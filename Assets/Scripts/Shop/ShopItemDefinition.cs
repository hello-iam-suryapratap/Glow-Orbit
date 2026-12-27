using System;
using UnityEngine;

[Serializable]
public class ShopItemDefinition
{
    [Header("Identity")]
    public string itemId = "item_default";
    public string displayName = "Default Item";
    public ShopCategory category = ShopCategory.Ball;
    public int price = 0;
    [TextArea(2, 4)]
    public string description = "Cosmetic description.";
    public bool isDefaultUnlocked = false;

    [Header("Ball Visuals")]
    public Color ballColor = Color.white;
    public Color glowColor = new Color(0f, 0.94f, 1f);

    [Header("Trail Visuals")]
    public Color trailColorStart = new Color(0f, 1f, 1f, 0.95f);
    public Color trailColorEnd = new Color(0f, 0.4f, 1f, 0f);
    public float trailWidth = 0.28f;

    [Header("UI Theme")]
    public Color primaryAccentColor = new Color(0f, 0.94f, 1f); // Cyan
    public Color secondaryAccentColor = new Color(1f, 0.85f, 0f); // Gold
    public Color panelBackgroundColor = new Color(0.04f, 0.05f, 0.1f, 0.95f);

    [Header("Music Track")]
    public string musicTrackId = "default";
    public AudioClip musicClip;
}
