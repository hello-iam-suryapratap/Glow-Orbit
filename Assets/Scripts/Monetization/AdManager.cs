using System;
using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;

namespace GlowOrbit.Monetization
{
    public enum AdInitState
    {
        Uninitialized,
        Initializing,
        Ready,
        Failed
    }

    /// <summary>
    /// Centralized monetization service for Glow Orbit.
    /// Manages Google Mobile Ads initialization, ad request state machines, audio/gameplay pause & resume,
    /// and provides clean, decoupled APIs for Rewarded and Interstitial ads.
    /// Gameplay systems MUST communicate through AdManager rather than directly calling Google Mobile Ads.
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        private static AdManager _instance;
        public static AdManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    // Find existing instance or create persistent singleton
                    _instance = FindFirstObjectByType<AdManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("[AdManager]");
                        _instance = go.AddComponent<AdManager>();
                        if (Application.isPlaying)
                        {
                            DontDestroyOnLoad(go);
                        }
                    }
                }
                return _instance;
            }
        }

        [Header("State")]
        [SerializeField] private AdInitState _initState = AdInitState.Uninitialized;
        public AdInitState InitState => _initState;

        private RewardedAdService _rewardedService;
        private InterstitialAdService _interstitialService;

        public RewardedAdService RewardedService
        {
            get
            {
                if (_rewardedService == null) InitializeServices();
                return _rewardedService;
            }
        }

        public InterstitialAdService InterstitialService
        {
            get
            {
                if (_interstitialService == null) InitializeServices();
                return _interstitialService;
            }
        }

        // Game Pause & Audio Restoration state
        private float _cachedTimeScale = 1f;
        private bool _cachedAudioPaused = false;
        private bool _isAdShowing = false;
        public bool IsAdShowing => _isAdShowing;

        [Header("Interstitial Rules & State")]
        [SerializeField] private int _lossCounter = 0;
        public int LossCounter => _lossCounter;

        private float _lastInterstitialShowTime = -9999f;
        public float LastInterstitialShowTime => _lastInterstitialShowTime;

        public bool IsInterstitialOnCooldown => (Time.unscaledTime - _lastInterstitialShowTime) < AdConfiguration.InterstitialCooldownSeconds;
        public float RemainingInterstitialCooldown => Mathf.Max(0f, AdConfiguration.InterstitialCooldownSeconds - (Time.unscaledTime - _lastInterstitialShowTime));

        // Events for listeners / UI
        public event Action<AdInitState> OnInitStateChanged;
        public event Action OnRewardedLoaded;
        public event Action OnInterstitialLoaded;
        public event Action<int> OnLossCounterChanged;
        public event Action OnInterstitialEligible;
        public event Action OnInterstitialSkipped;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }

            InitializeServices();
        }

        private void Start()
        {
            if (_initState == AdInitState.Uninitialized)
            {
                InitializeConsentAndAds();
            }
        }

        /// <summary>
        /// Initiates the Google User Messaging Platform (UMP) consent flow, followed by Mobile Ads initialization.
        /// Handles offline state, returning users, and cached consent without blocking gameplay.
        /// </summary>
        public void InitializeConsentAndAds()
        {
            if (_initState == AdInitState.Initializing || _initState == AdInitState.Ready)
            {
                return;
            }

            Debug.Log("[AdManager] Requesting UMP consent information update...");
            var request = new ConsentRequestParameters();

            ConsentInformation.Update(request, (FormError updateError) =>
            {
                UnityMainThreadDispatcher.Enqueue(() =>
                {
                    if (updateError != null)
                    {
                        Debug.LogWarning($"[AdManager] ConsentInformation.Update failed: {updateError.Message}. Proceeding with cached/default consent.");
                    }

                    // Load and show consent form if required by regional privacy regulations (e.g. GDPR/EEA)
                    ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) =>
                    {
                        UnityMainThreadDispatcher.Enqueue(() =>
                        {
                            if (formError != null)
                            {
                                Debug.LogWarning($"[AdManager] ConsentForm display error: {formError.Message}");
                            }

                            if (CanRequestAds())
                            {
                                InitializeGoogleMobileAds();
                            }
                            else
                            {
                                Debug.Log("[AdManager] Cannot request ads yet based on UMP consent status.");
                            }
                        });
                    });
                });
            });
        }

        private void InitializeServices()
        {
            _rewardedService = new RewardedAdService();
            _interstitialService = new InterstitialAdService();

            // Rewarded service event forwarding
            _rewardedService.OnAdOpened += HandleAdOpened;
            _rewardedService.OnAdClosed += HandleAdClosed;
            _rewardedService.OnAdFailedToShow += (err) => HandleAdClosed();
            _rewardedService.OnAdLoaded += () => OnRewardedLoaded?.Invoke();

            // Interstitial service event forwarding
            _interstitialService.OnAdOpened += HandleAdOpened;
            _interstitialService.OnAdClosed += HandleAdClosed;
            _interstitialService.OnAdFailedToShow += (err) => HandleAdClosed();
            _interstitialService.OnAdLoaded += () => OnInterstitialLoaded?.Invoke();
        }

        /// <summary>
        /// Initializes the Google Mobile Ads SDK exactly once at startup.
        /// Initialization errors are handled gracefully without interrupting normal gameplay.
        /// </summary>
        public void InitializeGoogleMobileAds()
        {
            if (_initState == AdInitState.Initializing || _initState == AdInitState.Ready)
            {
                Debug.Log($"[AdManager] SDK already {_initState}. Skipping duplicate initialization.");
                return;
            }

            _initState = AdInitState.Initializing;
            OnInitStateChanged?.Invoke(_initState);
            Debug.Log("[AdManager] Initializing Google Mobile Ads SDK...");

            try
            {
                MobileAds.Initialize((InitializationStatus initStatus) =>
                {
                    UnityMainThreadDispatcher.Enqueue(() =>
                    {
                        if (initStatus == null)
                        {
                            Debug.LogWarning("[AdManager] InitializationStatus was null.");
                            _initState = AdInitState.Failed;
                            OnInitStateChanged?.Invoke(_initState);
                            return;
                        }

                        _initState = AdInitState.Ready;
                        Debug.Log("[AdManager] Google Mobile Ads SDK successfully initialized.");
                        OnInitStateChanged?.Invoke(_initState);

                        // Preload initial test ads only if consent allows
                        if (CanRequestAds())
                        {
                            LoadRewarded();
                            LoadInterstitial();
                        }
                        else
                        {
                            Debug.Log("[AdManager] Cannot request ads yet according to consent rules.");
                        }
                    });
                });
            }
            catch (Exception ex)
            {
                Debug.LogError($"[AdManager] Exception during MobileAds.Initialize: {ex.Message}");
                _initState = AdInitState.Failed;
                OnInitStateChanged?.Invoke(_initState);
                // Gameplay continues normally
            }
        }

        /// <summary>
        /// Checks whether privacy/consent guidelines currently permit ad requests.
        /// Respects official Google UMP (User Messaging Platform) ConsentInformation.CanRequestAds().
        /// Safe in offline state, Editor, and test environments.
        /// </summary>
        public bool CanRequestAds()
        {
            // Official UMP query
            if (ConsentInformation.CanRequestAds())
            {
                return true;
            }

            // Fallback for Editor and Development Test Mode when native UMP provider is not available
            if (AdConfiguration.IsTestMode || Application.isEditor)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Returns true if regional privacy regulations require exposing a privacy/consent management option in settings.
        /// </summary>
        public bool IsPrivacyOptionsRequired()
        {
            return ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
        }

        /// <summary>
        /// Opens the Google UMP Privacy Options form if required, allowing the user to update their consent choices.
        /// </summary>
        public void ShowPrivacyOptionsForm(Action onComplete = null)
        {
            ConsentForm.ShowPrivacyOptionsForm((FormError error) =>
            {
                UnityMainThreadDispatcher.Enqueue(() =>
                {
                    if (error != null)
                    {
                        Debug.LogWarning($"[AdManager] Error showing privacy options form: {error.Message}");
                    }
                    onComplete?.Invoke();
                });
            });
        }

        #region Public Ad APIs

        /// <summary>
        /// Returns true if a rewarded ad is loaded and ready to show.
        /// </summary>
        public bool IsRewardedReady()
        {
            return _rewardedService != null && _rewardedService.IsReady;
        }

        /// <summary>
        /// Loads a new rewarded ad if not already loaded or loading.
        /// </summary>
        public void LoadRewarded(bool force = false)
        {
            if (_rewardedService == null) return;
            _rewardedService.Load(force);
        }

        /// <summary>
        /// Displays a full-screen rewarded ad.
        /// Guaranteed:
        /// - Reward is only granted through official callback.
        /// - Cannot show two ads simultaneously.
        /// - Pauses and restores audio and timescale properly.
        /// </summary>
        public void ShowRewarded(Action onRewardGranted, Action onClosed = null, Action<string> onFailed = null)
        {
            if (_isAdShowing)
            {
                Debug.LogWarning("[AdManager] Cannot show Rewarded Ad while another ad is already active.");
                onFailed?.Invoke("Ad is already showing.");
                return;
            }

            if (!IsRewardedReady())
            {
                Debug.LogWarning("[AdManager] Rewarded ad is not ready.");
                onFailed?.Invoke("Rewarded ad is not ready.");
                return;
            }

            _rewardedService.Show(onRewardGranted, onClosed, onFailed);
        }

        /// <summary>
        /// Returns true if an interstitial ad is loaded and ready to show.
        /// </summary>
        public bool IsInterstitialReady()
        {
            return _interstitialService != null && _interstitialService.IsReady;
        }

        /// <summary>
        /// Loads a new interstitial ad if not already loaded or loading.
        /// </summary>
        public void LoadInterstitial(bool force = false)
        {
            if (_interstitialService == null) return;
            _interstitialService.Load(force);
        }

        /// <summary>
        /// Displays a full-screen interstitial ad.
        /// If unavailable, silently fails and calls onFailed without blocking the game.
        /// </summary>
        public void ShowInterstitial(Action onClosed = null, Action<string> onFailed = null)
        {
            if (GameManager.Instance != null && GameManager.Instance.currentState == GameManager.GameState.Playing)
            {
                Debug.LogWarning("[AdManager] Cannot show Interstitial during active gameplay.");
                onFailed?.Invoke("Cannot show interstitial during active gameplay.");
                return;
            }

            if (_isAdShowing)
            {
                Debug.LogWarning("[AdManager] Cannot show Interstitial while another ad is already active.");
                onFailed?.Invoke("Ad is already showing.");
                return;
            }

            if (!IsInterstitialReady())
            {
                Debug.Log("[AdManager] Interstitial not ready. Silently continuing game.");
                onFailed?.Invoke("Interstitial ad is not ready.");
                return;
            }

            _interstitialService.Show(onClosed, onFailed);
        }

        #endregion

        #region Interstitial Eligibility & Game Over Flow

        /// <summary>
        /// Handles Game Over loss progression for interstitial ads according to GDD specifications:
        /// 1. Verifies higher-priority modal state (Distance Reward modal takes absolute priority; interstitial deferred/skipped).
        /// 2. Verifies game state (never during active gameplay).
        /// 3. Increments eligible loss counter.
        /// 4. Checks loss threshold (default 5).
        /// 5. Verifies time-based cooldown (default 120s).
        /// 6. Verifies ad readiness, consent, and single-showing protection.
        /// 7. Triggers ad or gracefully recovers without interrupting the player.
        /// </summary>
        public void HandleGameOverLoss()
        {
            if (!UnityMainThreadDispatcher.IsMainThread)
            {
                UnityMainThreadDispatcher.Enqueue(HandleGameOverLoss);
                return;
            }

            // 1. Check Distance Reward priority: Never overlay or conflict with Distance Reward cosmetic flows
            bool isDistanceRewardActive = (DistanceRewardModal.Instance != null && DistanceRewardModal.Instance.IsOpen)
                || (DistanceRewardManager.Instance != null && DistanceRewardManager.Instance.IsRewardReadyForReveal());

            if (isDistanceRewardActive)
            {
                Debug.Log("[AdManager] Distance Reward modal active or ready for reveal. Skipping interstitial to prioritize cosmetic rewarded ad.");
                _lossCounter = 0; // Reset counter so player is not immediately served another ad upon completing or closing the reward
                OnLossCounterChanged?.Invoke(_lossCounter);
                OnInterstitialSkipped?.Invoke();
                return;
            }

            // 2. Never show during active gameplay
            if (GameManager.Instance != null && GameManager.Instance.currentState == GameManager.GameState.Playing)
            {
                Debug.LogWarning("[AdManager] Cannot process interstitial loss during active gameplay.");
                return;
            }

            // 3. Prevent duplicate calls if an ad is already showing
            if (_isAdShowing)
            {
                Debug.LogWarning("[AdManager] Ad already displaying. Ignoring duplicate GameOver event.");
                return;
            }

            // 4. Increment loss counter
            _lossCounter++;
            Debug.Log($"[AdManager] Game Over recorded. Loss counter: {_lossCounter}/{AdConfiguration.InterstitialLossThreshold}");
            OnLossCounterChanged?.Invoke(_lossCounter);

            // 5. Check if threshold reached
            if (_lossCounter < AdConfiguration.InterstitialLossThreshold)
            {
                return;
            }

            // 6. Threshold reached (5 losses) — Evaluate eligibility rules
            if (!AdConfiguration.IsInterstitialEnabled)
            {
                Debug.Log("[AdManager] Interstitial ads are disabled by configuration. Skipping and resetting loss counter.");
                _lossCounter = 0;
                OnLossCounterChanged?.Invoke(_lossCounter);
                OnInterstitialSkipped?.Invoke();
                return;
            }

            if (!CanRequestAds())
            {
                Debug.Log("[AdManager] Privacy/Consent does not permit ad requests. Skipping and resetting loss counter.");
                _lossCounter = 0;
                OnLossCounterChanged?.Invoke(_lossCounter);
                OnInterstitialSkipped?.Invoke();
                return;
            }

            // Check Cooldown
            if (IsInterstitialOnCooldown)
            {
                Debug.Log($"[AdManager] Interstitial eligible by losses ({_lossCounter}), but on cooldown ({RemainingInterstitialCooldown:F1}s remaining). Skipping and resetting loss counter.");
                _lossCounter = 0;
                OnLossCounterChanged?.Invoke(_lossCounter);
                OnInterstitialSkipped?.Invoke();
                return;
            }

            // Check Ad Readiness
            if (!IsInterstitialReady())
            {
                Debug.Log("[AdManager] Interstitial threshold reached, but ad is not ready. Skipping without blocking and requesting preload.");
                _lossCounter = 0;
                OnLossCounterChanged?.Invoke(_lossCounter);
                OnInterstitialSkipped?.Invoke();
                LoadInterstitial();
                return;
            }

            // All eligibility criteria passed! Trigger interstitial
            Debug.Log($"[AdManager] Loss threshold reached ({_lossCounter}) and cooldown satisfied. Showing Interstitial Ad...");
            _lossCounter = 0;
            _lastInterstitialShowTime = Time.unscaledTime;
            OnLossCounterChanged?.Invoke(_lossCounter);
            OnInterstitialEligible?.Invoke();

            ShowInterstitial(
                onClosed: () =>
                {
                    Debug.Log("[AdManager] Interstitial closed cleanly after GameOver.");
                },
                onFailed: (err) =>
                {
                    Debug.LogWarning($"[AdManager] Interstitial failed on GameOver: {err}. Gameplay continues normally.");
                }
            );
        }

        public void ResetLossCounter()
        {
            _lossCounter = 0;
            OnLossCounterChanged?.Invoke(_lossCounter);
            Debug.Log("[AdManager] Interstitial loss counter reset to 0.");
        }

        public void SetLossCounter(int count)
        {
            _lossCounter = Mathf.Max(0, count);
            OnLossCounterChanged?.Invoke(_lossCounter);
            Debug.Log($"[AdManager] Interstitial loss counter set to {_lossCounter}.");
        }

        public void ResetInterstitialCooldown()
        {
            _lastInterstitialShowTime = -9999f;
            Debug.Log("[AdManager] Interstitial cooldown reset.");
        }

        public void SetLastInterstitialShowTime(float time)
        {
            _lastInterstitialShowTime = time;
        }

        #endregion

        #region Game Pause / Resume & Audio Handling

        private void HandleAdOpened()
        {
            if (!UnityMainThreadDispatcher.IsMainThread)
            {
                UnityMainThreadDispatcher.Enqueue(HandleAdOpened);
                return;
            }

            PauseGameForAd();
        }

        private void HandleAdClosed()
        {
            if (!UnityMainThreadDispatcher.IsMainThread)
            {
                UnityMainThreadDispatcher.Enqueue(HandleAdClosed);
                return;
            }

            ResumeGameAfterAd();
        }

        /// <summary>
        /// Pauses audio and caches timescale on Unity main thread while an ad is displaying.
        /// </summary>
        public void PauseGameForAd()
        {
            if (!UnityMainThreadDispatcher.IsMainThread)
            {
                UnityMainThreadDispatcher.Enqueue(PauseGameForAd);
                return;
            }

            _isAdShowing = true;

            // Cache current state before ad takes over the screen
            _cachedTimeScale = Time.timeScale;
            _cachedAudioPaused = AudioListener.pause;

            // Pause audio
            AudioListener.pause = true;

            Debug.Log($"[AdManager] Full-screen ad opened. Audio muted. Cached timeScale: {_cachedTimeScale}");
        }

        /// <summary>
        /// Restores audio and timescale on Unity main thread after an ad completes or is dismissed.
        /// </summary>
        public void ResumeGameAfterAd()
        {
            if (!UnityMainThreadDispatcher.IsMainThread)
            {
                UnityMainThreadDispatcher.Enqueue(ResumeGameAfterAd);
                return;
            }

            _isAdShowing = false;
            if (_rewardedService != null) _rewardedService.ResetShowingState();
            if (_interstitialService != null) _interstitialService.ResetShowingState();

            // Restore exact state prior to ad
            AudioListener.pause = _cachedAudioPaused;
            Time.timeScale = _cachedTimeScale;

            Debug.Log($"[AdManager] Full-screen ad closed. Audio restored to {_cachedAudioPaused}. TimeScale restored to {_cachedTimeScale}.");
        }

        #endregion
    }
}
