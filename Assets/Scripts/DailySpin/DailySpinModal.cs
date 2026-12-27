using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using GlowOrbit.UI;

public class DailySpinModal : MonoBehaviour
{
    private static DailySpinModal _instance;
    public static DailySpinModal Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = UnityEngine.Object.FindAnyObjectByType<DailySpinModal>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    public enum SpinState
    {
        Ready,
        Spinning,
        Claimable,
        Cooldown
    }

    [Header("Main Panels")]
    public GameObject modalPanel;
    public CanvasGroup canvasGroup;
    public Button closeButton;

    public bool IsOpen => modalPanel != null && modalPanel.activeSelf;

    [Header("Wheel Elements")]
    public RectTransform wheelTransform;
    public Image pointerImage;
    public Text[] sliceTexts; // 6 texts for slices

    [Header("Spin Controls")]
    public Button spinButton;
    public Text spinButtonText;
    public Text cooldownText;
    public Text coinsBalanceText;

    [Header("Win Dialog Overlay")]
    public GameObject winDialogPanel;
    public Text winRewardText;
    public Button winClaimButton;

    [Header("Status State")]
    public SpinState currentState = SpinState.Ready;

    private Coroutine spinCoroutine;
    private int pendingRewardIndex = -1;
    private float lastTickAngle = 0f;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        if (canvasGroup == null && modalPanel != null)
        {
            canvasGroup = modalPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = modalPanel.AddComponent<CanvasGroup>();
        }

