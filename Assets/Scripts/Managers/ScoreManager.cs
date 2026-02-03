using UnityEngine;
using TMPro;
using System.Collections;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [Header("Score Settings")]
    public int currentScore = 0;
    public TMP_Text scoreText;

    [Header("Scoring Values")]
    public int killPoints = 100;
    public int bonePoints = 10;
    public int waveCompletionBonus = 500;

    [Header("High Score")]
    public int highScore = 0;
    public TMP_Text highScoreText; // Optional: for displaying high score in UI

    [Header("Visual Effects")]
    public float textPopScale = 1.3f;
    public float popDuration = 0.2f;

    private Vector3 originalTextScale;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    private void Start()
    {
        // Load high score from PlayerPrefs
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateHighScoreUI();

        if (scoreText != null)
        {
            originalTextScale = scoreText.transform.localScale;
        }
        UpdateScoreUI();
    }

    // Add points for killing an enemy
    public void AddKillPoints(int killCount = 1)
    {
        int points = killPoints * killCount;
        AddScore(points);
    }

    // Add points for collecting bones
    public void AddBonePoints(int boneCount = 1)
    {
        int points = bonePoints * boneCount;
        AddScore(points);
    }

    // Add bonus points for completing a wave
    public void AddWaveCompletionBonus(int waveNumber)
    {
        int bonus = waveCompletionBonus * waveNumber;
        AddScore(bonus);
        Debug.Log($"Wave {waveNumber} completion bonus: +{bonus} points!");
    }

    // Main method to add score
    public void AddScore(int points)
    {
        currentScore += points;
        UpdateScoreUI();

        // Visual feedback
        StopAllCoroutines();
        StartCoroutine(ScorePopEffect());

        Debug.Log($"Score: +{points} (Total: {currentScore})");
    }

    // Reset score (for new game)
    public void ResetScore()
    {
        currentScore = 0;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {currentScore}";
    }

    void UpdateHighScoreUI()
    {
        if (highScoreText != null)
            highScoreText.text = $"High Score: {highScore}";
    }

    IEnumerator ScorePopEffect()
    {
        if (scoreText == null) yield break;

        Vector3 enlargedScale = originalTextScale * textPopScale;

        // Scale up
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / popDuration;
            scoreText.transform.localScale = Vector3.Lerp(originalTextScale, enlargedScale, t);
            yield return null;
        }

        // Scale back down
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / popDuration;
            scoreText.transform.localScale = Vector3.Lerp(enlargedScale, originalTextScale, t);
            yield return null;
        }

        // Ensure it's exactly back to original scale
        scoreText.transform.localScale = originalTextScale;
    }

    // Get current score for saving/displaying
    public int GetCurrentScore()
    {
        return currentScore;
    }

    // Check and update high score when game ends
    public void OnGameEnd()
    {
        CheckHighScore();
    }

    public void CheckHighScore()
    {
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
            UpdateHighScoreUI();
            Debug.Log("New High Score: " + highScore);
        }
    }
}