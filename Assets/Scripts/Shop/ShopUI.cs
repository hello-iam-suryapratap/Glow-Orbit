using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GlowOrbit.UI;

public class ShopUI : MonoBehaviour
{
    [Header("Category Navigation")]
    public ShopCategory activeCategory = ShopCategory.Ball;
    public Button ballsTabButton;
    public Button trailsTabButton;
    public Button uiTabButton;
    public Button musicTabButton;

    [Header("Currency & Header")]
    public Text coinsBalanceText;
    public Button closeButton;
    public Button returnButton;

    [Header("Item List Scroll")]
    public RectTransform itemListContent;
    public GameObject itemButtonPrefab;

    [Header("Detail & Actions")]
    public Text itemNameText;
    public Text itemCategoryText;
    public Text itemDescriptionText;
    public Text itemStatusText;
    public Button buyButton;
    public Text buyButtonText;
    public Button equipButton;
    public Text equipButtonText;

    [Header("Preview Elements")]
    public GameObject previewRoot;
    public Image previewBallOrb;
    public Image previewTrailStart;
    public Image previewTrailEnd;
    public GameObject previewUISwatchRoot;
    public Image previewUIPrimary;
    public Image previewUISecondary;
    public Button previewMusicButton;
    public Text previewMusicButtonText;

    private ShopItemDefinition selectedItem;
    private List<GameObject> spawnedItemButtons = new List<GameObject>();
    private Coroutine statusFlashCoroutine;
    private bool listenersBound = false;

    private void Awake()
    {
        EnsureUIReferences();
        ClearItemList();
    }

    private void OnEnable()
    {
        EnsureUIReferences();
    }

    private void Start()
    {
        BindListeners();
    }

    public void OpenShop()
    {
        EnsureUIReferences();
        BindListeners();
        UpdateCoinBalance();
        SelectCategory(activeCategory);
        ResetScrollPosition();
    }

    public void CloseShop()
    {
        // Stop music preview and revert to equipped track
        if (ShopManager.Instance != null && SoundEffects.Instance != null)
        {
            ShopItemDefinition equippedMusic = ShopManager.Instance.GetEquippedItem(ShopCategory.Music);
            SoundEffects.Instance.PlayMusicTrack(equippedMusic != null ? equippedMusic.musicTrackId : "default");
        }

        // Revert any UI theme preview back to equipped theme
        if (GameplayBackground.Instance != null)
        {
            GameplayBackground.Instance.RestoreEquippedTheme();
        }

        if (previewRoot != null)
        {
            var previewBoxImg = previewRoot.GetComponent<Image>();
            if (previewBoxImg != null) previewBoxImg.color = new Color(0.08f, 0.10f, 0.18f, 0.95f);
        }
    }

    public void UpdateCoinBalance()
    {
        int coins = GameManager.Instance != null ? GameManager.Instance.totalCoins : PlayerPrefs.GetInt("GlowOrbit_TotalCoins", 0);
        if (coinsBalanceText != null)
        {
            coinsBalanceText.text = $"COINS: {coins}";
        }
    }

    public void SelectCategory(ShopCategory category)
    {
        // Revert UI theme preview if navigating away from UI tab
        if (activeCategory == ShopCategory.UI && category != ShopCategory.UI)
        {
            if (GameplayBackground.Instance != null)
            {
                GameplayBackground.Instance.RestoreEquippedTheme();
            }
        }

        activeCategory = category;
        UpdateTabHighlights();
        PopulateItemList();
        ResetScrollPosition();
    }

    public void ResetScrollPosition()
    {
        if (itemListContent != null && itemListContent.parent != null && itemListContent.parent.parent != null)
        {
            ScrollRect sr = itemListContent.parent.parent.GetComponent<ScrollRect>();
            if (sr != null)
            {
                sr.verticalNormalizedPosition = 1f;
            }
        }
    }

