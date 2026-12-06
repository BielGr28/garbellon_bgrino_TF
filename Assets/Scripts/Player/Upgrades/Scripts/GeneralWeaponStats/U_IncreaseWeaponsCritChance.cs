using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/AllWeapons/Increase CritChance")]
public class U_IncreaseCritChance : Upgrades
{
    [SerializeField] private float CRIncrease;

    public override void UpgradeAllWeapons(WeaponController weaponController)
    {   

        if(weaponController.generalUpgrades.critChanceMultiplier > 0.0f)
        {
            weaponController.generalUpgrades.critChanceMultiplier += CRIncrease;

        }
        else
        {
            weaponController.generalUpgrades.critChanceMultiplier = CRIncrease;
        }

        weaponController.UpdateAllWeaponsStats();
        
        
    }

    public override void UpgradeCurrentWeapon(Weapon upgradeWeapon)
    {}

    public override void UpgradePlayer(PlayerController playerController)
    {}
}
