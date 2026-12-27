#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using UnityEngine;
using GlowOrbit.Monetization;

public struct DevStatus
{
    public int score;
    public int best;
    public int coins;
    public float dist;
    public float rewardDist;
    public float rewardReq;
    public int cycle;
    public string spinStatus;
    public int ownedItems;
    public int totalItems;
    public string adSdkStatus;
    public string rewardedStatus;
    public string interstitialStatus;
    public int interstitialLosses;
    public int interstitialThreshold;
    public float interstitialCooldown;
}

public static class DeveloperTestTools
{
    private static readonly string[] SAFE_KEYS_TO_RESET = new string[]
    {
        "GlowOrbit_HighScore",
        "GlowOrbit_TotalCoins",
        "GlowOrbit_DailySpin_LastDate",
        "GlowOrbit_Reward_CycleIndex",
        "GlowOrbit_Reward_Distance",
        "GlowOrbit_Reward_ActiveItemId",
        "GlowOrbit_Reward_LastSkippedId",
        "GlowOrbit_SFX_Enabled",
        "GlowOrbit_Master_Volume",
        "GlowOrbit_EquippedSkin",
        "GlowOrbit_Equipped_Ball",
        "GlowOrbit_Equipped_Trail",
        "GlowOrbit_Equipped_UI",
        "GlowOrbit_Equipped_Music"
    };