    private void UpdateTabHighlights()
    {
        Color activeCol = GlowOrbitUIDesignTokens.PrimaryCyan;
        Color inactiveCol = GlowOrbitUIDesignTokens.TextMuted;

        SetTabVisual(ballsTabButton, activeCategory == ShopCategory.Ball, activeCol, inactiveCol);
        SetTabVisual(trailsTabButton, activeCategory == ShopCategory.Trail, activeCol, inactiveCol);
        SetTabVisual(uiTabButton, activeCategory == ShopCategory.UI, activeCol, inactiveCol);
        SetTabVisual(musicTabButton, activeCategory == ShopCategory.Music, activeCol, inactiveCol);
    }

    private void SetTabVisual(Button btn, bool isActive, Color activeCol, Color inactiveCol)
    {
        if (btn == null) return;
        Text t = btn.GetComponentInChildren<Text>();
        if (t != null)
        {
            t.color = isActive ? activeCol : inactiveCol;
            t.fontStyle = isActive ? FontStyle.Bold : FontStyle.Normal;
        }
        Image bg = btn.GetComponent<Image>();
        if (bg != null)
        {
            if (!GlowOrbitUIDesignTokens.HasCustomSprite(bg))
            {
                bg.sprite = GlowOrbitUIDesignTokens.GetCandyPillSprite();
                bg.type = Image.Type.Sliced;
                bg.color = isActive ? new Color(0f, 0.96f, 1f, 0.28f) : GlowOrbitUIDesignTokens.SurfaceRaised;
                Outline outline = bg.GetComponent<Outline>();
                if (outline == null && isActive) outline = bg.gameObject.AddComponent<Outline>();
                if (outline != null)
                {
                    outline.enabled = isActive;
                    outline.effectColor = activeCol;
                    outline.effectDistance = new Vector2(1.5f, -1.5f);
                }
            }
            else
            {
                bg.color = isActive ? Color.white : new Color(0.7f, 0.7f, 0.7f, 1f);
            }
        }
    }

    public void ClearItemList()
    {
        if (itemListContent != null)
        {
            for (int i = itemListContent.childCount - 1; i >= 0; i--)
            {
                Transform child = itemListContent.GetChild(i);
                if (child != null)
                {
                    child.gameObject.SetActive(false);
                    if (Application.isPlaying)
                    {
                        Destroy(child.gameObject);
                    }
                    else
                    {
                        DestroyImmediate(child.gameObject);
                    }
                }
            }
        }
        spawnedItemButtons.Clear();
    }

    private void PopulateItemList(ShopItemDefinition itemToSelect = null)
    {
        ClearItemList();

        if (ShopManager.Instance == null || itemListContent == null)
        {
            return;
        }

        List<ShopItemDefinition> items = ShopManager.Instance.GetItems(activeCategory);
        ShopItemDefinition targetSelect = null;

        for (int i = 0; i < items.Count; i++)
        {
            ShopItemDefinition item = items[i];
            GameObject btnObj = CreateItemButton(item);
            spawnedItemButtons.Add(btnObj);

            if (itemToSelect != null && item.itemId == itemToSelect.itemId)
            {
                targetSelect = item;
            }
            else if (targetSelect == null && itemToSelect == null && ShopManager.Instance.IsEquipped(item.itemId))
            {
                targetSelect = item;
            }
        }

        if (targetSelect == null && items.Count > 0)
        {
            targetSelect = items[0];
        }

        if (targetSelect != null)
        {
            SelectItem(targetSelect);
        }
    }

    private GameObject CreateItemButton(ShopItemDefinition item)
    {
        GameObject btnObj = new GameObject("Item_" + item.itemId, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
        btnObj.transform.SetParent(itemListContent, false);
        btnObj.transform.localScale = Vector3.one;
        btnObj.transform.localPosition = Vector3.zero;

        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = new Vector2(0f, 60f);

        LayoutElement le = btnObj.GetComponent<LayoutElement>();
        le.minHeight = 60f;
        le.preferredHeight = 60f;
        le.flexibleHeight = 0f;

        Image img = btnObj.GetComponent<Image>();
        img.sprite = GlowOrbitUIDesignTokens.GetRoundedBoxSprite();
        img.type = Image.Type.Sliced;
        img.color = GlowOrbitUIDesignTokens.SurfaceRaised;
        Outline outline = btnObj.AddComponent<Outline>();
        outline.effectColor = GlowOrbitUIDesignTokens.SurfaceBorder;
        outline.effectDistance = new Vector2(1f, -1f);

        Button btn = btnObj.GetComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
            SelectItem(item);
        });

