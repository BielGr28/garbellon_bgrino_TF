using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/HealFullHp")]
public class UpgradeHealFullHP : Upgrades
{
    public override void UpgradeAllWeapons(WeaponController weaponController)
    {}

    public override void UpgradeCurrentWeapon(Weapon upgradeWeapon)
    {}

    public override void UpgradePlayer(PlayerController playerController)
    {
        
        playerController._playerHealth.GainHealth(playerController._playerHealth.maxHealth);
    }
}
