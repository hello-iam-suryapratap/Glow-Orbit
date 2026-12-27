using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SkinCompleteModal : MonoBehaviour
{
    [Header("Modal UI Elements")]
    public GameObject modalPanel;
    public Text titleText;
    public Text skinNameText;
    public Text fragmentCountText;
    public Text descriptionText;
    public Image skinPreviewOrb;
    public Button watchAdButton;
    public Text watchAdButtonText;
    public Button equipButton;
    public Text equipButtonText;
    public Button closeButton;

    private SkinData currentSkin;
    private CanvasGroup canvasGroup;
    private bool wasGamePaused = false;

    private void Awake()
    {
        if (modalPanel != null)
        {
            canvasGroup = modalPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = modalPanel.AddComponent<CanvasGroup>();
        }

        if (watchAdButton != null)
        {
            watchAdButton.onClick.AddListener(OnWatchAdClicked);
        }

        if (equipButton != null)
        {
            equipButton.onClick.AddListener(OnEquipClicked);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseModal);
        }
    }

    private void Start()
    {
        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.OnSkinCompleted += HandleSkinCompleted;
        }

        HideImmediate();
    }

    private void OnDestroy()
    {
        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.OnSkinCompleted -= HandleSkinCompleted;
        }
    }

    public void HandleSkinCompleted(SkinData skin)
    {
        currentSkin = skin;
        ShowModal();
    }

    public void ShowModal()
    {
        if (modalPanel == null || currentSkin == null) return;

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

        if (skinNameText != null) skinNameText.text = currentSkin.skinName.ToUpper();
        if (fragmentCountText != null) fragmentCountText.text = $"{currentSkin.currentFragments} / {currentSkin.requiredFragments} FRAGMENTS";
        if (descriptionText != null) descriptionText.text = currentSkin.description;
        if (skinPreviewOrb != null) skinPreviewOrb.color = currentSkin.glowColor;

        bool unlocked = currentSkin.isUnlocked;
        if (watchAdButton != null)
        {
            watchAdButton.gameObject.SetActive(!unlocked);
            watchAdButton.interactable = true;
            if (watchAdButtonText != null) watchAdButtonText.text = "▶ WATCH AD TO UNLOCK";
        }

        if (equipButton != null)
        {
            equipButton.gameObject.SetActive(unlocked);
            if (equipButtonText != null) equipButtonText.text = currentSkin.isEquipped ? "EQUIPPED" : "EQUIP SKIN";
        }

        modalPanel.SetActive(true);
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayMilestoneReward();
        }
    }

    private void OnWatchAdClicked()
    {
        if (currentSkin == null) return;

        if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();

        // Simulate rewarded ad flow
        StartCoroutine(SimulateRewardedAdRoutine());
    }

    private IEnumerator SimulateRewardedAdRoutine()
    {
        if (watchAdButton != null) watchAdButton.interactable = false;
        if (watchAdButtonText != null) watchAdButtonText.text = "SIMULATING AD (0.8s)...";

        yield return new WaitForSecondsRealtime(0.8f);

        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.WatchAdToUnlockSkin(currentSkin.skinId);
        }

        if (watchAdButton != null) watchAdButton.gameObject.SetActive(false);

        if (equipButton != null)
        {
            equipButton.gameObject.SetActive(true);
            if (equipButtonText != null) equipButtonText.text = "✓ UNLOCKED & EQUIPPED!";
        }

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayMilestoneReward();
        }
    }

    private void OnEquipClicked()
    {
        if (currentSkin == null) return;

        if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();

        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.EquipSkin(currentSkin.skinId);
        }

        if (equipButtonText != null) equipButtonText.text = "EQUIPPED";
        CloseModal();
    }

    public void CloseModal()
    {
        if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();

        if (wasGamePaused)
        {
            Time.timeScale = 1f;
            wasGamePaused = false;
        }

        HideImmediate();
    }

    public void HideImmediate()
    {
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
