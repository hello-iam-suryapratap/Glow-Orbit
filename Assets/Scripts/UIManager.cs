using UnityEngine;
using UnityEngine.UI;
using GlowOrbit.UI;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;
    public static UIManager Instance
    {
        get
        {
            if (_instance == null) _instance = Object.FindAnyObjectByType<UIManager>();
            return _instance;
        }
    }

    [Header("In-Game HUD")]
    public GameObject hudBar;
    public Text scoreText;
    public Text stageBannerText;
    public GameObject startPrompt;
    public Text totalCoinsText;
    public Button settingsButton;

    [Header("Main Menu Screen")]
    public GameObject mainMenuPanel;
    public Button menuPlayButton;
    public Button menuDailySpinButton;
    public Button menuShopButton;
    public Button menuSettingsButton;
    public Text menuHighScoreText;
    public Text menuTotalCoinsText;

    [Header("Shop System (Phase 5A)")]
    public ShopUI shopUI;

    [Header("Shop Placeholder Modal")]
    public GameObject shopPlaceholderModal;
    public Button closeShopButton;
    public Text shopNeonShadowStatusText;
    public Button shopEquipNeonShadowButton;
    public Text shopEquipButtonText;
    public Button shopEquipDefaultButton;
    public Text shopDefaultButtonText;

    [Header("Progression & Cosmetics (Phase 4)")]
    public VerticalProgressionUI verticalProgressionUI;
    [System.Obsolete("Replaced by DistanceRewardModal in Phase 5B")]
    public SkinCompleteModal skinCompleteModal;

    [Header("Distance Reward System (Phase 5B)")]
    public DistanceRewardWidget distanceRewardWidget;
    public DistanceRewardModal distanceRewardModal;

    [Header("Daily Spin System (Phase 5C)")]
    public DailySpinModal dailySpinModal;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    [Header("Developer Test Panel (Phase 5D.2)")]
    public Button devToolsButton;
    public DeveloperTestPanel developerTestPanel;
#endif

    [Header("Game Over Screen")]
    public GameObject gameOverPanel;
    public Text finalScoreText;
    public Text highScoreText;
    public Text coinsEarnedText;
    public Text walletBalanceText;
    public Button retryButton;
    public Button doubleCoinsButton;
    public Text doubleCoinsButtonText;
    public Button homeButton;
    public Button gameOverSettingsButton;

    [Header("Settings Modal")]
    public GameObject settingsModal;
    public Button closeSettingsButton;
    public Button resumeSettingsButton;
    public Button sfxToggleButton;
    public Text sfxStatusText;
    public Slider volumeSlider;
    public Text volumePercentText;
    public Button privacyOptionsButton;

    public bool isSettingsOpen = false;
    private bool wasSettingsGamePaused = false;

    private float scorePunchTimer = 0f;
    private float stageBannerTimer = 0f;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        if (verticalProgressionUI != null)
        {
            verticalProgressionUI.ResetWindow();
            verticalProgressionUI.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        ApplySafeArea();
        ApplyCyberStyling();

        // Bind UI button listeners
        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OpenSettings);
        }

        if (gameOverSettingsButton != null)
        {
            gameOverSettingsButton.onClick.AddListener(OpenSettings);
        }

        if (closeSettingsButton != null)
        {
            closeSettingsButton.onClick.AddListener(CloseSettings);
        }

        if (resumeSettingsButton != null)
        {
            resumeSettingsButton.onClick.AddListener(CloseSettings);
        }

        if (sfxToggleButton != null)
        {
            sfxToggleButton.onClick.AddListener(ToggleSFX);
        }

        if (volumeSlider != null)
        {
            if (SoundEffects.Instance != null)
            {
                volumeSlider.value = SoundEffects.Instance.masterVolume;
            }
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            UpdateVolumeUI(volumeSlider.value);
        }

        if (retryButton != null)
        {
            retryButton.onClick.AddListener(() =>
            {
                if (GlowOrbit.Monetization.AdManager.Instance != null && GlowOrbit.Monetization.AdManager.Instance.IsAdShowing) return;
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (GameManager.Instance != null) GameManager.Instance.RestartGame();
            });
        }

        if (doubleCoinsButton != null)
        {
            doubleCoinsButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (GameManager.Instance != null) GameManager.Instance.DoubleCoinsReward();
            });
        }

        if (menuPlayButton != null)
        {
            menuPlayButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (GameManager.Instance != null) GameManager.Instance.StartGameFromMenu();
            });
        }

        if (menuDailySpinButton != null)
        {
            menuDailySpinButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (dailySpinModal != null)
                {
                    dailySpinModal.ShowModal();
                }
            });
        }

        if (privacyOptionsButton != null)
        {
            privacyOptionsButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (GlowOrbit.Monetization.AdManager.Instance != null)
                {
                    GlowOrbit.Monetization.AdManager.Instance.ShowPrivacyOptionsForm();
                }
            });
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (devToolsButton != null)
        {
            devToolsButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                ShowDeveloperPanel(true);
            });
        }
