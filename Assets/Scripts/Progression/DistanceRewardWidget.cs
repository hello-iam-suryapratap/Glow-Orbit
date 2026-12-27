using UnityEngine;
using UnityEngine.UI;

public class DistanceRewardWidget : MonoBehaviour
{
    [Header("UI Elements")]
    public Text headerText;
    public Text itemNameText;
    public Image mysteryIcon;
    public Slider progressBar;
    public Text progressPercentText;
    public Text progressDistanceText;
    public Image progressFill;

    public void Refresh(float currentDistance, float maxDistance, ShopItemDefinition activeItem)
    {
        if (activeItem == null)
        {
            if (headerText != null) headerText.text = "ALL COSMETICS UNLOCKED";
            if (itemNameText != null) itemNameText.text = "COLLECTION COMPLETE!";
            if (progressBar != null) progressBar.gameObject.SetActive(false);
            if (progressPercentText != null) progressPercentText.text = "100%";
            if (progressDistanceText != null) progressDistanceText.text = "ALL CLAIMED";
            if (mysteryIcon != null) mysteryIcon.color = new Color(1f, 0.85f, 0f, 0.8f);
            return;
        }

        if (headerText != null) headerText.text = "NEW OUTFIT";
        if (itemNameText != null) itemNameText.text = $"MYSTERY {activeItem.category.ToString().ToUpper()}";

        float pct = Mathf.Clamp01(currentDistance / maxDistance);
        if (progressBar != null)
        {
            progressBar.gameObject.SetActive(true);
            progressBar.value = pct;
        }

        int percentInt = Mathf.RoundToInt(pct * 100f);
        if (progressPercentText != null)
        {
            progressPercentText.text = $"{percentInt}%";
        }

        if (progressDistanceText != null)
        {
            progressDistanceText.text = $"{Mathf.FloorToInt(currentDistance)} / {Mathf.FloorToInt(maxDistance)}m";
        }

        if (mysteryIcon != null)
        {
            // Subtle category hint color
            switch (activeItem.category)
            {
                case ShopCategory.Ball: mysteryIcon.color = new Color(0f, 0.94f, 1f, 0.9f); break; // Cyan
                case ShopCategory.Trail: mysteryIcon.color = new Color(0.2f, 1f, 0.6f, 0.9f); break; // Mint
                case ShopCategory.UI: mysteryIcon.color = new Color(1f, 0.8f, 0.2f, 0.9f); break; // Gold
                case ShopCategory.Music: mysteryIcon.color = new Color(0.85f, 0.4f, 1f, 0.9f); break; // Violet
                default: mysteryIcon.color = Color.white; break;
            }
        }
    }
}
