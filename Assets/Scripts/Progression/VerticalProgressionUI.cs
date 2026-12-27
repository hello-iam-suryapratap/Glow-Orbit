using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VerticalProgressionUI : MonoBehaviour
{
    [Header("Track References")]
    public Image trackBackground;
    public Image fillBar;
    public RectTransform runnerHead;
    public Text distanceText;

    [Header("Moving Window Configuration")]
    [Tooltip("Visible distance window represented across the vertical track height (meters).")]
    public float visibleWindow = 400f;

    [Tooltip("Target normalized height (0-1) where the runner sits once scrolling begins (default 0.65 = 65%).")]
    [Range(0.4f, 0.85f)]
    public float playerAnchorRatio = 0.65f;

    [Tooltip("Distance interval between milestone nodes along the track (meters).")]
    public float milestoneInterval = 100f;

    [Tooltip("Interpolation speed for smoothing window shifts.")]
    public float windowSmoothSpeed = 10.0f;

    [Header("Milestone Node Pool")]
    public MilestoneNode[] milestoneNodes;

    [Header("Feedback Toast")]
    public Text fragmentToastText;
    private Coroutine toastCoroutine;
    private CanvasGroup toastCanvasGroup;

    // Runtime window state
    private float currentTrackDistance = 0f;
    private float targetWindowBottom = 0f;
    private float displayedWindowBottom = 0f;
    private bool isWindowInitialized = false;

    // Color definitions
    private static readonly Color ColorPassedDot = new Color(0f, 0.94f, 1f, 1f);          // Glowing Cyan
    private static readonly Color ColorPassedLabel = new Color(1f, 0.92f, 0.2f, 1f);       // Bright Gold
    private static readonly Color ColorUpcomingDot = new Color(0.35f, 0.65f, 0.95f, 0.9f); // Soft Cyan/Blue
    private static readonly Color ColorUpcomingLabel = new Color(0.75f, 0.85f, 0.95f, 0.9f);
    private static readonly Color ColorFutureDot = new Color(0.25f, 0.32f, 0.42f, 0.65f);     // Dimmed slate
    private static readonly Color ColorFutureLabel = new Color(0.45f, 0.52f, 0.62f, 0.65f);

    [Serializable]
    public class MilestoneNode
    {
        [HideInInspector] public int milestoneDistance = 100;
        public RectTransform nodeTransform;
        public Image dotImage;
        public Text labelText;
        public Image glowPulse;
        [HideInInspector] public bool isClaimed = false;

        public void ApplyVisuals(bool isPassed, bool isUpcoming, bool hasGlow)
        {
            isClaimed = isPassed;
            if (dotImage != null)
            {
                if (isPassed) dotImage.color = ColorPassedDot;
                else if (isUpcoming) dotImage.color = ColorUpcomingDot;
                else dotImage.color = ColorFutureDot;
            }

            if (labelText != null)
            {
                if (isPassed) labelText.color = ColorPassedLabel;
                else if (isUpcoming) labelText.color = ColorUpcomingLabel;
                else labelText.color = ColorFutureLabel;
            }

            if (glowPulse != null)
            {
                glowPulse.gameObject.SetActive(hasGlow);
            }
        }
    }

    private void Awake()
    {
        if (fragmentToastText != null)
        {
            toastCanvasGroup = fragmentToastText.GetComponent<CanvasGroup>();
            if (toastCanvasGroup == null) toastCanvasGroup = fragmentToastText.gameObject.AddComponent<CanvasGroup>();
            toastCanvasGroup.alpha = 0f;
        }

        EnsurePoolCapacity(7);
    }

    private void OnEnable()
    {
        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.OnDistanceChanged -= UpdateDistance;
            ProgressionManager.Instance.OnDistanceChanged += UpdateDistance;
            ProgressionManager.Instance.OnMilestoneReached -= HandleMilestoneReached;
            ProgressionManager.Instance.OnMilestoneReached += HandleMilestoneReached;
        }

        ResetWindow();
    }

    private void OnDisable()
    {
        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.OnDistanceChanged -= UpdateDistance;
            ProgressionManager.Instance.OnMilestoneReached -= HandleMilestoneReached;
        }
    }

    public void ResetWindow()
    {
        currentTrackDistance = 0f;
        targetWindowBottom = 0f;
        displayedWindowBottom = 0f;
        isWindowInitialized = true;

        if (distanceText != null)
        {
            distanceText.text = "0m";
        }

        if (toastCoroutine != null)
        {
            StopCoroutine(toastCoroutine);
            toastCoroutine = null;
        }

        if (toastCanvasGroup != null)
        {
            toastCanvasGroup.alpha = 0f;
        }

        UpdateDistance(0f);
        RenderWindow();
    }

    public void EnsurePoolCapacity(int targetCount)
    {
        if (milestoneNodes == null || milestoneNodes.Length == 0) return;

        if (milestoneNodes.Length >= targetCount) return;

        var list = new List<MilestoneNode>(milestoneNodes);
        var template = milestoneNodes[0];

        if (template != null && template.nodeTransform != null)
        {
            Transform parent = template.nodeTransform.parent;
            while (list.Count < targetCount)
            {
                GameObject cloneGO = Instantiate(template.nodeTransform.gameObject, parent, false);
                cloneGO.name = $"Node_Pool_{list.Count}";
                var cloneNode = new MilestoneNode
                {
                    nodeTransform = cloneGO.GetComponent<RectTransform>(),
                    dotImage = cloneGO.transform.Find("Dot")?.GetComponent<Image>(),
                    labelText = cloneGO.transform.Find("Label")?.GetComponent<Text>(),
                    glowPulse = cloneGO.transform.Find("Glow")?.GetComponent<Image>()
                };
                if (cloneNode.labelText != null)
                {
                    cloneNode.labelText.horizontalOverflow = HorizontalWrapMode.Overflow;
                }
                list.Add(cloneNode);
            }
            milestoneNodes = list.ToArray();
        }
    }

    public void SnapWindow()
    {
        displayedWindowBottom = targetWindowBottom;
        RenderWindow();
    }

    public void UpdateDistance(float distance)
    {
        currentTrackDistance = distance;

        if (distanceText != null)
        {
            distanceText.text = $"{Mathf.FloorToInt(distance)}m";
        }

        // Early in run: windowBottom stays at 0 until distance crosses visibleWindow * playerAnchorRatio
        float scrollThreshold = visibleWindow * playerAnchorRatio;
        if (distance <= scrollThreshold)
        {
            targetWindowBottom = 0f;
        }
        else
        {
            targetWindowBottom = distance - scrollThreshold;
        }

        // If run reset or new game
        if (distance <= 0.01f)
        {
            targetWindowBottom = 0f;
            displayedWindowBottom = 0f;
        }
        // If huge jump (e.g. dev jump > 1 window), snap immediately
        else if (Mathf.Abs(targetWindowBottom - displayedWindowBottom) > visibleWindow * 0.9f)
        {
            displayedWindowBottom = targetWindowBottom;
        }

        RenderWindow();
    }

    private void Update()
    {
        // Smoothly interpolate displayedWindowBottom towards targetWindowBottom
        float dt = Time.unscaledDeltaTime;
        if (!isWindowInitialized)
        {
            displayedWindowBottom = targetWindowBottom;
            isWindowInitialized = true;
        }
        else
        {
            displayedWindowBottom = Mathf.Lerp(displayedWindowBottom, targetWindowBottom, dt * windowSmoothSpeed);
            if (Mathf.Abs(displayedWindowBottom - targetWindowBottom) < 0.05f)
            {
                displayedWindowBottom = targetWindowBottom;
            }
        }

        RenderWindow();
    }

    public void RenderWindow()
    {
        if (trackBackground == null) return;

        float trackHeight = trackBackground.rectTransform.rect.height;
        if (trackHeight <= 0f) trackHeight = trackBackground.rectTransform.sizeDelta.y;
        if (trackHeight <= 0f) trackHeight = 540f;

        float winBottom = displayedWindowBottom;
        float winTop = winBottom + visibleWindow;

        // 1. Position Runner Head
        float playerProgress01 = Mathf.Clamp01((currentTrackDistance - winBottom) / visibleWindow);
        if (runnerHead != null)
        {
            float runnerY = playerProgress01 * trackHeight;
            runnerHead.anchoredPosition = new Vector2(runnerHead.anchoredPosition.x, runnerY);
        }

        // 2. Fill Bar: fills up to player progress in this visible window
        if (fillBar != null)
        {
            fillBar.fillAmount = playerProgress01;
        }

        // 3. Render Milestones
        if (milestoneNodes == null || milestoneNodes.Length == 0) return;

        int interval = Mathf.Max(10, Mathf.RoundToInt(milestoneInterval));
        int firstMilestone = Mathf.CeilToInt(winBottom / interval) * interval;
        if (firstMilestone <= 0) firstMilestone = interval;

        int nodeCount = milestoneNodes.Length;
        for (int i = 0; i < nodeCount; i++)
        {
            var node = milestoneNodes[i];
            if (node == null || node.nodeTransform == null) continue;

            int mDist = firstMilestone + (i * interval);
            if (mDist > winTop + 10f)
            {
                node.nodeTransform.gameObject.SetActive(false);
                continue;
            }

            node.nodeTransform.gameObject.SetActive(true);
            node.milestoneDistance = mDist;

            // Normalized Y position in visible window
            float normY = (mDist - winBottom) / visibleWindow;
            float nodeY = normY * trackHeight;
            node.nodeTransform.anchoredPosition = new Vector2(0f, nodeY);

            // Text label
            if (node.labelText != null)
            {
                node.labelText.horizontalOverflow = HorizontalWrapMode.Overflow;
                node.labelText.text = $"{mDist}m";
            }

            // Visual State
            bool isPassed = (currentTrackDistance >= mDist);
            bool isUpcoming = !isPassed && (mDist - currentTrackDistance <= interval);
            bool hasGlow = isPassed || isUpcoming;

            node.ApplyVisuals(isPassed, isUpcoming, hasGlow);
        }
    }

    public void HandleMilestoneReached(int milestoneDistance, int fragmentIndex)
    {
        ShowToast($"{milestoneDistance}m COMPLETE!");

        if (milestoneNodes == null) return;

        foreach (var node in milestoneNodes)
        {
            if (node != null && node.nodeTransform != null && node.nodeTransform.gameObject.activeInHierarchy && node.milestoneDistance == milestoneDistance)
            {
                StartCoroutine(AnimateNodePulse(node));
                break;
            }
        }
    }

    private IEnumerator AnimateNodePulse(MilestoneNode node)
    {
        if (node.nodeTransform == null || !gameObject.activeInHierarchy) yield break;

        Vector3 originalScale = Vector3.one;
        float elapsed = 0f;
        float duration = 0.35f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            float scale = 1.0f + 0.45f * Mathf.Sin(t * Mathf.PI);
            node.nodeTransform.localScale = originalScale * scale;
            yield return null;
        }

        node.nodeTransform.localScale = originalScale;
    }

    public void ShowToast(string message)
    {
        if (fragmentToastText == null) return;
        fragmentToastText.text = message;

        if (toastCanvasGroup == null) return;
        toastCanvasGroup.alpha = 1f;

        if (!gameObject.activeInHierarchy) return;

        if (toastCoroutine != null) StopCoroutine(toastCoroutine);
        toastCoroutine = StartCoroutine(ToastRoutine());
    }

    private IEnumerator ToastRoutine()
    {
        Vector2 startPos = new Vector2(-15f, 0f);
        Vector2 targetPos = new Vector2(-15f, 35f);

        float elapsed = 0f;
        float duration = 1.6f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;

            if (t > 0.65f)
            {
                toastCanvasGroup.alpha = Mathf.Clamp01(1f - ((t - 0.65f) / 0.35f));
            }

            fragmentToastText.rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }

        toastCanvasGroup.alpha = 0f;
    }
}
