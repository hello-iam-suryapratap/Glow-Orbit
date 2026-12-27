using System;
using UnityEngine;

public class DistanceTracker : MonoBehaviour
{
    private static DistanceTracker _instance;
    public static DistanceTracker Instance
    {
        get
        {
            if (_instance == null) _instance = UnityEngine.Object.FindAnyObjectByType<DistanceTracker>();
            return _instance;
        }
    }

    [Header("Distance Tracking")]
    [SerializeField] private float distanceMultiplier = 4.0f;
    public float currentDistance = 0f;

    [Header("Runtime State")]
    public bool isTracking = false;
    private float startPegY = 0f;
    private float highestPointReached = 0f;

    [Header("References")]
    public BallController ball;

    public event Action<float> OnDistanceChanged;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    public void Initialize(float multiplier, BallController ballRef)
    {
        distanceMultiplier = multiplier;
        if (ballRef != null) ball = ballRef;
    }

    public void StartTracking(float startY)
    {
        startPegY = startY;
        highestPointReached = startY;
        currentDistance = 0f;
        isTracking = true;
        OnDistanceChanged?.Invoke(0f);
    }

    public void StopTracking()
    {
        isTracking = false;
    }

    public void ResetDistance()
    {
        currentDistance = 0f;
        highestPointReached = startPegY;
        isTracking = false;
        OnDistanceChanged?.Invoke(0f);
    }

    public void AddDistance(float amount)
    {
        if (!isTracking) return;
        currentDistance += amount;
        OnDistanceChanged?.Invoke(currentDistance);
    }

    private void Update()
    {
        if (!isTracking) return;

        if (GameManager.Instance != null && GameManager.Instance.currentState != GameManager.GameState.Playing)
        {
            return;
        }

        if (ball == null)
        {
            if (GameManager.Instance != null) ball = GameManager.Instance.ball;
            if (ball == null) return;
        }

        // Only track if ball is in active orbit or flight
        if (ball.currentState == BallController.State.Dead) return;

        float ballY = ball.transform.position.y;
        if (ballY > highestPointReached)
        {
            highestPointReached = ballY;
            float rawAscent = Mathf.Max(0f, highestPointReached - startPegY);
            float newDist = rawAscent * distanceMultiplier;

            if (Mathf.Abs(newDist - currentDistance) >= 0.1f)
            {
                currentDistance = newDist;
                OnDistanceChanged?.Invoke(currentDistance);
            }
        }
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    public void SetTestDistance(float distance)
    {
        currentDistance = Mathf.Max(0f, distance);
        OnDistanceChanged?.Invoke(currentDistance);
    }
#endif
}
