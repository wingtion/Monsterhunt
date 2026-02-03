using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject settingsPanel;
    public Slider sensitivitySlider;
    public TMP_Text sensitivityValueText;
    public Button backButton;

    [Header("References - Assign as Needed")]
    public PauseMenu pauseMenu; // For pause menu - ASSIGN THIS IN GAME SCENE

    [Header("Sensitivity Settings")]
    public float minSensitivity = 0.1f;
    public float maxSensitivity = 2.0f;
    public float defaultSensitivity = 0.6f;

    private MouseLook mouseLook;

    void Start()
    {
        // In Game scene, we ALWAYS have a player
        FindMouseLookInScene();

        // Setup button listeners
        if (backButton != null)
            backButton.onClick.AddListener(CloseSettings);

        // Setup slider
        if (sensitivitySlider != null)
        {
            sensitivitySlider.minValue = minSensitivity;
            sensitivitySlider.maxValue = maxSensitivity;

            // Load saved sensitivity or use default
            float savedSensitivity = PlayerPrefs.HasKey("MouseSensitivity")
                ? PlayerPrefs.GetFloat("MouseSensitivity")
                : defaultSensitivity;

            sensitivitySlider.value = savedSensitivity;
            sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);

            UpdateSensitivityText(savedSensitivity);
        }

        // Initially hide settings panel
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    void FindMouseLookInScene()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            mouseLook = player.GetComponentInChildren<MouseLook>();
            if (mouseLook == null)
            {
                Debug.LogWarning("MouseLook not found on player!");
            }
        }
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);

            // In Game scene, hide pause panel when opening settings
            if (pauseMenu != null && pauseMenu.pausePanel != null)
            {
                pauseMenu.pausePanel.SetActive(false);
            }

            // Update cursor for settings
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);

            // In Game scene, return to pause menu
            if (pauseMenu != null)
            {
                pauseMenu.ReturnToPauseMenuFromSettings();
            }

            // Save settings
            PlayerPrefs.Save();
        }
    }

    void OnSensitivityChanged(float value)
    {
        UpdateSensitivityText(value);

        // Apply sensitivity change
        if (mouseLook != null)
        {
            mouseLook.SetSensitivity(value);
        }

        PlayerPrefs.SetFloat("MouseSensitivity", value);
    }

    void UpdateSensitivityText(float value)
    {
        if (sensitivityValueText != null)
        {
            sensitivityValueText.text = value.ToString("F2");
        }
    }

    public bool IsSettingsOpen()
    {
        return settingsPanel != null && settingsPanel.activeInHierarchy;
    }

    public void ResetToDefaults()
    {
        if (sensitivitySlider != null)
        {
            sensitivitySlider.value = defaultSensitivity;
            PlayerPrefs.SetFloat("MouseSensitivity", defaultSensitivity);

            if (mouseLook != null)
                mouseLook.SetSensitivity(defaultSensitivity);

            UpdateSensitivityText(defaultSensitivity);
        }
    }
}