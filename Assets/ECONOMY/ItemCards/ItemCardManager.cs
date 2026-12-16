using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum CardSource
{
    Shop,
    Levelup
}

public class ItemCardManager : MonoBehaviour
{
    [Header("ItemCard Components")]
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;
    [SerializeField] private RawImage icon;
    [SerializeField] private RawImage rarityFrame;
    [SerializeField] private TMP_Text cost;
    [Header("References")]
    [SerializeField] private Button interactButton;
    [SerializeField] private Sprite[] rarityPrefabs; //sprite container
    [HideInInspector] public Upgrades currentUpgrade;
    private LevelXPManager levelXP;
    public CardSource currentCardSource;


    void Awake()
    {
        levelXP = GameObject.Find("LevelManager").GetComponent<LevelXPManager>();
    }

    void Start()
    {
        //Sets close function
        if(currentCardSource == CardSource.Levelup)
        {
            interactButton.onClick.AddListener(levelXP.CloseLvlUpMenu);
        }
    }

    public void InitializeCard(Upgrades data)
    {
        Debug.Log("Card Initialized");
        currentUpgrade = data;

        //item info
        title.text = data.upgradeName;
        description.text = data.upgradeDescription;
        icon.texture = data.upgradeIcon.texture;

        //price
        if(currentCardSource == CardSource.Shop)
        {
            cost.text = data.shopCost.ToString();
        }
        else if (currentCardSource == CardSource.Levelup)
        {
            cost.transform.parent.gameObject.SetActive(false);
        }

        interactButton.interactable = true;

        //visual
        icon.color = Color.white;
        title.color = Color.white;
        description.color = Color.white;
        cost.color = Color.black;

        UpdateRarityFrame();
    }

    public void OnItemPurchased() //Disable interaction on buy
    {
        interactButton.interactable = false;

        icon.color = Color.gray;
        title.color = Color.gray;
        description.color = Color.gray;
        cost.color = Color.gray;
    }

    private void UpdateRarityFrame()
    {
        switch(currentUpgrade.upgradeRarity)
        {
            case UpgradeRarity.Common:
            rarityFrame.texture = rarityPrefabs[0].texture;
            break;

            case UpgradeRarity.Uncommon:
            rarityFrame.texture = rarityPrefabs[1].texture;
            break;

            case UpgradeRarity.Rare:
            rarityFrame.texture = rarityPrefabs[2].texture;
            break;

            case UpgradeRarity.Epic:
            rarityFrame.texture = rarityPrefabs[3].texture;
            break;

            case UpgradeRarity.Legendary:
            rarityFrame.texture = rarityPrefabs[4].texture;
            break;
        }
    }
}
