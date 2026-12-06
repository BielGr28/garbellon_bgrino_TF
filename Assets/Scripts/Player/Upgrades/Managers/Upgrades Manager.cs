using System.Collections.Generic;
using UnityEngine;

public class UpgradesManager : MonoBehaviour
{
    [SerializeField] private LevelXPManager _playerXp;
    public WeaponController weaponController;
    public WeaponGeneralUpgrades specialAbilities;
    public PlayerController playerController;
    //public WeaponGeneralUpgrades weaponsGeneral;
    public UpgradesList upgradesList;
    public List<Upgrades> PlayerUpgrades;

    [SerializeField] private ItemCardManager[] cards;


    void Awake()
    {
        upgradesList = GameObject.FindGameObjectWithTag("UpgradesContainer").GetComponentInChildren<UpgradesList>();
        _playerXp = GameObject.Find("LevelManager").GetComponentInChildren<LevelXPManager>();
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<PlayerController>();
        weaponController = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<WeaponController>();
        specialAbilities = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<WeaponGeneralUpgrades>();
    }

    public void ChooseAbility(ItemCardManager choosenCard)
    {
       Upgrades choosenUpgrade = choosenCard.currentUpgrade;

        switch(choosenUpgrade.upgradeType)
        {
            case UpgradeType.CurrentWepon:
                //choosenUpgrade.EspecialWeaponEffect(weaponController.CurrentWeapon.GetComponent<WeaponGeneral_Script>());
                choosenUpgrade.UpgradeCurrentWeapon(weaponController.weapon);
            break;

             case UpgradeType.Player:
                choosenUpgrade.UpgradePlayer(playerController);
            break;

            case UpgradeType.Weapons:
                choosenUpgrade.UpgradeAllWeapons(weaponController);
            break;
        }

        /*UpgradesUI.SetActive(false); 

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;

        Time.timeScale = 1.0f;
        weaponController.canShoot = true;*/
    }

    public void ShowUpgradesUI()
    {
        SetRandomUpgrade();
        //UpgradesUI.SetActive(true);
    }


    //Choose between all upgrades available without repeating;
    public void SetRandomUpgrade()
    {
        //Create an editable List of upgrades.
        List<Upgrades> availableUpgrades = new List<Upgrades>();

        //Fill player unlocked upgrades list.        
        for(int i = 0;  i < upgradesList.LevelUpUpgrades.Count; i++)
        {
            //Check upgrade level and if its already on players list.
            if(upgradesList.LevelUpUpgrades[i].unlockLevel <= _playerXp.currentLevel && !PlayerUpgrades.Contains(upgradesList.LevelUpUpgrades[i]))
            {
                PlayerUpgrades.Add(upgradesList.LevelUpUpgrades[i]);
            }
        }

        //Fill the list with all the available upgrades.
        for (int i = 0; i < PlayerUpgrades.Count; i++)
        {
            //Check if an Upgrade gives player a Special Effect they already have.
            Upgrades upgradeToList = PlayerUpgrades[i];
            if(upgradeToList.name.Contains("SP_"))
            {
                U_GetEspecialAbility special = (U_GetEspecialAbility)upgradeToList;
                //If player already has the ability, we jump to the next Upgrade.
                if(specialAbilities.playerSpecials.Contains(special.specialAbility))
                {
                    Debug.Log($"Has {upgradeToList.name}, return.");
                    continue;
                }
            }
            
            availableUpgrades.Add(PlayerUpgrades[i]);
            Debug.Log($"Added {PlayerUpgrades[i].name}, Current Length: {availableUpgrades.Count}");
        }
        
        //Fill the UI elements with a random Upgrade.
        for (var i = 0; i < cards.Length; i++)
        {
            int randomUpgrade = Random.Range(0,availableUpgrades.Count-1);

            Upgrades upgradeItem = availableUpgrades[randomUpgrade];

            cards[i].InitializeCard(upgradeItem); 
           
            
            //Remove the chosen upgrade from the editable list to avoid repeating them; 
            availableUpgrades.RemoveAt(randomUpgrade);
        }
    }

}
