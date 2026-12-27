using UnityEngine;

public class BallController : MonoBehaviour
{
    public enum State
    {
        Ready,
        Orbiting,
        Flying,
        Dead
    }

    [Header("Current State")]
    public State currentState = State.Ready;
    public Peg currentPeg;
    public Peg lastPeg;

    [Header("Motion Settings")]
    public float launchSpeed = 18f;
    public float currentAngle = 0f;
    public int orbitDirection = 1; // 1 = CCW, -1 = CW

    [Header("Visual Components")]
    public SpriteRenderer ballVisual;
    public TrailRenderer trailRenderer;

    [Header("Aim / Trajectory Guide")]
    public LineRenderer aimLine;
    public float aimLineLength = 3.2f;

    private Vector2 flightVelocity;
    private float flightDistance = 0f;
    private const float MAX_FLIGHT_DISTANCE = 18f;

    private float squashTimer = 0f;
    private bool hasTriggeredNearMiss = false;
    private float dissolveTimer = 0f;
    private Color baseBallColor = Color.white;

    private void Update()
    {
        switch (currentState)
        {
            case State.Ready:
            case State.Orbiting:
                UpdateOrbit();
                break;

            case State.Flying:
                UpdateFlight();
                break;

            case State.Dead:
                UpdateDeathDissolve();
                break;
        }

        UpdateScaleAnimation();
    }

    private Vector3 baseScale = new Vector3(0.42f, 0.42f, 1f);

    private void UpdateScaleAnimation()
    {
        if (currentState == State.Dead) return;

        if (squashTimer > 0f)
        {
            squashTimer -= Time.deltaTime * 6f;
            float scale = Mathf.Lerp(1.0f, 1.35f, Mathf.Clamp01(squashTimer));
            transform.localScale = baseScale * scale;
        }
        else if (currentState == State.Orbiting || currentState == State.Ready)
        {
            // Subtle breathing glow pulse while primed on peg
            float breath = 1.0f + 0.06f * Mathf.Sin(Time.time * 7f);
            transform.localScale = baseScale * breath;
        }
        else
        {
            transform.localScale = baseScale;
        }
    }

    private void UpdateDeathDissolve()
    {
        if (dissolveTimer > 0f)
        {
            dissolveTimer -= Time.deltaTime * 4f;
            if (ballVisual != null)
            {
                Color c = baseBallColor;
                c.a = Mathf.Clamp01(dissolveTimer);
                ballVisual.color = c;
            }
        }
    }

    private void UpdateOrbit()
    {
        if (currentPeg == null) return;

        // Advance orbit angle
        float angularSpeedRad = currentPeg.baseOrbitSpeed * Mathf.Deg2Rad;
        currentAngle += angularSpeedRad * orbitDirection * Time.deltaTime;

        // Keep angle within [-2PI, 2PI]
        if (currentAngle > Mathf.PI * 2f) currentAngle -= Mathf.PI * 2f;
        else if (currentAngle < -Mathf.PI * 2f) currentAngle += Mathf.PI * 2f;

        // Position on circular orbit around current peg
        Vector3 pegPos = currentPeg.transform.position;
        float x = pegPos.x + Mathf.Cos(currentAngle) * currentPeg.orbitRadius;
        float y = pegPos.y + Mathf.Sin(currentAngle) * currentPeg.orbitRadius;
        transform.position = new Vector3(x, y, 0f);

        UpdateAimLine();
    }

    private Gradient normalGradient;
    private Gradient alignedGradient;

