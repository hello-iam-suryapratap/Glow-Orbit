using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private static CameraFollow _instance;
    public static CameraFollow Instance
    {
        get
        {
            if (_instance == null) _instance = Object.FindAnyObjectByType<CameraFollow>();
            return _instance;
        }
    }

    [Header("Tracking Target")]
    public Transform target;
    public float yOffset = 2.5f;
    public float smoothTime = 0.22f;

    private float currentMaxY;
    private float velocityY = 0f;
    private float initialY = 0f;

    private float shakeTimer = 0f;
    private float shakeDuration = 0f;
    private float shakeMagnitude = 0f;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        initialY = transform.position.y;
        currentMaxY = initialY;
    }

    private void LateUpdate()
    {
        if (target != null)
        {
            // Upward progression only: camera never scrolls backwards
            float desiredY = target.position.y + yOffset;
            if (desiredY > currentMaxY)
            {
                currentMaxY = desiredY;
            }
        }

        Vector3 shakeOffset = Vector3.zero;
        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;
            float damper = Mathf.Clamp01(shakeTimer / (shakeDuration > 0f ? shakeDuration : 1f));
            shakeOffset = (Vector3)(Random.insideUnitCircle * shakeMagnitude * damper);
        }

        float newY = Mathf.SmoothDamp(transform.position.y, currentMaxY, ref velocityY, smoothTime);
        transform.position = new Vector3(shakeOffset.x, newY + shakeOffset.y, transform.position.z);
    }

    public void Shake(float duration, float magnitude)
    {
        shakeDuration = duration;
        shakeTimer = duration;
        shakeMagnitude = magnitude;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public void ResetCamera()
    {
        currentMaxY = initialY;
        velocityY = 0f;
        shakeTimer = 0f;
        transform.position = new Vector3(0f, initialY, transform.position.z);
    }
}
