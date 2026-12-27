using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShopManager : MonoBehaviour
{
    private static ShopManager _instance;
    public static ShopManager Instance
    {
        get
        {
            if (_instance == null) _instance = UnityEngine.Object.FindAnyObjectByType<ShopManager>();
            return _instance;
        }
    }

    [Header("Catalog")]
    public ShopDatabase database;

    public event Action<ShopItemDefinition> OnItemPurchased;
    public event Action<ShopItemDefinition> OnItemEquipped;
    public event Action OnShopStateChanged;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        InitializeDatabase();
    }

    private void Start()
    {
        ApplyAllEquippedCosmetics();
    }

    private void Update()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // Dev Hotkey 'C': Add +100 coins for testing shop
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddCoins(100);
                OnShopStateChanged?.Invoke();
                Debug.Log($"[ShopManager] Debug hotkey 'C': Added +100 coins! Total = {GameManager.Instance.totalCoins}");
            }
        }
#endif
    }

    public void InitializeDatabase()
    {
        if (database == null)
        {
            database = ScriptableObject.CreateInstance<ShopDatabase>();
            database.InitializeDefaultCatalog();
        }
        else if (database.items == null || database.items.Count == 0)
        {
            database.InitializeDefaultCatalog();
        }

        // Validate equipped items against saved data
        ValidateEquippedItem(ShopCategory.Ball, "ball_default");
        ValidateEquippedItem(ShopCategory.Trail, "trail_default");
        ValidateEquippedItem(ShopCategory.UI, "ui_default");
        ValidateEquippedItem(ShopCategory.Music, "music_default");
    }

    private void ValidateEquippedItem(ShopCategory category, string defaultId)
    {
        string equippedId = ShopSaveSystem.GetEquippedItemId(category, defaultId);
        ShopItemDefinition item = database.GetById(equippedId);

        // If item is missing, not unlocked, or wrong category, reset to default
        if (item == null || item.category != category || !IsUnlocked(item.itemId))
        {
            ShopSaveSystem.SetEquippedItemId(category, defaultId);
        }
        else if (!ShopSaveSystem.HasEquippedKey(category))
        {
            ShopSaveSystem.SetEquippedItemId(category, defaultId);
        }
    }

    public bool IsUnlocked(string itemId)
    {
        if (string.IsNullOrEmpty(itemId)) return false;
        ShopItemDefinition item = database.GetById(itemId);
        if (item == null) return false;
        return ShopSaveSystem.IsItemUnlocked(itemId, item.isDefaultUnlocked);
    }

    public bool IsEquipped(string itemId)
    {
        if (string.IsNullOrEmpty(itemId)) return false;
        ShopItemDefinition item = database.GetById(itemId);
        if (item == null) return false;
        ShopItemDefinition defaultItem = database.GetDefaultItem(item.category);
        string defaultId = defaultItem != null ? defaultItem.itemId : "";
        string equippedId = ShopSaveSystem.GetEquippedItemId(item.category, defaultId);
        return equippedId == itemId;
    }

    public ShopItemDefinition GetEquippedItem(ShopCategory category)
    {
        ShopItemDefinition defaultItem = database.GetDefaultItem(category);
        string defaultId = defaultItem != null ? defaultItem.itemId : "";
        string equippedId = ShopSaveSystem.GetEquippedItemId(category, defaultId);
        ShopItemDefinition item = database.GetById(equippedId);
        return item ?? defaultItem;
    }

    public List<ShopItemDefinition> GetItems(ShopCategory category)
    {
        return database != null ? database.GetByCategory(category) : new List<ShopItemDefinition>();
    }

    public bool PurchaseItem(string itemId)
    {
        if (string.IsNullOrEmpty(itemId)) return false;

        ShopItemDefinition item = database.GetById(itemId);
        if (item == null) return false;

        // If already unlocked
        if (IsUnlocked(itemId)) return true;

        int playerCoins = GameManager.Instance != null ? GameManager.Instance.totalCoins : 0;
        if (playerCoins < item.price)
        {
            Debug.Log($"[ShopManager] Cannot purchase {item.displayName}: Not enough coins (needs {item.price}, has {playerCoins}).");
            return false;
        }

        // Deduct coins safely
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SpendCoins(item.price);
        }

        // Unlock item and persist
        ShopSaveSystem.SetItemUnlocked(itemId, true);
        Debug.Log($"[ShopManager] Purchased {item.displayName} for {item.price} coins!");

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayUIClick();
        }

        OnItemPurchased?.Invoke(item);
        OnShopStateChanged?.Invoke();
        return true;
    }

    public bool EquipItem(string itemId)
    {
        if (string.IsNullOrEmpty(itemId)) return false;

        ShopItemDefinition item = database.GetById(itemId);
        if (item == null) return false;

        if (!IsUnlocked(itemId))
        {
            Debug.LogWarning($"[ShopManager] Cannot equip locked item: {item.displayName}");
            return false;
        }

        ShopSaveSystem.SetEquippedItemId(item.category, itemId);
        Debug.Log($"[ShopManager] Equipped {item.category}: {item.displayName}");

        ApplyCosmetic(item);

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayUIClick();
        }

        OnItemEquipped?.Invoke(item);
        OnShopStateChanged?.Invoke();
        return true;
    }

    public void ApplyCosmetic(ShopItemDefinition item)
    {
        if (item == null) return;

        switch (item.category)
        {
            case ShopCategory.Ball:
                if (GameManager.Instance != null && GameManager.Instance.ball != null)
                {
                    GameManager.Instance.ball.ApplyBallCosmetic(item);
                }
                break;

            case ShopCategory.Trail:
                if (GameManager.Instance != null && GameManager.Instance.ball != null)
                {
                    GameManager.Instance.ball.ApplyTrailCosmetic(item);
                }
                break;

            case ShopCategory.UI:
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ApplyUITheme(item);
                }
                if (GameplayBackground.Instance != null)
                {
                    GameplayBackground.Instance.ApplyTheme(item);
                }
                break;

            case ShopCategory.Music:
                if (SoundEffects.Instance != null)
                {
                    SoundEffects.Instance.PlayMusicTrack(item.musicTrackId);
                }
                break;
        }
    }

    public void ApplyAllEquippedCosmetics()
    {
        ApplyCosmetic(GetEquippedItem(ShopCategory.Ball));
        ApplyCosmetic(GetEquippedItem(ShopCategory.Trail));
        ApplyCosmetic(GetEquippedItem(ShopCategory.UI));
        ApplyCosmetic(GetEquippedItem(ShopCategory.Music));
    }
}
