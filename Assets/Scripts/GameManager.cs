using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null) _instance = Object.FindAnyObjectByType<GameManager>();
            return _instance;
        }
    }

    public enum GameState
    {
        MainMenu,
        Ready,
        Playing,
        GameOver
    }

    [Header("Game State")]
    public GameState currentState = GameState.MainMenu;
    public int currentScore = 0;
    public int highScore = 0;

    [Header("Economy")]
    public int totalCoins = 0;
    public int coinsEarnedThisRun = 0;
    private bool hasDoubledCoinsThisRun = false;

    [Header("Core References")]
    public BallController ball;
    public PegSpawner pegSpawner;
    public CameraFollow cameraFollow;
    public UIManager uiManager;

    private float gameOverTime = 0f;
    private const float RESTART_DEBOUNCE_TIME = 0.4f;
    private DifficultyStage currentStage;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        Application.runInBackground = true;
        highScore = PlayerPrefs.GetInt("GlowOrbit_HighScore", 0);
        totalCoins = PlayerPrefs.GetInt("GlowOrbit_TotalCoins", 0);
    }

    private void Start()
    {
        ReturnToMainMenu();
    }

    private void Update()
    {
        // Playtest debug hotkeys: Jump directly to stages 1–5
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame) JumpToScore(0);
            else if (Keyboard.current.digit2Key.wasPressedThisFrame) JumpToScore(11);
            else if (Keyboard.current.digit3Key.wasPressedThisFrame) JumpToScore(26);
            else if (Keyboard.current.digit4Key.wasPressedThisFrame) JumpToScore(51);
            else if (Keyboard.current.digit5Key.wasPressedThisFrame) JumpToScore(101);
        }

        if (CheckTapInput())
        {
            HandleTap();
        }

        CheckBackNavigation();
    }

    private void CheckBackNavigation()
    {
        bool escapePressed = false;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            escapePressed = true;
        }

        if (!escapePressed) return;

        // If full-screen ad is currently active, AdMob handles back navigation internally
        if (GlowOrbit.Monetization.AdManager.Instance != null && GlowOrbit.Monetization.AdManager.Instance.IsAdShowing)
        {
            return;
        }

        // 1. If Developer Test Panel is open, close it
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (DeveloperTestPanel.Instance != null && DeveloperTestPanel.Instance.gameObject.activeSelf)
        {
            if (uiManager != null) uiManager.ShowDeveloperPanel(false);
            return;
        }
