using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager instance;

    [Header("Player References")]
    public Gun playerGun;
    public PlayerController playerController;
    public PlayerHealth playerHealth;
    public BoneManager boneManager;

    [Header("Shop Panels")]
    public GameObject mainShopPanel;
    public GameObject gunUpgradesPanel;
    public GameObject playerUpgradesPanel;

    [Header("Wave Manager Reference")]
    public WaveManager waveManager;

    private bool isShopOpen = false;

    // Gun Upgrade levels
    private int damageUpgradeLevel = 0;
    private int fireRateUpgradeLevel = 0;
    private int reloadSpeedUpgradeLevel = 0;
    private int magSizeUpgradeLevel = 0;

    // Player Upgrade levels
    private int healthUpgradeLevel = 0;
    private int speedUpgradeLevel = 0;
    private int staminaUpgradeLevel = 0;

    // Gun Cost scaling arrays
    private int[] damageCosts = { 100, 175, 280, 360, 500 };
    private int[] fireRateCosts = { 110, 185, 290, 550 };
    private int[] reloadCosts = { 65, 140, 220 };
    private int[] magSizeCosts = { 85, 150, 250, 375 };

    // Player Cost scaling arrays
    private int[] healthCosts = { 100, 195, 265, 390, 510 }; // Increasing costs for health
    private int[] speedCosts = { 110, 220, 315, 445, 600 };   // Increasing costs for speed
    private int[] staminaCosts = { 110, 225, 330, 500 };     // Costs for stamina

    // Gun Max levels
    public bool IsDamageMaxed() => damageUpgradeLevel >= damageCosts.Length;
    public bool IsFireRateMaxed() => fireRateUpgradeLevel >= fireRateCosts.Length;
    public bool IsReloadMaxed() => reloadSpeedUpgradeLevel >= reloadCosts.Length;
    public bool IsMagSizeMaxed() => magSizeUpgradeLevel >= magSizeCosts.Length;

    // Player Max levels
    public bool IsHealthMaxed() => healthUpgradeLevel >= healthCosts.Length;
    public bool IsSpeedMaxed() => speedUpgradeLevel >= speedCosts.Length;
    public bool IsStaminaMaxed() => staminaUpgradeLevel >= staminaCosts.Length;

    // Gun Cost getters
    public int GetDamageUpgradeCost() => damageUpgradeLevel < damageCosts.Length ? damageCosts[damageUpgradeLevel] : -1;
    public int GetFireRateUpgradeCost() => fireRateUpgradeLevel < fireRateCosts.Length ? fireRateCosts[fireRateUpgradeLevel] : -1;
    public int GetReloadUpgradeCost() => reloadSpeedUpgradeLevel < reloadCosts.Length ? reloadCosts[reloadSpeedUpgradeLevel] : -1;
    public int GetMagSizeUpgradeCost() => magSizeUpgradeLevel < magSizeCosts.Length ? magSizeCosts[magSizeUpgradeLevel] : -1;

    // Player Cost getters
    public int GetHealthUpgradeCost() => healthUpgradeLevel < healthCosts.Length ? healthCosts[healthUpgradeLevel] : -1;
    public int GetSpeedUpgradeCost() => speedUpgradeLevel < speedCosts.Length ? speedCosts[speedUpgradeLevel] : -1;
    public int GetStaminaUpgradeCost() => staminaUpgradeLevel < staminaCosts.Length ? staminaCosts[staminaUpgradeLevel] : -1;

    // Gun Cost text getters
    public string GetDamageUpgradeCostText() => IsDamageMaxed() ? "MAxED" : GetDamageUpgradeCost().ToString();
    public string GetFireRateUpgradeCostText() => IsFireRateMaxed() ? "MAxED" : GetFireRateUpgradeCost().ToString();
    public string GetReloadUpgradeCostText() => IsReloadMaxed() ? "MAxED" : GetReloadUpgradeCost().ToString();
    public string GetMagSizeUpgradeCostText() => IsMagSizeMaxed() ? "MAxED" : GetMagSizeUpgradeCost().ToString();

    // Player Cost text getters
    public string GetHealthUpgradeCostText() => IsHealthMaxed() ? "MAxED" : GetHealthUpgradeCost().ToString();
    public string GetSpeedUpgradeCostText() => IsSpeedMaxed() ? "MAxED" : GetSpeedUpgradeCost().ToString();
    public string GetStaminaUpgradeCostText() => IsStaminaMaxed() ? "MAxED" : GetStaminaUpgradeCost().ToString();

    // Gun Level getters
    public int GetDamageUpgradeLevel() => damageUpgradeLevel;
    public int GetFireRateUpgradeLevel() => fireRateUpgradeLevel;
    public int GetReloadUpgradeLevel() => reloadSpeedUpgradeLevel;
    public int GetMagSizeUpgradeLevel() => magSizeUpgradeLevel;

    // Player Level getters
    public int GetHealthUpgradeLevel() => healthUpgradeLevel;
    public int GetSpeedUpgradeLevel() => speedUpgradeLevel;
    public int GetStaminaUpgradeLevel() => staminaUpgradeLevel;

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
        // Safely close all panels with null checks
        if (mainShopPanel != null) mainShopPanel.SetActive(false);
        if (gunUpgradesPanel != null) gunUpgradesPanel.SetActive(false);
        if (playerUpgradesPanel != null) playerUpgradesPanel.SetActive(false);
    }

    private void Update()
    {
        // Add null check for waveManager
        if (waveManager == null) return;

        
    }



    // NEW: Called automatically by WaveManager between waves
    public void OpenMainShopAutomatically()
    {
        if (waveManager != null && waveManager.waveInProgress)
        {
            Debug.Log("Cannot open shop - wave in progress");
            return;
        }

        if (mainShopPanel == null)
        {
            Debug.LogError("MainShopPanel reference is missing!");
            return;
        }

        isShopOpen = true;
        mainShopPanel.SetActive(true);
        if (gunUpgradesPanel != null) gunUpgradesPanel.SetActive(false);
        if (playerUpgradesPanel != null) playerUpgradesPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f; // Pause game during shop

        Debug.Log("Shop opened automatically between waves");
    }

    // New method to open only the main shop panel (not sub-panels)
    public void OpenMainShopOnly()
    {
        if (waveManager.waveInProgress) return;

        isShopOpen = true;
        mainShopPanel.SetActive(true);
        gunUpgradesPanel.SetActive(false);
        playerUpgradesPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    
    public void ToggleShop()
    {
        if (waveManager != null && waveManager.waveInProgress)
        {
            Debug.Log("Cannot open shop - wave in progress");
            return;
        }

        isShopOpen = !isShopOpen;

        if (isShopOpen)
        {
            OpenMainShopAutomatically();
        }
        else
        {
            CloseAllPanels();
        }
    }

    // new method to completely close the shop (for when starting next wave)
    public void CloseShopCompletely()
    {
        isShopOpen = false;
        if (mainShopPanel != null) mainShopPanel.SetActive(false);
        if (gunUpgradesPanel != null) gunUpgradesPanel.SetActive(false);
        if (playerUpgradesPanel != null) playerUpgradesPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
    }


    // CloseAllPanels method to not always hide everything:
    public void CloseAllPanels()
    {
        // Only completely close shop if we're not just switching between panels
        bool shouldCloseShop = true;

        // If any shop panel is still active, don't fully close the shop
        if ((mainShopPanel != null && mainShopPanel.activeInHierarchy) ||
            (gunUpgradesPanel != null && gunUpgradesPanel.activeInHierarchy) ||
            (playerUpgradesPanel != null && playerUpgradesPanel.activeInHierarchy))
        {
            shouldCloseShop = false;
        }

        if (shouldCloseShop)
        {
            isShopOpen = false;
            if (mainShopPanel != null) mainShopPanel.SetActive(false);
            if (gunUpgradesPanel != null) gunUpgradesPanel.SetActive(false);
            if (playerUpgradesPanel != null) playerUpgradesPanel.SetActive(false);

            // Only unlock cursor and resume time if we're completely closing the shop
            if (waveManager == null || !waveManager.waveInProgress)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                Time.timeScale = 1f;
            }
        }
        else
        {
            // We're just switching panels, keep shop open
            isShopOpen = true;
        }
    }

    // Button methods for main shop menu
    public void OpenGunUpgrades()
    {
        if (gunUpgradesPanel == null || mainShopPanel == null) return;

        
        gunUpgradesPanel.SetActive(true);
        mainShopPanel.SetActive(false);

        // Keep shop state as open
        isShopOpen = true;
    }

    public void OpenPlayerUpgrades()
    {
        if (playerUpgradesPanel == null || mainShopPanel == null) return;

        playerUpgradesPanel.SetActive(true);
        mainShopPanel.SetActive(false);

        // Keeping shop state as open
        isShopOpen = true;
    }


    // Back button method for all sub-panels
    public void BackToMainShop()
    {

        if (gunUpgradesPanel != null) gunUpgradesPanel.SetActive(false);
        if (playerUpgradesPanel != null) playerUpgradesPanel.SetActive(false);
        if (mainShopPanel != null) mainShopPanel.SetActive(true);

        isShopOpen = true;
    }

    public bool IsShopOpen() => isShopOpen;

    // ========== GUN UPGRADES ==========
    public void BuyGunDamageUpgrade()
    {
        if (IsDamageMaxed()) return;

        int cost = GetDamageUpgradeCost();
        if (boneManager.currentBones >= cost)
        {
            boneManager.currentBones -= cost;
            boneManager.RefreshUI();
            playerGun.damage *= 1.1f;
            damageUpgradeLevel++;
            Debug.Log($"Damage upgraded to level {damageUpgradeLevel}! New damage: {playerGun.damage:F1}");
        }
        else
        {
            Debug.Log("Not enough Bones!");
        }
    }

    public void BuyGunFireRateUpgrade()
    {
        if (IsFireRateMaxed()) return;

        int cost = GetFireRateUpgradeCost();
        if (boneManager.currentBones >= cost)
        {
            boneManager.currentBones -= cost;
            boneManager.RefreshUI();
            playerGun.fireRate *= 1.1f;
            fireRateUpgradeLevel++;
            Debug.Log($"Fire Rate upgraded to level {fireRateUpgradeLevel}! New fireRate: {playerGun.fireRate:F1}");
        }
    }

    public void BuyGunReloadUpgrade()
    {
        if (IsReloadMaxed()) return;

        int cost = GetReloadUpgradeCost();
        if (boneManager.currentBones >= cost)
        {
            boneManager.currentBones -= cost;
            boneManager.RefreshUI();
            playerGun.reloadDuration *= 0.9f;
            reloadSpeedUpgradeLevel++;
            Debug.Log($"Reload upgraded to level {reloadSpeedUpgradeLevel}! New reload duration: {playerGun.reloadDuration:F2}s");
        }
    }

    public void BuyGunMagSizeUpgrade()
    {
        if (IsMagSizeMaxed()) return;

        int cost = GetMagSizeUpgradeCost();
        if (boneManager.currentBones >= cost)
        {
            boneManager.currentBones -= cost;
            boneManager.RefreshUI();
            playerGun.maxBullets += 5;
            playerGun.currentBullets = playerGun.maxBullets;
            magSizeUpgradeLevel++;
            Debug.Log($"Magazine Size upgraded to level {magSizeUpgradeLevel}! New maxBullets: {playerGun.maxBullets}");
        }
    }

    // ========== PLAYER UPGRADES ==========
    public void BuyHealthUpgrade()
    {
        if (IsHealthMaxed()) return;

        int cost = GetHealthUpgradeCost();
        if (boneManager.currentBones >= cost)
        {
            boneManager.currentBones -= cost;
            boneManager.RefreshUI();

            // Increase max health by 20
            float healthIncrease = 20f;
            playerHealth.maxHealth += healthIncrease;
            playerHealth.currentHealth += healthIncrease; // Also heal the player

            // Call the method to update the health number text
            playerHealth.OnMaxHealthIncreased();

            healthUpgradeLevel++;
            Debug.Log($"Health upgraded to level {healthUpgradeLevel}! New max health: {playerHealth.maxHealth}");
        }
        else
        {
            Debug.Log("Not enough Bones for health upgrade!");
        }
    }

    public void BuySpeedUpgrade()
    {
        if (IsSpeedMaxed()) return;

        int cost = GetSpeedUpgradeCost();
        if (boneManager.currentBones >= cost)
        {
            boneManager.currentBones -= cost;
            boneManager.RefreshUI();

            // Increase movement speed by 8%
            playerController.moveSpeed *= 1.08f;
            speedUpgradeLevel++;
            Debug.Log($"Speed upgraded to level {speedUpgradeLevel}! New move speed: {playerController.moveSpeed:F1}");
        }
        else
        {
            Debug.Log("Not enough Bones for speed upgrade!");
        }
    }

    // Method called by the Start Next Wave button
    public void StartNextWave()
    {
        if (waveManager != null)
        {
            // Close the shop COMPLETELY before starting the wave
            CloseShopCompletely();

            // Then start the next wave
            waveManager.OnStartNextWaveButton();
        }
    }

    public void BuyStaminaUpgrade()
    {
        if (IsStaminaMaxed()) return;

        int cost = GetStaminaUpgradeCost();
        if (boneManager.currentBones >= cost)
        {
            boneManager.currentBones -= cost;
            boneManager.RefreshUI();

            // Increase max stamina by 25 (instead of run multiplier)
            float staminaIncrease = 25f;
            playerController.UpgradeStamina(staminaIncrease);

            staminaUpgradeLevel++;
            Debug.Log($"Stamina upgraded to level {staminaUpgradeLevel}! New max stamina: {playerController.maxStamina}");
        }
        else
        {
            Debug.Log("Not enough Bones for stamina upgrade!");
        }
    }
}