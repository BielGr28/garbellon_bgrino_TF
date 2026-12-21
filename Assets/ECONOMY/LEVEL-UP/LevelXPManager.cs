using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class LevelXPManager : MonoBehaviour
{
    [Header("Level References")]
    public int currentLevel = 1;
    [SerializeField] private int xpToLevelUp = 10; //Saves the amount of xp needed to lvl-up
    [SerializeField] float xpLvlMultiplier = 1.2f;
    [Header ("Components")]
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private UpgradesManager upgradesManager;
    [SerializeField] private GameObject playerHpBanner;
    [SerializeField] private GameObject playerWeaponBanner;
    [Header("UI")]
    [SerializeField] private GameObject levelMenu;
    [SerializeField] private GameObject playerCoinBanner;  //In-game coin display
    [SerializeField] private GameObject playerXPBanner; //In-game xp display bar
    [SerializeField] private TextMeshProUGUI currentLvlText;
    [SerializeField] private TextMeshProUGUI currentXPText;
    [SerializeField] private Slider gameXPSlider;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private GameObject sniperZoom;
    [Header("General Refs")]
    [SerializeField] private GameObject player;


    void Awake()
    {
        levelMenu.SetActive(false);
        //player = GameObject.FindGameObjectWithTag("Player");
    }
    void Update()
    {
        LevelUp();
        DisplayLvlUI();

        Debug.Log("Cursor: " + Cursor.lockState);
    }

    void LevelUp()
    {
        if(resourceManager.TotalRunXP() >= xpToLevelUp)
        {
            currentLevel++; //Lvl increase
            resourceManager.ResetXP(xpToLevelUp); //resets current xp based on lvl
            xpToLevelUp = Mathf.RoundToInt(xpToLevelUp * xpLvlMultiplier); //xp to lvl multiplier
            
            player.GetComponent<PlayerHealth>().maxHealth += 5;
            player.GetComponent<PlayerHealth>().currentHealth += 5;
            player.GetComponent<PlayerHealth>().UpdateUI();

            upgradesManager.SetRandomUpgrade();
            StartCoroutine(OpenLvlUpMenu());
        }
    }

    void DisplayLvlUI()
    {
        currentLvlText.text = "Level "+currentLevel; //Level 9
        currentXPText.text = resourceManager.TotalRunXP()+" / "+xpToLevelUp+"xp"; //15 / 42xp

        gameXPSlider.maxValue = xpToLevelUp; //Gets the bar scaling based on xp needed
        gameXPSlider.value = resourceManager.TotalRunXP(); //Moves slider bar based on xp gained
    }

    private IEnumerator OpenLvlUpMenu() //Called on level-up
    {
        yield return new WaitForSeconds(2f);
        
        //Visual
        Debug.Log("Menu Opened!");
        levelMenu.SetActive(true);
        playerCoinBanner.SetActive(false); 
        playerXPBanner.SetActive(false);

        if(!player.GetComponentInChildren<WeaponController>().isAimming)
        {
            Image[] images =  crosshair.GetComponentsInParent<Image>();
            foreach (Image img in images)
            {
                img.enabled = false;
            }     
        }
  
        playerHpBanner.SetActive(false); 
        playerWeaponBanner.SetActive(false); 

        //Logic
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        player.GetComponent<AudioSource>().Pause();
        player.GetComponent<PlayerController>().enabled = false;
        player.GetComponent<PlayerUI_Controller>().enabled = false;
        player.GetComponent<CameraController>().enabled = false;
        player.GetComponentInChildren<WeaponController>().weapon._audioSource.Pause();
        player.GetComponentInChildren<WeaponController>().enabled = false;
        
    }

    public void CloseLvlUpMenu() //Called from itemCard button comp.
    {
        //Visual
        Debug.Log("Menu Closed!");
        levelMenu.SetActive(false);
        playerCoinBanner.SetActive(true);
        playerXPBanner.SetActive(true);

        if(!player.GetComponentInChildren<WeaponController>().isAimming)
        {
            Image[] images =  crosshair.GetComponentsInParent<Image>();
            foreach (Image img in images)
            {
                img.enabled = true;
            }     
        }
        playerHpBanner.SetActive(true); 
        playerWeaponBanner.SetActive(true);

        //Logic
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        player.GetComponent<AudioSource>().UnPause();
        player.GetComponent<PlayerController>().enabled = true;
        player.GetComponent<PlayerUI_Controller>().enabled = true;
        player.GetComponent<CameraController>().enabled = true;
        player.GetComponentInChildren<WeaponController>().enabled = true;
        player.GetComponentInChildren<WeaponController>().weapon._audioSource.UnPause();
    }
}