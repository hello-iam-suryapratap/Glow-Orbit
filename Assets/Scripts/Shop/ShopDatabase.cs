using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShopDatabase", menuName = "Glow Orbit/Shop Database")]
public class ShopDatabase : ScriptableObject
{
    public List<ShopItemDefinition> items = new List<ShopItemDefinition>();

    public List<ShopItemDefinition> GetByCategory(ShopCategory category)
    {
        List<ShopItemDefinition> result = new List<ShopItemDefinition>();
        if (items != null)
        {
            foreach (var item in items)
            {
                if (item != null && item.category == category)
                {
                    result.Add(item);
                }
            }
        }
        return result;
    }

    public ShopItemDefinition GetById(string id)
    {
        if (string.IsNullOrEmpty(id) || items == null) return null;
        return items.Find(i => i != null && i.itemId == id);
    }

    public ShopItemDefinition GetDefaultItem(ShopCategory category)
    {
        if (items != null)
        {
            foreach (var item in items)
            {
                if (item != null && item.category == category && item.isDefaultUnlocked)
                {
                    return item;
                }
            }
        }
        return null;
    }

    public void InitializeDefaultCatalog()
    {
        items = new List<ShopItemDefinition>
        {
            // === BALLS ===
            new ShopItemDefinition
            {
                itemId = "ball_default",
                displayName = "Default Ball",
                category = ShopCategory.Ball,
                price = 0,
                isDefaultUnlocked = true,
                description = "Standard high-energy luminous core with balanced cyan aura.",
                ballColor = Color.white,
                glowColor = new Color(0f, 0.94f, 1f)
            },
            new ShopItemDefinition
            {
                itemId = "ball_neon",
                displayName = "Neon Ball",
                category = ShopCategory.Ball,
                price = 50,
                isDefaultUnlocked = false,
                description = "Vibrant electric cyan core pulsing with pure neon energy.",
                ballColor = new Color(0f, 1f, 1f),
                glowColor = new Color(0f, 0.8f, 1f)
            },
            new ShopItemDefinition
            {
                itemId = "ball_plasma",
                displayName = "Plasma Ball",
                category = ShopCategory.Ball,
                price = 100,
                isDefaultUnlocked = false,
                description = "Hyper-charged plasma orb radiating ionized violet light.",
                ballColor = new Color(0.7f, 0.3f, 1f),
                glowColor = new Color(0.9f, 0.2f, 1f)
            },
            new ShopItemDefinition
            {
                itemId = "ball_fire",
                displayName = "Fire Ball",
                category = ShopCategory.Ball,
                price = 200,
                isDefaultUnlocked = false,
                description = "Incandescent solar core blazing with fierce amber-gold flame.",
                ballColor = new Color(1f, 0.55f, 0f),
                glowColor = new Color(1f, 0.85f, 0f)
            },
            new ShopItemDefinition
            {
                itemId = "ball_void",
                displayName = "Void Ball",
                category = ShopCategory.Ball,
                price = 400,
                isDefaultUnlocked = false,
                description = "Singularity core forged from dark matter with ultraviolet refraction.",
                ballColor = new Color(0.12f, 0.08f, 0.22f),
                glowColor = new Color(0.74f, 0f, 1f)
            },

            // === TRAILS ===
            new ShopItemDefinition
            {
                itemId = "trail_default",
                displayName = "Default Trail",
                category = ShopCategory.Trail,
                price = 0,
                isDefaultUnlocked = true,
                description = "Classic linear trajectory trail in radiant cyber cyan.",
                trailColorStart = new Color(0f, 1f, 1f, 0.95f),
                trailColorEnd = new Color(0f, 0.4f, 1f, 0f),
                trailWidth = 0.28f
            },
            new ShopItemDefinition
            {
                itemId = "trail_spark",
                displayName = "Spark Trail",
                category = ShopCategory.Trail,
                price = 50,
                isDefaultUnlocked = false,
                description = "High-voltage streak fading from electric yellow to cyan.",
                trailColorStart = new Color(1f, 0.9f, 0.1f, 0.95f),
                trailColorEnd = new Color(0f, 0.94f, 1f, 0f),
                trailWidth = 0.32f
            },
            new ShopItemDefinition
            {
                itemId = "trail_comet",
                displayName = "Comet Trail",
                category = ShopCategory.Trail,
                price = 100,
                isDefaultUnlocked = false,
                description = "Blazing thermal exhaust streaming from vivid magenta to solar orange.",
                trailColorStart = new Color(1f, 0f, 0.4f, 0.95f),
                trailColorEnd = new Color(1f, 0.55f, 0f, 0f),
                trailWidth = 0.36f
            },
            new ShopItemDefinition
            {
                itemId = "trail_pulse",
                displayName = "Pulse Trail",
                category = ShopCategory.Trail,
                price = 200,
                isDefaultUnlocked = false,
                description = "Resonant particle ribbon shifting through deep violet and indigo.",
                trailColorStart = new Color(0.74f, 0f, 1f, 0.95f),
                trailColorEnd = new Color(0.2f, 0f, 0.5f, 0f),
                trailWidth = 0.30f
            },

            // === UI THEMES ===
            new ShopItemDefinition
            {
                itemId = "ui_default",
                displayName = "Default UI",
                category = ShopCategory.UI,
                price = 0,
                isDefaultUnlocked = true,
                description = "Standard dark-synthwave interface with Cyber Cyan telemetry accents.",
                primaryAccentColor = new Color(0f, 0.94f, 1f),
                secondaryAccentColor = new Color(1f, 0.85f, 0.1f),
                panelBackgroundColor = new Color(0.05f, 0.16f, 0.28f, 1f) // Dark Cyan/Navy (#0D2947)
            },
            new ShopItemDefinition
            {
                itemId = "ui_cyber",
                displayName = "Cyber UI",
                category = ShopCategory.UI,
                price = 100,
                isDefaultUnlocked = false,
                description = "High-voltage cyberpunk HUD styling bathed in vivid magenta and violet.",
                primaryAccentColor = new Color(1f, 0f, 0.5f),
                secondaryAccentColor = new Color(0.6f, 0.2f, 1f),
                panelBackgroundColor = new Color(0.24f, 0.04f, 0.30f, 1f) // Dark Violet/Magenta (#3D0A4D)
            },
            new ShopItemDefinition
            {
                itemId = "ui_minimal",
                displayName = "Minimal UI",
                category = ShopCategory.UI,
                price = 200,
                isDefaultUnlocked = false,
                description = "Ultra-clean monochrome aesthetic with pure white precision readouts.",
                primaryAccentColor = Color.white,
                secondaryAccentColor = new Color(0.7f, 0.78f, 0.88f),
                panelBackgroundColor = new Color(0.12f, 0.14f, 0.17f, 1f) // Graphite/Slate (#1F242B)
            },

            // === MUSIC PACKS ===
            new ShopItemDefinition
            {
                itemId = "music_default",
                displayName = "Default Music",
                category = ShopCategory.Music,
                price = 0,
                isDefaultUnlocked = true,
                description = "Atmospheric minimal sub-bass pulse tailored for precision timing.",
                musicTrackId = "default"
            },
            new ShopItemDefinition
            {
                itemId = "music_arcade",
                displayName = "Arcade Music",
                category = ShopCategory.Music,
                price = 100,
                isDefaultUnlocked = false,
                description = "Energetic 8-bit chiptune groove radiating classic arcade nostalgia.",
                musicTrackId = "arcade"
            },
            new ShopItemDefinition
            {
                itemId = "music_synth",
                displayName = "Synth Music",
                category = ShopCategory.Music,
                price = 200,
                isDefaultUnlocked = false,
                description = "Melodic neon synthwave arpeggio evoking retro futuristic night drives.",
                musicTrackId = "synth"
            }
        };
    }
}
