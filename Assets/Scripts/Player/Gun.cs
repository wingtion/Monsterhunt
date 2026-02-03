using System.Collections;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Gun Settings")]
    public Camera fpsCam;
    public float damage = 10f;
    public float range = 100f;
    public Transform muzzlePosition;
    public GameObject muzzleFlashPrefab;
    public GameObject impactEffect;

    [Header("Spray Settings")]
    public bool isAutomatic = true;
    public float fireRate = 600f;
    private float nextTimeToFire = 0f;
    private int shotsFired = 0;
    private float timeSinceLastShot = 0f;
    public float sprayResetTime = 0.5f;

    [Header("CSGO-style Recoil Pattern")]
    public AnimationCurve recoilPattern;
    public float maxRecoilY = 5f;
    public float maxRecoilX = 2f;
    public int accurateShots = 8;
    public float patternIntensity = 1f;

    [Header("Weapon Recoil")]
    public float weaponRecoilAmount = 1f;
    public float weaponReturnSpeed = 2f;
    private Vector3 weaponRecoilRotation = Vector3.zero;

    [Header("Ammo Settings")]
    public int maxBullets = 30;
    public int currentBullets;
    public float reloadDuration = 2f;
    private bool isReloading = false;

    [Header("Crosshair")]
    public RectTransform crosshair;
    public float crosshairSpread = 50f;
    public float crosshairReturnSpeed = 8f;
    private Vector2 originalCrosshairSize;

    [Header("Animator")]
    public Animator gunAnimator;

    [Header("Audio")]
    public AudioSource gunAudioSource;
    public AudioClip shootSound;
    public AudioClip reloadSound;
    private float reloadSoundTime = 0f;
    [Range(0f, 1f)] public float shootVolume = 1f;
    [Range(0f, 1f)] public float reloadVolume = 1f;

    private GameObject currentMuzzleFlash;
    private MouseLook mouseLook;

    [Header("Blood Effects")]
    public GameObject bloodEffectPrefab;
    public float bloodEffectDuration = 2f;
    public Vector3 bloodEffectOffset = new Vector3(0, 0, -0.01f); // Small offset to prevent z-fighting

    [Header("Headshot Settings")]
    public AudioClip headshotSound;
    [Range(0f, 1f)] public float hsVolume = 0.8f;
    private AudioSource playerAudio;


    void Start()
    {
        currentBullets = maxBullets;
        mouseLook = GetComponentInParent<MouseLook>();

        if (crosshair != null)
            originalCrosshairSize = crosshair.sizeDelta;

        playerAudio = GetComponent<AudioSource>();


        // Create a default recoil pattern if none is assigned
        if (recoilPattern == null || recoilPattern.length == 0)
        {
            recoilPattern = new AnimationCurve(
                new Keyframe(0, 0),
                new Keyframe(0.1f, 0.3f),
                new Keyframe(0.3f, 0.8f),
                new Keyframe(0.6f, 1f),
                new Keyframe(1f, 0.7f)
            );
        }
    }

    void Update()
    {
        // Skip all gun input if shop is open
        if (ShopManager.instance != null && ShopManager.instance.IsShopOpen() || Time.timeScale == 0f)
            return;

        
        // Reset spray pattern if player stops shooting
        if (Time.time - timeSinceLastShot > sprayResetTime && shotsFired > 0)
        {
            ResetSprayPattern();
        }

        // Manual reload
        if (Input.GetKeyDown(KeyCode.R) && currentBullets < maxBullets && !isReloading)
        {
            StartCoroutine(Reload());
        }

        // Automatic firing
        if (isAutomatic && Input.GetMouseButton(0))
        {
            if (Time.time >= nextTimeToFire && !isReloading)
            {
                Shoot();
                nextTimeToFire = Time.time + 60f / fireRate;
            }
        }
        // Single shot
        else if (!isAutomatic && Input.GetMouseButtonDown(0))
        {
            if (!isReloading)
                Shoot();
        }

        // Handle weapon recoil return
        weaponRecoilRotation = Vector3.Lerp(weaponRecoilRotation, Vector3.zero, weaponReturnSpeed * Time.deltaTime);
        transform.localRotation = Quaternion.Euler(weaponRecoilRotation);

        // Update crosshair
        UpdateCrosshair();
    }

    void PlayHeadshotSound()
    {
        if (headshotSound != null && playerAudio != null)
        {
            playerAudio.PlayOneShot(headshotSound,hsVolume);
        }
    }


    void Shoot()
    {
        if (currentBullets <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        currentBullets--;
        shotsFired++;
        timeSinceLastShot = Time.time;

        RaycastHit hit;

        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
        {
            // Check for HEAD FIRST
            if (hit.collider.CompareTag("Head"))
            {
                PlayHeadshotSound();

                EnemyAI enemy = hit.collider.GetComponentInParent<EnemyAI>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage * 2.5f); // headshot damage
                }
            }
            else
            {
                EnemyAI enemy = hit.collider.GetComponent<EnemyAI>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }

        }

        // Calculate spray pattern
        Vector3 sprayOffset = CalculateSprayPattern();

        // Apply camera recoil (affects where bullets go)
        ApplyCameraRecoil(sprayOffset);

        // Apply weapon visual recoil
        ApplyWeaponRecoil(sprayOffset);

        // Spread crosshair based on current spray intensity
        UpdateCrosshairSpread();

        // Play effects
        PlayShootEffects();

        // Calculate shot direction with spray pattern
        Vector3 shotDirection = CalculateShotDirection(sprayOffset);

        // Raycast for damage
        PerformRaycast(shotDirection);
    }

    Vector3 CalculateSprayPattern()
    {
        // First few shots are accurate
        if (shotsFired <= accurateShots)
        {
            return Vector3.zero;
        }

        // Calculate pattern progression (0 to 1)
        float patternProgress = Mathf.Clamp01((shotsFired - accurateShots) / 20f);

        // Get pattern from animation curve - POSITIVE values for upward recoil
        float patternY = recoilPattern.Evaluate(patternProgress) * maxRecoilY;
        float patternX = Mathf.Sin(patternProgress * Mathf.PI * 4f) * maxRecoilX;

        return new Vector3(patternX, patternY, 0) * patternIntensity;
    }

    void ApplyCameraRecoil(Vector3 sprayOffset)
    {
        // FIXED: Use POSITIVE vertical recoil to push camera UP
        float verticalRecoil = sprayOffset.y * 0.1f; // POSITIVE for upward recoil
        float horizontalRecoil = sprayOffset.x * 0.1f;

        // Apply to mouse look
        if (mouseLook != null)
        {
            mouseLook.AddRecoil(horizontalRecoil, verticalRecoil);
        }
    }

    void ApplyWeaponRecoil(Vector3 sprayOffset)
    {
        // FIXED: Weapon should also kick upwards (positive X rotation)
        weaponRecoilRotation += new Vector3(
            sprayOffset.y * 0.5f * weaponRecoilAmount, // POSITIVE for upward kick
            sprayOffset.x * 0.3f * weaponRecoilAmount,
            Random.Range(-0.1f, 0.1f) * weaponRecoilAmount
        );
    }

    Vector3 CalculateShotDirection(Vector3 sprayOffset)
    {
        Vector3 direction = fpsCam.transform.forward;

        // Convert spray offset from screen space to world space
        if (sprayOffset != Vector3.zero)
        {
            Vector3 screenCenter = fpsCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, range));

            // FIXED: Positive Y offset should make bullets go higher
            Vector3 sprayTarget = screenCenter +
                                fpsCam.transform.right * sprayOffset.x * 0.01f +
                                fpsCam.transform.up * sprayOffset.y * 0.01f; // POSITIVE Y for higher shots

            direction = (sprayTarget - fpsCam.transform.position).normalized;
        }

        return direction;
    }

    void UpdateCrosshairSpread()
    {
        if (crosshair == null) return;

        float sprayIntensity = Mathf.Clamp01(shotsFired / 15f);
        float currentSpread = Mathf.Lerp(originalCrosshairSize.x, originalCrosshairSize.x + crosshairSpread, sprayIntensity);
        crosshair.sizeDelta = new Vector2(currentSpread, currentSpread);
    }

    void PlayShootEffects()
    {
        // Play shoot animation
        if (gunAnimator != null)
            gunAnimator.SetTrigger("Shoot");

        // Play shoot sound
        if (gunAudioSource != null && shootSound != null)
            gunAudioSource.PlayOneShot(shootSound, shootVolume);

        // Muzzle flash
        if (muzzleFlashPrefab != null && muzzlePosition != null)
        {
            if (currentMuzzleFlash != null) Destroy(currentMuzzleFlash);
            currentMuzzleFlash = Instantiate(muzzleFlashPrefab, muzzlePosition.position, muzzlePosition.rotation, muzzlePosition);
            currentMuzzleFlash.transform.localScale = Vector3.one;

            ParticleSystem ps = currentMuzzleFlash.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
                Destroy(currentMuzzleFlash, ps.main.duration + ps.main.startLifetime.constantMax);
            }
            else
            {
                Destroy(currentMuzzleFlash, 2f);
            }
        }
    }

    void SpawnBloodEffect(Vector3 hitPoint, Vector3 hitNormal)
    {
        if (bloodEffectPrefab != null)
        {
            // Calculate the exact spawn position with a small offset to prevent z-fighting
            Vector3 spawnPosition = hitPoint + hitNormal * 0.01f;

            // Calculate rotation to make the blood effect face away from the surface
            Quaternion bloodRotation = Quaternion.LookRotation(hitNormal);

            // Spawn the blood effect at the exact hit point
            GameObject bloodEffect = Instantiate(bloodEffectPrefab, spawnPosition, bloodRotation);

            // Optional: Added some random variation to make it look more natural
            float randomScale = Random.Range(0.8f, 1.2f);
            bloodEffect.transform.localScale = Vector3.one * randomScale;

            // Optional: Random rotation around the hit normal for variation
            bloodEffect.transform.Rotate(0, 0, Random.Range(0, 360f));

            Destroy(bloodEffect, bloodEffectDuration);

            Debug.Log($"Blood effect spawned at: {hitPoint}");
        }
    }
    void PerformRaycast(Vector3 shotDirection)
    {
        RaycastHit hit;
        Vector3 hitPoint;

        if (Physics.Raycast(fpsCam.transform.position, shotDirection, out hit, range))
        {
            hitPoint = hit.point;


            EnemyAI enemy = hit.transform.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);

                // Spawn blood effect at the EXACT hit point with proper surface alignment
                SpawnBloodEffect(hit.point, hit.normal);
            }

            // Impact effect (for non-enemy surfaces)
            if (impactEffect != null && enemy == null)
            {
                GameObject impactGO = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impactGO, 1f);
            }
        }
        else
        {
            hitPoint = fpsCam.transform.position + shotDirection * range;
        }


    }

    void ResetSprayPattern()
    {
        shotsFired = 0;

        // Reset crosshair quickly
        if (crosshair != null)
        {
            crosshair.sizeDelta = originalCrosshairSize;
        }
    }

    void UpdateCrosshair()
    {
        if (crosshair == null) return;

        // Gradually return crosshair to original size when not shooting
        if (!Input.GetMouseButton(0) || isReloading)
        {
            float currentSize = Mathf.Lerp(crosshair.sizeDelta.x, originalCrosshairSize.x, crosshairReturnSpeed * Time.deltaTime);
            crosshair.sizeDelta = new Vector2(currentSize, currentSize);
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;
        ResetSprayPattern();

        // Play reload animation
        if (gunAnimator != null)
            gunAnimator.SetTrigger("Reload");

        // Play reload sound
        if (gunAudioSource != null && reloadSound != null)
        {

            gunAudioSource.time = reloadSoundTime;
            gunAudioSource.PlayOneShot(reloadSound, reloadVolume);

        }

        float reloadTimer = 0f;
        while (reloadTimer < reloadDuration)
        {
            // Pause if shop is open
            if (ShopManager.instance != null && ShopManager.instance.IsShopOpen())
            {
                if (gunAudioSource != null && gunAudioSource.isPlaying)
                {
                    reloadSoundTime = gunAudioSource.time;
                    gunAudioSource.Pause();
                }
                yield return null; // wait for next frame
            }
            else
            {
                // Resume sound if paused
                if (gunAudioSource != null && !gunAudioSource.isPlaying)
                    gunAudioSource.UnPause();

                reloadTimer += Time.deltaTime;
                yield return null;
            }
        }

        // Reload complete
        currentBullets = maxBullets;
        isReloading = false;
        reloadSoundTime = 0f;
    }

}