        // Item Name label
        GameObject nameObj = new GameObject("Name", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        nameObj.transform.SetParent(btnObj.transform, false);
        RectTransform nameRt = nameObj.GetComponent<RectTransform>();
        nameRt.anchorMin = new Vector2(0f, 0f);
        nameRt.anchorMax = new Vector2(0.65f, 1f);
        nameRt.offsetMin = new Vector2(16f, 0f);
        nameRt.offsetMax = new Vector2(0f, 0f);

        Text nameText = nameObj.GetComponent<Text>();
        nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        nameText.fontSize = 18;
        nameText.alignment = TextAnchor.MiddleLeft;
        nameText.color = GlowOrbitUIDesignTokens.TextHigh;
        nameText.text = item.displayName;

        // Status / Price label
        GameObject tagObj = new GameObject("StatusTag", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        tagObj.transform.SetParent(btnObj.transform, false);
        RectTransform tagRt = tagObj.GetComponent<RectTransform>();
        tagRt.anchorMin = new Vector2(0.65f, 0f);
        tagRt.anchorMax = new Vector2(1f, 1f);
        tagRt.offsetMin = new Vector2(0f, 0f);
        tagRt.offsetMax = new Vector2(-16f, 0f);

        Text tagText = tagObj.GetComponent<Text>();
        tagText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tagText.fontSize = 15;
        tagText.alignment = TextAnchor.MiddleRight;

        bool isEquipped = ShopManager.Instance != null && ShopManager.Instance.IsEquipped(item.itemId);
        bool isOwned = ShopManager.Instance != null && ShopManager.Instance.IsUnlocked(item.itemId);

        if (isEquipped)
        {
            tagText.text = "EQUIPPED";
            tagText.color = GlowOrbitUIDesignTokens.SuccessEmerald;
        }
        else if (isOwned)
        {
            tagText.text = "OWNED";
            tagText.color = GlowOrbitUIDesignTokens.PrimaryCyan;
        }
        else
        {
            tagText.text = $"{item.price} C";
            tagText.color = GlowOrbitUIDesignTokens.CurrencyGold;
        }

        return btnObj;
    }

    public void SelectItem(ShopItemDefinition item)
    {
        if (item == null) return;
        selectedItem = item;

        // Highlight selected button in list
        for (int i = 0; i < spawnedItemButtons.Count; i++)
        {
            GameObject b = spawnedItemButtons[i];
            if (b == null) continue;
            Image bg = b.GetComponent<Image>();
            Outline ol = b.GetComponent<Outline>();
            if (bg != null)
            {
                bool isThis = b.name == "Item_" + item.itemId;
                bg.color = isThis ? new Color(0.12f, 0.22f, 0.38f, 0.95f) : GlowOrbitUIDesignTokens.SurfaceRaised;
                if (ol != null)
                {
                    ol.effectColor = isThis ? GlowOrbitUIDesignTokens.PrimaryCyan : GlowOrbitUIDesignTokens.SurfaceBorder;
                    ol.effectDistance = isThis ? new Vector2(1.5f, -1.5f) : new Vector2(1f, -1f);
                }
            }
        }

        // Details
        if (itemNameText != null) itemNameText.text = item.displayName;
        if (itemCategoryText != null) itemCategoryText.text = item.category.ToString().ToUpper();
        if (itemDescriptionText != null) itemDescriptionText.text = item.description;

        bool isOwned = ShopManager.Instance != null && ShopManager.Instance.IsUnlocked(item.itemId);
        bool isEquipped = ShopManager.Instance != null && ShopManager.Instance.IsEquipped(item.itemId);

        if (itemStatusText != null)
        {
            if (isEquipped)
            {
                itemStatusText.text = "STATUS: EQUIPPED";
                itemStatusText.color = GlowOrbitUIDesignTokens.SuccessEmerald;
            }
            else if (isOwned)
            {
                itemStatusText.text = "STATUS: OWNED";
                itemStatusText.color = GlowOrbitUIDesignTokens.PrimaryCyan;
            }
            else
            {
                itemStatusText.text = $"LOCKED — {item.price} COINS";
                itemStatusText.color = GlowOrbitUIDesignTokens.TextMuted;
            }
        }

        // Action buttons
        if (buyButton != null)
        {
            buyButton.gameObject.SetActive(!isOwned);
            GlowOrbitUIDesignTokens.StyleCandyPillButton(buyButton, GlowOrbitUIDesignTokens.CurrencyGold);
            if (buyButtonText != null)
            {
                buyButtonText.text = $"BUY ({item.price} COINS)";
                buyButtonText.color = GlowOrbitUIDesignTokens.VoidBackground;
                buyButtonText.fontStyle = FontStyle.Bold;
            }
        }

        if (equipButton != null)
        {
            equipButton.gameObject.SetActive(isOwned);
            equipButton.interactable = !isEquipped;
            GlowOrbitUIDesignTokens.StyleCandyPillButton(equipButton, isEquipped ? GlowOrbitUIDesignTokens.SurfaceRaised : GlowOrbitUIDesignTokens.PrimaryCyan);
            if (equipButtonText != null)
            {
                equipButtonText.text = isEquipped ? "EQUIPPED" : "EQUIP";
                equipButtonText.color = isEquipped ? GlowOrbitUIDesignTokens.SuccessEmerald : GlowOrbitUIDesignTokens.VoidBackground;
                equipButtonText.fontStyle = FontStyle.Bold;
            }
        }

        // Live Preview
        UpdatePreview(item);
    }

    private void UpdatePreview(ShopItemDefinition item)
    {
        if (previewBallOrb != null) previewBallOrb.gameObject.SetActive(item.category == ShopCategory.Ball);
        if (previewTrailStart != null && previewTrailStart.transform.parent != null)
        {
            previewTrailStart.transform.parent.gameObject.SetActive(item.category == ShopCategory.Trail);
        }
        if (previewUISwatchRoot != null) previewUISwatchRoot.SetActive(item.category == ShopCategory.UI);
        if (previewMusicButton != null) previewMusicButton.gameObject.SetActive(item.category == ShopCategory.Music);

        if (item.category != ShopCategory.UI && previewRoot != null)
        {
            var previewBoxImg = previewRoot.GetComponent<Image>();
            if (previewBoxImg != null) previewBoxImg.color = new Color(0.08f, 0.10f, 0.18f, 0.95f);
        }

        switch (item.category)
        {
            case ShopCategory.Ball:
                if (previewBallOrb != null)
                {
                    previewBallOrb.color = item.ballColor;
                }
                break;

            case ShopCategory.Trail:
                if (previewTrailStart != null) previewTrailStart.color = item.trailColorStart;
                if (previewTrailEnd != null) previewTrailEnd.color = item.trailColorEnd;
                break;

            case ShopCategory.UI:
                if (previewUIPrimary != null) previewUIPrimary.color = item.primaryAccentColor;
                if (previewUISecondary != null) previewUISecondary.color = item.secondaryAccentColor;
                if (previewRoot != null)
                {
                    var previewBoxImg = previewRoot.GetComponent<Image>();
                    if (previewBoxImg != null) previewBoxImg.color = item.panelBackgroundColor;
                }
                if (GameplayBackground.Instance != null)
                {
                    GameplayBackground.Instance.PreviewTheme(item);
                }
                break;

            case ShopCategory.Music:
                if (previewMusicButtonText != null)
                {
                    previewMusicButtonText.text = $"PREVIEW \"{item.displayName.ToUpper()}\"";
                }
                break;
        }
    }

    public void OnBuyClicked()
    {
        if (selectedItem == null || ShopManager.Instance == null) return;

        ShopItemDefinition current = selectedItem;
        bool success = ShopManager.Instance.PurchaseItem(current.itemId);
        if (success)
        {
            if (SoundEffects.Instance != null) SoundEffects.Instance.PlayMilestoneReward();
            UpdateCoinBalance();
            PopulateItemList(current);
        }
        else
        {
            if (SoundEffects.Instance != null) SoundEffects.Instance.PlayMiss();
            if (statusFlashCoroutine != null) StopCoroutine(statusFlashCoroutine);
            statusFlashCoroutine = StartCoroutine(FlashStatusMessage("NOT ENOUGH COINS!", Color.red));
        }
    }

    public void OnEquipClicked()
    {
        if (selectedItem == null || ShopManager.Instance == null) return;

        ShopItemDefinition current = selectedItem;
        ShopManager.Instance.EquipItem(current.itemId);
        if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();

        PopulateItemList(current);
    }

    public void OnMusicPreviewClicked()
    {
        if (selectedItem == null || selectedItem.category != ShopCategory.Music) return;

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PreviewMusicTrack(selectedItem.musicTrackId);
        }
    }

