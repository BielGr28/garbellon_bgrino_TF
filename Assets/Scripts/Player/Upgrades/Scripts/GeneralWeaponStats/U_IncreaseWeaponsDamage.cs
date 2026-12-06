using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/AllWeapons/Increase Weapons Damage")]
public class U_IncreaseWeaponsDamage : Upgrades
{
    [SerializeField] private float DamageIncrease;

    public override void UpgradeAllWeapons(WeaponController weaponController)
    {   

        if(weaponController.generalUpgrades.damageMultiplier > 0.0f)
        {
            weaponController.generalUpgrades.damageMultiplier += DamageIncrease;
        }
        else
        {
            weaponController.generalUpgrades.damageMultiplier = DamageIncrease;
        }

        weaponController.UpdateAllWeaponsStats();
        
    }

    public override void UpgradeCurrentWeapon(Weapon upgradeWeapon)
    {}

    public override void UpgradePlayer(PlayerController playerController)
    {}
}
