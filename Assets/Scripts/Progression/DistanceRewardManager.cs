using System;
using System.Collections.Generic;
using UnityEngine;

public class DistanceRewardManager : MonoBehaviour
{
    private static DistanceRewardManager _instance;
    public static DistanceRewardManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = UnityEngine.Object.FindAnyObjectByType<DistanceRewardManager>();
            }
            return _instance;
        }
    }

    public const float BASE_REWARD_DISTANCE = 500f;
    public const float DISTANCE_PER_CYCLE = 100f;

    private const string KEY_CYCLE_INDEX = "GlowOrbit_Reward_CycleIndex";
    private const string KEY_DISTANCE = "GlowOrbit_Reward_Distance";
    private const string KEY_ACTIVE_ITEM = "GlowOrbit_Reward_ActiveItemId";
    private const string KEY_LAST_SKIPPED = "GlowOrbit_Reward_LastSkippedId";

    [Header("Catalog Reference")]
    public ShopDatabase database;

    [Header("Runtime State")]
    public int rewardCycleIndex = 0;
    public float accumulatedDistance = 0f;
    public string activeRewardItemId = "";
    public string lastSkippedItemId = "";
    public bool isRunProcessed = false;

    public event Action<float, float, ShopItemDefinition> OnProgressChanged; // current, max, activeItem
    public event Action<ShopItemDefinition> OnRewardReady;
    public event Action<ShopItemDefinition> OnRewardClaimed;
    public event Action<ShopItemDefinition> OnRewardSkipped;

    public float GetRequiredDistance()
    {
        return BASE_REWARD_DISTANCE + (rewardCycleIndex * DISTANCE_PER_CYCLE);
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        InitializeManager();
    }

    public void InitializeManager()
    {
        if (database == null)
        {
            if (ShopManager.Instance != null && ShopManager.Instance.database != null)
            {
                database = ShopManager.Instance.database;
            }
            else
            {
                database = Resources.Load<ShopDatabase>("ShopDatabase");
            }
        }

        LoadState();
        EnsureActiveReward();
    }

    private void LoadState()
    {
        rewardCycleIndex = Mathf.Max(0, PlayerPrefs.GetInt(KEY_CYCLE_INDEX, 0));
        accumulatedDistance = Mathf.Clamp(PlayerPrefs.GetFloat(KEY_DISTANCE, 0f), 0f, GetRequiredDistance());
        activeRewardItemId = PlayerPrefs.GetString(KEY_ACTIVE_ITEM, "");
        lastSkippedItemId = PlayerPrefs.GetString(KEY_LAST_SKIPPED, "");
        isRunProcessed = false;
    }

    public void EnsureActiveReward()
    {
        if (database == null || database.items == null || database.items.Count == 0)
        {
            return;
        }

        // If we have an active reward, verify it still exists and is not yet unlocked
        if (!string.IsNullOrEmpty(activeRewardItemId))
        {
            ShopItemDefinition item = database.GetById(activeRewardItemId);
            if (item != null && !item.isDefaultUnlocked && !IsItemOwned(item))
            {
                // Active reward is still valid
                return;
            }
        }

        // Otherwise, select a new candidate
        SelectNextReward();
    }

    public void SelectNextReward()
    {
        List<ShopItemDefinition> unowned = GetUnownedCandidates();

        if (unowned.Count == 0)
        {
            activeRewardItemId = "";
            PlayerPrefs.SetString(KEY_ACTIVE_ITEM, "");
            PlayerPrefs.Save();
            Debug.Log("[DistanceRewardManager] All cosmetic rewards in catalog are already unlocked!");
            return;
        }

        // Filter out last skipped if more than 1 choice
        List<ShopItemDefinition> pool = new List<ShopItemDefinition>(unowned);
        if (pool.Count > 1 && !string.IsNullOrEmpty(lastSkippedItemId))
        {
            pool.RemoveAll(i => i.itemId == lastSkippedItemId);
            if (pool.Count == 0) pool = unowned; // Fallback
        }

        int index = UnityEngine.Random.Range(0, pool.Count);
        ShopItemDefinition selected = pool[index];
        activeRewardItemId = selected.itemId;

        PlayerPrefs.SetString(KEY_ACTIVE_ITEM, activeRewardItemId);
        PlayerPrefs.Save();

        Debug.Log($"[DistanceRewardManager] Selected new active reward: {selected.displayName} ({selected.itemId}) [{selected.category}] for cycle {rewardCycleIndex} ({GetRequiredDistance()}m)");
    }

    public List<ShopItemDefinition> GetUnownedCandidates()
    {
        List<ShopItemDefinition> list = new List<ShopItemDefinition>();
        if (database == null || database.items == null) return list;

        foreach (var item in database.items)
        {
            if (item == null) continue;
            if (item.isDefaultUnlocked) continue;
            if (IsItemOwned(item)) continue;

            list.Add(item);
        }
        return list;
    }

    private bool IsItemOwned(ShopItemDefinition item)
    {
        if (item == null) return false;
        if (item.isDefaultUnlocked) return true;
        return ShopSaveSystem.IsItemUnlocked(item.itemId, item.isDefaultUnlocked);
    }

    public ShopItemDefinition GetActiveRewardItem()
    {
        if (string.IsNullOrEmpty(activeRewardItemId) || database == null) return null;
        return database.GetById(activeRewardItemId);
    }

    public void OnRunStarted()
    {
        isRunProcessed = false;
    }

    public void ProcessRunDistance(float runDistance)
    {
        if (isRunProcessed)
        {
            Debug.Log("[DistanceRewardManager] Run distance already processed for this attempt, skipping.");
            return;
        }

        isRunProcessed = true;

        if (runDistance <= 0f)
        {
            return;
        }

        EnsureActiveReward();

        ShopItemDefinition activeItem = GetActiveRewardItem();
        if (activeItem == null)
        {
            Debug.Log("[DistanceRewardManager] No active reward item available (all unlocked or database empty).");
            return;
        }

        float reqDist = GetRequiredDistance();
        float prev = accumulatedDistance;
        accumulatedDistance = Mathf.Clamp(accumulatedDistance + runDistance, 0f, reqDist);

        PlayerPrefs.SetFloat(KEY_DISTANCE, accumulatedDistance);
        PlayerPrefs.Save();

        Debug.Log($"[DistanceRewardManager] Run distance +{runDistance:F1}m added. Progress: {prev:F1}m -> {accumulatedDistance:F1}m / {reqDist}m (Cycle {rewardCycleIndex}) for {activeItem.displayName}");

        OnProgressChanged?.Invoke(accumulatedDistance, reqDist, activeItem);

        if (accumulatedDistance >= reqDist)
        {
            Debug.Log($"[DistanceRewardManager] Requirement {reqDist}m reached! Reward {activeItem.displayName} is ready to reveal!");
            OnRewardReady?.Invoke(activeItem);
        }
    }

    public void ClaimActiveReward()
    {
        ShopItemDefinition item = GetActiveRewardItem();
        if (item == null) return;

        // Unlock in Shop persistence
        ShopSaveSystem.SetItemUnlocked(item.itemId, true);
        Debug.Log($"[DistanceRewardManager] Reward CLAIMED: {item.displayName} ({item.itemId}) is now UNLOCKED in Shop!");

        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.InitializeDatabase();
        }

        // Reset distance to 0m
        accumulatedDistance = 0f;
        PlayerPrefs.SetFloat(KEY_DISTANCE, 0f);

        // Advance cycle index only if unowned candidates remain
        if (GetUnownedCandidates().Count > 0)
        {
            rewardCycleIndex++;
            PlayerPrefs.SetInt(KEY_CYCLE_INDEX, rewardCycleIndex);
        }

        // Pick next reward
        activeRewardItemId = "";
        PlayerPrefs.SetString(KEY_ACTIVE_ITEM, "");
        PlayerPrefs.Save();

        SelectNextReward();

        OnRewardClaimed?.Invoke(item);
        OnProgressChanged?.Invoke(accumulatedDistance, GetRequiredDistance(), GetActiveRewardItem());
    }

    public void SkipActiveReward()
    {
        ShopItemDefinition item = GetActiveRewardItem();
        if (item == null) return;

        Debug.Log($"[DistanceRewardManager] Reward SKIPPED: {item.displayName} ({item.itemId}) remains LOCKED.");

        // Record last skipped so it won't be reselected immediately
        lastSkippedItemId = item.itemId;
        PlayerPrefs.SetString(KEY_LAST_SKIPPED, lastSkippedItemId);

        // Reset progress to 0m
        accumulatedDistance = 0f;
        PlayerPrefs.SetFloat(KEY_DISTANCE, 0f);

        // Advance cycle index only if unowned candidates remain
        if (GetUnownedCandidates().Count > 0)
        {
            rewardCycleIndex++;
            PlayerPrefs.SetInt(KEY_CYCLE_INDEX, rewardCycleIndex);
        }

        // Pick next reward
        activeRewardItemId = "";
        PlayerPrefs.SetString(KEY_ACTIVE_ITEM, "");
        PlayerPrefs.Save();

        SelectNextReward();

        OnRewardSkipped?.Invoke(item);
        OnProgressChanged?.Invoke(accumulatedDistance, GetRequiredDistance(), GetActiveRewardItem());
    }

    public bool IsRewardReadyForReveal()
    {
        return accumulatedDistance >= GetRequiredDistance() && GetActiveRewardItem() != null;
    }

    public bool IsAllRewardsCompleted()
    {
        return GetActiveRewardItem() == null && GetUnownedCandidates().Count == 0;
    }

    public void ResetRewardProgressForTesting()
    {
        accumulatedDistance = 0f;
        rewardCycleIndex = 0;
        activeRewardItemId = "";
        lastSkippedItemId = "";
        PlayerPrefs.DeleteKey(KEY_DISTANCE);
        PlayerPrefs.DeleteKey(KEY_CYCLE_INDEX);
        PlayerPrefs.DeleteKey(KEY_ACTIVE_ITEM);
        PlayerPrefs.DeleteKey(KEY_LAST_SKIPPED);
        PlayerPrefs.Save();
        EnsureActiveReward();
        isRunProcessed = false;
        Debug.Log("[DistanceRewardManager] Reward progression reset for testing (cycle=0, req=500m).");
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    public void ResetRewardState()
    {
        ResetRewardProgressForTesting();
        OnProgressChanged?.Invoke(accumulatedDistance, GetRequiredDistance(), GetActiveRewardItem());
    }

    public void SetRewardProgress(float progress)
    {
        EnsureActiveReward();
        float reqDist = GetRequiredDistance();
        accumulatedDistance = Mathf.Clamp(progress, 0f, reqDist);
        PlayerPrefs.SetFloat(KEY_DISTANCE, accumulatedDistance);
        PlayerPrefs.Save();
        ShopItemDefinition activeItem = GetActiveRewardItem();
        OnProgressChanged?.Invoke(accumulatedDistance, reqDist, activeItem);
        if (accumulatedDistance >= reqDist && activeItem != null)
        {
            OnRewardReady?.Invoke(activeItem);
        }
    }
#endif
}
