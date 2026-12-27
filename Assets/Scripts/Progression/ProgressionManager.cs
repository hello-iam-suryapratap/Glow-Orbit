using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ProgressionManager : MonoBehaviour
{
    private static ProgressionManager _instance;
    public static ProgressionManager Instance
    {
        get
        {
            if (_instance == null) _instance = UnityEngine.Object.FindAnyObjectByType<ProgressionManager>();
            return _instance;
        }
    }

    [Header("Configuration")]
    public ProgressionConfig config;
    public DistanceTracker distanceTracker;

    [Header("Active State")]
    public SkinData activeProgressionSkin;
    public SkinData equippedSkin;

    public event Action<float> OnDistanceChanged;
    public event Action<int> OnDistanceAchievementReached; // milestoneDistance
    public event Action<int, int> OnMilestoneReached; // milestoneDistance, index
    public event Action<string, int, int> OnFragmentCollected; // skinId, current, total
    public event Action<SkinData> OnSkinCompleted;
    public event Action<SkinData> OnSkinUnlocked;
    public event Action<SkinData> OnSkinEquipped;

    private readonly HashSet<int> achievedMilestonesThisRun = new HashSet<int>();

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        InitializeCatalog();
    }

    private void InitializeCatalog()
    {
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<ProgressionConfig>();
            config.InitializeDefaultCatalog();
        }
        else if (config.skins == null || config.skins.Count == 0)
        {
            config.InitializeDefaultCatalog();
        }

        // Load saved state for each skin
        string savedEquippedId = ProgressionSaveSystem.GetEquippedSkinId();
        foreach (var skin in config.skins)
        {
            ProgressionSaveSystem.LoadSkinProgress(skin);
            if (skin.skinId == savedEquippedId && skin.isUnlocked)
            {
                equippedSkin = skin;
                skin.isEquipped = true;
            }
            else
            {
                skin.isEquipped = false;
            }

            if (skin.skinId == "neon_shadow")
            {
                activeProgressionSkin = skin;
            }
        }

        if (equippedSkin == null && config.skins.Count > 0)
        {
            equippedSkin = config.skins[0];
            equippedSkin.isEquipped = true;
        }

        if (distanceTracker == null)
        {
            distanceTracker = GetComponent<DistanceTracker>();
            if (distanceTracker == null) distanceTracker = gameObject.AddComponent<DistanceTracker>();
        }

        distanceTracker.Initialize(config.distanceMultiplier, GameManager.Instance != null ? GameManager.Instance.ball : null);
    }

    private void Start()
    {
        if (distanceTracker != null)
        {
            distanceTracker.OnDistanceChanged += HandleDistanceChanged;
        }

        ApplyEquippedSkin();
    }

    private void OnDestroy()
    {
        if (distanceTracker != null)
        {
            distanceTracker.OnDistanceChanged -= HandleDistanceChanged;
        }
    }

    public void ApplyEquippedSkin()
    {
        // ShopManager is the authoritative cosmetic manager for Ball, Trail, UI, and Music
        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.ApplyAllEquippedCosmetics();
            return;
        }

        if (equippedSkin != null && GameManager.Instance != null && GameManager.Instance.ball != null)
        {
            GameManager.Instance.ball.ApplySkin(equippedSkin);
        }
    }

    public void StartRun(float startY)
    {
        achievedMilestonesThisRun.Clear();
        if (distanceTracker != null)
        {
            distanceTracker.StartTracking(startY);
        }
    }

    public void EndRun()
    {
        achievedMilestonesThisRun.Clear();
        if (distanceTracker != null)
        {
            distanceTracker.ResetDistance();
        }
        else
        {
            OnDistanceChanged?.Invoke(0f);
        }
    }

    public void ResetRun()
    {
        EndRun();
    }

    private void HandleDistanceChanged(float distance)
    {
        OnDistanceChanged?.Invoke(distance);

        // Distance Achievements: triggers once per 100m milestone reached during this run
        int maxMilestone = Mathf.FloorToInt(distance / 100f) * 100;
        for (int m = 100; m <= maxMilestone; m += 100)
        {
            if (!achievedMilestonesThisRun.Contains(m))
            {
                achievedMilestonesThisRun.Add(m);
                TriggerDistanceAchievement(m);
            }
        }
    }

    private void TriggerDistanceAchievement(int milestoneDistance)
    {
        Debug.Log($"[ProgressionManager] Distance achievement reached: {milestoneDistance}m COMPLETE!");

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayMilestoneReward();
        }

        OnDistanceAchievementReached?.Invoke(milestoneDistance);
        OnMilestoneReached?.Invoke(milestoneDistance, milestoneDistance / 100);
    }

    private void AwardMilestone(SkinData skin, int milestoneDistance, int fragmentIndex)
    {
        ProgressionSaveSystem.SetMilestoneClaimed(skin.skinId, milestoneDistance);
        skin.currentFragments = Mathf.Clamp(skin.currentFragments + 1, 0, skin.requiredFragments);
        ProgressionSaveSystem.SaveSkinProgress(skin);

        Debug.Log($"[ProgressionManager] Milestone {milestoneDistance}m reached! Fragment {skin.currentFragments}/{skin.requiredFragments} awarded for {skin.skinName}.");

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayMilestoneReward();
        }

        OnMilestoneReached?.Invoke(milestoneDistance, fragmentIndex);
        OnFragmentCollected?.Invoke(skin.skinId, skin.currentFragments, skin.requiredFragments);

        if (skin.IsComplete)
        {
            Debug.Log($"[ProgressionManager] All fragments collected for {skin.skinName}! Skin is ready to unlock.");
            OnSkinCompleted?.Invoke(skin);
        }
    }

    public void WatchAdToUnlockSkin(string skinId)
    {
        SkinData skin = GetSkin(skinId);
        if (skin == null) return;

        skin.isUnlocked = true;
        ProgressionSaveSystem.SaveSkinProgress(skin);

        Debug.Log($"[ProgressionManager] Rewarded Ad simulated! {skin.skinName} is now UNLOCKED.");

        OnSkinUnlocked?.Invoke(skin);
        EquipSkin(skinId);
    }

    public void EquipSkin(string skinId)
    {
        SkinData targetSkin = GetSkin(skinId);
        if (targetSkin == null || !targetSkin.isUnlocked) return;

        foreach (var s in config.skins)
        {
            s.isEquipped = (s.skinId == skinId);
        }

        equippedSkin = targetSkin;
        ProgressionSaveSystem.SetEquippedSkinId(skinId);

        ApplyEquippedSkin();

        Debug.Log($"[ProgressionManager] Equipped cosmetic skin: {targetSkin.skinName}");
        OnSkinEquipped?.Invoke(targetSkin);
    }

    public SkinData GetSkin(string skinId)
    {
        if (config == null || config.skins == null) return null;
        return config.skins.Find(s => s.skinId == skinId);
    }

    private void Update()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        HandleDebugHotkeys();
#endif
    }

    private void HandleDebugHotkeys()
    {
        if (Keyboard.current == null) return;

        // Key M: Add 50m distance
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            if (distanceTracker != null && distanceTracker.isTracking)
            {
                distanceTracker.AddDistance(50f);
            }
        }

        // Shift + R: Reset all progression
        if (Keyboard.current.leftShiftKey.isPressed && Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetProgression();
        }
    }

    public void ResetProgression()
    {
        achievedMilestonesThisRun.Clear();
        ProgressionSaveSystem.ResetAllProgression(config);
        InitializeCatalog();
        if (distanceTracker != null) distanceTracker.ResetDistance();
        ApplyEquippedSkin();
        Debug.Log("[ProgressionManager] Complete progression reset executed.");
    }
}
