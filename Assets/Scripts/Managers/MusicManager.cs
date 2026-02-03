using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    [Header("Music Tracks")]
    public AudioClip mainMenuMusic;
    public AudioClip gameMusic;

    [Header("Volume Settings")]
    [Range(0f, 1f)] public float mainMenuVolume = 0.7f;
    [Range(0f, 1f)] public float gameMusicVolume = 0.7f;

    private AudioSource audioSource;
    private string currentScene;

    private void Awake()
    {
        
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // Create audio source for music only
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;

        // Set initial volume based on starting scene
        audioSource.volume = mainMenuVolume;
    }

    private void Start()
    {
        // Play main menu music when starting
        PlayMainMenuMusic();

        // Listen for scene changes
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string newScene = scene.name;

        // Change music based on scene
        if (newScene == "MainMenu")
        {
            PlayMainMenuMusic();
        }
        else if (newScene == "Game") 
        {
            PlayGameMusic();
        }
    }

    public void PlayMainMenuMusic()
    {
        if (mainMenuMusic != null && audioSource.clip != mainMenuMusic)
        {
            audioSource.Stop();
            audioSource.clip = mainMenuMusic;
            audioSource.volume = mainMenuVolume; // Set main menu volume
            audioSource.Play();
            Debug.Log("Playing main menu music");
        }
        else if (audioSource.clip == mainMenuMusic)
        {
            // Update volume if already playing main menu music
            audioSource.volume = mainMenuVolume;
        }
    }

    public void PlayGameMusic()
    {
        if (gameMusic != null && audioSource.clip != gameMusic)
        {
            audioSource.Stop();
            audioSource.clip = gameMusic;
            audioSource.volume = gameMusicVolume; // Set game music volume
            audioSource.Play();
            Debug.Log("Playing game music");
        }
        else if (audioSource.clip == gameMusic)
        {
            // Update volume if already playing game music
            audioSource.volume = gameMusicVolume;
        }
    }

    public void StopMusic()
    {
        audioSource.Stop();
    }

    // Set main menu volume (and update if currently playing)
    public void SetMainMenuVolume(float volume)
    {
        mainMenuVolume = Mathf.Clamp01(volume);
        if (currentScene == "MainMenu" && audioSource.clip == mainMenuMusic)
        {
            audioSource.volume = mainMenuVolume;
        }
    }

    // Set game music volume (and update if currently playing)
    public void SetGameMusicVolume(float volume)
    {
        gameMusicVolume = Mathf.Clamp01(volume);
        if (currentScene == "Game" && audioSource.clip == gameMusic)
        {
            audioSource.volume = gameMusicVolume;
        }
    }

    // Get current volumes
    public float GetMainMenuVolume()
    {
        return mainMenuVolume;
    }

    public float GetGameMusicVolume()
    {
        return gameMusicVolume;
    }

    private void OnDestroy()
    {
        // Clean up
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}