    public static void ResetCurrentRun()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.currentScore = 0;
            GameManager.Instance.coinsEarnedThisRun = 0;
        }

        if (DistanceTracker.Instance != null)
        {
            DistanceTracker.Instance.ResetDistance();
        }

        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.EndRun();
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReturnToMainMenu();
        }

        Debug.Log("[DeveloperTestTools] Current run reset to Main Menu.");
    }

    public static void SetCoins(int amount)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetCoins(amount);
        }
    }

    public static void AddCoins(int amount)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddCoins(amount);
        }
    }

    public static void ResetCoins()
    {
        SetCoins(0);
    }

    public static void SetHighScore(int score)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetHighScore(score);
        }
    }

    public static void ResetHighScore()
    {
        SetHighScore(0);
    }

    public static void ResetDistanceAchievements()
    {
        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.EndRun();
        }
        Debug.Log("[DeveloperTestTools] Distance achievements reset for current run.");
    }

    public static void SetDistance(float distance)
    {
        if (DistanceTracker.Instance != null)
        {
            DistanceTracker.Instance.SetTestDistance(distance);
        }
    }

    public static void ResetDistanceReward()
    {
        if (DistanceRewardManager.Instance != null)
        {
            DistanceRewardManager.Instance.ResetRewardState();
        }
    }

    public static void SetRewardProgress(float distance)
    {
        if (DistanceRewardManager.Instance != null)
        {
            DistanceRewardManager.Instance.SetRewardProgress(distance);
        }
    }

    public static void ResetDailySpin()
    {
        if (DailySpinManager.Instance != null)
        {
            DailySpinManager.Instance.ResetDailySpin();
        }
        if (DailySpinModal.Instance != null)
        {
            DailySpinModal.Instance.RefreshState();
        }
        Debug.Log("[DeveloperTestTools] Daily Spin reset. Now available.");
    }

    public static void ResetShopData()
    {
        ShopDatabase db = ShopManager.Instance != null ? ShopManager.Instance.database : null;
        ShopSaveSystem.ResetShopSaveData(db);
        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.InitializeDatabase();
            ShopManager.Instance.ApplyAllEquippedCosmetics();
        }
        Debug.Log("[DeveloperTestTools] Shop data reset to default unlocks and equipment.");
    }

    public static void UnlockAllCosmetics()
    {
        ShopDatabase db = ShopManager.Instance != null ? ShopManager.Instance.database : null;
        if (db != null && db.items != null)
        {
            foreach (var item in db.items)
            {
                if (item != null)
                {
                    ShopSaveSystem.SetItemUnlocked(item.itemId, true);
                }
            }
        }
        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.InitializeDatabase();
        }
        Debug.Log("[DeveloperTestTools] All cosmetics unlocked.");
    }

    public static void LockNonDefaultCosmetics()
    {
        ResetShopData();
    }

    public static void ResetSettings()
    {
        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.SetSFXEnabled(true);
            SoundEffects.Instance.SetMasterVolume(0.85f);
        }
        Debug.Log("[DeveloperTestTools] Audio settings restored to defaults.");
    }

    public static void ResetAllSaveData()
    {
        // 1. Delete explicit known Glow Orbit keys
        foreach (string key in SAFE_KEYS_TO_RESET)
        {
            PlayerPrefs.DeleteKey(key);
        }

        // 2. Clear item unlock keys
        ShopDatabase db = ShopManager.Instance != null ? ShopManager.Instance.database : null;
        if (db != null && db.items != null)
        {
            foreach (var item in db.items)
            {
                if (item != null)
                {
                    PlayerPrefs.DeleteKey("GlowOrbit_Shop_Unlocked_" + item.itemId);
                }
            }
        }

        PlayerPrefs.Save();

        // 3. Re-initialize all systems through their standard APIs
        if (GameManager.Instance != null)
        {
            GameManager.Instance.highScore = 0;
            GameManager.Instance.totalCoins = 0;
            GameManager.Instance.currentScore = 0;
            GameManager.Instance.coinsEarnedThisRun = 0;
        }

        ResetShopData();
        ResetDailySpin();
        ResetDistanceReward();
        ResetDistanceAchievements();
        ResetSettings();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReturnToMainMenu();
        }

        Debug.Log("[DeveloperTestTools] Complete safe reset of all Glow Orbit save data accomplished.");
    }

    public static DevStatus GetStatus()
    {
        DevStatus s = new DevStatus();
        s.score = GameManager.Instance != null ? GameManager.Instance.currentScore : 0;
        s.best = GameManager.Instance != null ? GameManager.Instance.highScore : PlayerPrefs.GetInt("GlowOrbit_HighScore", 0);
        s.coins = GameManager.Instance != null ? GameManager.Instance.totalCoins : PlayerPrefs.GetInt("GlowOrbit_TotalCoins", 0);
        s.dist = DistanceTracker.Instance != null ? DistanceTracker.Instance.currentDistance : 0f;

        s.rewardDist = 0f;
        s.rewardReq = 500f;
        s.cycle = 0;
        if (DistanceRewardManager.Instance != null)
        {
            s.rewardDist = DistanceRewardManager.Instance.accumulatedDistance;
            s.rewardReq = DistanceRewardManager.Instance.GetRequiredDistance();
            s.cycle = DistanceRewardManager.Instance.rewardCycleIndex;
        }

        s.spinStatus = "AVAILABLE";
        if (DailySpinManager.Instance != null)
        {
            s.spinStatus = DailySpinManager.Instance.IsSpinAvailableToday() ? "AVAILABLE" : "COOLDOWN";
        }

        s.ownedItems = 0;
        s.totalItems = 0;
        ShopDatabase sdb = ShopManager.Instance != null ? ShopManager.Instance.database : null;
        if (sdb != null && sdb.items != null)
        {
            s.totalItems = sdb.items.Count;
            foreach (var it in sdb.items)
            {
                if (it != null && (it.isDefaultUnlocked || ShopSaveSystem.IsItemUnlocked(it.itemId, it.isDefaultUnlocked)))
                {
                    s.ownedItems++;
                }
            }
        }

        s.adSdkStatus = "NOT INITIALIZED";
        s.rewardedStatus = "NOT READY";
        s.interstitialStatus = "NOT READY";
        s.interstitialLosses = 0;
        s.interstitialThreshold = AdConfiguration.InterstitialLossThreshold;
        s.interstitialCooldown = 0f;

        if (AdManager.Instance != null)
        {
            s.adSdkStatus = AdManager.Instance.InitState.ToString().ToUpperInvariant();
            s.rewardedStatus = AdManager.Instance.IsRewardedReady() ? "READY" : "NOT READY";
            s.interstitialStatus = AdManager.Instance.IsInterstitialReady() ? "READY" : "NOT READY";
            s.interstitialLosses = AdManager.Instance.LossCounter;
            s.interstitialCooldown = AdManager.Instance.RemainingInterstitialCooldown;
        }

        return s;
    }

    public static void ResetInterstitialLossCounter()
    {
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ResetLossCounter();
        }
    }

    public static void SetInterstitialLossCounter(int count)
    {
        if (AdManager.Instance != null)
        {
            AdManager.Instance.SetLossCounter(count);
        }
    }

    public static void ForceInterstitialEligible()
    {
        if (AdManager.Instance != null)
        {
            AdManager.Instance.SetLossCounter(AdConfiguration.InterstitialLossThreshold);
            AdManager.Instance.ResetInterstitialCooldown();
            Debug.Log($"[DeveloperTestTools] Interstitial forced eligible (Losses set to {AdConfiguration.InterstitialLossThreshold}, cooldown reset).");
        }
    }

    public static void ResetInterstitialCooldown()
    {
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ResetInterstitialCooldown();
        }
    }

    public static void ShowTestInterstitial(Action onClosed = null, Action<string> onFailed = null)
    {
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowInterstitial(onClosed, onFailed);
        }
    }
}
#endif
