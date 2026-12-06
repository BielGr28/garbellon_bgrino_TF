using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/Increase Damage_DecreaseFR")]
public class UpgradeIncreaseDamage_DecreaseFR : Upgrades
{

    [SerializeField] float DamageIncrease;
    [SerializeField] float FRDecrease;

    public override void UpgradeAllWeapons(WeaponController weaponController)
    {}

    public override void UpgradeCurrentWeapon(Weapon upgradeWeapon)
    {
        //Increase Damage
        upgradeWeapon.Damage *= DamageIncrease;
        
        //Decrease FR
        float frValue = upgradeWeapon.FireRate * FRDecrease;
        upgradeWeapon.FireRate += frValue; 
    }

    public override void UpgradePlayer(PlayerController playerController)
    {}
}
