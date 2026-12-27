using System;
using System.Collections.Concurrent;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GlowOrbit.Monetization
{
    /// <summary>
    /// Thread-safe dispatcher that marshals callbacks from background/SDK threads onto Unity's main thread.
    /// Uses ConcurrentQueue for lock-free enqueueing and zero allocation when idle.
    /// Automatically persists across scene loads and cleans up safely on shutdown.
    /// </summary>
    public class UnityMainThreadDispatcher : MonoBehaviour
    {
        private static UnityMainThreadDispatcher _instance;
        private static int _mainThreadId;
        private static readonly ConcurrentQueue<Action> _executionQueue = new ConcurrentQueue<Action>();
        private static bool _isQuitting = false;

        public static UnityMainThreadDispatcher Instance => _instance;

        /// <summary>
        /// True if the calling code is executing on Unity's main thread.
        /// </summary>
        public static bool IsMainThread => System.Threading.Thread.CurrentThread.ManagedThreadId == _mainThreadId;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoInitialize()
        {
            _mainThreadId = System.Threading.Thread.CurrentThread.ManagedThreadId;
            _isQuitting = false;
            EnsureInstanceExists();
        }

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        private static void EditorInitialize()
        {
            _mainThreadId = System.Threading.Thread.CurrentThread.ManagedThreadId;
            UnityEditor.EditorApplication.update -= DrainQueue;
            UnityEditor.EditorApplication.update += DrainQueue;
        }
#endif

        /// <summary>
        /// Ensures a persistent dispatcher instance exists in the scene.
        /// Must only be called from Unity's main thread.
        /// </summary>
        public static void EnsureInstanceExists()
        {
            if (_isQuitting) return;
            if (!IsMainThread) return;

            if (_instance == null)
            {
                _instance = FindFirstObjectByType<UnityMainThreadDispatcher>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("[UnityMainThreadDispatcher]");
                    _instance = go.AddComponent<UnityMainThreadDispatcher>();
                    if (Application.isPlaying)
                    {
                        DontDestroyOnLoad(go);
                    }
                }
            }
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            _mainThreadId = System.Threading.Thread.CurrentThread.ManagedThreadId;

            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

#if UNITY_EDITOR
        private void OnEnable()
        {
            EditorApplication.update -= DrainQueue;
            EditorApplication.update += DrainQueue;
        }

        private void OnDisable()
        {
            EditorApplication.update -= DrainQueue;
        }
#endif

        private void OnApplicationQuit()
        {
            _isQuitting = true;
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
#if UNITY_EDITOR
            EditorApplication.update -= DrainQueue;
#endif
        }

        /// <summary>
        /// Schedules an action to run on Unity's main thread on the next frame update.
        /// Thread-safe; safe to call from any background or Android/iOS SDK thread.
        /// </summary>
        public static void Enqueue(Action action)
        {
            if (action == null || _isQuitting) return;

            _executionQueue.Enqueue(action);
            EnsureInstanceExists();
        }

        private void Update()
        {
            DrainQueue();
        }

        /// <summary>
        /// Drains all currently queued actions on the main thread.
        /// Catches and logs exceptions individually to prevent one faulty action from halting the queue.
        /// </summary>
        public static void DrainQueue()
        {
            while (_executionQueue.TryDequeue(out Action action))
            {
                try
                {
                    action?.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
            }
        }
    }
}
