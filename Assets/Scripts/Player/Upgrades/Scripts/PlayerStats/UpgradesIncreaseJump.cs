using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/Increase Jump")]
public class UpgradesIncreaseJump : Upgrades
{
    [SerializeField] private float JumpIncrease;
    
    public override void UpgradeAllWeapons(WeaponController weaponController)
    {}

    public override void UpgradeCurrentWeapon(Weapon upgradeWeapon)
    {}

    public override void UpgradePlayer(PlayerController playerController)
    {
        float value = playerController.JumpHeight * JumpIncrease;
        playerController.JumpHeight = Mathf.Max(UPGRADES_LIMITS.MAX_JUMP, playerController.JumpHeight + value);
        Debug.Log(playerController.JumpHeight);
    }
}
