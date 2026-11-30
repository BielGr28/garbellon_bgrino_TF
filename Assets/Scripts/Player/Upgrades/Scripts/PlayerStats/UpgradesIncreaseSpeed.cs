using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/Increase Player Speed")]
public class UpgradesIncreaseSpeed : Upgrades
{
    [SerializeField] private float SpeedIncrease;
    public override void UpgradeAllWeapons(WeaponController weaponController)
    {}

    public override void UpgradeCurrentWeapon(Weapon upgradeWeapon)
    {}

    public override void UpgradePlayer(PlayerController playerController)
    {
        float walkValue = playerController.MoveSpeed * SpeedIncrease;
        float sprintValue = playerController.SprintSpeed * SpeedIncrease;

        playerController.MoveSpeed = Mathf.Max(UPGRADES_LIMITS.MAX_WALK, playerController.MoveSpeed + walkValue);
        playerController.SprintSpeed = Mathf.Max(UPGRADES_LIMITS.MAX_SPRINT, playerController.SprintSpeed + sprintValue);

        Debug.Log(playerController.MoveSpeed + " / " + playerController.SprintSpeed);
    }
}
