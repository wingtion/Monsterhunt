using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text ammoText;
    public Gun playerGun;
    public TMP_Text killText;
    public TMP_Text scoreText; 

    void Start()
    {
        // Initialize score text if ScoreManager exists
        if (scoreText != null && ScoreManager.instance != null)
        {
            scoreText.text = $"{ScoreManager.instance.GetCurrentScore()}";
        }
    }

    void Update()
    {
        if (playerGun != null && ammoText != null)
        {
            ammoText.text = $"{playerGun.currentBullets}/{playerGun.maxBullets}";
        }

        killText.text = "" + EnemyAI.totalKills;

        
        if (scoreText != null && ScoreManager.instance != null)
        {
            scoreText.text = $"Score: {ScoreManager.instance.GetCurrentScore()}";
        }
    }
}