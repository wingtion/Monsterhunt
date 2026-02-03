using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public Slider healthSlider;
    public TMP_Text healthNumberText;


    [Header("Game Over")]
    public GameOverPanel gameOverPanel;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip hurtSound;
    [Range(0f, 1f)] public float hurtSoundVolume = 0.8f;

    public DamageFlash damageFlash;


    void Start()
    {
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        UpdateHealthNumberText();
    }

    public void TakeDamage(float amount)
    {
        // Prevent damage if already dead
        if (currentHealth <= 0) return;

        if (damageFlash != null)
            damageFlash.Flash();

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);


        Debug.Log($"GOT {amount} DAMAGE, Current Health: {currentHealth}");

        // Play hurt sound
        if (hurtSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hurtSound, hurtSoundVolume);
        }

        // Update UI
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
        UpdateHealthNumberText();

        if (currentHealth <= 0)
            Die();
    }

    // Add this new method
    public void HealToMax()
    {
        currentHealth = maxHealth;

        // Update the UI Slider
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        // Update the text numbers
        UpdateHealthNumberText();

        Debug.Log("Wave Complete: Player healed to max health!");
    }


    public void OnMaxHealthIncreased()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            currentHealth = maxHealth; // Full heal on upgrade
            healthSlider.value = currentHealth;
        }

        UpdateHealthNumberText();
    }

    void UpdateHealthNumberText()
    {
        if (healthNumberText != null)
        {
            healthNumberText.text = $"{currentHealth:F0}/{maxHealth:F0}";
        }
    }

    void Die()
    {
        Debug.Log("Player Died!");

        DeathCameraFall fall = GetComponent<DeathCameraFall>();
        if (fall != null)
            fall.PlayDeathFall();


        // Trigger game over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.OnPlayerDeath();
        }
        else
        {
            
            GameOverPanel panel = FindFirstObjectByType<GameOverPanel>();
            if (panel != null)
                panel.OnPlayerDeath();
        }

        // Disable player controls
        PlayerController playerController = GetComponent<PlayerController>();
        if (playerController != null)
            playerController.enabled = false;

        // Disable gun
        Gun playerGun = GetComponentInChildren<Gun>();
        if (playerGun != null)
            playerGun.enabled = false;
    }
}