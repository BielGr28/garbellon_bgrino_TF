using System.Collections.Generic;
using UnityEngine;

public class UpgradesManager : MonoBehaviour
{
    [SerializeField] private LevelXPManager _playerXp;
    public WeaponController weaponController;
    public PlayerController playerController;
    //public WeaponGeneralUpgrades weaponsGeneral;
    public UpgradesList upgradesList;
    public List<Upgrades> PlayerUpgrades;

    public List<XPSO_Holder> UpgradesHolders;
    //[SerializeField] GameObject UpgradesUI;
    [SerializeField] private ItemCardManager[] cards;


    void Awake()
    {
        upgradesList = GameObject.FindGameObjectWithTag("UpgradesContainer").GetComponentInChildren<UpgradesList>();
        _playerXp = GameObject.Find("LevelManager").GetComponentInChildren<LevelXPManager>();
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<PlayerController>();
        weaponController = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<WeaponController>();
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

        //Fill the list with all the Upgrades with the same or lower level than the player.
        for(int i = 0;  i < upgradesList.LevelUpUpgrades.Count; i++)
        {
            //Check upgrade level and if its already on players list.
            if(upgradesList.LevelUpUpgrades[i].unlockLevel <= _playerXp.currentLevel && !PlayerUpgrades.Contains(upgradesList.LevelUpUpgrades[i]))
            {
                //availableUpgrades.Add(upgradesList.LevelUpUpgrades[i]);
                PlayerUpgrades.Add(upgradesList.LevelUpUpgrades[i]);
            }
        }
        for (int i = 0; i < PlayerUpgrades.Count; i++)
        {
            availableUpgrades.Add(PlayerUpgrades[i]);
        }
        
        Debug.Log($"Holders Count: {UpgradesHolders.Count}  || availableUpgrades Count: {availableUpgrades.Count}");
        //Fill the UI elements with a random Upgrade.
        for (var i = 0; i < UpgradesHolders.Count; i++)
        {
            int randomUpgrade = Random.Range(0,availableUpgrades.Count-1);

            //XPSO_Holder currentUpgrade =  UpgradesHolders[i];
            Upgrades upgradeItem = availableUpgrades[randomUpgrade];

            cards[i].InitializeCard(upgradeItem);
            
            //Remove the chosen upgrade from the editable list to avoid repeating them.
            availableUpgrades.RemoveAt(randomUpgrade);
            Debug.Log("Upgrades Count: " + i);
        }
    }     
}
