using UnityEngine;
[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/AllWeapons/Special Abilities")]
public class U_GetEspecialAbility : Upgrades
{

    [SerializeField] public ESPECIALEFFECTS specialAbility;

    public override void UpgradeAllWeapons(WeaponController weaponController)
    {
       weaponController.generalUpgrades.playerSpecials.Add(specialAbility);
       weaponController.generalUpgrades.UpdateSPIcons(upgradeIcon);
    }

    public override void UpgradeCurrentWeapon(Weapon upgradeWeapon)
    {}

    public override void UpgradePlayer(PlayerController playerController)
    {}
}
