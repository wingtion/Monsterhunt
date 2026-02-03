using UnityEngine;
using System.Collections;
using TMPro;

public class HelicopterCutscene : MonoBehaviour
{
    [Header("Helicopter Setup")]
    public GameObject helicopter;
    public GameObject rotor;

    [Header("Marker Points")]
    public Transform startPoint;
    public Transform approachPoint;
    public Transform hoverPoint;
    public Transform landingPoint;
    public Transform exitPoint;

    [Header("Player Reference")]
    public GameObject scenePlayer;

    [Header("Timing")]
    public float approachDuration = 3f;
    public float hoverDuration = 2f;
    public float landingDuration = 2f;
    public float rotorSpeed = 1000f;
    public float skipDelay = 2f; // How long before player can skip

    [Header("Camera Settings")]
    public Vector3 cameraOffset = new Vector3(-5f, 3f, -8f); // Single offset for all phases
    public float cameraFollowSpeed = 5f;

    [Header("Cameras")]
    public Camera cutsceneCamera;
    public Camera playerCamera;

    [Header("Audio Listeners")]
    public AudioListener cutsceneAudioListener; // Assign from cutscene camera
    public AudioListener playerAudioListener;   // Assign from player camera

    [Header("UI")]
    public GameObject skipText;

    [Header("Audio")]
    public AudioSource helicopterAudio;
    public AudioClip engineSound;
    public AudioClip landingSound;
    [Range(0f, 1f)] public float engineVolume = 0.7f;

    private bool isPlaying = false;
    private bool canSkip = false;

    void Start()
    {
        // Hide skip text
        if (skipText != null) skipText.SetActive(false);

        // Position helicopter
        helicopter.transform.position = startPoint.position;
        helicopter.transform.rotation = startPoint.rotation;

        // Hide player at start
        if (scenePlayer != null)
        {
            scenePlayer.SetActive(false);
        }
        else
        {
            Debug.LogError("Scene Player not assigned to HelicopterCutscene!");
        }

        if (scenePlayer != null) scenePlayer.GetComponentInChildren<Gun>().crosshair.gameObject.SetActive(false);

        // Setup cameras and audio listeners
        SetupAudioListeners();

        // Disable player controls during cutscene
        DisablePlayerControls();

        // Start cutscene
        StartCoroutine(PlayCutscene());

        // Enable skipping after delay
        StartCoroutine(EnableSkipAfterDelay());
    }

    IEnumerator EnableSkipAfterDelay()
    {
        yield return new WaitForSeconds(skipDelay);
        canSkip = true;

        if (skipText != null)
        {
            skipText.SetActive(true);
            Debug.Log("Skip enabled - Press SPACE to skip");
        }
    }

    void SetupAudioListeners()
    {
        // Disable player camera, enable cutscene camera
        if (playerCamera != null)
        {
            playerCamera.enabled = false;
            // Find or create player audio listener
            if (playerAudioListener == null)
            {
                playerAudioListener = playerCamera.GetComponent<AudioListener>();
                if (playerAudioListener == null)
                {
                    playerAudioListener = playerCamera.gameObject.AddComponent<AudioListener>();
                }
            }
            playerAudioListener.enabled = false; // Disable during cutscene
        }
        else
        {
            Debug.LogError("Player Camera not assigned!");
        }

        if (cutsceneCamera != null)
        {
            cutsceneCamera.enabled = true;
            // Set initial camera position
            cutsceneCamera.transform.position = startPoint.position + cameraOffset;
            cutsceneCamera.transform.LookAt(startPoint);

            // Find or create cutscene audio listener
            if (cutsceneAudioListener == null)
            {
                cutsceneAudioListener = cutsceneCamera.GetComponent<AudioListener>();
                if (cutsceneAudioListener == null)
                {
                    cutsceneAudioListener = cutsceneCamera.gameObject.AddComponent<AudioListener>();
                }
            }
            cutsceneAudioListener.enabled = true; // Enable during cutscene
        }
        else
        {
            Debug.LogError("Cutscene Camera not assigned!");
        }

        Debug.Log("Audio Listeners: Cutscene enabled, Player disabled");
    }

