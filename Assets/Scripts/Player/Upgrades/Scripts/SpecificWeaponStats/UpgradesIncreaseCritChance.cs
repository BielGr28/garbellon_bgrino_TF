using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/Increase Crit Chance")]
public class UpgradesIncreaseCritChance : Upgrades
{

    [SerializeField] private float CRIncreasePercentage;

    public override void UpgradeAllWeapons(WeaponController weaponController)
    {}

    public override void UpgradeCurrentWeapon(Weapon upgradeWeapon)
    {
        float value = upgradeWeapon.CritChance * CRIncreasePercentage;

        //Cut fire rate to maximum
        upgradeWeapon.CritChance = Mathf.Min(UPGRADES_LIMITS.MAX_CRIT, upgradeWeapon.CritChance + value);;

        Debug.Log(upgradeWeapon.CritChance);
    }

    public override void UpgradePlayer(PlayerController playerController)
    {}
}
