using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Countdown,
        Playing,
        Paused,
        GameOver
    }

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI countdownText;
    public TextMeshProUGUI bestScoreText;
    public TextMeshProUGUI coinBalanceText;

    // UI REFERENCES for Game Over / Pause Menu
    public GameObject dimmingPanel;
    public GameObject gameOverButtonsPanel;
    public Button retryButton;
    public Button homeButton;
    public Button optionsButton;

    // UI REFERENCES for Pause
    public Button pauseButton;
    public Button continueButton;


    public float scoreIncreaseRate = 1f;
    private float _score = 0f;
    public float Score => _score;

    private float _highScore = 0f;
    private const string HIGH_SCORE_KEY = "HighScore";

    private int _tokenBalance = 0;
    private const string TOKEN_BALANCE_KEY = "TokenBalance";

    public GameState currentGameState;

    public float initialTrafficSpeed = 3f;
    public float trafficSpeedIncreaseRate = 0.05f;
    public float maxTrafficSpeed = 10f;
    private float _currentTrafficSpeed;

    public float initialSpawnInterval = 2f;
    public float spawnIntervalDecreaseRate = 0.02f;
    public float minSpawnInterval = 0.5f;
    private float _currentSpawnInterval;

    public float countdownDuration = 3f;
    private float _countdownTimer;

    public int totalLives = 3;
    private int _currentLives;
    public Image[] heartImages;
    public Sprite fullHeartSprite;
    public Sprite emptyHeartSprite;

    public float highScoreBlinkDuration = 2f;
    public float highScoreBlinkInterval = 0.2f;
    private Coroutine _highScoreBlinkCoroutine;

    public float CurrentTrafficSpeed => _currentTrafficSpeed;
    public float CurrentSpawnInterval => _currentSpawnInterval;
    public bool IsGamePlaying => currentGameState == GameState.Playing;


    void Start()
    {
        // UI element null checks
        if (scoreText == null) { Debug.LogError("GameManager: ScoreText UI not assigned!"); }
        if (gameOverText == null) { Debug.LogError("GameManager: GameOverText UI not assigned!"); }
        if (countdownText == null) { Debug.LogError("GameManager: CountdownText UI not assigned!"); }
        if (bestScoreText == null) { Debug.LogError("GameManager: BestScoreText UI not assigned!"); }
        if (coinBalanceText == null) { Debug.LogError("GameManager: CoinBalanceText UI not assigned!"); }
        if (heartImages == null || heartImages.Length == 0) { Debug.LogError("GameManager: Heart Images not assigned!"); }
        if (fullHeartSprite == null) { Debug.LogError("GameManager: Full Heart Sprite not assigned!"); }
        if (emptyHeartSprite == null) { Debug.LogError("GameManager: Empty Heart Sprite not assigned!"); }
        if (dimmingPanel == null) Debug.LogError("GameManager: Dimming Panel not assigned!");
        if (gameOverButtonsPanel == null) Debug.LogError("GameManager: Game Over Buttons Panel not assigned!");
        if (retryButton == null) Debug.LogError("GameManager: Retry Button not assigned!");
        if (homeButton == null) Debug.LogError("GameManager: Home Button not assigned!");
        if (optionsButton == null) Debug.LogError("GameManager: Options Button not assigned!");
        if (pauseButton == null) Debug.LogError("GameManager: Pause Button not assigned!");
        if (continueButton == null) Debug.LogError("GameManager: Continue Button not assigned!");


        _score = 0f;
        _currentTrafficSpeed = initialTrafficSpeed;
        _currentSpawnInterval = initialSpawnInterval;
        _currentLives = totalLives;

        currentGameState = GameState.Countdown;
        _countdownTimer = countdownDuration;

        // Load saved data
        _highScore = PlayerPrefs.GetFloat(HIGH_SCORE_KEY, 0f);
        _tokenBalance = PlayerPrefs.GetInt(TOKEN_BALANCE_KEY, 0);

        // Initial UI visibility for all elements
        scoreText.gameObject.SetActive(true);
        countdownText.gameObject.SetActive(true);
        gameOverText.gameObject.SetActive(false);
        dimmingPanel.SetActive(false);
        gameOverButtonsPanel.SetActive(false);
        pauseButton.gameObject.SetActive(true);
        continueButton.gameObject.SetActive(false);


        UpdateScoreDisplay();
        UpdateCountdownDisplay();
        UpdateLivesDisplay();
        UpdateHighScoreDisplay();
        UpdateTokenBalanceDisplay();

        // Add Button Listeners
        if (retryButton != null)
        {
            retryButton.onClick.AddListener(OnRetryButtonPressed);
        }
        if (homeButton != null)
        {
            homeButton.onClick.AddListener(OnHomeButtonPressed);
        }
        if (pauseButton != null)
        {
            pauseButton.onClick.AddListener(OnPauseButtonPressed);
        }
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(OnContinueButtonPressed);
        }

        Time.timeScale = 0f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && currentGameState != GameState.GameOver && currentGameState != GameState.Countdown)
        {
            if (currentGameState == GameState.Playing)
            {
                PauseGame();
            }
            else if (currentGameState == GameState.Paused)
            {
                UnpauseGame();
            }
        }

        switch (currentGameState)
        {
            case GameState.Countdown:
                HandleCountdown();
                break;
            case GameState.Playing:
                HandlePlayingState();
                break;
            case GameState.Paused:
                break;
            case GameState.GameOver:
                HandleGameOverState();
                break;
        }
    }

    void HandleCountdown()
    {
        _countdownTimer -= Time.unscaledDeltaTime;
        UpdateCountdownDisplay();

        if (_countdownTimer <= 0)
        {
            StartGame();
        }
    }

    void HandlePlayingState()
    {
        _score += scoreIncreaseRate * Time.deltaTime;
        UpdateScoreDisplay();

        _currentTrafficSpeed += trafficSpeedIncreaseRate * Time.deltaTime;
        _currentTrafficSpeed = Mathf.Min(_currentTrafficSpeed, maxTrafficSpeed);

        _currentSpawnInterval -= spawnIntervalDecreaseRate * Time.deltaTime;
        _currentSpawnInterval = Mathf.Max(_currentSpawnInterval, minSpawnInterval);
    }

    void HandleGameOverState()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            OnRetryButtonPressed();
        }
    }

    void StartGame()
    {
        currentGameState = GameState.Playing;
        countdownText.gameObject.SetActive(false);
        pauseButton.gameObject.SetActive(true);
        Time.timeScale = 1f;
        Debug.Log("Game Started!");
        SoundManager.Instance.PlaySound("EngineIdle"); // Start engine sound
    }

    void UpdateScoreDisplay()
    {
        if (scoreText == null) return;
        scoreText.text = "Score: " + Mathf.FloorToInt(_score).ToString();
    }

    void UpdateCountdownDisplay()
    {
        if (countdownText == null) return;
        int countdownInt = Mathf.CeilToInt(_countdownTimer);
        if (countdownInt > 0)
        {
            countdownText.text = countdownInt.ToString();
        }
        else
        {
            countdownText.text = "GO!";
        }
    }

    void UpdateLivesDisplay()
    {
        if (heartImages == null || heartImages.Length == 0) return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < _currentLives)
            {
                heartImages[i].sprite = fullHeartSprite;
            }
            else
            {
                heartImages[i].sprite = emptyHeartSprite;
            }
        }
    }

    void UpdateHighScoreDisplay()
    {
        if (bestScoreText == null) return;
        bestScoreText.text = "Best: " + Mathf.FloorToInt(_highScore).ToString();
    }

    void UpdateTokenBalanceDisplay()
    {
        if (coinBalanceText == null) return;
        coinBalanceText.text = _tokenBalance.ToString();
    }

    IEnumerator BlinkHighScoreText()
    {
        if (bestScoreText == null) yield break;

        float timer = 0f;
        Color originalColor = bestScoreText.color;
        Color transparentColor = originalColor;
        transparentColor.a = 0f;

        while (timer < highScoreBlinkDuration)
        {
            if (bestScoreText.color.a == 0f)
            {
                bestScoreText.color = originalColor;
            }
            else
            {
                bestScoreText.color = transparentColor;
            }

            yield return new WaitForSecondsRealtime(highScoreBlinkInterval);
            timer += highScoreBlinkInterval;
        }

        bestScoreText.color = originalColor;
    }

    public void LoseLife()
    {
        if (currentGameState != GameState.Playing) return;

        _currentLives--;
        Debug.Log("Player lost a life. Lives remaining: " + _currentLives);
        UpdateLivesDisplay();

        if (_currentLives <= 0)
        {
            GameOver();
        }
        else
        {
            FindObjectOfType<PlayerController>()?.StartInvincibility();
        }
    }

    public void RestoreLife()
    {
        if (currentGameState != GameState.Playing) return;

        if (_currentLives < totalLives)
        {
            _currentLives++;
            Debug.Log("Player restored a life! Lives remaining: " + _currentLives);
            UpdateLivesDisplay();
        }
        else
        {
            Debug.Log("Player tried to restore life but was already at max lives.");
        }
    }

    public void AddTokens(int amount)
    {
        _tokenBalance += amount;
        PlayerPrefs.SetInt(TOKEN_BALANCE_KEY, _tokenBalance);
        PlayerPrefs.Save();
        UpdateTokenBalanceDisplay();
        Debug.Log($"Added {amount} tokens. New balance: {_tokenBalance}");
    }

    public void GameOver()
    {
        if (currentGameState != GameState.GameOver)
        {
            SoundManager.Instance.StopSound("EngineIdle"); // Stop engine loop
            SoundManager.Instance.StopSound("Whoosh");    // NEW: Also stop whoosh loop
            SoundManager.Instance.PlaySound("Crash"); 

            currentGameState = GameState.GameOver;
            Debug.Log("Game Over!");

            if (gameOverText != null) gameOverText.gameObject.SetActive(true);
            if (dimmingPanel != null) dimmingPanel.SetActive(true);
            if (gameOverButtonsPanel != null) gameOverButtonsPanel.SetActive(true);

            // Configure buttons for Game Over
            if (retryButton != null) retryButton.gameObject.SetActive(true);
            if (continueButton != null) continueButton.gameObject.SetActive(false);
            if (homeButton != null) homeButton.gameObject.SetActive(true);
            if (optionsButton != null) optionsButton.gameObject.SetActive(true);
            if (pauseButton != null) pauseButton.gameObject.SetActive(false);

            if (_score > _highScore)
            {
                _highScore = _score;
                PlayerPrefs.SetFloat(HIGH_SCORE_KEY, _highScore);
                PlayerPrefs.Save();
                UpdateHighScoreDisplay();
                Debug.Log("New High Score: " + Mathf.FloorToInt(_highScore));

                if (_highScoreBlinkCoroutine != null)
                {
                    StopCoroutine(_highScoreBlinkCoroutine);
                }
                _highScoreBlinkCoroutine = StartCoroutine(BlinkHighScoreText());
            }

            Time.timeScale = 0f;
        }
    }

    void OnPauseButtonPressed()
    {
        SoundManager.Instance.PlaySound("Click");
        PauseGame();
    }

    void PauseGame()
    {
        if (currentGameState == GameState.Playing)
        {
            currentGameState = GameState.Paused;
            Time.timeScale = 0f;

            // Show Pause Menu UI
            if (dimmingPanel != null) dimmingPanel.SetActive(true);
            if (gameOverButtonsPanel != null) gameOverButtonsPanel.SetActive(true);
            if (gameOverText != null) gameOverText.gameObject.SetActive(false);

            // Configure buttons for Pause Menu
            if (continueButton != null) continueButton.gameObject.SetActive(true);
            if (retryButton != null) retryButton.gameObject.SetActive(false);
            if (homeButton != null) homeButton.gameObject.SetActive(true);
            if (optionsButton != null) optionsButton.gameObject.SetActive(true);
            if (pauseButton != null) pauseButton.gameObject.SetActive(false);

            Debug.Log("Game Paused!");
        }
    }

    void UnpauseGame()
    {
        if (currentGameState == GameState.Paused)
        {
            currentGameState = GameState.Playing;
            Time.timeScale = 1f;

            // Hide the panel and specific buttons
            if (dimmingPanel != null) dimmingPanel.SetActive(false);
            if (gameOverButtonsPanel != null) gameOverButtonsPanel.SetActive(false);
            if (continueButton != null) continueButton.gameObject.SetActive(false);
            if (pauseButton != null) pauseButton.gameObject.SetActive(true);

            Debug.Log("Game Unpaused!");
        }
    }

   void OnRetryButtonPressed()
   {
        SoundManager.Instance.PlaySound("Click");
        Debug.Log("Retry button clicked!");
        RestartGame(); 
   }

   void OnHomeButtonPressed()
   {
        SoundManager.Instance.PlaySound("Click");
        Debug.Log("Home button clicked! Loading Main Menu...");
        Time.timeScale = 1f; 
        SceneManager.LoadScene("MainMenu");
   }

   void OnContinueButtonPressed()
   {
        SoundManager.Instance.PlaySound("Click");
        Debug.Log("Continue button clicked!");
        UnpauseGame();
   }

    void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnDestroy()
    {
        if (retryButton != null) retryButton.onClick.RemoveListener(OnRetryButtonPressed);
        if (homeButton != null) homeButton.onClick.RemoveListener(OnHomeButtonPressed);
        if (pauseButton != null) pauseButton.onClick.RemoveListener(OnPauseButtonPressed);
        if (continueButton != null) continueButton.onClick.RemoveListener(OnContinueButtonPressed);
    }
}