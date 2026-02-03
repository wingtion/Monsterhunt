using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pausePanel;
    public Button resumeButton;
    public Button settingsButton; // NEW
    public Button restartButton;
    public Button mainMenuButton;

    [Header("Settings Reference")] // NEW
    public SettingsMenu settingsMenu;

    private bool isPaused = false;

    void Start()
    {
        // ensuring panel starts hidden
        if (pausePanel != null)
            pausePanel.SetActive(false);

        // Setup button listeners
        if (resumeButton != null)
            resumeButton.onClick.AddListener(ResumeGame);
        if (settingsButton != null) // NEW
            settingsButton.onClick.AddListener(OpenSettings);
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);
    }

    void Update()
    {
        // Don't allow pausing if any shop panel is open
        if (IsAnyShopPanelOpen() || IsSettingsOpen())
            return;

        // Toggle pause with Escape key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }


    // NEW: Method to open settings from pause menu
    public void OpenSettings()
    {
        if (settingsMenu != null)
        {
            settingsMenu.OpenSettings();
        }
        else
        {
            Debug.LogWarning("SettingsMenu not assigned to PauseMenu!");
        }
    }

    // NEW: Method to return from settings to pause menu
    public void ReturnToPauseMenuFromSettings()
    {
        // Show pause panel again
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }

        // Keep cursor visible for pause menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    bool IsAnyShopPanelOpen()
    {
        if (ShopManager.instance == null) return false;

        if (ShopManager.instance.mainShopPanel != null && ShopManager.instance.mainShopPanel.activeInHierarchy)
            return true;

        if (ShopManager.instance.gunUpgradesPanel != null && ShopManager.instance.gunUpgradesPanel.activeInHierarchy)
            return true;

        if (ShopManager.instance.playerUpgradesPanel != null && ShopManager.instance.playerUpgradesPanel.activeInHierarchy)
            return true;

        return false;
    }

    bool IsSettingsOpen()
    {
        // Check if SettingsMenu exists and its panel is active
        if (settingsMenu != null)
        {
            return settingsMenu.IsSettingsOpen();
        }
        return false;
    }

    public void PauseGame()
    {
        if (isPaused) return;

        if (IsAnyShopPanelOpen())
        {
            Debug.Log("Cannot pause while shop is open");
            return;
        }

        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        AudioListener.pause = true;
    }

    public void ResumeGame()
    {
        if (!isPaused) return;

        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        AudioListener.pause = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        EnemyAI.totalKills = 0;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Debug.Log("Going to main menu");
        Time.timeScale = 1f;
        AudioListener.pause = false;
        EnemyAI.totalKills = 0;

        SceneManager.LoadScene("MainMenu");
    }
}