    private void Awake()
    {
        if (transform.localScale.x > 0.05f) baseScale = transform.localScale;
        if (ballVisual != null) baseBallColor = ballVisual.color;

        normalGradient = new Gradient();
        normalGradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(new Color(0f, 1f, 1f), 0f), new GradientColorKey(new Color(0f, 0.6f, 1f), 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0.85f, 0f), new GradientAlphaKey(0f, 1f) }
        );

        alignedGradient = new Gradient();
        alignedGradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(new Color(1f, 0.92f, 0.15f), 0f), new GradientColorKey(new Color(0.3f, 1f, 0.2f), 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0f), new GradientAlphaKey(0.2f, 1f) }
        );
    }

    private void UpdateAimLine()
    {
        if (aimLine == null) return;

        if (currentState == State.Orbiting || currentState == State.Ready)
        {
            aimLine.enabled = true;
            Vector2 tangent = new Vector2(-Mathf.Sin(currentAngle), Mathf.Cos(currentAngle)) * orbitDirection;
            Vector3 startPos = transform.position;

            bool isAligned = false;
            if (PegSpawner.Instance != null && currentPeg != null)
            {
                isAligned = PegSpawner.Instance.IsAimingAtNextPeg(startPos, tangent.normalized, currentPeg);
            }

            // If aligned with the next peg, extend line all the way to target and turn bright gold
            float currentLength = isAligned ? (aimLineLength * 1.35f) : aimLineLength;
            Vector3 endPos = startPos + (Vector3)(tangent.normalized * currentLength);

            aimLine.positionCount = 2;
            aimLine.SetPosition(0, startPos);
            aimLine.SetPosition(1, endPos);

            if (normalGradient == null) Awake();

            aimLine.colorGradient = isAligned ? alignedGradient : normalGradient;
            aimLine.startWidth = isAligned ? 0.20f : 0.13f;
            aimLine.endWidth = isAligned ? 0.04f : 0.02f;
        }
        else
        {
            aimLine.enabled = false;
        }
    }

    public void Launch()
    {
        if (currentState != State.Orbiting && currentState != State.Ready) return;
        if (currentPeg == null) return;

        // Unit tangent vector based on instantaneous angle and orbit direction
        Vector2 tangent = new Vector2(-Mathf.Sin(currentAngle), Mathf.Cos(currentAngle)) * orbitDirection;
        flightVelocity = tangent.normalized * launchSpeed;

        lastPeg = currentPeg;
        currentPeg = null;
        flightDistance = 0f;
        hasTriggeredNearMiss = false;
        squashTimer = 0f;
        currentState = State.Flying;

        // Visual & Audio Launch Feedback
        if (lastPeg != null)
        {
            lastPeg.OnBallLaunch();
        }

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayLaunch();
        }

        if (aimLine != null)
        {
            aimLine.enabled = false;
        }

        if (trailRenderer != null)
        {
            trailRenderer.emitting = true;
        }
    }

    private void UpdateFlight()
    {
        Vector2 prevPos = transform.position;
        Vector2 step = flightVelocity * Time.deltaTime;
        Vector2 newPos = prevPos + step;
        flightDistance += step.magnitude;

        transform.position = new Vector3(newPos.x, newPos.y, 0f);

        // Continuous collision check along the movement segment
        if (PegSpawner.Instance != null)
        {
            Peg caughtPeg = PegSpawner.Instance.CheckCatchSegment(prevPos, newPos, lastPeg);
            if (caughtPeg != null)
            {
                CatchPeg(caughtPeg);
                return;
            }

            // Near-miss detection: passes narrowly outside catch radius
            if (!hasTriggeredNearMiss && lastPeg != null)
            {
                Peg targetPeg = PegSpawner.Instance.GetNextPegAhead(lastPeg);
                if (targetPeg != null)
                {
                    float dist = Vector2.Distance(newPos, targetPeg.transform.position);
                    if (dist > targetPeg.catchRadius && dist <= targetPeg.catchRadius + 0.45f)
                    {
                        hasTriggeredNearMiss = true;
                        targetPeg.OnNearMiss();
                        if (SoundEffects.Instance != null)
                        {
                            SoundEffects.Instance.PlayNearMiss();
                        }
                    }
                }
            }
        }

        // Out of bounds / miss check
        CheckMissCondition();
    }

    private void CatchPeg(Peg peg)
    {
        currentPeg = peg;
        lastPeg = peg;

        // Determine angle of entry relative to new peg center
        Vector2 diff = (Vector2)transform.position - (Vector2)peg.transform.position;
        currentAngle = Mathf.Atan2(diff.y, diff.x);

        // Snap position onto new orbit radius
        float x = peg.transform.position.x + Mathf.Cos(currentAngle) * peg.orbitRadius;
        float y = peg.transform.position.y + Mathf.Sin(currentAngle) * peg.orbitRadius;
        transform.position = new Vector3(x, y, 0f);

        // Reverse orbit direction on each catch for an addictive rhythmic feel
        orbitDirection = -orbitDirection;

        currentState = State.Orbiting;
        squashTimer = 1.0f; // Trigger ball catch punch bounce

        if (ballVisual != null)
        {
            Color c = baseBallColor;
            c.a = 1f;
            ballVisual.color = c;
        }

        peg.PulseCatch();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPegCatch(peg);
        }
    }

    private void CheckMissCondition()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 camPos = cam.transform.position;
        float camHalfHeight = cam.orthographicSize;
        float camHalfWidth = camHalfHeight * cam.aspect;

        // If the ball has traveled too far, or left the horizontal/vertical boundary
        bool outHorizontal = Mathf.Abs(transform.position.x - camPos.x) > (camHalfWidth + 3.0f);
        bool outBottom = transform.position.y < (camPos.y - camHalfHeight - 2.5f);
        bool outTop = transform.position.y > (camPos.y + camHalfHeight + 8f);
        bool maxDistReached = flightDistance > MAX_FLIGHT_DISTANCE;

        if (outHorizontal || outBottom || outTop || maxDistReached)
        {
            Die();
        }
    }

    public void Die()
    {
        if (currentState == State.Dead) return;

        currentState = State.Dead;
        dissolveTimer = 1.0f;

        if (aimLine != null)
        {
            aimLine.enabled = false;
        }

        if (trailRenderer != null)
        {
            trailRenderer.emitting = false;
        }

        if (CameraFollow.Instance != null)
        {
            CameraFollow.Instance.Shake(0.25f, 0.20f);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameOver();
        }
    }

    public void ResetBall(Peg startPeg)
    {
        currentPeg = startPeg;
        lastPeg = null;
        currentAngle = 0f;
        orbitDirection = 1;
        currentState = State.Ready;
        flightDistance = 0f;
        squashTimer = 0f;
        hasTriggeredNearMiss = false;
        dissolveTimer = 0f;

        if (ballVisual != null)
        {
            Color c = baseBallColor;
            c.a = 1f;
            ballVisual.color = c;
        }
        transform.localScale = baseScale;

        if (trailRenderer != null)
        {
            trailRenderer.Clear();
            trailRenderer.emitting = true;
        }

        if (currentPeg != null)
        {
            UpdateOrbit();
        }

        UpdateAimLine();
    }

    public void ApplySkin(SkinData skin)
    {
        if (skin == null) return;

        baseBallColor = skin.ballColor;
        if (ballVisual != null)
        {
            Color c = skin.ballColor;
            c.a = (currentState == State.Dead) ? ballVisual.color.a : 1f;
            ballVisual.color = c;
        }

        if (trailRenderer != null)
        {
            Gradient g = new Gradient();
            g.SetKeys(
                new GradientColorKey[] { 
                    new GradientColorKey(skin.trailColorStart, 0.0f), 
                    new GradientColorKey(skin.trailColorEnd, 1.0f) 
                },
                new GradientAlphaKey[] { 
                    new GradientAlphaKey(skin.trailColorStart.a, 0.0f), 
                    new GradientAlphaKey(skin.trailColorEnd.a, 1.0f) 
                }
            );
            trailRenderer.colorGradient = g;
        }
    }

    public void ApplyBallCosmetic(ShopItemDefinition item)
    {
        if (item == null) return;
        baseBallColor = item.ballColor;
        if (ballVisual != null)
        {
            Color c = item.ballColor;
            c.a = (currentState == State.Dead) ? ballVisual.color.a : 1f;
            ballVisual.color = c;
        }
    }

    public void ApplyTrailCosmetic(ShopItemDefinition item)
    {
        if (item == null) return;
        if (trailRenderer != null)
        {
            Gradient g = new Gradient();
            g.SetKeys(
                new GradientColorKey[] {
                    new GradientColorKey(item.trailColorStart, 0.0f),
                    new GradientColorKey(item.trailColorEnd, 1.0f)
                },
                new GradientAlphaKey[] {
                    new GradientAlphaKey(item.trailColorStart.a, 0.0f),
                    new GradientAlphaKey(item.trailColorEnd.a, 1.0f)
                }
            );
            trailRenderer.colorGradient = g;
            if (item.trailWidth > 0.05f)
            {
                trailRenderer.startWidth = item.trailWidth;
            }
        }
    }
}