    void SwitchToPlayerCamera()
    {
        // Disable cutscene camera and its audio listener
        if (cutsceneCamera != null)
        {
            cutsceneCamera.enabled = false;
            if (cutsceneAudioListener != null)
                cutsceneAudioListener.enabled = false;
            Debug.Log("Cutscene camera and audio listener disabled");
        }

        // Enable player camera and its audio listener
        if (playerCamera != null)
        {
            playerCamera.enabled = true;
            if (playerAudioListener != null)
                playerAudioListener.enabled = true;
            Debug.Log("Player camera and audio listener enabled");
        }
        else
        {
            Debug.LogError("Player camera is null!");
        }
    }

    void Update()
    {
        // Spin rotor
        if (rotor != null && isPlaying)
        {
            rotor.transform.Rotate(Vector3.up, rotorSpeed * Time.deltaTime);
        }

        // Skip cutscene with SPACE BAR ONLY (when allowed)
        if (canSkip && isPlaying && Input.GetKeyDown(KeyCode.Space))
        {
            SkipCutscene();
        }
    }

    void SkipCutscene()
    {
        if (!isPlaying) return;

        Debug.Log("Cutscene skipped!");

        // Stop all coroutines including the cutscene and fadeout
        StopAllCoroutines();

        // Hide helicopter immediately
        helicopter.SetActive(false);

        // Stop helicopter sound immediately
        if (helicopterAudio != null && helicopterAudio.isPlaying)
        {
            helicopterAudio.Stop();
        }

        // Show player immediately at landing position
        if (scenePlayer != null)
        {
            scenePlayer.SetActive(true);
            scenePlayer.transform.position = landingPoint.position + new Vector3(2f, 0, 0);
            Debug.Log("Player shown immediately (skip)");
        }

        // End the cutscene
        ForceEndCutscene();

        //Tell WaveManager that cutscene was skipped
        WaveManager waveManager = FindObjectOfType<WaveManager>();
        if (waveManager != null)
        {
            waveManager.OnCutsceneSkipped();
        }
    }

    void ForceEndCutscene()
    {
        isPlaying = false;
        canSkip = false;

        // Switch cameras AND audio listeners
        SwitchToPlayerCamera();

        // Enable player controls
        EnablePlayerControls();

        if (scenePlayer != null) scenePlayer.GetComponentInChildren<Gun>().crosshair.gameObject.SetActive(true);

        // Hide skip text
        if (skipText != null) skipText.SetActive(false);

        Debug.Log("Cutscene skipped - Game starting immediately!");
    }

    IEnumerator PlayCutscene()
    {
        isPlaying = true;

        // Engine sound
        if (helicopterAudio != null && engineSound != null)
        {
            helicopterAudio.clip = engineSound;
            helicopterAudio.volume = engineVolume;
            helicopterAudio.loop = true;
            helicopterAudio.Play();
            Debug.Log("Helicopter engine sound started");
        }

        Debug.Log("Cutscene: Starting approach...");

        // 1. Approach
        yield return StartCoroutine(MoveHelicopter(approachPoint.position, approachPoint.rotation, approachDuration));

        // 2. Hover
        yield return new WaitForSeconds(hoverDuration);

        Debug.Log("Cutscene: Landing...");

        // 3. Land
        yield return StartCoroutine(MoveHelicopter(landingPoint.position, landingPoint.rotation, landingDuration));

        // Landing sound
        if (helicopterAudio != null && landingSound != null)
        {
            helicopterAudio.PlayOneShot(landingSound, 0.5f);
            Debug.Log("Landing sound played");
        }

        Debug.Log("Cutscene: Player exiting...");

        // 4. Show player
        ShowPlayer();

        // 5. END CUTSCENE HERE (when helicopter lands)
        EndCutscene();

        // 6. Helicopter flies away AFTER cutscene ends
        StartCoroutine(HelicopterFlyAway());
    }

