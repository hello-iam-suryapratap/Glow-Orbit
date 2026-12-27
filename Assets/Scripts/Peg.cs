using UnityEngine;

public enum PegVisualRole
{
    Future,
    NextTarget,
    CurrentPivot,
    Previous
}

public class Peg : MonoBehaviour
{
    [Header("Peg Parameters")]
    public float catchRadius = 1.63f; // Base 1.35 + default 0.28 margin
    public float orbitRadius = 1.35f;
    public float baseOrbitSpeed = 180f;

    [Header("Visuals")]
    public SpriteRenderer coreVisual;
    public SpriteRenderer ringVisual;
    public SpriteRenderer rippleVisual;
    public PegVisualRole currentRole = PegVisualRole.Future;

    [Header("Movement")]
    public bool isOscillating = false;
    public float oscillateSpeed = 1.4f;
    public float oscillateWidth = 1.2f;
    public bool isRandomMovement = false;

    private Vector3 initialPosition;
    private float oscillationTimeOffset;
    private Vector3 baseScale = Vector3.one;
    private float pulseTimer = 0f;
    private float rippleTimer = 0f;
    private float launchFlareTimer = 0f;
    private float nearMissTimer = 0f;

    private Color baseCoreColor = new Color(1f, 0.15f, 0.55f, 1f);
    private Color baseRingColor = new Color(0f, 0.94f, 1f, 1f);

    private void Awake()
    {
        initialPosition = transform.position;
        oscillationTimeOffset = Random.Range(0f, Mathf.PI * 2f);
        baseScale = transform.localScale;

        if (coreVisual != null) baseCoreColor = coreVisual.color;
        if (ringVisual != null) baseRingColor = ringVisual.color;
    }

    private void Update()
    {
        if (isOscillating)
        {
            float speedMultiplier = isRandomMovement ? (1f + 0.25f * Mathf.Sin(Time.time * 3f)) : 1f;
            float offsetX = Mathf.Sin((Time.time * oscillateSpeed * speedMultiplier) + oscillationTimeOffset) * oscillateWidth;
            transform.position = new Vector3(initialPosition.x + offsetX, initialPosition.y, initialPosition.z);
        }

        // Catch scale punch feedback
        if (pulseTimer > 0f)
        {
            pulseTimer -= Time.deltaTime * 5f;
            float scaleMultiplier = Mathf.Lerp(1.0f, 1.35f, Mathf.Clamp01(pulseTimer));
            transform.localScale = baseScale * scaleMultiplier;
        }
        else
        {
            transform.localScale = baseScale;
        }

        // Catch ripple / shockwave expansion and fade
        if (rippleVisual != null)
        {
            if (rippleTimer > 0f)
            {
                rippleTimer -= Time.deltaTime * 3.5f;
                float progress = 1f - Mathf.Clamp01(rippleTimer);
                rippleVisual.transform.localScale = Vector3.one * Mathf.Lerp(1.0f, 2.5f, progress);
                Color c = rippleVisual.color;
                c.a = Mathf.Lerp(0.85f, 0f, progress);
                rippleVisual.color = c;
            }
            else if (nearMissTimer > 0f)
            {
                nearMissTimer -= Time.deltaTime * 4.5f;
                float progress = 1f - Mathf.Clamp01(nearMissTimer);
                rippleVisual.transform.localScale = Vector3.one * Mathf.Lerp(1.0f, 1.6f, progress);
                Color c = baseRingColor;
                c.a = Mathf.Lerp(0.45f, 0f, progress);
                rippleVisual.color = c;
            }
            else
            {
                Color c = rippleVisual.color;
                c.a = 0f;
                rippleVisual.color = c;
            }
        }

        UpdateVisualRolePresentation();
    }

    private void UpdateVisualRolePresentation()
    {
        float targetRingAlpha = 0.85f;
        float targetCoreAlpha = 1.0f;
        float ringScaleBonus = 1.0f;

        switch (currentRole)
        {
            case PegVisualRole.CurrentPivot:
                targetRingAlpha = 1.0f;
                targetCoreAlpha = 1.0f;
                if (launchFlareTimer > 0f)
                {
                    launchFlareTimer -= Time.deltaTime * 6f;
                    ringScaleBonus = Mathf.Lerp(1.0f, 1.25f, Mathf.Clamp01(launchFlareTimer));
                    targetRingAlpha = Mathf.Lerp(1.0f, 1.3f, Mathf.Clamp01(launchFlareTimer));
                }
                break;

            case PegVisualRole.NextTarget:
                // Pulsing accent on next target so the player clearly identifies the destination peg
                float pulse = 0.80f + 0.20f * Mathf.Sin(Time.time * 6f);
                targetRingAlpha = pulse;
                targetCoreAlpha = 1.0f;
                ringScaleBonus = 1.0f + 0.04f * Mathf.Sin(Time.time * 6f);
                break;

            case PegVisualRole.Previous:
                // Previous pegs fade out into the background
                targetRingAlpha = 0.35f;
                targetCoreAlpha = 0.40f;
                break;

            case PegVisualRole.Future:
                targetRingAlpha = 0.70f;
                targetCoreAlpha = 0.85f;
                break;
        }

        if (ringVisual != null)
        {
            Color rc = baseRingColor;
            rc.a = targetRingAlpha;
            ringVisual.color = rc;
            ringVisual.transform.localScale = Vector3.one * ringScaleBonus;
        }

        if (coreVisual != null)
        {
            Color cc = baseCoreColor;
            cc.a = targetCoreAlpha;
            coreVisual.color = cc;
        }
    }

    public void SetRole(PegVisualRole newRole)
    {
        currentRole = newRole;
    }

    public void SetThemeColor(Color themeColor)
    {
        baseRingColor = themeColor;
        if (rippleVisual != null)
        {
            rippleVisual.color = themeColor;
        }
    }

    public void OnBallLaunch()
    {
        launchFlareTimer = 1.0f;
    }

    public void OnNearMiss()
    {
        nearMissTimer = 1.0f;
        if (CatchParticles.Instance != null)
        {
            CatchParticles.Instance.EmitSparks(transform.position, 6);
        }
    }

    public void PulseCatch()
    {
        pulseTimer = 1.0f;
        rippleTimer = 1.0f;

        if (CameraFollow.Instance != null)
        {
            CameraFollow.Instance.Shake(0.08f, 0.08f);
        }

        if (CatchParticles.Instance != null)
        {
            CatchParticles.Instance.EmitSparks(transform.position, 16);
        }
    }

    public void ApplyDifficulty(DifficultyStage stage, int score)
    {
        if (stage == null) return;

        float scaleFactor = stage.pegScale;
        baseScale = Vector3.one * scaleFactor;
        transform.localScale = baseScale;

        // Orbit radius matches visual peg size
        orbitRadius = 1.35f * scaleFactor;

        // Catch radius includes forgiving, fair collision margin
        catchRadius = orbitRadius + stage.collisionMargin;

        baseOrbitSpeed = stage.orbitSpeed;
        isOscillating = stage.hasMovement;
        oscillateSpeed = stage.moveSpeed;
        oscillateWidth = stage.moveWidth;
        isRandomMovement = stage.isRandomMovement;
    }

    public void ResetPosition(Vector3 newPos)
    {
        transform.position = newPos;
        initialPosition = newPos;
        transform.localScale = baseScale;
        pulseTimer = 0f;
        rippleTimer = 0f;

        if (rippleVisual != null)
        {
            Color c = rippleVisual.color;
            c.a = 0f;
            rippleVisual.color = c;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, catchRadius);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, orbitRadius);
    }
}
