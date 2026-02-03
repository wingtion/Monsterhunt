using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    [Header("UI References")]
    public Button playButton;
    public Button quitButton;
    public Button howToPlayButton;
    public TMP_InputField playerNameInput;

    [Header("Panels")]
    public GameObject howToPlayPanel;
    public GameObject mainMenuPanel;
    public GameObject leaderboardPanel;


    [Header("Settings")]
    public Button settingsButton;
    public SettingsMenu settingsMenu; // Reference to your SettingsMenu script

    void Start()
    {
        // Setup button listeners
        if (playButton != null)
            playButton.onClick.AddListener(PlayGame);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        if (howToPlayButton != null)
            howToPlayButton.onClick.AddListener(OpenHowToPlay);

        // Setup input field listener
        if (playerNameInput != null)
        {
            playerNameInput.onValueChanged.AddListener(OnNameInputChanged);

            // Load saved name if exists
            if (PlayerPrefs.HasKey("PlayerName"))
            {
                playerNameInput.text = PlayerPrefs.GetString("PlayerName");
            }
        }

        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);

        // Initial states
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);

        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(false);


        // Initial play button state
        UpdatePlayButtonState();

        // ensuring cursor is visible and unlocked in main menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // ensuring time scale is normal (in case coming from paused game)
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

 
    public void OpenSettings()
    {
        if (settingsMenu != null)
        {
            settingsMenu.OpenSettings();
        }
    }

    void OnNameInputChanged(string newText)
    {
        UpdatePlayButtonState();
    }

    void UpdatePlayButtonState()
    {
        if (playButton == null) return;

        bool hasValidName = !string.IsNullOrWhiteSpace(playerNameInput?.text);

        // Enable/disable button
        playButton.interactable = hasValidName;

        // Visual feedback - make button gray when disabled
        Image buttonImage = playButton.GetComponent<Image>();
        if (buttonImage != null)
        {
            buttonImage.color = hasValidName ? Color.white : new Color(0.7f, 0.7f, 0.7f, 0.5f);
        }

        // Update button text color
        TMP_Text buttonText = playButton.GetComponentInChildren<TMP_Text>();
        if (buttonText != null)
        {
            buttonText.color = hasValidName ? Color.white : new Color(1f, 1f, 1f, 0.5f);
        }
    }

    public void PlayGame()
    {

        Debug.Log("Starting game with cutscene...");

        // Save player name
        string playerName = playerNameInput.text.Trim();
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.Save();

        // Reset any static variables that need resetting
        EnemyAI.totalKills = 0;

        // Tell music manager to switch music immediately
        if (MusicManager.instance != null)
            MusicManager.instance.PlayGameMusic();

        // Load the game scene
        SceneManager.LoadScene("Game");
    }


    public void QuitGame()
    {
        Debug.Log("Quitting game...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OpenLeaderboard()
    {
        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(true);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
    }

    public void CloseLeaderboard()
    {
        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }



    public void OpenHowToPlay()
    {
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(true);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
    }

    public void CloseHowToPlay()
    {
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }
}