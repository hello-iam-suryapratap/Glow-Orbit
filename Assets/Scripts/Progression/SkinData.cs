using System;
using UnityEngine;

[Serializable]
public class SkinData
{
    [Header("Identity")]
    public string skinId = "default_core";
    public string skinName = "Default Core";
    [TextArea(2, 4)]
    public string description = "Standard high-energy luminous core.";

    [Header("Progression")]
    public int requiredFragments = 4;
    public int currentFragments = 0;
    public bool isUnlocked = false;
    public bool isEquipped = false;
    public int[] milestoneDistances = new int[] { 100, 200, 300, 400 };

    [Header("Visual Aesthetics")]
    public Color ballColor = Color.white;
    public Color glowColor = new Color(0f, 0.94f, 1f); // Cyan
    public Color trailColorStart = new Color(0f, 1f, 1f, 0.95f);
    public Color trailColorEnd = new Color(0f, 0.4f, 1f, 0f);

    public bool IsComplete => currentFragments >= requiredFragments;
}