#endif

        // 2. If Distance Reward modal is open, close it
        if (DistanceRewardModal.Instance != null && DistanceRewardModal.Instance.IsOpen)
        {
            DistanceRewardModal.Instance.CloseModal();
            return;
        }

        // 3. If Daily Spin modal is open, close it
        if (uiManager != null && uiManager.dailySpinModal != null && uiManager.dailySpinModal.IsOpen)
        {
            uiManager.dailySpinModal.CloseModal();
            return;
        }

        // 4. If Shop modal is open, close it
        if (uiManager != null && uiManager.shopPlaceholderModal != null && uiManager.shopPlaceholderModal.activeSelf)
        {
            uiManager.ShowShopPlaceholder(false);
            return;
        }

        // 5. If Settings modal is open, close it
        if (uiManager != null && uiManager.isSettingsOpen)
        {
            uiManager.CloseSettings();
            return;
        }

        // 6. State-specific back navigation
        if (currentState == GameState.Playing)
        {
            if (uiManager != null) uiManager.OpenSettings();
            return;
        }
        else if (currentState == GameState.Ready || currentState == GameState.GameOver)
        {
            ReturnToMainMenu();
            return;
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            // App backgrounded
            if (currentState == GameState.Playing)
            {
                // Auto-pause playing session to prevent unexpected deaths while suspended
                if (uiManager != null && !uiManager.isSettingsOpen)
                {
                    uiManager.OpenSettings();
                }
                else
                {
                    Time.timeScale = 0f;
                }
            }
        }
        else
        {
            // App foregrounded / resumed
            // Ensure timeScale is not left frozen unless an ad, settings modal, or reward modal is actively open
            bool adShowing = GlowOrbit.Monetization.AdManager.Instance != null && GlowOrbit.Monetization.AdManager.Instance.IsAdShowing;
            bool settingsOpen = uiManager != null && uiManager.isSettingsOpen;
            bool rewardOpen = DistanceRewardModal.Instance != null && DistanceRewardModal.Instance.IsOpen;

            if (!adShowing && !settingsOpen && !rewardOpen && currentState == GameState.Playing)
            {
                Time.timeScale = 1f;
            }
        }
    }

    private bool CheckTapInput()
    {
        // Guard against tapping when in Main Menu
        if (currentState == GameState.MainMenu)
        {
            return false;
        }

        // Guard against tapping when settings modal is open
        if (uiManager != null && uiManager.isSettingsOpen)
        {
            return false;
        }

        // Guard against clicks/taps over interactive UI elements (Buttons, Sliders, etc.)
        if (UnityEngine.EventSystems.EventSystem.current != null)
        {
            if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            {
                return false;
            }
            // Mobile touch pointer over UI check
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                int touchId = Touchscreen.current.primaryTouch.touchId.ReadValue();
                if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(touchId))
                {
                    return false;
                }
            }
        }

        // Mouse click
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return true;
        }

        // Touch or Pointer input
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            return true;
        }

        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            return true;
        }

        // Keyboard Space
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    public void HandleTap()
    {
        switch (currentState)
        {
            case GameState.MainMenu:
                break;

            case GameState.Ready:
                currentState = GameState.Playing;
                if (uiManager != null) uiManager.ShowStartPrompt(false);
                if (ball != null)
                {
                    if (ProgressionManager.Instance != null && ball.currentPeg != null)
                    {
                        ProgressionManager.Instance.StartRun(ball.currentPeg.transform.position.y);
                    }
                    if (DistanceRewardManager.Instance != null)
                    {
                        DistanceRewardManager.Instance.OnRunStarted();
                    }
                    ball.Launch();
                }
                break;

            case GameState.Playing:
                if (ball != null && ball.currentState == BallController.State.Orbiting)
                {
                    ball.Launch();
                }
                break;

            case GameState.GameOver:
                if (Time.time - gameOverTime >= RESTART_DEBOUNCE_TIME)
                {
                    RestartGame();
                }
                break;
        }
    }

    public void OnPegCatch(Peg caughtPeg)
    {
        currentScore++;
        coinsEarnedThisRun++;
        totalCoins++;

        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("GlowOrbit_HighScore", highScore);
        }

        PlayerPrefs.SetInt("GlowOrbit_TotalCoins", totalCoins);
        PlayerPrefs.Save();

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayCatch(currentScore);
        }

        if (uiManager != null)
        {
            uiManager.UpdateScoreAndCoins(currentScore, totalCoins);
        }

        CheckStageProgression();

        if (pegSpawner != null)
        {
            pegSpawner.OnPegCaught(caughtPeg, currentScore);
        }

        if (cameraFollow != null)
        {
            cameraFollow.SetTarget(caughtPeg.transform);
        }
    }

    public void CheckStageProgression()
    {
        if (pegSpawner == null || pegSpawner.difficultyConfig == null) return;
        DifficultyStage newStage = pegSpawner.difficultyConfig.GetStageForScore(currentScore);
        if (newStage != null && (currentStage == null || newStage.stageName != currentStage.stageName))
        {
            currentStage = newStage;
            if (uiManager != null)
            {
                uiManager.ShowStageNotification(newStage.stageName);
            }
            pegSpawner.ApplyStageThemeToAllPegs(newStage.stageColor);
        }
    }

    public void JumpToScore(int targetScore)
    {
        currentScore = targetScore;
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("GlowOrbit_HighScore", highScore);
            PlayerPrefs.Save();
        }

        if (uiManager != null)
        {
            uiManager.UpdateScore(currentScore);
        }

        CheckStageProgression();

        if (ball != null && ball.currentPeg != null && currentStage != null)
        {
            ball.currentPeg.ApplyDifficulty(currentStage, currentScore);
        }

        if (pegSpawner != null && ball != null && ball.currentPeg != null)
        {
            pegSpawner.OnPegCaught(ball.currentPeg, currentScore);
        }
    }

    public void OnGameOver()
    {
        currentState = GameState.GameOver;
        gameOverTime = Time.time;

        float runDist = 0f;
        if (DistanceTracker.Instance != null)
        {
            runDist = DistanceTracker.Instance.currentDistance;
        }

        if (DistanceRewardManager.Instance != null)
        {
            DistanceRewardManager.Instance.ProcessRunDistance(runDist);
        }

        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.EndRun();
        }

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayMiss();
        }

        if (uiManager != null)
        {
            uiManager.ShowGameOver(currentScore, highScore, coinsEarnedThisRun, totalCoins);
        }

        if (GlowOrbit.Monetization.AdManager.Instance != null)
        {
            GlowOrbit.Monetization.AdManager.Instance.HandleGameOverLoss();
        }
    }

    public void DoubleCoinsReward()
    {
        if (hasDoubledCoinsThisRun || coinsEarnedThisRun <= 0) return;

        hasDoubledCoinsThisRun = true;
        totalCoins += coinsEarnedThisRun;
        PlayerPrefs.SetInt("GlowOrbit_TotalCoins", totalCoins);
        PlayerPrefs.Save();

        if (SoundEffects.Instance != null)
        {
            SoundEffects.Instance.PlayCatch(12);
        }

        if (uiManager != null)
        {
            uiManager.OnCoinsDoubled(coinsEarnedThisRun, totalCoins);
        }
    }

    public void RestartGame()
    {
        if (GlowOrbit.Monetization.AdManager.Instance != null && GlowOrbit.Monetization.AdManager.Instance.IsAdShowing)
        {
            Debug.LogWarning("[GameManager] Cannot restart game while an ad is currently displaying.");
            return;
        }

        currentScore = 0;
        coinsEarnedThisRun = 0;
        hasDoubledCoinsThisRun = false;
        currentState = GameState.Ready;
        currentStage = null;

        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.EndRun();
        }

        if (DistanceRewardManager.Instance != null)
        {
            DistanceRewardManager.Instance.OnRunStarted();
        }

        if (uiManager != null)
        {
            uiManager.UpdateScoreAndCoins(0, totalCoins);
            uiManager.HideGameOver();
            uiManager.ShowStartPrompt(true);
        }

        CheckStageProgression();

        Peg startPeg = null;
        if (pegSpawner != null)
        {
            startPeg = pegSpawner.InitializePegs();
        }

        if (cameraFollow != null)
        {
            cameraFollow.ResetCamera();
            if (startPeg != null)
            {
                cameraFollow.SetTarget(startPeg.transform);
            }
        }

        if (ball != null && startPeg != null)
        {
            ball.ResetBall(startPeg);
        }

        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.ApplyAllEquippedCosmetics();
        }
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0) return true;
        if (totalCoins < amount) return false;

        totalCoins -= amount;
        PlayerPrefs.SetInt("GlowOrbit_TotalCoins", totalCoins);
        PlayerPrefs.Save();

        if (uiManager != null)
        {
            uiManager.UpdateScoreAndCoins(currentScore, totalCoins);
        }
        return true;
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;
        totalCoins += amount;
        PlayerPrefs.SetInt("GlowOrbit_TotalCoins", totalCoins);
        PlayerPrefs.Save();

        if (uiManager != null)
        {
            uiManager.UpdateScoreAndCoins(currentScore, totalCoins);
            if (uiManager.menuTotalCoinsText != null)
            {
                uiManager.menuTotalCoinsText.text = totalCoins.ToString();
            }
        }

        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.InitializeDatabase();
        }
    }

    public void StartGameFromMenu()
    {
        if (uiManager != null)
        {
            uiManager.HideMainMenu();
        }
        RestartGame();
    }

    public void ReturnToMainMenu()
    {
        if (GlowOrbit.Monetization.AdManager.Instance != null && GlowOrbit.Monetization.AdManager.Instance.IsAdShowing)
        {
            Debug.LogWarning("[GameManager] Cannot return to main menu while an ad is currently displaying.");
            return;
        }

        currentState = GameState.MainMenu;
        currentScore = 0;
        coinsEarnedThisRun = 0;
        hasDoubledCoinsThisRun = false;
        currentStage = null;

        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.EndRun();
        }

        if (uiManager != null)
        {
            uiManager.ShowMainMenu(highScore, totalCoins);
            uiManager.HideGameOver();
            uiManager.ShowStartPrompt(false);
        }

        Peg startPeg = null;
        if (pegSpawner != null)
        {
            startPeg = pegSpawner.InitializePegs();
        }

        if (cameraFollow != null)
        {
            cameraFollow.ResetCamera();
            if (startPeg != null)
            {
                cameraFollow.SetTarget(startPeg.transform);
            }
        }

        if (ball != null && startPeg != null)
        {
            ball.ResetBall(startPeg);
        }

        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.ApplyAllEquippedCosmetics();
        }
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    public void SetCoins(int amount)
    {
        totalCoins = Mathf.Max(0, amount);
        PlayerPrefs.SetInt("GlowOrbit_TotalCoins", totalCoins);
        PlayerPrefs.Save();
        if (uiManager != null)
        {
            uiManager.UpdateScoreAndCoins(currentScore, totalCoins);
            if (uiManager.menuTotalCoinsText != null) uiManager.menuTotalCoinsText.text = totalCoins.ToString();
            if (uiManager.shopUI != null) uiManager.shopUI.UpdateCoinBalance();
        }
    }

    public void SetHighScore(int score)
    {
        highScore = Mathf.Max(0, score);
        PlayerPrefs.SetInt("GlowOrbit_HighScore", highScore);
        PlayerPrefs.Save();
        if (uiManager != null && uiManager.menuHighScoreText != null)
        {
            uiManager.menuHighScoreText.text = highScore.ToString();
        }
    }
#endif
}
