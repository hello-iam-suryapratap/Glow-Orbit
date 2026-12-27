using System.Collections.Generic;
using UnityEngine;

public class PegSpawner : MonoBehaviour
{
    private static PegSpawner _instance;
    public static PegSpawner Instance
    {
        get
        {
            if (_instance == null) _instance = Object.FindAnyObjectByType<PegSpawner>();
            return _instance;
        }
    }

    [Header("Peg Prefab / Template")]
    public GameObject pegPrefab;

    [Header("Difficulty Configuration")]
    public DifficultyConfig difficultyConfig;

    [Header("Spawn Parameters")]
    public float minYSpacing = 3.6f;
    public float maxYSpacing = 4.4f;
    public float maxHorizontalOffset = 1.8f;

    private readonly List<Peg> activePegs = new List<Peg>();
    private float highestPegY = 0f;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        if (difficultyConfig == null)
        {
            difficultyConfig = ScriptableObject.CreateInstance<DifficultyConfig>();
        }
    }

    public Peg InitializePegs()
    {
        ClearAllPegs();

        // Spawn first peg (origin)
        Peg startPeg = SpawnPegAt(new Vector3(0f, -2.5f, 0f), 0);

        // Spawn second peg ahead
        SpawnPegAt(new Vector3(Random.Range(-0.8f, 0.8f), 1.8f, 0f), 0);

        // Pre-spawn a third peg
        SpawnPegAt(new Vector3(Random.Range(-1.2f, 1.2f), 5.9f, 0f), 0);

        UpdatePegVisualRoles(startPeg);

        return startPeg;
    }

    public void OnPegCaught(Peg caughtPeg, int score)
    {
        // Ensure at least 3 pegs ahead of current
        while (activePegs.Count < 4 || highestPegY < caughtPeg.transform.position.y + 12f)
        {
            SpawnNextPeg(score);
        }

        CleanupObsoletePegs();
        UpdatePegVisualRoles(caughtPeg);
    }

    public void UpdatePegVisualRoles(Peg currentPivot)
    {
        if (currentPivot == null) return;

        Peg nextTarget = GetNextPegAhead(currentPivot);

        for (int i = 0; i < activePegs.Count; i++)
        {
            Peg p = activePegs[i];
            if (p == null) continue;

            if (p == currentPivot)
            {
                p.SetRole(PegVisualRole.CurrentPivot);
            }
            else if (p == nextTarget)
            {
                p.SetRole(PegVisualRole.NextTarget);
            }
            else if (p.transform.position.y < currentPivot.transform.position.y - 0.2f)
            {
                p.SetRole(PegVisualRole.Previous);
            }
            else
            {
                p.SetRole(PegVisualRole.Future);
            }
        }
    }

    public void ApplyStageThemeToAllPegs(Color themeColor)
    {
        for (int i = 0; i < activePegs.Count; i++)
        {
            if (activePegs[i] != null)
            {
                activePegs[i].SetThemeColor(themeColor);
            }
        }
    }

    private void SpawnNextPeg(int score)
    {
        float deltaY = Random.Range(minYSpacing, maxYSpacing);
        float nextY = highestPegY + deltaY;

        // Get stage configuration for this peg
        DifficultyStage stage = difficultyConfig != null ? difficultyConfig.GetStageForScore(score) : null;
        float moveWidth = (stage != null && stage.hasMovement) ? stage.moveWidth : 0f;
        float pegRadius = (stage != null ? stage.pegScale : 1f) * 1.35f;

        // Calculate safe screen bounds (portrait aspect ratio)
        float camHalfWidth = 4.2f;
        if (Camera.main != null)
        {
            camHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;
        }

        // Clamp maximum spawn offset so the peg's oscillation and orbit ring stay well within camera view
        float safeMargin = 0.5f;
        float safeMaxX = Mathf.Max(0.6f, camHalfWidth - moveWidth - pegRadius - safeMargin);
        float nextX = Random.Range(-safeMaxX, safeMaxX);

        SpawnPegAt(new Vector3(nextX, nextY, 0f), score);
    }

    private Peg SpawnPegAt(Vector3 position, int score)
    {
        GameObject pegObj;
        if (pegPrefab != null)
        {
            pegObj = Instantiate(pegPrefab, position, Quaternion.identity, transform);
        }
        else
        {
            pegObj = new GameObject("Peg_" + activePegs.Count);
            pegObj.transform.position = position;
            pegObj.transform.SetParent(transform);
            pegObj.AddComponent<Peg>();
        }

        Peg peg = pegObj.GetComponent<Peg>();
        peg.ResetPosition(position);

        DifficultyStage stage = difficultyConfig != null ? difficultyConfig.GetStageForScore(score) : null;
        peg.ApplyDifficulty(stage, score);
        if (stage != null)
        {
            peg.SetThemeColor(stage.stageColor);
        }

        activePegs.Add(peg);

        if (position.y > highestPegY || activePegs.Count == 1)
        {
            highestPegY = position.y;
        }

        return peg;
    }

    public Peg CheckCatchSegment(Vector2 segStart, Vector2 segEnd, Peg ignorePeg)
    {
        Vector2 segDir = segEnd - segStart;
        float segLenSq = segDir.sqrMagnitude;

        for (int i = 0; i < activePegs.Count; i++)
        {
            Peg peg = activePegs[i];
            if (peg == null || peg == ignorePeg) continue;

            Vector2 pegPos = peg.transform.position;

            // Distance from point to line segment
            float dist;
            if (segLenSq < 0.0001f)
            {
                dist = Vector2.Distance(segStart, pegPos);
            }
            else
            {
                float t = Mathf.Clamp01(Vector2.Dot(pegPos - segStart, segDir) / segLenSq);
                Vector2 projection = segStart + t * segDir;
                dist = Vector2.Distance(pegPos, projection);
            }

            // Catch condition: line segment passes within fair catch radius
            if (dist <= peg.catchRadius)
            {
                return peg;
            }
        }
        return null;
    }

    private void CleanupObsoletePegs()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        float cullThreshold = cam.transform.position.y - 12f;

        for (int i = activePegs.Count - 1; i >= 0; i--)
        {
            Peg peg = activePegs[i];
            if (peg != null && peg.transform.position.y < cullThreshold)
            {
                activePegs.RemoveAt(i);
                Destroy(peg.gameObject);
            }
        }
    }

    public Peg GetNextPegAhead(Peg currentPeg)
    {
        if (currentPeg == null) return null;
        Peg closest = null;
        float minDeltaY = 999f;

        for (int i = 0; i < activePegs.Count; i++)
        {
            Peg p = activePegs[i];
            if (p == null || p == currentPeg) continue;

            float dy = p.transform.position.y - currentPeg.transform.position.y;
            if (dy > 0.1f && dy < minDeltaY)
            {
                minDeltaY = dy;
                closest = p;
            }
        }
        return closest;
    }

    public bool IsAimingAtNextPeg(Vector2 origin, Vector2 direction, Peg currentPeg)
    {
        Peg targetPeg = GetNextPegAhead(currentPeg);
        if (targetPeg == null) return false;

        Vector2 toPeg = (Vector2)targetPeg.transform.position - origin;
        float projection = Vector2.Dot(toPeg, direction);
        if (projection <= 0f) return false;

        Vector2 closestPoint = origin + direction * projection;
        float dist = Vector2.Distance(closestPoint, targetPeg.transform.position);
        return dist <= targetPeg.catchRadius;
    }

    public void ClearAllPegs()
    {
        for (int i = 0; i < activePegs.Count; i++)
        {
            if (activePegs[i] != null)
            {
                activePegs[i].gameObject.SetActive(false);
                Destroy(activePegs[i].gameObject);
            }
        }
        activePegs.Clear();

        // Ensure any orphan or spawned peg children are cleaned up
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        highestPegY = -100f;
    }
}