        if (spinButton != null)
        {
            spinButton.onClick.AddListener(OnSpinClicked);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseModal);
        }

        if (winClaimButton != null)
        {
            winClaimButton.onClick.AddListener(OnClaimClicked);
        }

        if (winDialogPanel != null)
        {
            winDialogPanel.SetActive(false);
        }
    }

    private void Start()
    {
        ApplyCyberStyling();

        if (DailySpinManager.Instance != null)
        {
            DailySpinManager.Instance.InitializeRewards();
            UpdateSliceLabels();
        }

        HideImmediate();
    }

    private void Update()
    {
        if (modalPanel == null || !modalPanel.activeSelf) return;

        if (currentState == SpinState.Cooldown)
        {
            UpdateCooldownTimer();
        }
    }

    public void UpdateSliceLabels()
    {
        if (DailySpinManager.Instance == null || sliceTexts == null) return;
        var rewards = DailySpinManager.Instance.rewards;
        for (int i = 0; i < sliceTexts.Length && i < rewards.Count; i++)
        {
            if (sliceTexts[i] != null)
            {
                sliceTexts[i].text = rewards[i].label;
            }
        }
    }

    public void ShowModal()
    {
        if (modalPanel == null) return;

        modalPanel.SetActive(true);
        if (canvasGroup == null) canvasGroup = modalPanel.GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        if (winDialogPanel != null)
        {
            winDialogPanel.SetActive(false);
        }

        UpdateCoinsDisplay();
        RefreshState();
    }

    public void CloseModal()
    {
        if (currentState == SpinState.Spinning)
        {
            // Do not allow closing while wheel is spinning
            return;
        }

        if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();

        if (modalPanel != null)
        {
            if (canvasGroup != null)
            {
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }
            modalPanel.SetActive(false);
        }

        // Refresh Main Menu coin display
        if (UIManager.Instance != null && GameManager.Instance != null)
        {
            UIManager.Instance.UpdateScoreAndCoins(GameManager.Instance.currentScore, GameManager.Instance.totalCoins);
        }
    }

    public void HideImmediate()
    {
        if (modalPanel != null)
        {
            if (canvasGroup != null)
            {
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }
            modalPanel.SetActive(false);
        }
    }

    public void RefreshState()
    {
        bool available = DailySpinManager.Instance != null && DailySpinManager.Instance.IsSpinAvailableToday();

        if (available)
        {
            currentState = SpinState.Ready;
            if (spinButton != null)
            {
                spinButton.interactable = true;
                GlowOrbitUIDesignTokens.StyleCandyPillButton(spinButton, GlowOrbitUIDesignTokens.CurrencyGold);
            }
            if (spinButtonText != null)
            {
                spinButtonText.text = "FREE SPIN";
                spinButtonText.color = GlowOrbitUIDesignTokens.VoidBackground;
                spinButtonText.fontStyle = FontStyle.Bold;
            }
            if (cooldownText != null)
            {
                cooldownText.gameObject.SetActive(false);
            }
        }
        else
        {
            currentState = SpinState.Cooldown;
            if (spinButton != null)
            {
                spinButton.interactable = false;
                GlowOrbitUIDesignTokens.StyleCandyPillButton(spinButton, GlowOrbitUIDesignTokens.SurfaceRaised);
            }
            if (spinButtonText != null)
            {
                spinButtonText.text = "CLAIMED";
                spinButtonText.color = GlowOrbitUIDesignTokens.TextMuted;
            }
            if (cooldownText != null)
            {
                cooldownText.gameObject.SetActive(true);
            }
            UpdateCooldownTimer();
        }
    }

    private void UpdateCooldownTimer()
    {
        if (DailySpinManager.Instance == null) return;

        if (DailySpinManager.Instance.IsSpinAvailableToday())
        {
            RefreshState();
            return;
        }

        TimeSpan remaining = DailySpinManager.Instance.GetTimeUntilNextSpin();
        if (cooldownText != null)
        {
            cooldownText.text = string.Format("NEXT SPIN IN {0:D2}:{1:D2}:{2:D2}", remaining.Hours, remaining.Minutes, remaining.Seconds);
        }
    }

    public void UpdateCoinsDisplay()
    {
        int coins = GameManager.Instance != null ? GameManager.Instance.totalCoins : PlayerPrefs.GetInt("GlowOrbit_TotalCoins", 0);
        if (coinsBalanceText != null)
        {
            coinsBalanceText.text = $"COINS: {coins:N0}";
        }
    }

    public void OnSpinClicked()
    {
        if (currentState != SpinState.Ready) return;
        if (DailySpinManager.Instance == null) return;
        if (!DailySpinManager.Instance.IsSpinAvailableToday()) return;

        if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();

        pendingRewardIndex = DailySpinManager.Instance.PickRandomRewardIndex();
        if (spinCoroutine != null) StopCoroutine(spinCoroutine);
        spinCoroutine = StartCoroutine(SpinRoutine(pendingRewardIndex));
    }

    private IEnumerator SpinRoutine(int targetIndex)
    {
        currentState = SpinState.Spinning;
        if (spinButton != null) spinButton.interactable = false;
        if (closeButton != null) closeButton.interactable = false;

        // Pointer is at 12 o'clock (0 degrees).
        // Slices are 60 degrees each (indices 0..5).
        // Slices arranged counter-clockwise: slice k is at k * 60 deg.
        // Rotating clockwise by - (k * 60) brings slice k under the top pointer.
        // Slight random jitter within slice (+-12 deg) for organic wheel stopping
        float randomOffset = UnityEngine.Random.Range(-12f, 12f);
        float sliceAngle = targetIndex * 60f;
        int fullRotations = 5; // 5 full turns (1800 deg)
        float totalSpinAngle = (fullRotations * 360f) + sliceAngle + randomOffset;

        float startZ = wheelTransform != null ? wheelTransform.eulerAngles.z : 0f;
        float targetZ = startZ - totalSpinAngle;

        float duration = 3.2f;
        float elapsed = 0f;
        lastTickAngle = startZ;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Quintic Ease-Out: 1 - (1 - t)^5
            float ease = 1f - Mathf.Pow(1f - t, 5f);
            float currentZ = Mathf.Lerp(startZ, targetZ, ease);

            if (wheelTransform != null)
            {
                wheelTransform.eulerAngles = new Vector3(0f, 0f, currentZ);
            }

            // Audio ticking every 60 degrees
            float deltaAngle = Mathf.Abs(currentZ - lastTickAngle);
            if (deltaAngle >= 60f)
            {
                lastTickAngle = currentZ;
                float pitch = Mathf.Lerp(1.25f, 0.85f, t);
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayWheelTick(pitch);
            }

            yield return null;
        }

        // Snap to exact target
        if (wheelTransform != null)
        {
            wheelTransform.eulerAngles = new Vector3(0f, 0f, targetZ);
        }

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayWheelWin();
        }

        yield return new WaitForSecondsRealtime(0.4f);

        ShowWinDialog(targetIndex);
    }

    private void ShowWinDialog(int rewardIndex)
    {
        currentState = SpinState.Claimable;
        if (DailySpinManager.Instance != null && rewardIndex >= 0 && rewardIndex < DailySpinManager.Instance.rewards.Count)
        {
            var reward = DailySpinManager.Instance.rewards[rewardIndex];
            if (winRewardText != null)
            {
                winRewardText.text = $"{reward.label} COINS!";
            }
        }

        if (winDialogPanel != null)
        {
            winDialogPanel.SetActive(true);
        }
    }

    public void OnClaimClicked()
    {
        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayCoinCollect();
        }

        if (winDialogPanel != null)
        {
            winDialogPanel.SetActive(false);
        }

        if (DailySpinManager.Instance != null && pendingRewardIndex >= 0)
        {
            DailySpinManager.Instance.ClaimReward(pendingRewardIndex);
        }

        pendingRewardIndex = -1;
        if (closeButton != null) closeButton.interactable = true;

        UpdateCoinsDisplay();
        RefreshState();
    }

    private void ApplyCyberStyling()
    {
        if (modalPanel != null)
        {
            Image panelImg = modalPanel.GetComponent<Image>();
            if (panelImg != null)
            {
                GlowOrbitUIDesignTokens.StyleSurfaceCard(panelImg, GlowOrbitUIDesignTokens.NeonViolet);
            }
        }

        if (pointerImage != null)
        {
            pointerImage.color = GlowOrbitUIDesignTokens.PrimaryCyan;
            Outline outline = pointerImage.GetComponent<Outline>();
            if (outline == null) outline = pointerImage.gameObject.AddComponent<Outline>();
            outline.effectColor = GlowOrbitUIDesignTokens.CyanGlow;
            outline.effectDistance = new Vector2(2f, -2f);
        }

        if (winDialogPanel != null)
        {
            Image winImg = winDialogPanel.GetComponent<Image>();
            if (winImg != null)
            {
                GlowOrbitUIDesignTokens.StyleSurfaceCard(winImg, GlowOrbitUIDesignTokens.CurrencyGold);
            }
        }

        if (winClaimButton != null)
        {
            GlowOrbitUIDesignTokens.StyleCandyPillButton(winClaimButton, GlowOrbitUIDesignTokens.CurrencyGold);
            Text claimTxt = winClaimButton.GetComponentInChildren<Text>();
            if (claimTxt != null)
            {
                claimTxt.color = GlowOrbitUIDesignTokens.VoidBackground;
                claimTxt.fontStyle = FontStyle.Bold;
            }
        }

        if (closeButton != null)
        {
            GlowOrbitUIDesignTokens.StyleCandyPillButton(closeButton, GlowOrbitUIDesignTokens.SurfaceRaised);
        }
    }
}
