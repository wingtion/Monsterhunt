using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class GameOverPanel : MonoBehaviour
{
    [Header("UI References")]
    public GameObject gameOverPanel;
    public TMP_Text waveReachedText;
    public TMP_Text totalKillsText;
    public TMP_Text totalBonesText;
    public TMP_Text timeSurvivedText;
    public TMP_Text finalScoreText;
    public TMP_Text personalRecordText; // NEW: Personal Record display
    public Button tryAgainButton;
    public Button mainMenuButton;
    public Button quitButton;
    public Button leaderboardButton; // NEW: Leaderboard button

    [Header("Panels")]
    public GameObject leaderboardPanel; // NEW: Leaderboard panel

    [Header("Death Settings")]
    public AudioClip deathSound;
    [Range(0f, 1f)] public float deathSoundVolume = 0.8f;
    public float gameOverDelay = 0.25f;

    private float gameStartTime;
    private bool isGameOver = false;
    private AudioSource audioSource;

    void Start()
    {
        gameStartTime = Time.time;

        // Get or add AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Setup button listeners - do this even if panel is inactive
        if (tryAgainButton != null)
            tryAgainButton.onClick.AddListener(TryAgain);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        // NEW: Leaderboard button listener
        if (leaderboardButton != null)
            leaderboardButton.onClick.AddListener(OpenLeaderboard);

        // Ensure panels are in correct initial state
        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(false);
    }

    void Update()
    {

    }

    public void ShowGameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        // Play death sound immediately
        PlayDeathSound();

        // Start coroutine to show game over panel after delay
        StartCoroutine(ShowGameOverWithDelay());
    }

    // NEW: Open Leaderboard Panel
    public void OpenLeaderboard()
    {
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(true);

            // Refresh leaderboard data when opened
            Leaderboard leaderboard = FindObjectOfType<Leaderboard>();
            if (leaderboard != null)
            {
                StartCoroutine(leaderboard.FetchTopHighscoresRoutine());
            }
        }

        // Optional: Hide game over panel when leaderboard is open
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    // NEW: Close Leaderboard Panel
    public void CloseLeaderboard()
    {
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(false);
        }

        // Show game over panel again
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }


    private IEnumerator ShowGameOverWithDelay()
    {
        // Wait for the specified delay before showing the panel
        yield return new WaitForSeconds(gameOverDelay);

        // Calculate statistics
        float timeSurvived = Time.time - gameStartTime;
        int totalKills = EnemyAI.totalKills;
        int totalBones = BoneManager.instance != null ? BoneManager.instance.currentBones : 0;
        int waveReached = WaveManager.instance != null ? WaveManager.instance.currentWave + 1 : 1;
        int currentScore = ScoreManager.instance != null ? ScoreManager.instance.GetCurrentScore() : 0;

        // Get the OLD personal record BEFORE updating (for leaderboard check)
        int oldPersonalRecord = PlayerPrefs.GetInt("HighScore", 0);

        // CHECK AND UPDATE HIGH SCORE FIRST!
        ScoreManager.instance?.OnGameEnd();

        // NOW get the UPDATED personal record for display
        int newPersonalRecord = PlayerPrefs.GetInt("HighScore", 0);

        // ONLY SUBMIT SCORE IF IT'S A NEW HIGH SCORE (compare with OLD record)
        Leaderboard leaderboard = FindObjectOfType<Leaderboard>();
        if (leaderboard != null && currentScore > oldPersonalRecord)
        {
            yield return StartCoroutine(leaderboard.SubmitScoreRoutine(currentScore));
            Debug.Log("New high score submitted to leaderboard: " + currentScore);
        }
        else if (leaderboard != null)
        {
            Debug.Log("Score not submitted (not a high score): " + currentScore);
        }

        // Update UI texts
        if (waveReachedText != null)
            waveReachedText.text = $"Wave Reached: {waveReached}";

        if (totalKillsText != null)
            totalKillsText.text = $"total Kills: {totalKills}";

        if (totalBonesText != null)
            totalBonesText.text = $"Bones Collected: {totalBones}";

        if (timeSurvivedText != null)
        {
            int minutes = Mathf.FloorToInt(timeSurvived / 60f);
            int seconds = Mathf.FloorToInt(timeSurvived % 60f);
            timeSurvivedText.text = $"time Survived: {minutes:00}:{seconds:00}";
        }

        // Display final score
        if (finalScoreText != null && ScoreManager.instance != null)
        {
            finalScoreText.text = $"Score: {currentScore}";
        }

        // FIXED: Display UPDATED Personal Record
        if (personalRecordText != null)
        {
            personalRecordText.text = $"Personal Record: {newPersonalRecord}";
        }

        // Activate the panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Pause the game
        Time.timeScale = 0f;

        // Unlock cursor and make visible
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    private void PlayDeathSound()
    {
        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound, deathSoundVolume);
        }
    }

    public void OnPlayerDeath()
    {
        ShowGameOver();
    }

    public void TryAgain()
    {
        // Resume time scale
        Time.timeScale = 1f;

        EnemyAI.totalKills = 0; // Reset kills

        // Reload current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Debug.Log("Going to main menu");
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        // If running in editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}