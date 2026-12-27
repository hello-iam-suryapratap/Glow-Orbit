using System;
using UnityEngine;

[Serializable]
public class DifficultyStage
{
    public string stageName = "Stage 1";
    public int minScore = 0;
    public int maxScore = 10;

    [Header("Peg Size")]
    [Range(0.2f, 1.5f)]
    public float pegScale = 1.0f; // 100%, 80%, 70%, 55%, 45%

    [Header("Peg Movement")]
    public bool hasMovement = false;
    public float moveSpeed = 1.4f;
    public float moveWidth = 1.2f;
    public bool isRandomMovement = false;

    [Header("Reaction Time / Orbit")]
    public float orbitSpeed = 180f; // deg/sec

    [Header("Collision Fairness Margin")]
    public float collisionMargin = 0.28f; // Extra forgiving hit margin

    [Header("Visual Theme Color")]
    public Color stageColor = new Color(0f, 0.94f, 1f);
}

[CreateAssetMenu(fileName = "DifficultyConfig", menuName = "GlowOrbit/DifficultyConfig")]
public class DifficultyConfig : ScriptableObject
{
    [Header("GDD 5-Stage Progression")]
    public DifficultyStage[] stages = new DifficultyStage[]
    {
        // Stage 1 (0–10): 100%, generous, static, slow orbit - Cyber Cyan
        new DifficultyStage {
            stageName = "Stage 1 (Warm-up)",
            minScore = 0,
            maxScore = 10,
            pegScale = 1.00f,
            hasMovement = false,
            orbitSpeed = 180f,
            collisionMargin = 0.30f,
            stageColor = new Color(0f, 0.94f, 1f)
        },
        // Stage 2 (11–25): 80%, moderate, static - Electric Blue
        new DifficultyStage {
            stageName = "Stage 2 (Ramp-up)",
            minScore = 11,
            maxScore = 25,
            pegScale = 0.80f,
            hasMovement = false,
            orbitSpeed = 210f,
            collisionMargin = 0.26f,
            stageColor = new Color(0.2f, 0.55f, 1f)
        },
        // Stage 3 (26–50): 70%, moderate, slow side-to-side - Neon Violet
        new DifficultyStage {
            stageName = "Stage 3 (Wobble)",
            minScore = 26,
            maxScore = 50,
            pegScale = 0.70f,
            hasMovement = true,
            moveSpeed = 1.4f,
            moveWidth = 1.2f,
            orbitSpeed = 240f,
            collisionMargin = 0.24f,
            stageColor = new Color(0.68f, 0.35f, 1f)
        },
        // Stage 4 (51–100): 55%, tight, fast side-to-side - Hot Magenta
        new DifficultyStage {
            stageName = "Stage 4 (Snap Reflex)",
            minScore = 51,
            maxScore = 100,
            pegScale = 0.55f,
            hasMovement = true,
            moveSpeed = 2.4f,
            moveWidth = 1.5f,
            orbitSpeed = 280f,
            collisionMargin = 0.22f,
            stageColor = new Color(1f, 0.15f, 0.55f)
        },
        // Stage 5 (100+): 45%, very tight, fast randomized - Solar Gold
        new DifficultyStage {
            stageName = "Stage 5 (Endless Chaos)",
            minScore = 101,
            maxScore = int.MaxValue,
            pegScale = 0.45f,
            hasMovement = true,
            isRandomMovement = true,
            moveSpeed = 3.2f,
            moveWidth = 1.8f,
            orbitSpeed = 320f,
            collisionMargin = 0.20f,
            stageColor = new Color(1f, 0.75f, 0.1f)
        }
    };

    public DifficultyStage GetStageForScore(int score)
    {
        if (stages == null || stages.Length == 0) return null;
        for (int i = 0; i < stages.Length; i++)
        {
            if (score >= stages[i].minScore && score <= stages[i].maxScore)
            {
                return stages[i];
            }
        }
        return stages[stages.Length - 1];
    }
}
