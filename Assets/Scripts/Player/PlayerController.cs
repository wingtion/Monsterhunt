using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float runMultiplier = 1.8f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Stamina System")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaDrainRate = 20f;
    public float staminaRegenRate = 15f;
    public float staminaRegenDelay = 1.5f;
    private float staminaRegenTimer = 0f;
    public Slider staminaSlider;
    public TMP_Text staminaNumberText; 

    [Header("Animator")]
    public Animator gunAnimator;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip footstepClip;
    public AudioClip jumpClip;
    public AudioClip outOfBreathClip;
    [Range(0f, 1f)] public float footstepVolume = 1f;
    [Range(0f, 1f)] public float jumpVolume = 1f;
    [Range(0f, 1f)] public float outOfBreathVolume = 1f;

    [Header("Step Timing")]
    public float walkStepRate = 0.6f;
    public float runStepRate = 0.3f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private float stepTimer = 0f;
    private bool isRunning = false;
    private bool canSprint = true;
    private bool playedOutOfBreath = false;

    [Header("Flashlight")]
    public Light flashlight;
    private bool isFlashlightOn = true;
    public AudioClip flashlightClick;
    [Range(0f, 1f)] public float flashLightSwitchSound = 1f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        currentStamina = maxStamina;
        UpdateStaminaUI();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // Already I have that in MouseLook, but good in Player too

        // Skip all player input if shop is open
        if (ShopManager.instance != null && ShopManager.instance.IsShopOpen())
            return;

        bool shopOpen = ShopManager.instance != null && ShopManager.instance.IsShopOpen();

        // Ground check
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // Movement input
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Running logic with stamina
        bool wantsToRun = Input.GetKey(KeyCode.LeftShift) && z > 0 && canSprint && currentStamina > 0;
        isRunning = wantsToRun && currentStamina > 0;

        float currentSpeed = isRunning ? moveSpeed * runMultiplier : moveSpeed;

        // Handle stamina
        HandleStamina();

        // Movement
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * currentSpeed * Time.deltaTime);

        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            if (jumpClip != null && audioSource != null)
                audioSource.PlayOneShot(jumpClip, jumpVolume);
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Animation parameters
        float speedPercent = Mathf.Clamp01(new Vector2(x, z).magnitude);
        gunAnimator.SetFloat("Speed", speedPercent);
        gunAnimator.SetBool("isRunning", isRunning);

        // Footstep sound
        HandleFootsteps(x, z, isRunning);

        // Toggle flashlight
        if (Input.GetKeyDown(KeyCode.F))
        {
            isFlashlightOn = !isFlashlightOn;
            if (flashlight != null && audioSource != null)
            {
                audioSource.PlayOneShot(flashlightClick,flashLightSwitchSound);
                flashlight.enabled = isFlashlightOn;

            }
        }
    }

    void HandleStamina()
    {
        // Safety check: If current stamina is 0 but we have max stamina, reset sprint ability
        if (currentStamina <= 0f && maxStamina > 0f)
        {
            canSprint = false;
        }

        if (isRunning)
        {
            currentStamina -= staminaDrainRate * Time.deltaTime;
            currentStamina = Mathf.Max(currentStamina, 0f);
            staminaRegenTimer = 0f;

            if (currentStamina <= 0f && canSprint)
            {
                canSprint = false;
                playedOutOfBreath = false;

                if (outOfBreathClip != null && audioSource != null && !playedOutOfBreath)
                {
                    audioSource.PlayOneShot(outOfBreathClip, outOfBreathVolume);
                    playedOutOfBreath = true;
                }
            }
        }
        else
        {
            staminaRegenTimer += Time.deltaTime;

            if (staminaRegenTimer >= staminaRegenDelay && currentStamina < maxStamina)
            {
                currentStamina += staminaRegenRate * Time.deltaTime;
                currentStamina = Mathf.Min(currentStamina, maxStamina);

                if (currentStamina >= maxStamina * 0.1f)
                {
                    canSprint = true;
                }
            }
        }

        UpdateStaminaUI();
    }

    void UpdateStaminaUI()
    {
        if (staminaSlider != null)
        {
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = currentStamina;
        }

        UpdateStaminaNumberText();
    }

    void UpdateStaminaNumberText()
    {
        if (staminaNumberText != null)
        {
            staminaNumberText.text = $"{currentStamina:F0}/{maxStamina:F0}";
        }
    }

    void HandleFootsteps(float x, float z, bool isRunning)
    {
        if (isGrounded && new Vector2(x, z).magnitude > 0.1f && footstepClip != null)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.PlayOneShot(footstepClip, footstepVolume);
                stepTimer = isRunning ? runStepRate : walkStepRate;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    // Method to upgrade stamina (called from ShopManager)
    public void UpgradeStamina(float amount)
    {
        maxStamina += amount;
        currentStamina = maxStamina; // Refill stamina on upgrade

        // RESET sprint ability when upgrading stamina
        canSprint = true;
        playedOutOfBreath = false;

        UpdateStaminaUI();

        Debug.Log($"Stamina upgraded! New max: {maxStamina}, Current: {currentStamina}, Can Sprint: {canSprint}");
    }
}