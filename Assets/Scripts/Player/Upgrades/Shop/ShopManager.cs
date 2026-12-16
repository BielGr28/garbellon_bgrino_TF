using UnityEngine;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{    
    public UpgradesList upgradesList;
    [SerializeField] LevelXPManager playerXP;
    [SerializeField] PlayerController playerController;
    [SerializeField] WeaponController weaponController;
    private ResourceManager resourceManager;

    [Header("SHOP ITEMS COMPOENENTS")]
    [SerializeField] private ItemCardManager[] cardsShop;
    public List<Upgrades> WeaponsInShop;
    public Upgrades weaponTierUp;


    void Awake()
    {
        upgradesList = GameObject.FindGameObjectWithTag("UpgradesContainer").GetComponentInChildren<UpgradesList>();
        playerXP = GameObject.Find("LevelManager").GetComponent<LevelXPManager>();
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<PlayerController>();
        weaponController = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<WeaponController>();
        resourceManager = GameObject.Find("ResourceManager").GetComponent<ResourceManager>();
    }

    public void SetShopItems()
    {
        
        List<Upgrades> availableShopUpgrades = new List<Upgrades>();

        for (int i = 0; i < upgradesList.ShopUpgrades.Count; i++)
        {
            if(upgradesList.ShopUpgrades[i].unlockLevel <= playerXP.currentLevel)
            {
                availableShopUpgrades.Add(upgradesList.ShopUpgrades[i]);
            }
        }

        //ShopHolders.Count = 3
        //int 0, 1, 2
        //Fill only the first 2 items.
        for(int i = 0; i < 2; i++)
        {
            int randomUpgrade = Random.Range(0,availableShopUpgrades.Count-1);
            Debug.Log(randomUpgrade);
            Upgrades upgradeItem = availableShopUpgrades[randomUpgrade];
            ItemCardManager currentItem = cardsShop[i];

            currentItem.InitializeCard(upgradeItem); //Sets card values
            availableShopUpgrades.RemoveAt(randomUpgrade);
        }

        //Sets the last ShopHolder object.
        SetWeaponToGet(cardsShop[^1]);

    }

    void SetWeaponToGet(ItemCardManager lastShopItem)
    {
        int randomWeapon = Random.Range(0,WeaponsInShop.Count);
        BuyWeapon selectedWeapon = (BuyWeapon)WeaponsInShop[randomWeapon];
        string selectedWeaponName = selectedWeapon.weaponToGet.GetComponentInChildren<Weapon>().WeaponName;
        Debug.Log($"Shop Weapon {selectedWeaponName}");

        Upgrades finalItem;

        if(selectedWeaponName.Equals(weaponController.weapon.WeaponName))
        {
           finalItem = weaponTierUp;
        } 
        else
        {
            if(weaponController.WeaponsList[1].GetComponentInChildren<Weapon>(true) != null &&
                selectedWeaponName.Equals(weaponController.WeaponsList[1].GetComponentInChildren<Weapon>(true).WeaponName))
            {
                finalItem = weaponTierUp;
            }
            else
            {
                finalItem = selectedWeapon;
            }
        }
        lastShopItem.InitializeCard(finalItem); //Sets card values       
    }

    public void ChooseShopItem(ItemCardManager choosenCard)
    {
        Upgrades choosenUpgrade = choosenCard.currentUpgrade;

        if(resourceManager.TotalRunCoins() >= choosenUpgrade.shopCost)
        {
            //ITEM BOUGHT SUCCESSFULLY
            resourceManager.ResetCoins(choosenUpgrade.shopCost);
            choosenCard.OnItemPurchased();//Disables item button interaction
            //GameObject.Find("StoreManager").GetComponent<StoreManager>().CloseStore();

            switch(choosenUpgrade.upgradeType)
            {
                case UpgradeType.CurrentWepon:
                    choosenUpgrade.UpgradeCurrentWeapon(weaponController.weapon);
                break;

                case UpgradeType.Player:
                    choosenUpgrade.UpgradePlayer(playerController);
                break;

                case UpgradeType.Weapons:
                    choosenUpgrade.UpgradeAllWeapons(weaponController);
                break;

                case UpgradeType.WeaponInShop:
                    choosenUpgrade.UpgradeAllWeapons(weaponController);
                break;
            }
        }
    }
}
