#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using UnityEngine.UI;
using GlowOrbit.Monetization;

public class DeveloperTestPanel : MonoBehaviour
{
    private static DeveloperTestPanel _instance;
    public static DeveloperTestPanel Instance => _instance;

    [Header("Main UI")]
    public Button closeButton;
    public Text statusSummaryText;

    [Header("Score Controls")]
    public InputField highScoreInputField;
    public Button applyHighScoreButton;
    public Button resetHighScoreButton;

    [Header("Coin Controls")]
    public InputField coinsInputField;
    public Button applyCoinsButton;
    public Button resetCoinsButton;
    public Button add100CoinsButton;
    public Button add1000CoinsButton;
    public Button add10000CoinsButton;

    [Header("Distance Controls")]
    public InputField distanceInputField;
    public Button applyDistanceButton;
    public Button resetAchievementsButton;

    [Header("Reward Controls")]
    public InputField rewardProgressInputField;
    public Button applyRewardProgressButton;
    public Button resetRewardButton;

    [Header("Daily Spin Controls")]
    public Button resetDailySpinButton;
    public Button forceDailySpinButton;

    [Header("Shop Controls")]
    public Button resetShopDataButton;
    public Button unlockAllCosmeticsButton;
    public Button lockNonDefaultCosmeticsButton;

    [Header("Settings & Run")]
    public Button resetRunButton;
    public Button resetSettingsButton;

    [Header("Ad Testing")]
    public Text adStatusText;
    public Button loadRewardedButton;
    public Button showRewardedButton;
    public Button loadInterstitialButton;
    public Button showInterstitialButton;
    public Text adFeedbackText;

    [Header("Destructive Reset")]
    public Button resetAllDataButton;
    public GameObject confirmationOverlay;
    public Button confirmResetButton;
    public Button cancelResetButton;

    private bool listenersBound = false;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    private void Start()
    {
        BindListeners();
    }

