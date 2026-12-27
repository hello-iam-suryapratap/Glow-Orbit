using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class DailySpinManager : MonoBehaviour
{
    private static DailySpinManager _instance;
    public static DailySpinManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = UnityEngine.Object.FindAnyObjectByType<DailySpinManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    public const string PREF_LAST_SPIN_DATE = "GlowOrbit_DailySpin_LastDate";

    [Header("Rewards Configuration")]
    public List<DailySpinReward> rewards = new List<DailySpinReward>();

    public event Action<DailySpinReward> OnRewardClaimed;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeRewards();
    }

    public void InitializeRewards()
    {
        if (rewards != null && rewards.Count == 6) return;

        rewards = new List<DailySpinReward>
        {
            // 25 coins: 30%
            new DailySpinReward(25, 30f, new Color(0.15f, 0.75f, 0.95f, 1f), "+25"),
            // 50 coins: 30%
            new DailySpinReward(50, 30f, new Color(0.2f, 0.9f, 0.45f, 1f), "+50"),
            // 75 coins: 20%
            new DailySpinReward(75, 20f, new Color(0.95f, 0.85f, 0.15f, 1f), "+75"),
            // 100 coins: 12%
            new DailySpinReward(100, 12f, new Color(1.0f, 0.55f, 0.1f, 1f), "+100"),
            // 150 coins: 6%
            new DailySpinReward(150, 6f, new Color(0.95f, 0.25f, 0.65f, 1f), "+150"),
            // 250 coins: 2%
            new DailySpinReward(250, 2f, new Color(0.7f, 0.3f, 1.0f, 1f), "+250")
        };
    }

    public bool IsSpinAvailableToday()
    {
        string lastDate = PlayerPrefs.GetString(PREF_LAST_SPIN_DATE, string.Empty);
        if (string.IsNullOrEmpty(lastDate))
        {
            return true;
        }

        string today = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return !string.Equals(lastDate, today, StringComparison.OrdinalIgnoreCase);
    }

    public TimeSpan GetTimeUntilNextSpin()
    {
        DateTime now = DateTime.Now;
        DateTime nextMidnight = now.Date.AddDays(1);
        TimeSpan remaining = nextMidnight - now;
        if (remaining.TotalSeconds < 0) remaining = TimeSpan.Zero;
        return remaining;
    }

    public int PickRandomRewardIndex()
    {
        InitializeRewards();

        float totalWeight = 0f;
        for (int i = 0; i < rewards.Count; i++)
        {
            totalWeight += rewards[i].weight;
        }

        float roll = UnityEngine.Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < rewards.Count; i++)
        {
            cumulative += rewards[i].weight;
            if (roll <= cumulative)
            {
                return i;
            }
        }

        return rewards.Count - 1;
    }

    public void ClaimReward(int rewardIndex)
    {
        InitializeRewards();
        if (rewardIndex < 0 || rewardIndex >= rewards.Count) return;

        DailySpinReward won = rewards[rewardIndex];

        // Authoritatively record today's date
        string today = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        PlayerPrefs.SetString(PREF_LAST_SPIN_DATE, today);
        PlayerPrefs.Save();

        // Disburse coins authoritatively
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddCoins(won.coinAmount);
        }
        else
        {
            int currentCoins = PlayerPrefs.GetInt("GlowOrbit_TotalCoins", 0);
            currentCoins += won.coinAmount;
            PlayerPrefs.SetInt("GlowOrbit_TotalCoins", currentCoins);
            PlayerPrefs.Save();
        }

        OnRewardClaimed?.Invoke(won);
    }

    public void ResetDailySpin()
    {
        PlayerPrefs.DeleteKey(PREF_LAST_SPIN_DATE);
        PlayerPrefs.Save();
    }
}
