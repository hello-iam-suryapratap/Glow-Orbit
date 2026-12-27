using UnityEngine;

public static class ShopSaveSystem
{
    private const string PREFIX_UNLOCKED = "GlowOrbit_Shop_Unlocked_";
    private const string KEY_EQUIPPED_BALL = "GlowOrbit_Equipped_Ball";
    private const string KEY_EQUIPPED_TRAIL = "GlowOrbit_Equipped_Trail";
    private const string KEY_EQUIPPED_UI = "GlowOrbit_Equipped_UI";
    private const string KEY_EQUIPPED_MUSIC = "GlowOrbit_Equipped_Music";

    public static bool IsItemUnlocked(string itemId, bool isDefaultUnlocked)
    {
        if (string.IsNullOrEmpty(itemId)) return false;
        if (isDefaultUnlocked) return true;
        return PlayerPrefs.GetInt(PREFIX_UNLOCKED + itemId, 0) == 1;
    }

    public static void SetItemUnlocked(string itemId, bool unlocked)
    {
        if (string.IsNullOrEmpty(itemId)) return;
        PlayerPrefs.SetInt(PREFIX_UNLOCKED + itemId, unlocked ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static string GetEquippedItemId(ShopCategory category, string defaultId)
    {
        string key = GetCategoryKey(category);
        return PlayerPrefs.GetString(key, defaultId);
    }

    public static void SetEquippedItemId(ShopCategory category, string itemId)
    {
        string key = GetCategoryKey(category);
        PlayerPrefs.SetString(key, itemId);
        PlayerPrefs.Save();
    }

    public static bool HasEquippedKey(ShopCategory category)
    {
        string key = GetCategoryKey(category);
        return PlayerPrefs.HasKey(key);
    }

    private static string GetCategoryKey(ShopCategory category)
    {
        switch (category)
        {
            case ShopCategory.Ball: return KEY_EQUIPPED_BALL;
            case ShopCategory.Trail: return KEY_EQUIPPED_TRAIL;
            case ShopCategory.UI: return KEY_EQUIPPED_UI;
            case ShopCategory.Music: return KEY_EQUIPPED_MUSIC;
            default: return "GlowOrbit_Equipped_Unknown";
        }
    }

    public static void ResetShopSaveData(ShopDatabase database)
    {
        if (database != null && database.items != null)
        {
            foreach (var item in database.items)
            {
                if (item != null)
                {
                    PlayerPrefs.DeleteKey(PREFIX_UNLOCKED + item.itemId);
                }
            }
        }
        PlayerPrefs.SetString(KEY_EQUIPPED_BALL, "ball_default");
        PlayerPrefs.SetString(KEY_EQUIPPED_TRAIL, "trail_default");
        PlayerPrefs.SetString(KEY_EQUIPPED_UI, "ui_default");
        PlayerPrefs.SetString(KEY_EQUIPPED_MUSIC, "music_default");
        PlayerPrefs.Save();
        Debug.Log("[ShopSaveSystem] Reset all shop unlock & equip save data.");
    }
}
