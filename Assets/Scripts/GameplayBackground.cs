using UnityEngine;

public class GameplayBackground : MonoBehaviour
{
    private static GameplayBackground _instance;
    public static GameplayBackground Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = Object.FindAnyObjectByType<GameplayBackground>();
                if (_instance == null)
                {
                    Camera mainCam = Camera.main;
                    GameObject go = mainCam != null ? mainCam.gameObject : new GameObject("GameplayBackground");
                    _instance = go.AddComponent<GameplayBackground>();
                }
            }
            return _instance;
        }
    }

    [Header("Target References")]
    public Camera targetCamera;
    public MeshRenderer backgroundRenderer;
    public Material backgroundMaterial;

    private readonly Color defaultBackgroundColor = new Color(0.05f, 0.16f, 0.28f, 1f);
    private ShopItemDefinition currentAppliedTheme;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            if (Application.isPlaying) Destroy(this);
            else DestroyImmediate(this);
            return;
        }
        _instance = this;

        EnsureSetup();
    }

    private void Start()
    {
        EnsureSetup();
        RestoreEquippedTheme();
    }

    public void EnsureSetup()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
            if (targetCamera == null)
            {
                targetCamera = Object.FindAnyObjectByType<Camera>();
            }
        }

        // Ensure visible background quad renderer exists under camera
        if (targetCamera != null && backgroundRenderer == null)
        {
            Transform existing = targetCamera.transform.Find("VisibleBackgroundQuad");
            GameObject quadGo;
            if (existing != null)
            {
                quadGo = existing.gameObject;
            }
            else
            {
                quadGo = GameObject.CreatePrimitive(PrimitiveType.Quad);
                quadGo.name = "VisibleBackgroundQuad";
                quadGo.transform.SetParent(targetCamera.transform, false);
                quadGo.transform.localPosition = new Vector3(0f, 0f, 10f); // In front of camera, behind 2D world
                quadGo.transform.localRotation = Quaternion.identity;
                quadGo.transform.localScale = new Vector3(80f, 80f, 1f); // Generously covers screen at all aspect ratios

                // Remove collider so it never interacts with physics or raycasts
                Collider col = quadGo.GetComponent<Collider>();
                if (col != null)
                {
                    if (Application.isPlaying) Destroy(col);
                    else DestroyImmediate(col);
                }
            }

            backgroundRenderer = quadGo.GetComponent<MeshRenderer>();
            if (backgroundRenderer != null)
            {
                backgroundRenderer.sortingLayerName = "Default";
                backgroundRenderer.sortingOrder = -500; // Behind pegs, ball, and effects

                Shader s = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit") ??
                           Shader.Find("Sprites/Default") ??
                           Shader.Find("Unlit/Color");
                if (backgroundMaterial == null)
                {
                    backgroundMaterial = new Material(s);
                    backgroundMaterial.name = "RuntimeBackgroundMat";
                }
                backgroundRenderer.material = backgroundMaterial;
            }
        }
    }

    public void ApplyTheme(ShopItemDefinition theme)
    {
        EnsureSetup();

        Color col = defaultBackgroundColor;
        string themeName = "Default (Fallback)";

        if (theme != null)
        {
            currentAppliedTheme = theme;
            col = new Color(theme.panelBackgroundColor.r, theme.panelBackgroundColor.g, theme.panelBackgroundColor.b, 1f);
            themeName = theme.displayName;
        }

        SetVisualColor(col, themeName, isPreview: false);
    }

    public void PreviewTheme(ShopItemDefinition theme)
    {
        EnsureSetup();

        if (theme == null) return;
        Color col = new Color(theme.panelBackgroundColor.r, theme.panelBackgroundColor.g, theme.panelBackgroundColor.b, 1f);
        SetVisualColor(col, theme.displayName, isPreview: true);
    }

    public void RestoreEquippedTheme()
    {
        EnsureSetup();

        ShopItemDefinition equipped = null;
        if (ShopManager.Instance != null)
        {
            equipped = ShopManager.Instance.GetEquippedItem(ShopCategory.UI);
        }

        if (equipped != null)
        {
            ApplyTheme(equipped);
        }
        else if (currentAppliedTheme != null)
        {
            ApplyTheme(currentAppliedTheme);
        }
        else
        {
            SetVisualColor(defaultBackgroundColor, "Default Navy", isPreview: false);
        }
    }

    private void SetVisualColor(Color col, string themeName, bool isPreview)
    {
        // 1. Update Camera background clear color
        if (targetCamera != null)
        {
            targetCamera.backgroundColor = col;
        }

        // 2. Update visible background quad renderer
        if (backgroundRenderer != null)
        {
            if (backgroundMaterial == null && backgroundRenderer.material != null)
            {
                backgroundMaterial = backgroundRenderer.material;
            }

            if (backgroundMaterial != null)
            {
                backgroundMaterial.color = col;
            }
        }

        // 3. Development logging
        string prefix = isPreview ? "[UI THEME PREVIEW]" : "[UI THEME]";
        string targetName = backgroundRenderer != null ? backgroundRenderer.gameObject.name : "None";
        bool targetActive = backgroundRenderer != null && backgroundRenderer.gameObject.activeInHierarchy;
        bool rendererEnabled = backgroundRenderer != null && backgroundRenderer.enabled;
        string camName = targetCamera != null ? targetCamera.name : "None";
        string hex = "#" + ColorUtility.ToHtmlStringRGB(col);

        Debug.Log($"{prefix} Applying theme: {themeName} | Target: {targetName} (active={targetActive}, enabled={rendererEnabled}) | Camera: {camName} | Color: {hex} {col}");
    }
}
