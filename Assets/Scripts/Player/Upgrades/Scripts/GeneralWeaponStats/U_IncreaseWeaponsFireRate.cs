using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/AllWeapons/Increase Weapons Fire Rate")]
public class U_IncreaseWeaponsFireRate : Upgrades
{
    [SerializeField] private float FRIncrease;

    public override void UpgradeAllWeapons(WeaponController weaponController)
    {   

        if(weaponController.generalUpgrades.damageMultiplier > 0.0f)
        {
            weaponController.generalUpgrades.damageMultiplier += FRIncrease;
        }
        else
        {
            weaponController.generalUpgrades.damageMultiplier = FRIncrease;
        }

        weaponController.UpdateAllWeaponsStats();
        
    }

    public override void UpgradeCurrentWeapon(Weapon upgradeWeapon)
    {}

    public override void UpgradePlayer(PlayerController playerController)
    {}
}
