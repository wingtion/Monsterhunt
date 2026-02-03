using TMPro;
using UnityEngine;

public class GunShopUI : MonoBehaviour
{
    public TMP_Text damageText;
    public TMP_Text fireRateText;
    public TMP_Text reloadText;
    public TMP_Text magText;

    void Update()
    {
        if (ShopManager.instance == null) return;

        var shop = ShopManager.instance;
        var gun = shop.playerGun;

        if (gun == null) return;


        damageText.text = $"Damage: {gun.damage:F1} | Level: {shop.GetDamageUpgradeLevel() + 1} | " +
                  $"<color=yellow>Cost: {shop.GetDamageUpgradeCostText()}</color>";

        fireRateText.text = $"Fire Rate: {gun.fireRate:F1} | Level: {shop.GetFireRateUpgradeLevel() + 1} | " +
                            $"<color=yellow>Cost: {shop.GetFireRateUpgradeCostText()}</color>";

        reloadText.text = $"Reload: {gun.reloadDuration:F2}s | Level: {shop.GetReloadUpgradeLevel() + 1} | " +
                          $"<color=yellow>Cost: {shop.GetReloadUpgradeCostText()}</color>";

        magText.text = $"Magazine: {gun.maxBullets} | Level: {shop.GetMagSizeUpgradeLevel() + 1} | " +
                       $"<color=yellow>Cost: {shop.GetMagSizeUpgradeCostText()}</color>";

    }
}