    private System.Collections.IEnumerator FlashStatusMessage(string msg, Color col)
    {
        if (itemStatusText == null) yield break;
        string original = itemStatusText.text;
        Color origCol = itemStatusText.color;

        itemStatusText.text = msg;
        itemStatusText.color = col;
        yield return new WaitForSecondsRealtime(1.4f);

        if (selectedItem != null)
        {
            SelectItem(selectedItem);
        }
    }

    private void BindListeners()
    {
        if (listenersBound) return;
        listenersBound = true;

        if (ballsTabButton != null)
        {
            ballsTabButton.onClick.RemoveAllListeners();
            ballsTabButton.onClick.AddListener(() => { if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick(); SelectCategory(ShopCategory.Ball); });
        }
        if (trailsTabButton != null)
        {
            trailsTabButton.onClick.RemoveAllListeners();
            trailsTabButton.onClick.AddListener(() => { if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick(); SelectCategory(ShopCategory.Trail); });
        }
        if (uiTabButton != null)
        {
            uiTabButton.onClick.RemoveAllListeners();
            uiTabButton.onClick.AddListener(() => { if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick(); SelectCategory(ShopCategory.UI); });
        }
        if (musicTabButton != null)
        {
            musicTabButton.onClick.RemoveAllListeners();
            musicTabButton.onClick.AddListener(() => { if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick(); SelectCategory(ShopCategory.Music); });
        }

        if (buyButton != null)
        {
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(OnBuyClicked);
        }
        if (equipButton != null)
        {
            equipButton.onClick.RemoveAllListeners();
            equipButton.onClick.AddListener(OnEquipClicked);
        }
        if (previewMusicButton != null)
        {
            previewMusicButton.onClick.RemoveAllListeners();
            previewMusicButton.onClick.AddListener(OnMusicPreviewClicked);
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (UIManager.Instance != null) UIManager.Instance.ShowShopPlaceholder(false);
            });
        }

        if (returnButton != null)
        {
            returnButton.onClick.RemoveAllListeners();
            returnButton.onClick.AddListener(() =>
            {
                if (SoundEffects.Instance != null) SoundEffects.Instance.PlayUIClick();
                if (UIManager.Instance != null) UIManager.Instance.ShowShopPlaceholder(false);
            });
        }
    }

    public void EnsureUIReferences()
    {
        // Auto-find components from children if not manually linked
        if (coinsBalanceText == null)
        {
            Transform t = transform.Find("ShopCard/SubHeader");
            if (t != null) coinsBalanceText = t.GetComponent<Text>();
        }

        if (closeButton == null)
        {
            Transform t = transform.Find("ShopCard/CloseButton");
            if (t != null) closeButton = t.GetComponent<Button>();
        }

        if (returnButton == null)
        {
            Transform t = transform.Find("ShopCard/ReturnButton");
            if (t != null) returnButton = t.GetComponent<Button>();
        }

        // Ensure Viewport has RectMask2D for clean clipping
        if (itemListContent != null && itemListContent.parent != null)
        {
            RectMask2D mask = itemListContent.parent.GetComponent<RectMask2D>();
            if (mask == null)
            {
                itemListContent.parent.gameObject.AddComponent<RectMask2D>();
            }
        }
    }
}
