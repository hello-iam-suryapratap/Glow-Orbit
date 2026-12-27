using UnityEngine;

public static class ProgressionSaveSystem
{
    private const string PREFIX_FRAGMENTS = "GlowOrbit_Skin_Fragments_";
    private const string PREFIX_UNLOCKED = "GlowOrbit_Skin_Unlocked_";
    private const string PREFIX_MILESTONE = "GlowOrbit_Milestone_Claimed_";
    private const string KEY_EQUIPPED = "GlowOrbit_EquippedSkin";

    public static void SaveSkinProgress(SkinData skin)
    {
        if (skin == null || string.IsNullOrEmpty(skin.skinId)) return;

        PlayerPrefs.SetInt(PREFIX_FRAGMENTS + skin.skinId, skin.currentFragments);
        PlayerPrefs.SetInt(PREFIX_UNLOCKED + skin.skinId, skin.isUnlocked ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void LoadSkinProgress(SkinData skin)
    {
        if (skin == null || string.IsNullOrEmpty(skin.skinId)) return;

        // Default skin is always unlocked
        if (skin.skinId == "default_core")
        {
            skin.isUnlocked = true;
            skin.currentFragments = 0;
            return;
        }

        skin.currentFragments = PlayerPrefs.GetInt(PREFIX_FRAGMENTS + skin.skinId, 0);
        skin.isUnlocked = PlayerPrefs.GetInt(PREFIX_UNLOCKED + skin.skinId, 0) == 1;
    }

    public static bool IsMilestoneClaimed(string skinId, int milestoneDistance)
    {
        string key = $"{PREFIX_MILESTONE}{skinId}_{milestoneDistance}";
        return PlayerPrefs.GetInt(key, 0) == 1;
    }

    public static void SetMilestoneClaimed(string skinId, int milestoneDistance)
    {
        string key = $"{PREFIX_MILESTONE}{skinId}_{milestoneDistance}";
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
    }

    public static string GetEquippedSkinId()
    {
        return PlayerPrefs.GetString(KEY_EQUIPPED, "default_core");
    }

    public static void SetEquippedSkinId(string skinId)
    {
        PlayerPrefs.SetString(KEY_EQUIPPED, skinId);
        PlayerPrefs.Save();
    }

    public static void ResetAllProgression(ProgressionConfig config)
    {
        if (config != null && config.skins != null)
        {
            foreach (var skin in config.skins)
            {
                PlayerPrefs.DeleteKey(PREFIX_FRAGMENTS + skin.skinId);
                PlayerPrefs.DeleteKey(PREFIX_UNLOCKED + skin.skinId);
                if (skin.milestoneDistances != null)
                {
                    foreach (int m in skin.milestoneDistances)
                    {
                        PlayerPrefs.DeleteKey($"{PREFIX_MILESTONE}{skin.skinId}_{m}");
                    }
                }
            }
        }
        PlayerPrefs.SetString(KEY_EQUIPPED, "default_core");
        PlayerPrefs.Save();
        Debug.Log("[ProgressionSaveSystem] Reset all cosmetic & milestone progression.");
    }
}