#else
        // Guarantee dev tools button and panel never appear in production release builds
        GameObject devBtn = GameObject.Find("DevToolsButton");
        if (devBtn != null) devBtn.SetActive(false);
        GameObject devPanel = GameObject.Find("DeveloperTestPanel");
        if (devPanel != null) devPanel.SetActive(false);
#endif

        if (menuShopButton != null)
        {
            menuShopButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                ShowShopPlaceholder(true);
            });
        }

        if (closeShopButton != null)
        {
            closeShopButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                ShowShopPlaceholder(false);
            });
        }

        if (shopEquipNeonShadowButton != null)
        {
            shopEquipNeonShadowButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (ProgressionManager.Instance != null)
                {
                    ProgressionManager.Instance.EquipSkin("neon_shadow");
                    RefreshShopUI();
                }
            });
        }

        if (shopEquipDefaultButton != null)
        {
            shopEquipDefaultButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (ProgressionManager.Instance != null)
                {
                    ProgressionManager.Instance.EquipSkin("default_core");
                    RefreshShopUI();
                }
            });
        }

        if (menuSettingsButton != null)
        {
            menuSettingsButton.onClick.AddListener(OpenSettings);
        }

        if (homeButton != null)
        {
            homeButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (GameManager.Instance != null) GameManager.Instance.ReturnToMainMenu();
            });
        }

        RefreshSettingsUI();
    }

    private void Update()
    {
        // Score bounce / punch feedback animation
        if (scorePunchTimer > 0f && scoreText != null)
        {
            scorePunchTimer -= Time.deltaTime * 5f;
            float scale = Mathf.Lerp(1.0f, 1.35f, Mathf.Clamp01(scorePunchTimer));
            scoreText.rectTransform.localScale = Vector3.one * scale;
        }
        else if (scoreText != null)
        {
            scoreText.rectTransform.localScale = Vector3.one;
        }

        // Stage banner display / fade
        if (stageBannerText != null)
        {
            if (stageBannerTimer > 0f)
            {
                stageBannerTimer -= Time.deltaTime * 0.8f;
                Color c = stageBannerText.color;
                c.a = Mathf.Clamp01(stageBannerTimer);
                stageBannerText.color = c;
            }
        }
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
            scorePunchTimer = 1.0f; // Trigger bounce feedback
        }
    }

    public void UpdateScoreAndCoins(int score, int totalCoins)
    {
        UpdateScore(score);
        if (totalCoinsText != null)
        {
            totalCoinsText.text = totalCoins.ToString();
        }
    }

    public void ShowStageNotification(string stageName)
    {
        if (stageBannerText != null)
        {
            stageBannerText.text = stageName.ToUpper();
            stageBannerTimer = 2.5f;
            Color c = stageBannerText.color;
            c.a = 1f;
            stageBannerText.color = c;
            stageBannerText.rectTransform.localScale = Vector3.one * 1.15f;
        }
    }

    public void ShowStartPrompt(bool show)
    {
        if (startPrompt != null)
        {
            startPrompt.SetActive(show);
        }
    }

    private CanvasGroup GetOrAddCanvasGroup(GameObject go)
    {
        if (go == null) return null;
        CanvasGroup cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        return cg;
    }

    private System.Collections.IEnumerator FadeCanvasGroup(CanvasGroup cg, float fromAlpha, float toAlpha, float duration, System.Action onComplete = null)
    {
        if (cg == null || !Application.isPlaying)
        {
            if (cg != null) cg.alpha = toAlpha;
            if (onComplete != null) onComplete();
            yield break;
        }

        cg.alpha = fromAlpha;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Lerp(fromAlpha, toAlpha, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        cg.alpha = toAlpha;
        if (onComplete != null) onComplete();
    }

    public void ShowMainMenu(int highScore, int totalCoins)
    {
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
            CanvasGroup cg = GetOrAddCanvasGroup(mainMenuPanel);
            cg.interactable = true;
            cg.blocksRaycasts = true;
            StartCoroutine(FadeCanvasGroup(cg, 0f, 1f, 0.18f));
        }

        if (hudBar != null)
        {
            hudBar.SetActive(false);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (shopPlaceholderModal != null)
        {
            shopPlaceholderModal.SetActive(false);
        }

        if (verticalProgressionUI != null)
        {
            verticalProgressionUI.ResetWindow();
            verticalProgressionUI.gameObject.SetActive(false);
        }

        if (menuHighScoreText != null)
        {
            menuHighScoreText.text = highScore.ToString();
        }

        if (menuTotalCoinsText != null)
        {
            menuTotalCoinsText.text = totalCoins.ToString();
        }

        if (dailySpinModal != null)
        {
            dailySpinModal.RefreshState();
        }
    }

    public void HideMainMenu()
    {
        if (mainMenuPanel != null)
        {
            CanvasGroup cg = GetOrAddCanvasGroup(mainMenuPanel);
            cg.interactable = false;
            cg.blocksRaycasts = false;
            StartCoroutine(FadeCanvasGroup(cg, cg.alpha, 0f, 0.14f, () => mainMenuPanel.SetActive(false)));
        }

        if (hudBar != null)
        {
            hudBar.SetActive(true);
            CanvasGroup cg = GetOrAddCanvasGroup(hudBar);
            StartCoroutine(FadeCanvasGroup(cg, 0f, 1f, 0.16f));
        }

        if (verticalProgressionUI != null)
        {
            verticalProgressionUI.ResetWindow();
            verticalProgressionUI.gameObject.SetActive(true);
        }
    }

    public void ApplyUITheme(ShopItemDefinition theme)
    {
        if (theme == null) return;

        // UI Theme must NOT recolor in-game HUD text (score, coins, stage banner)
        // Delegate theme application to the GameplayBackground controller
        if (GameplayBackground.Instance != null)
        {
            GameplayBackground.Instance.ApplyTheme(theme);
        }
    }

    public void ShowShopPlaceholder(bool show)
    {
        if (shopPlaceholderModal != null)
        {
            if (show)
            {
                if (mainMenuPanel != null && mainMenuPanel.activeSelf)
                {
                    mainMenuPanel.SetActive(false);
                }
                if (verticalProgressionUI != null)
                {
                    verticalProgressionUI.gameObject.SetActive(false);
                }
                shopPlaceholderModal.SetActive(true);
                if (shopUI != null)
                {
                    shopUI.OpenShop();
                }
                else
                {
                    RefreshShopUI();
                }
                CanvasGroup cg = GetOrAddCanvasGroup(shopPlaceholderModal);
                cg.interactable = true;
                cg.blocksRaycasts = true;
                StartCoroutine(FadeCanvasGroup(cg, 0f, 1f, 0.15f));
            }
            else
            {
                if (shopUI != null)
                {
                    shopUI.CloseShop();
                }
                CanvasGroup cg = GetOrAddCanvasGroup(shopPlaceholderModal);
                cg.interactable = false;
                cg.blocksRaycasts = false;
                StartCoroutine(FadeCanvasGroup(cg, cg.alpha, 0f, 0.12f, () =>
                {
                    shopPlaceholderModal.SetActive(false);
                    if (mainMenuPanel != null && GameManager.Instance != null && GameManager.Instance.currentState == GameManager.GameState.MainMenu)
                    {
                        mainMenuPanel.SetActive(true);
                    }
                    if (verticalProgressionUI != null)
                    {
                        bool inGameplay = (GameManager.Instance != null &&
                            (GameManager.Instance.currentState == GameManager.GameState.Ready ||
                             GameManager.Instance.currentState == GameManager.GameState.Playing));
                        verticalProgressionUI.gameObject.SetActive(inGameplay);
                    }
                }));
            }
        }
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    public void ShowDeveloperPanel(bool show)
    {
        if (developerTestPanel != null)
        {
            if (show)
            {
                if (mainMenuPanel != null && mainMenuPanel.activeSelf)
                {
                    mainMenuPanel.SetActive(false);
                }
                if (verticalProgressionUI != null)
                {
                    verticalProgressionUI.gameObject.SetActive(false);
                }
                developerTestPanel.OpenPanel();
                CanvasGroup cg = GetOrAddCanvasGroup(developerTestPanel.gameObject);
                cg.interactable = true;
                cg.blocksRaycasts = true;
                StartCoroutine(FadeCanvasGroup(cg, 0f, 1f, 0.12f));
            }
            else
            {
                CanvasGroup cg = GetOrAddCanvasGroup(developerTestPanel.gameObject);
                cg.interactable = false;
                cg.blocksRaycasts = false;
                StartCoroutine(FadeCanvasGroup(cg, cg.alpha, 0f, 0.12f, () =>
                {
                    developerTestPanel.gameObject.SetActive(false);
                    if (mainMenuPanel != null && GameManager.Instance != null && GameManager.Instance.currentState == GameManager.GameState.MainMenu)
                    {
                        mainMenuPanel.SetActive(true);
                    }
                    if (verticalProgressionUI != null)
                    {
                        bool inGameplay = (GameManager.Instance != null &&
                            (GameManager.Instance.currentState == GameManager.GameState.Ready ||
                             GameManager.Instance.currentState == GameManager.GameState.Playing));
                        verticalProgressionUI.gameObject.SetActive(inGameplay);
                    }
                }));
            }
        }
    }
#endif

    public void RefreshShopUI()
    {
        if (ProgressionManager.Instance == null) return;

        SkinData neon = ProgressionManager.Instance.GetSkin("neon_shadow");
        SkinData def = ProgressionManager.Instance.GetSkin("default_core");

        if (neon != null && shopNeonShadowStatusText != null)
        {
            if (neon.isEquipped)
            {
                shopNeonShadowStatusText.text = "STATUS: EQUIPPED";
                shopNeonShadowStatusText.color = new Color(0.75f, 0.2f, 1f); // Neon Violet
            }
            else if (neon.isUnlocked)
            {
                shopNeonShadowStatusText.text = "STATUS: UNLOCKED";
                shopNeonShadowStatusText.color = new Color(0f, 0.94f, 1f); // Cyan
            }
            else
            {
                shopNeonShadowStatusText.text = "STATUS: LOCKED";
                shopNeonShadowStatusText.color = new Color(0.6f, 0.6f, 0.6f);
            }
        }

        if (shopEquipNeonShadowButton != null && neon != null)
        {
            shopEquipNeonShadowButton.interactable = neon.isUnlocked && !neon.isEquipped;
            if (shopEquipButtonText != null)
            {
                if (neon.isEquipped) shopEquipButtonText.text = "EQUIPPED";
                else if (neon.isUnlocked) shopEquipButtonText.text = "EQUIP";
                else shopEquipButtonText.text = "LOCKED";
            }
        }

        if (shopEquipDefaultButton != null && def != null)
        {
            shopEquipDefaultButton.interactable = !def.isEquipped;
            if (shopDefaultButtonText != null)
            {
                shopDefaultButtonText.text = def.isEquipped ? "EQUIPPED" : "EQUIP";
            }
        }
    }

    public void ShowGameOver(int score, int highScore, int coinsEarned, int totalCoins)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            CanvasGroup cg = GetOrAddCanvasGroup(gameOverPanel);
            cg.interactable = true;
            cg.blocksRaycasts = true;
            StartCoroutine(FadeCanvasGroup(cg, 0f, 1f, 0.20f));
        }

        if (hudBar != null)
        {
            hudBar.SetActive(false);
        }

        if (verticalProgressionUI != null)
        {
            verticalProgressionUI.ResetWindow();
            verticalProgressionUI.gameObject.SetActive(false);
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = score.ToString();
        }

        if (highScoreText != null)
        {
            highScoreText.text = highScore.ToString();
        }

        if (coinsEarnedText != null)
        {
            coinsEarnedText.text = $"+{coinsEarned} COINS";
        }

        if (walletBalanceText != null)
        {
            walletBalanceText.text = $"{totalCoins} COINS";
        }

        if (doubleCoinsButton != null)
        {
            doubleCoinsButton.interactable = (coinsEarned > 0);
        }

        if (doubleCoinsButtonText != null)
        {
            doubleCoinsButtonText.text = (coinsEarned > 0) ? $"DOUBLE COINS (+{coinsEarned})" : "DOUBLE COINS";
        }

        RefreshGameOverRewardWidget();

        // If 100m threshold was reached, show reward modal
        if (DistanceRewardManager.Instance != null && DistanceRewardManager.Instance.IsRewardReadyForReveal())
        {
            if (distanceRewardModal != null)
            {
                distanceRewardModal.ShowModal(DistanceRewardManager.Instance.GetActiveRewardItem());
            }
        }

        ShowStartPrompt(false);
    }

    public void RefreshGameOverRewardWidget()
    {
        if (distanceRewardWidget != null && DistanceRewardManager.Instance != null)
        {
            distanceRewardWidget.Refresh(
                DistanceRewardManager.Instance.accumulatedDistance,
                DistanceRewardManager.Instance.GetRequiredDistance(),
                DistanceRewardManager.Instance.GetActiveRewardItem()
            );
        }
    }

    public void OnCoinsDoubled(int bonusCoins, int newTotalCoins)
    {
        if (walletBalanceText != null)
        {
            walletBalanceText.text = $"{newTotalCoins} COINS";
        }

        if (totalCoinsText != null)
        {
            totalCoinsText.text = newTotalCoins.ToString();
        }

        if (coinsEarnedText != null)
        {
            coinsEarnedText.text = $"+{bonusCoins * 2} COINS (DOUBLED!)";
        }

        if (doubleCoinsButton != null)
        {
            doubleCoinsButton.interactable = false;
        }

        if (doubleCoinsButtonText != null)
        {
            doubleCoinsButtonText.text = "DOUBLED!";
        }
    }

    public void HideGameOver()
    {
        if (distanceRewardModal != null)
        {
            distanceRewardModal.HideImmediate();
        }

        if (gameOverPanel != null)
        {
            CanvasGroup cg = GetOrAddCanvasGroup(gameOverPanel);
            cg.interactable = false;
            cg.blocksRaycasts = false;
            StartCoroutine(FadeCanvasGroup(cg, cg.alpha, 0f, 0.14f, () => gameOverPanel.SetActive(false)));
        }

        bool inGameplay = (GameManager.Instance != null && GameManager.Instance.currentState != GameManager.GameState.MainMenu);

        if (hudBar != null && inGameplay)
        {
            hudBar.SetActive(true);
            CanvasGroup cg = GetOrAddCanvasGroup(hudBar);
            StartCoroutine(FadeCanvasGroup(cg, 0f, 1f, 0.16f));
        }

        if (verticalProgressionUI != null)
        {
            verticalProgressionUI.ResetWindow();
            verticalProgressionUI.gameObject.SetActive(inGameplay);
        }

        if (scoreText != null)
        {
            scoreText.rectTransform.localScale = Vector3.one;
            scorePunchTimer = 0f;
        }
    }

    public void OpenSettings()
    {
        if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
        isSettingsOpen = true;

        if (GameManager.Instance != null && GameManager.Instance.currentState == GameManager.GameState.Playing)
        {
            wasSettingsGamePaused = true;
            Time.timeScale = 0f;
        }
        else
        {
            wasSettingsGamePaused = false;
        }

        if (settingsModal != null)
        {
            settingsModal.SetActive(true);
        }
        if (verticalProgressionUI != null)
        {
            verticalProgressionUI.gameObject.SetActive(false);
        }
        RefreshSettingsUI();
    }

    public void CloseSettings()
    {
        if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
        isSettingsOpen = false;

        if (wasSettingsGamePaused)
        {
            Time.timeScale = 1f;
            wasSettingsGamePaused = false;
        }

        if (settingsModal != null)
        {
            settingsModal.SetActive(false);
        }
        if (verticalProgressionUI != null)
        {
            bool inGameplay = (GameManager.Instance != null &&
                (GameManager.Instance.currentState == GameManager.GameState.Ready ||
                 GameManager.Instance.currentState == GameManager.GameState.Playing));
            verticalProgressionUI.gameObject.SetActive(inGameplay);
        }
    }

    public void ToggleSFX()
    {
        if (SoundEffects.Instance != null)
        {
            bool newState = !SoundEffects.Instance.sfxEnabled;
            SoundEffects.Instance.SetSFXEnabled(newState);
            SoundEffects.Instance.PlayUIClick();
        }
        RefreshSettingsUI();
    }

    public void OnVolumeChanged(float value)
    {
        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.SetMasterVolume(value);
        }
        UpdateVolumeUI(value);
    }

    private void UpdateVolumeUI(float value)
    {
        if (volumePercentText != null)
        {
            volumePercentText.text = Mathf.RoundToInt(value * 100f) + "%";
        }
    }

    private void RefreshSettingsUI()
    {
        if (SoundEffects.Instance != null)
        {
            bool sfx = SoundEffects.Instance.sfxEnabled;
            if (sfxStatusText != null)
            {
                sfxStatusText.text = sfx ? "ACTIVE" : "MUTED";
                sfxStatusText.color = sfx ? new Color(0f, 0.94f, 1f) : new Color(0.6f, 0.6f, 0.6f);
            }
            if (volumeSlider != null)
            {
                volumeSlider.value = SoundEffects.Instance.masterVolume;
                UpdateVolumeUI(SoundEffects.Instance.masterVolume);
            }
        }

        if (privacyOptionsButton != null)
        {
            bool req = GlowOrbit.Monetization.AdManager.Instance != null &&
                       GlowOrbit.Monetization.AdManager.Instance.IsPrivacyOptionsRequired();
            privacyOptionsButton.gameObject.SetActive(req);
        }
    }

    private void ApplyCyberStyling()
    {
        // 1. Main Menu Buttons & Text
        if (menuPlayButton != null)
        {
            StyleCandyButton(menuPlayButton, GlowOrbitUIDesignTokens.CurrencyGold, GlowOrbitUIDesignTokens.VoidBackground);
            if (menuPlayButton.GetComponent<UIGlowEffect>() == null)
            {
                UIGlowEffect glow = menuPlayButton.gameObject.AddComponent<UIGlowEffect>();
                glow.pulseScale = true;
                glow.scaleMin = 0.98f;
                glow.scaleMax = 1.04f;
                glow.pulseSpeed = 3f;
            }
        }

        if (menuDailySpinButton != null)
        {
            StylePillButton(menuDailySpinButton, GlowOrbitUIDesignTokens.NeonViolet);
        }
        if (menuShopButton != null)
        {
            StylePillButton(menuShopButton, GlowOrbitUIDesignTokens.PrimaryCyan);
        }
        if (menuSettingsButton != null)
        {
            StylePillButton(menuSettingsButton, GlowOrbitUIDesignTokens.TextMuted);
        }

        if (menuHighScoreText != null) menuHighScoreText.color = GlowOrbitUIDesignTokens.PrimaryCyan;
        if (menuTotalCoinsText != null) menuTotalCoinsText.color = GlowOrbitUIDesignTokens.CurrencyGold;

        // 2. HUD Styling
        if (scoreText != null) scoreText.color = GlowOrbitUIDesignTokens.TextHigh;
        if (totalCoinsText != null) totalCoinsText.color = GlowOrbitUIDesignTokens.CurrencyGold;
        if (stageBannerText != null) stageBannerText.color = GlowOrbitUIDesignTokens.PrimaryCyan;
        if (settingsButton != null)
        {
            StylePillButton(settingsButton, GlowOrbitUIDesignTokens.PrimaryCyan);
        }

        // 3. Game Over Panel Styling
        if (gameOverPanel != null)
        {
            Image panelImg = gameOverPanel.GetComponent<Image>();
            if (panelImg != null)
            {
                GlowOrbitUIDesignTokens.StyleSurfaceCard(panelImg, GlowOrbitUIDesignTokens.SurfaceBorder);
            }
        }
        if (retryButton != null)
        {
            StyleCandyButton(retryButton, GlowOrbitUIDesignTokens.CurrencyGold, GlowOrbitUIDesignTokens.VoidBackground);
        }
        if (doubleCoinsButton != null)
        {
            StyleCandyButton(doubleCoinsButton, GlowOrbitUIDesignTokens.SuccessEmerald, GlowOrbitUIDesignTokens.VoidBackground);
            if (doubleCoinsButton.GetComponent<UIGlowEffect>() == null)
            {
                UIGlowEffect glow = doubleCoinsButton.gameObject.AddComponent<UIGlowEffect>();
                glow.pulseScale = true;
                glow.scaleMin = 0.98f;
                glow.scaleMax = 1.03f;
                glow.pulseSpeed = 2.5f;
            }
        }
        if (homeButton != null)
        {
            StylePillButton(homeButton, GlowOrbitUIDesignTokens.TextMuted);
        }
        if (gameOverSettingsButton != null)
        {
            StylePillButton(gameOverSettingsButton, GlowOrbitUIDesignTokens.TextMuted);
        }

        // 4. Settings Modal Styling
        if (settingsModal != null)
        {
            Image setImg = settingsModal.GetComponent<Image>();
            if (setImg != null)
            {
                GlowOrbitUIDesignTokens.StyleSurfaceCard(setImg, GlowOrbitUIDesignTokens.PrimaryCyan);
            }
        }
        if (resumeSettingsButton != null)
        {
            StyleCandyButton(resumeSettingsButton, GlowOrbitUIDesignTokens.PrimaryCyan, GlowOrbitUIDesignTokens.VoidBackground);
        }
        if (closeSettingsButton != null)
        {
            StylePillButton(closeSettingsButton, GlowOrbitUIDesignTokens.TextMuted);
        }
        if (privacyOptionsButton != null)
        {
            StylePillButton(privacyOptionsButton, GlowOrbitUIDesignTokens.NeonViolet);
        }
        if (sfxToggleButton != null)
        {
            StylePillButton(sfxToggleButton, GlowOrbitUIDesignTokens.SuccessEmerald);
        }
    }

    private void StyleCandyButton(Button btn, Color baseColor, Color textColor)
    {
        if (btn == null) return;
        GlowOrbitUIDesignTokens.StyleCandyPillButton(btn, baseColor);
        Text txt = btn.GetComponentInChildren<Text>();
        if (txt != null)
        {
            txt.color = textColor;
            txt.fontStyle = FontStyle.Bold;
        }
    }

    private void StylePillButton(Button btn, Color accentColor)
    {
        if (btn == null) return;
        Image img = btn.GetComponent<Image>();
        bool hasCustom = GlowOrbitUIDesignTokens.HasCustomSprite(img);

        if (img != null && !hasCustom)
        {
            img.sprite = GlowOrbitUIDesignTokens.GetCandyPillSprite();
            img.type = Image.Type.Sliced;
            img.color = GlowOrbitUIDesignTokens.SurfaceRaised;
            Outline outline = img.GetComponent<Outline>();
            if (outline == null) outline = img.gameObject.AddComponent<Outline>();
            outline.effectColor = accentColor;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
        }

        if (hasCustom)
        {
            GlowOrbitUIDesignTokens.StyleButton(btn, Color.white, new Color(0.85f, 0.85f, 0.85f, 1f), new Color(1.08f, 1.08f, 1.08f, 1f));
        }
        else
        {
            GlowOrbitUIDesignTokens.StyleButton(
                btn,
                GlowOrbitUIDesignTokens.SurfaceRaised,
                GlowOrbitUIDesignTokens.SurfaceDark,
                new Color(accentColor.r, accentColor.g, accentColor.b, 0.25f)
            );
        }
    }

    private void ApplySafeArea()
    {
        Rect safeArea = Screen.safeArea;
        if (Screen.height > 0 && safeArea.height < Screen.height)
        {
            float topInsetPixels = Screen.height - (safeArea.y + safeArea.height);
            if (topInsetPixels > 0 && hudBar != null)
            {
                RectTransform rt = hudBar.GetComponent<RectTransform>();
                if (rt != null)
                {
                    float scale = 1920f / (float)Screen.height;
                    float topInsetCanvas = topInsetPixels * scale;
                    rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -topInsetCanvas);
                }
            }
        }
    }
}