    private void OnEnable()
    {
        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }
        if (confirmationOverlay != null)
        {
            confirmationOverlay.SetActive(false);
        }
        UpdateStatusDisplay();
    }

    public void OpenPanel()
    {
        BindListeners();
        gameObject.SetActive(true);
        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }
        if (confirmationOverlay != null) confirmationOverlay.SetActive(false);
        UpdateStatusDisplay();
    }

    public void ClosePanel()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowDeveloperPanel(false);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public void UpdateStatusDisplay()
    {
        DevStatus s = DeveloperTestTools.GetStatus();

        if (statusSummaryText != null)
        {
            statusSummaryText.text =
                $"SCORE:        {s.score}\n" +
                $"BEST:         {s.best}\n" +
                $"COINS:        {s.coins}\n" +
                $"DISTANCE:     {s.dist:F0}m\n" +
                $"REWARD:       {s.rewardDist:F0} / {s.rewardReq:F0}m\n" +
                $"REWARD CYCLE: {s.cycle}\n" +
                $"DAILY SPIN:   {s.spinStatus}\n" +
                $"SHOP ITEMS:   {s.ownedItems} / {s.totalItems} OWNED";
        }

        if (adStatusText != null)
        {
            string cdText = s.interstitialCooldown > 0f ? $"{s.interstitialCooldown:F0}s (COOLDOWN)" : "READY";
            adStatusText.text =
                $"Ad SDK:       {s.adSdkStatus}\n" +
                $"Rewarded:     {s.rewardedStatus}\n" +
                $"Interstitial: {s.interstitialStatus}\n" +
                $"Loss Count:   {s.interstitialLosses} / {s.interstitialThreshold}\n" +
                $"Cooldown:     {cdText}";
        }
    }

    public void SetAdFeedback(string message)
    {
        if (adFeedbackText != null)
        {
            adFeedbackText.text = message;
        }
    }

    public void BindListeners()
    {
        if (listenersBound) return;
        listenersBound = true;

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                ClosePanel();
            });
        }

        // Run controls
        if (resetRunButton != null)
        {
            resetRunButton.onClick.RemoveAllListeners();
            resetRunButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.ResetCurrentRun();
                UpdateStatusDisplay();
            });
        }

        // High score controls
        if (applyHighScoreButton != null)
        {
            applyHighScoreButton.onClick.RemoveAllListeners();
            applyHighScoreButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (int.TryParse(highScoreInputField != null ? highScoreInputField.text : "100", out int val))
                {
                    DeveloperTestTools.SetHighScore(val);
                }
                UpdateStatusDisplay();
            });
        }

        if (resetHighScoreButton != null)
        {
            resetHighScoreButton.onClick.RemoveAllListeners();
            resetHighScoreButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.ResetHighScore();
                UpdateStatusDisplay();
            });
        }

        // Coin controls
        if (applyCoinsButton != null)
        {
            applyCoinsButton.onClick.RemoveAllListeners();
            applyCoinsButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (int.TryParse(coinsInputField != null ? coinsInputField.text : "1000", out int val))
                {
                    DeveloperTestTools.SetCoins(val);
                }
                UpdateStatusDisplay();
            });
        }

        if (resetCoinsButton != null)
        {
            resetCoinsButton.onClick.RemoveAllListeners();
            resetCoinsButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.ResetCoins();
                UpdateStatusDisplay();
            });
        }

        if (add100CoinsButton != null)
        {
            add100CoinsButton.onClick.RemoveAllListeners();
            add100CoinsButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.AddCoins(100);
                UpdateStatusDisplay();
            });
        }

        if (add1000CoinsButton != null)
        {
            add1000CoinsButton.onClick.RemoveAllListeners();
            add1000CoinsButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.AddCoins(1000);
                UpdateStatusDisplay();
            });
        }

        if (add10000CoinsButton != null)
        {
            add10000CoinsButton.onClick.RemoveAllListeners();
            add10000CoinsButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.AddCoins(10000);
                UpdateStatusDisplay();
            });
        }

        // Distance controls
        if (applyDistanceButton != null)
        {
            applyDistanceButton.onClick.RemoveAllListeners();
            applyDistanceButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (float.TryParse(distanceInputField != null ? distanceInputField.text : "100", out float val))
                {
                    DeveloperTestTools.SetDistance(val);
                }
                UpdateStatusDisplay();
            });
        }

        if (resetAchievementsButton != null)
        {
            resetAchievementsButton.onClick.RemoveAllListeners();
            resetAchievementsButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.ResetDistanceAchievements();
                UpdateStatusDisplay();
            });
        }

        // Reward controls
        if (applyRewardProgressButton != null)
        {
            applyRewardProgressButton.onClick.RemoveAllListeners();
            applyRewardProgressButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (float.TryParse(rewardProgressInputField != null ? rewardProgressInputField.text : "499", out float val))
                {
                    DeveloperTestTools.SetRewardProgress(val);
                }
                UpdateStatusDisplay();
            });
        }

        if (resetRewardButton != null)
        {
            resetRewardButton.onClick.RemoveAllListeners();
            resetRewardButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.ResetDistanceReward();
                UpdateStatusDisplay();
            });
        }

        // Daily spin
        if (resetDailySpinButton != null)
        {
            resetDailySpinButton.onClick.RemoveAllListeners();
            resetDailySpinButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.ResetDailySpin();
                UpdateStatusDisplay();
            });
        }

        if (forceDailySpinButton != null)
        {
            forceDailySpinButton.onClick.RemoveAllListeners();
            forceDailySpinButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.ResetDailySpin();
                UpdateStatusDisplay();
            });
        }

        // Shop controls
        if (resetShopDataButton != null)
        {
            resetShopDataButton.onClick.RemoveAllListeners();
            resetShopDataButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.ResetShopData();
                UpdateStatusDisplay();
            });
        }

        if (unlockAllCosmeticsButton != null)
        {
            unlockAllCosmeticsButton.onClick.RemoveAllListeners();
            unlockAllCosmeticsButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.UnlockAllCosmetics();
                UpdateStatusDisplay();
            });
        }

        if (lockNonDefaultCosmeticsButton != null)
        {
            lockNonDefaultCosmeticsButton.onClick.RemoveAllListeners();
            lockNonDefaultCosmeticsButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.LockNonDefaultCosmetics();
                UpdateStatusDisplay();
            });
        }

        // Settings
        if (resetSettingsButton != null)
        {
            resetSettingsButton.onClick.RemoveAllListeners();
            resetSettingsButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.ResetSettings();
                UpdateStatusDisplay();
            });
        }

        // Reset All Data Confirmation
        if (resetAllDataButton != null)
        {
            resetAllDataButton.onClick.RemoveAllListeners();
            resetAllDataButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (confirmationOverlay != null)
                {
                    confirmationOverlay.SetActive(true);
                }
                else
                {
                    DeveloperTestTools.ResetAllSaveData();
                    UpdateStatusDisplay();
                }
            });
        }

        if (confirmResetButton != null)
        {
            confirmResetButton.onClick.RemoveAllListeners();
            confirmResetButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                DeveloperTestTools.ResetAllSaveData();
                if (confirmationOverlay != null) confirmationOverlay.SetActive(false);
                UpdateStatusDisplay();
            });
        }

        if (cancelResetButton != null)
        {
            cancelResetButton.onClick.RemoveAllListeners();
            cancelResetButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (confirmationOverlay != null) confirmationOverlay.SetActive(false);
            });
        }

        // --- Ad Testing Listeners ---
        if (loadRewardedButton != null)
        {
            loadRewardedButton.onClick.RemoveAllListeners();
            loadRewardedButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (AdManager.Instance != null)
                {
                    AdManager.Instance.LoadRewarded(force: true);
                    SetAdFeedback("REQUESTING REWARDED AD...");
                }
                UpdateStatusDisplay();
            });
        }

        if (showRewardedButton != null)
        {
            showRewardedButton.onClick.RemoveAllListeners();
            showRewardedButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (AdManager.Instance != null)
                {
                    if (!AdManager.Instance.IsRewardedReady())
                    {
#if UNITY_EDITOR
                        SetAdFeedback("REWARDED NOT READY (ADS REQUIRE ANDROID BUILD)");
#else
                        SetAdFeedback("REWARDED AD NOT READY");
#endif
                        return;
                    }

                    SetAdFeedback("SHOWING REWARDED TEST AD...");
                    AdManager.Instance.ShowRewarded(
                        onRewardGranted: () =>
                        {
                            // Strict verification: Developer test feedback only. No coins, no cosmetics, no distance progress.
                            SetAdFeedback("TEST REWARD CALLBACK RECEIVED");
                            Debug.Log("[DevPanel] TEST REWARD CALLBACK RECEIVED — Verified callback infrastructure.");
                        },
                        onClosed: () =>
                        {
                            SetAdFeedback("REWARDED AD CLOSED");
                            UpdateStatusDisplay();
                        },
                        onFailed: (err) =>
                        {
                            SetAdFeedback($"REWARDED FAILED: {err}");
                            UpdateStatusDisplay();
                        }
                    );
                }
            });
        }

        if (loadInterstitialButton != null)
        {
            loadInterstitialButton.onClick.RemoveAllListeners();
            loadInterstitialButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (AdManager.Instance != null)
                {
                    AdManager.Instance.LoadInterstitial(force: true);
                    SetAdFeedback("REQUESTING INTERSTITIAL AD...");
                }
                UpdateStatusDisplay();
            });
        }

        if (showInterstitialButton != null)
        {
            showInterstitialButton.onClick.RemoveAllListeners();
            showInterstitialButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (AdManager.Instance != null)
                {
                    if (!AdManager.Instance.IsInterstitialReady())
                    {
#if UNITY_EDITOR
                        SetAdFeedback("INTERSTITIAL NOT READY (ADS REQUIRE ANDROID BUILD)");
#else
                        SetAdFeedback("INTERSTITIAL NOT READY");
#endif
                        return;
                    }

                    SetAdFeedback("SHOWING INTERSTITIAL TEST AD...");
                    AdManager.Instance.ShowInterstitial(
                        onClosed: () =>
                        {
                            SetAdFeedback("INTERSTITIAL CLOSED");
                            UpdateStatusDisplay();
                        },
                        onFailed: (err) =>
                        {
                            SetAdFeedback($"INTERSTITIAL FAILED: {err}");
                            UpdateStatusDisplay();
                        }
                    );
                }
            });
        }
    }
}
#endif
