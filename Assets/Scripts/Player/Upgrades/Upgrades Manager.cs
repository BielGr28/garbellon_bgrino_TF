using System.Collections.Generic;
using UnityEngine;

public class UpgradesManager : MonoBehaviour
{   
    [Header("XP UPGRADES COMPONENTS")]
    //[SerializeField] private LevelXPManager _playerXp;
    //[SerializeField] private ItemCardManager[] cards;
    [SerializeField] PlayerXP_Script _playerXp;
    public WeaponController weaponController;
    public PlayerController playerController;
    //public WeaponGeneralUpgrades weaponsGeneral;
    public UpgradesList upgradesList;
    public List<Upgrades> PlayerUpgrades;

    public List<XPSO_Holder> UpgradesHolders;
    [SerializeField] GameObject UpgradesUI;

 

    void Awake()
    {
        upgradesList = GameObject.FindGameObjectWithTag("UpgradesContainer").GetComponentInChildren<UpgradesList>();
        _playerXp = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<PlayerXP_Script>();
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<PlayerController>();
        weaponController = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<WeaponController>();
    }
    /*
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }*/

    public void ChooseAbility(XPSO_Holder choosenCard /*ItemCardManager choosenCard*/)
    {
        Upgrades choosenUpgrade = choosenCard.upgrade;
        //Upgrades choosenUpgrade = choosenCard.currentUpgrade;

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

        UpgradesUI.SetActive(false); 

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;

        Time.timeScale = 1.0f;
        weaponController.canShoot = true;
    }

    public void ShowUpgradesUI()
    {
        SetRandomUpgrade();
        //PlayerUpgrades.Clear();
        UpgradesUI.SetActive(true);
    }




    //Choose between all upgrades available without repeating;
    void SetRandomUpgrade()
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

        //Fill the UI elements with a random Upgrade.
        for (var i = 0; i < UpgradesHolders.Count; i++)
        {
            
           // List<Upgrades> playerPossibleUpgrades =
            int randomUpgrade = Random.Range(0,availableUpgrades.Count-1);
            //Debug.Log($"Available Upgrades: {availableUpgrades.Count} || Random Number {randomUpgrade}");
            XPSO_Holder currentUpgrade =  UpgradesHolders[i];
            Upgrades upgradeItem = availableUpgrades[randomUpgrade];

            //cards[i].InitializeCard(upgradeItem)
            currentUpgrade.upgrade = upgradeItem;
            currentUpgrade.upgradeTitle.text = upgradeItem.upgradeName;
            currentUpgrade.upgradeDescription.text = upgradeItem.upgradeDescription;
            //currentUpgrade.upgradeIcon = upgradeItem.upgradeIcon;

            //Remove the chosen upgrade from the editable list to avoid repeating them.
            availableUpgrades.RemoveAt(randomUpgrade);
            //Debug.Log("Upgrades Count: " + i);
        }
    }    

    
    
}