    IEnumerator MoveHelicopter(Vector3 targetPos, Quaternion targetRot, float duration)
    {
        Vector3 startPos = helicopter.transform.position;
        Quaternion startRot = helicopter.transform.rotation;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = Mathf.SmoothStep(0f, 1f, t);

            helicopter.transform.position = Vector3.Lerp(startPos, targetPos, t);
            helicopter.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);

            // Update camera (smooth follow)
            UpdateCamera();

            yield return null;
        }
    }

    void UpdateCamera()
    {
        if (cutsceneCamera == null) return;

        // Fixed camera offset (no zooming)
        Vector3 targetPosition = helicopter.transform.position + cameraOffset;

        // Smooth movement
        cutsceneCamera.transform.position = Vector3.Lerp(
            cutsceneCamera.transform.position,
            targetPosition,
            cameraFollowSpeed * Time.deltaTime
        );

        // Smooth look at
        Vector3 direction = helicopter.transform.position - cutsceneCamera.transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        cutsceneCamera.transform.rotation = Quaternion.Slerp(
            cutsceneCamera.transform.rotation,
            targetRotation,
            cameraFollowSpeed * Time.deltaTime
        );
    }

    void ShowPlayer()
    {
        if (scenePlayer != null)
        {
            // Enable player
            scenePlayer.SetActive(true);

            // Position player near landing point
            scenePlayer.transform.position = landingPoint.position + new Vector3(2f, 0, 0);
            scenePlayer.transform.LookAt(helicopter.transform);

            Debug.Log("Player shown from scene");
        }
    }

    void DisablePlayerControls()
    {
        // Player is already hidden (SetActive(false)), so controls are disabled
        Debug.Log("Player controls disabled during cutscene");
    }

    void EnablePlayerControls()
    {
        if (scenePlayer != null)
        {
            PlayerController pc = scenePlayer.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.enabled = true;
                Debug.Log("Enabled PlayerController");
            }

            Gun gun = scenePlayer.GetComponentInChildren<Gun>();
            if (gun != null)
            {
                gun.enabled = true;
                Debug.Log("Enabled Gun");
            }

            MouseLook ml = scenePlayer.GetComponentInChildren<MouseLook>();
            if (ml != null)
            {
                ml.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                Debug.Log("Enabled MouseLook and locked cursor");
            }
        }
    }

    void EndCutscene()
    {
        isPlaying = false;
        canSkip = false;

        // Switch cameras AND audio listeners
        SwitchToPlayerCamera();

        // Enable player controls
        EnablePlayerControls();

        if (scenePlayer != null) scenePlayer.GetComponentInChildren<Gun>().crosshair.gameObject.SetActive(true);

        // Hide skip text
        if (skipText != null) skipText.SetActive(false);

        Debug.Log("Cutscene ended - Game starting! Helicopter will fly away in background.");
    }

    IEnumerator HelicopterFlyAway()
    {
        // Wait a moment after cutscene ends
        yield return new WaitForSeconds(1f);

        Debug.Log("Helicopter flying away in background...");

        // Fly to exit point
        Vector3 startPos = helicopter.transform.position;
        Quaternion startRot = helicopter.transform.rotation;
        float exitDuration = 4f;
        float elapsed = 0f;

        while (elapsed < exitDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / exitDuration;
            t = Mathf.SmoothStep(0f, 1f, t);

            helicopter.transform.position = Vector3.Lerp(startPos, exitPoint.position, t);
            helicopter.transform.rotation = Quaternion.Slerp(startRot, exitPoint.rotation, t);

            yield return null;
        }

        // Fade out engine sound
        if (helicopterAudio != null)
        {
            StartCoroutine(FadeOutAudio(helicopterAudio, 2f));
        }

        // Hide helicopter after it flies away
        yield return new WaitForSeconds(2f);
        helicopter.SetActive(false);

        Debug.Log("Helicopter gone!");
    }

    IEnumerator FadeOutAudio(AudioSource audioSource, float duration)
    {
        float startVolume = audioSource.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
            yield return null;
        }

        audioSource.Stop();
        Debug.Log("Helicopter engine sound stopped");
    }
}