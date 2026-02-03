using TMPro;
using UnityEngine;

public class CharacterShopUI : MonoBehaviour
{
    [Header("Player Upgrade Texts")]
    public TMP_Text healthText;
    public TMP_Text speedText;
    public TMP_Text staminaText;

    [Header("Player References")]
    public PlayerHealth playerHealth;
    public PlayerController playerController;

    void Update()
    {
        // Only update if the player upgrades panel is active
        if (ShopManager.instance == null || !ShopManager.instance.playerUpgradesPanel.activeInHierarchy)
            return;

        var shop = ShopManager.instance;

        if (playerHealth == null || playerController == null)
            return;

        // Update health upgrade info
        int totalHealthIncrease = shop.GetHealthUpgradeLevel() * 20;
        healthText.text = $"Max health: {playerHealth.maxHealth:F0} (+{totalHealthIncrease}) | " +
                  $"Level: {shop.GetHealthUpgradeLevel() + 1} | " +
                  $"<color=yellow>Cost: {shop.GetHealthUpgradeCostText()}</color>";

        // Update speed upgrade info
        float speedBonusPercent = (shop.GetSpeedUpgradeLevel() * 8f);
        speedText.text = $"Move Speed: {playerController.moveSpeed:F1} (+{speedBonusPercent:F0}%) | " +
                 $"Level: {shop.GetSpeedUpgradeLevel() + 1} | " +
                 $"<color=yellow>Cost: {shop.GetSpeedUpgradeCostText()}</color>";

        // Update stamina upgrade info
        int totalStaminaIncrease = shop.GetStaminaUpgradeLevel() * 25;
        staminaText.text = $"Max Stamina: {playerController.maxStamina:F0} (+{totalStaminaIncrease}) | " +
                   $"Level: {shop.GetStaminaUpgradeLevel() + 1} | " +
                   $"<color=yellow>Cost: {shop.GetStaminaUpgradeCostText()}</color>";
    }
}