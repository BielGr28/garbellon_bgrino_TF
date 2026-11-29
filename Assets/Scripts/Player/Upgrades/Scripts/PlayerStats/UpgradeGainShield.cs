using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/Gain Shield")]
public class UpgradeGainShield : Upgrades
{
    [SerializeField] private float percentage;

    public override void UpgradeAllWeapons(WeaponController weaponController)
    {}

    public override void UpgradeCurrentWeapon(Weapon upgradeWeapon)
    {}

    public override void UpgradePlayer(PlayerController playerController)
    {
        float shieldToGain = playerController._playerHealth.currentHealth * percentage;
        playerController._playerHealth.GainShield(shieldToGain);
    }
}
