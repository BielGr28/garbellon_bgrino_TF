using UnityEngine;

//Adds weapon bought into players inventory.
[CreateAssetMenu(fileName = "Weapon In Shop", menuName ="Weapon/Buy Weapon")]
public class BuyWeapon : Upgrades
{   
    //Weapon to be bought.
    public GameObject weaponToGet;

    public override void UpgradeAllWeapons(WeaponController weaponController)
    {
        Transform weponSlot;
        //Firts check if player has 1 or 2 weapons.
        if(weaponController.SecondWeapon.GetComponentInChildren<Weapon>(true) != null)
        {
            //If player has 2 wapons.
            
            //Save current weapon object.
            Transform[] objects = weaponController.WeaponsList[0].GetComponentsInChildren<Transform>();            

            //Instantiate The New Weapon in the 1st slot.
            weponSlot = weaponController.CurrentWeapon.transform;
            GameObject instant = GameObject.Instantiate(weaponToGet,weponSlot.position,weponSlot.rotation,weponSlot);

            //Remove current weapon
            Destroy(objects[1].gameObject);

            //Set new weapon UI and Apply Multipliers.
            weaponController.weapon = instant.GetComponentInChildren<Weapon>();
            weaponController.generalUpgrades.AppplyMultipliers(weaponController.weapon);
            weaponController.UpdateUI();
            weaponController.weapon.UpdateWeaponUI(weaponController.weapon.CurrentAmmo);            
        }
        else
        {   
            //If player only has 1 weapon we spawn the new weapon in the second slot.

            //Get the second slot Transform.
            weponSlot = weaponController.SecondWeapon.transform;  
            GameObject instant = GameObject.Instantiate(weaponToGet,weponSlot.position,weponSlot.rotation,weponSlot);
            
            //Apply Multipliers and Updtae UI
            weaponController.SecondWeapon.SetActive(true);
            weaponController.generalUpgrades.AppplyMultipliers(instant.GetComponentInChildren<Weapon>(true));
            weaponController.UpdateUI();
            weaponController.SecondWeapon.SetActive(false);  
        }
        
    }

    public override void UpgradeCurrentWeapon(Weapon upgradeWeapon)
    {}

    public override void UpgradePlayer(PlayerController playerController)
    {}
}
