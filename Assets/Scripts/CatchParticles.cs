using UnityEngine;

public class CatchParticles : MonoBehaviour
{
    public static CatchParticles Instance { get; private set; }

    public Material particleMaterial;
    private ParticleSystem sparkParticles;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        SetupParticleSystem();
    }

    private void SetupParticleSystem()
    {
        sparkParticles = gameObject.GetComponent<ParticleSystem>();
        if (sparkParticles == null)
        {
            sparkParticles = gameObject.AddComponent<ParticleSystem>();
        }

        sparkParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = sparkParticles.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 0.35f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.35f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3.5f, 6.0f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
        main.startColor = new Color(0f, 1f, 1f, 1f); // Neon cyan sparks
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 300;

        var emission = sparkParticles.emission;
        emission.rateOverTime = 0f;

        var shape = sparkParticles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.2f;

        var colorOverLifetime = sparkParticles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[] { 
                new GradientColorKey(new Color(1f, 1f, 1f), 0f), 
                new GradientColorKey(new Color(0f, 1f, 1f), 0.5f), 
                new GradientColorKey(new Color(0f, 0.4f, 1f), 1f) 
            },
            new GradientAlphaKey[] { 
                new GradientAlphaKey(1f, 0f), 
                new GradientAlphaKey(0.9f, 0.5f), 
                new GradientAlphaKey(0f, 1f) 
            }
        );
        colorOverLifetime.color = grad;

        var sizeOverLifetime = sparkParticles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve();
        sizeCurve.AddKey(0f, 1f);
        sizeCurve.AddKey(1f, 0.1f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        var renderer = sparkParticles.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingOrder = 15;
            if (particleMaterial != null)
            {
                renderer.material = particleMaterial;
            }
        }
    }

    public void EmitSparks(Vector3 position, int count = 16)
    {
        if (sparkParticles == null) return;

        sparkParticles.transform.position = position;
        sparkParticles.Emit(count);
    }
}
