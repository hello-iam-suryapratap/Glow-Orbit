using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ProgressionConfig", menuName = "Glow Orbit/Progression Config", order = 2)]
public class ProgressionConfig : ScriptableObject
{
    [Header("Distance Tuning")]
    [Tooltip("Multiplier converting upward world ascent into displayed distance units (meters).")]
    public float distanceMultiplier = 4.0f;

    [Header("Skins Catalog")]
    public List<SkinData> skins = new List<SkinData>();

    public void InitializeDefaultCatalog()
    {
        skins.Clear();

        // 1. Default Core
        SkinData defaultSkin = new SkinData
        {
            skinId = "default_core",
            skinName = "Default Core",
            description = "High-energy radiant core with pure cyan resonance.",
            requiredFragments = 0,
            currentFragments = 0,
            isUnlocked = true,
            isEquipped = true,
            milestoneDistances = new int[0],
            ballColor = Color.white,
            glowColor = new Color(0f, 0.94f, 1f),
            trailColorStart = new Color(0f, 1f, 1f, 0.95f),
            trailColorEnd = new Color(0f, 0.4f, 1f, 0f)
        };
        skins.Add(defaultSkin);

        // 2. Neon Shadow (Phase 4 Progression Skin)
        SkinData neonShadow = new SkinData
        {
            skinId = "neon_shadow",
            skinName = "Neon Shadow",
            description = "Sleek void-black core surrounded by deep violet and indigo spectral emission.",
            requiredFragments = 4,
            currentFragments = 0,
            isUnlocked = false,
            isEquipped = false,
            milestoneDistances = new int[] { 100, 200, 300, 400 },
            ballColor = new Color(0.12f, 0.08f, 0.22f, 1f), // Stealth Obsidian-Violet
            glowColor = new Color(0.74f, 0f, 1f, 1f), // Neon Violet
            trailColorStart = new Color(0.74f, 0f, 1f, 0.95f), // Violet start
            trailColorEnd = new Color(1f, 0f, 0.5f, 0f) // Magenta finish
        };
        skins.Add(neonShadow);
    }
}
