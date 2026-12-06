using UnityEngine;
[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/Increase Stomp Damage")]
public class UpgradesIncreaseStomp : Upgrades
{
    [SerializeField] float stompIncrease;
    public override void UpgradeAllWeapons(WeaponController weaponController)
    {}

    public override void UpgradeCurrentWeapon(Weapon upgradeWeapon)
    {}

    public override void UpgradePlayer(PlayerController playerController)
    {
        playerController.StompDamage *= stompIncrease;
        Debug.Log(playerController.StompDamage);
    }

}
