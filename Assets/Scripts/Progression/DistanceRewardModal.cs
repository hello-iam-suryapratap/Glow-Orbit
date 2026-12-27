using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using GlowOrbit.Monetization;
using GlowOrbit.UI;

public class DistanceRewardModal : MonoBehaviour
{
    private static DistanceRewardModal _instance;
    public static DistanceRewardModal Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = UnityEngine.Object.FindAnyObjectByType<DistanceRewardModal>();
            }
            return _instance;
        }
    }

    [Header("Modal UI Elements")]
    public GameObject modalPanel;
    public Text titleText;
    public Text itemNameText;
    public Text categoryBadgeText;
    public Text progressStatusText;
    public Text descriptionText;
    public Image previewOrb;
    public Button watchAdButton;
    public Text watchAdButtonText;
    public Button closeButton;
    public Text closeButtonText;

    /// <summary>
    /// True if the Distance Reward cosmetic modal is currently open and active on screen.
    /// Used by AdManager to ensure interstitials never conflict with or overlay rewarded cosmetic flows.
    /// </summary>
    public bool IsOpen => modalPanel != null && modalPanel.activeSelf;

    private ShopItemDefinition currentItem;
    private CanvasGroup canvasGroup;
    private bool wasGamePaused = false;
    private bool isWatchingAd = false;
    private bool rewardClaimed = false;
    private Coroutine adNotReadyCoroutine = null;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        if (modalPanel != null)
        {
            canvasGroup = modalPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = modalPanel.AddComponent<CanvasGroup>();
        }

        if (watchAdButton != null)
        {
            watchAdButton.onClick.AddListener(OnWatchAdClicked);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(OnCloseClicked);
        }
    }

    private void Start()
    {
        HideImmediate();
    }

    public void ShowModal(ShopItemDefinition item)
    {
        if (item == null) return;
        currentItem = item;
        isWatchingAd = false;
        rewardClaimed = false;
        if (adNotReadyCoroutine != null)
        {
            StopCoroutine(adNotReadyCoroutine);
            adNotReadyCoroutine = null;
        }

        // If in active playing state, pause to prevent death during celebration
        if (GameManager.Instance != null && GameManager.Instance.currentState == GameManager.GameState.Playing)
        {
            wasGamePaused = true;
            Time.timeScale = 0f;
        }
        else
        {
            wasGamePaused = false;
        }

        if (modalPanel != null)
        {
            Image panelImg = modalPanel.GetComponent<Image>();
            if (panelImg != null)
            {
                GlowOrbitUIDesignTokens.StyleSurfaceCard(panelImg, GlowOrbitUIDesignTokens.NeonViolet);
            }
        }

        if (titleText != null)
        {
            titleText.text = "★ MILESTONE UNLOCKED! ★";
            titleText.color = GlowOrbitUIDesignTokens.CurrencyGold;
        }
        if (itemNameText != null)
        {
            itemNameText.text = item.displayName.ToUpper();
            itemNameText.color = GlowOrbitUIDesignTokens.TextHigh;
        }
        if (categoryBadgeText != null)
        {
            categoryBadgeText.text = $"[{item.category.ToString().ToUpper()}]";
            categoryBadgeText.color = GlowOrbitUIDesignTokens.NeonViolet;
        }
        if (progressStatusText != null)
        {
            progressStatusText.text = "100% COMPLETE";
            progressStatusText.color = GlowOrbitUIDesignTokens.SuccessEmerald;
        }
        if (descriptionText != null)
        {
            descriptionText.text = item.description;
            descriptionText.color = GlowOrbitUIDesignTokens.TextMuted;
        }

        // Preview color
        if (previewOrb != null)
        {
            switch (item.category)
            {
                case ShopCategory.Ball:
                    previewOrb.color = item.glowColor;
                    break;
                case ShopCategory.Trail:
                    previewOrb.color = item.trailColorStart;
                    break;
                case ShopCategory.UI:
                    previewOrb.color = item.primaryAccentColor;
                    break;
                case ShopCategory.Music:
                    previewOrb.color = new Color(0.85f, 0.4f, 1f); // Neon purple
                    break;
                default:
                    previewOrb.color = Color.cyan;
                    break;
            }
        }

        if (watchAdButton != null)
        {
            watchAdButton.gameObject.SetActive(true);
            watchAdButton.interactable = true;
            GlowOrbitUIDesignTokens.StyleCandyPillButton(watchAdButton, GlowOrbitUIDesignTokens.CurrencyGold);
            if (watchAdButton.GetComponent<UIGlowEffect>() == null)
            {
                UIGlowEffect glow = watchAdButton.gameObject.AddComponent<UIGlowEffect>();
                glow.pulseScale = true;
                glow.scaleMin = 0.98f;
                glow.scaleMax = 1.03f;
                glow.pulseSpeed = 2.8f;
            }
            if (watchAdButtonText != null)
            {
                watchAdButtonText.text = "▶ WATCH AD TO UNLOCK";
                watchAdButtonText.color = GlowOrbitUIDesignTokens.VoidBackground;
                watchAdButtonText.fontStyle = FontStyle.Bold;
            }
        }

        if (closeButton != null)
        {
            closeButton.gameObject.SetActive(true);
            closeButton.interactable = true;
            GlowOrbitUIDesignTokens.StyleCandyPillButton(closeButton, GlowOrbitUIDesignTokens.SurfaceRaised);
            if (closeButtonText != null)
            {
                closeButtonText.text = "✕ CLOSE";
                closeButtonText.color = GlowOrbitUIDesignTokens.TextMuted;
            }
        }

        if (modalPanel != null)
        {
            modalPanel.SetActive(true);
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
            }
        }

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayMilestoneReward();
        }
    }

    private void OnWatchAdClicked()
    {
        if (currentItem == null || isWatchingAd || rewardClaimed) return;

        if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();

        if (watchAdButton != null) watchAdButton.interactable = false;
        if (closeButton != null) closeButton.interactable = false;
        isWatchingAd = true;

        if (AdManager.Instance == null || !AdManager.Instance.IsRewardedReady())
        {
            if (AdManager.Instance != null)
            {
                AdManager.Instance.LoadRewarded();
            }
            if (adNotReadyCoroutine != null) StopCoroutine(adNotReadyCoroutine);
            adNotReadyCoroutine = StartCoroutine(ShowAdNotReadyRoutine());
            return;
        }

        if (watchAdButtonText != null) watchAdButtonText.text = "LOADING AD...";

        AdManager.Instance.ShowRewarded(
            onRewardGranted: () =>
            {
                if (this == null || gameObject == null) return;

                // Strict latch: only grant reward once per ad session
                if (rewardClaimed) return;
                rewardClaimed = true;

                if (DistanceRewardManager.Instance != null)
                {
                    DistanceRewardManager.Instance.ClaimActiveReward();
                }

                if (SoundEffects.Instance != null)
                {
                    SoundEffects.Instance.PlayMilestoneReward();
                }

                if (watchAdButtonText != null)
                {
                    watchAdButtonText.text = "✓ UNLOCKED!";
                }
            },
            onClosed: () =>
            {
                if (this == null || gameObject == null) return;

                if (rewardClaimed)
                {
                    if (isActiveAndEnabled)
                    {
                        StartCoroutine(CloseAfterRewardRoutine());
                    }
                    else
                    {
                        CloseModal();
                    }
                }
                else
                {
                    // User closed without watching full ad -> no reward granted, allow retry or skip
                    ResetAdButtonsState();
                }
            },
            onFailed: (error) =>
            {
                if (this == null || gameObject == null) return;

                Debug.LogWarning($"[DistanceRewardModal] Rewarded ad display failed: {error}");
                if (isActiveAndEnabled)
                {
                    if (adNotReadyCoroutine != null) StopCoroutine(adNotReadyCoroutine);
                    adNotReadyCoroutine = StartCoroutine(ShowAdNotReadyRoutine());
                }
                else
                {
                    ResetAdButtonsState();
                }
            }
        );
    }

    private IEnumerator ShowAdNotReadyRoutine()
    {
        if (watchAdButtonText != null) watchAdButtonText.text = "AD NOT READY";
        yield return new WaitForSecondsRealtime(1.5f);
        adNotReadyCoroutine = null;
        ResetAdButtonsState();
    }

    private IEnumerator CloseAfterRewardRoutine()
    {
        yield return new WaitForSecondsRealtime(0.3f);
        CloseModal();
    }

    private void ResetAdButtonsState()
    {
        isWatchingAd = false;
        if (watchAdButton != null)
        {
            watchAdButton.interactable = true;
            if (watchAdButtonText != null) watchAdButtonText.text = "▶ WATCH AD TO UNLOCK";
        }
        if (closeButton != null)
        {
            closeButton.interactable = true;
            if (closeButtonText != null) closeButtonText.text = "✕ CLOSE";
        }
    }

    private void OnCloseClicked()
    {
        if (isWatchingAd) return;

        if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();

        // Player skipped claiming this item
        if (DistanceRewardManager.Instance != null)
        {
            DistanceRewardManager.Instance.SkipActiveReward();
        }

        CloseModal();
    }

    public void CloseModal()
    {
        if (wasGamePaused)
        {
            Time.timeScale = 1f;
            wasGamePaused = false;
        }

        HideImmediate();

        // Refresh GameOver UI if currently active
        if (UIManager.Instance != null && GameManager.Instance != null && GameManager.Instance.currentState == GameManager.GameState.GameOver)
        {
            UIManager.Instance.RefreshGameOverRewardWidget();
        }
    }

    public void HideImmediate()
    {
        isWatchingAd = false;
        rewardClaimed = false;
        if (adNotReadyCoroutine != null)
        {
            StopCoroutine(adNotReadyCoroutine);
            adNotReadyCoroutine = null;
        }
        if (modalPanel != null)
        {
            modalPanel.SetActive(false);
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }
        }
    }
}
