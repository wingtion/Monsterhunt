using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class VictoryPanel : MonoBehaviour
{
    [Header("Victory UI Elements")]
    public GameObject victoryPanel;
    public TMP_Text victoryTitle;

    [Header("Stats Display")]
    public TMP_Text wavesSurvivedText;
    public TMP_Text totalKillsText;
    public TMP_Text totalBonesText;
    public TMP_Text timeSurvivedText;
    public TMP_Text finalScoreText; // ADD THIS: Final score display

    [Header("Victory Buttons")]
    public Button restartButton;
    public Button mainMenuButton;


    [Header("Victory Settings")]
    public float victoryDelay = 1.1f;

    private void Start()
    {
        // Hide victory panel at start
        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        // Setup button listeners
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);


    }

    public void ShowVictory()
    {
        StartCoroutine(ShowVictoryWithDelay());
    }

    private IEnumerator ShowVictoryWithDelay()
    {
        // Wait for 1.5 seconds before showing victory panel
        yield return new WaitForSeconds(victoryDelay);

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f; // Pause game

            UpdateStatsDisplay();

            // ADD THIS: Check for high score when victory is achieved
            ScoreManager.instance?.OnGameEnd();
        }
    }

    private void UpdateStatsDisplay()
    {
        // Display game statistics using specific text fields
        if (wavesSurvivedText != null)
            wavesSurvivedText.text = $"Waves Survived: {WaveManager.instance.currentWave + 1}";

        if (totalKillsText != null)
            totalKillsText.text = $"total Kills: {EnemyAI.totalKills}";

        if (totalBonesText != null && BoneManager.instance != null)
            totalBonesText.text = $"Bones Collected: {BoneManager.instance.currentBones}";

        if (timeSurvivedText != null)
        {
            float totalTime = Time.timeSinceLevelLoad;
            int minutes = Mathf.FloorToInt(totalTime / 60f);
            int seconds = Mathf.FloorToInt(totalTime % 60f);
            timeSurvivedText.text = $"time Survived: {minutes:00}:{seconds:00}";
        }

        //  Display final score
        if (finalScoreText != null && ScoreManager.instance != null)
        {
            finalScoreText.text = $"Score: {ScoreManager.instance.GetCurrentScore()}";
        }
    }

    // ========== BUTTON FUNCTIONS ==========

    public void RestartGame()
    {
        Time.timeScale = 1f; // Resume time
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }


}