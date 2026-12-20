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


    void Awake()
    {
        levelMenu.SetActive(false);
    }
    void Update()
    {
        LevelUp();
        DisplayLvlUI();
    }

    void LevelUp()
    {
        if(resourceManager.TotalRunXP() >= xpToLevelUp)
        {
            currentLevel++; //Lvl increase
            resourceManager.ResetXP(xpToLevelUp); //resets current xp based on lvl
            xpToLevelUp = Mathf.RoundToInt(xpToLevelUp * xpLvlMultiplier); //xp to lvl multiplier
            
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

        Image[] images =  crosshair.GetComponentsInParent<Image>();
        foreach (Image img in images)
        {
            img.enabled = false;
        }    
        //crosshair.enabled = false;
        playerHpBanner.SetActive(false); 
        playerWeaponBanner.SetActive(false);
        // /sniperZoom.SetActive(false); 

        //Logic
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        GameObject.FindGameObjectWithTag("Player").GetComponent<AudioSource>().Pause();
        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().enabled = false;
        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerUI_Controller>().enabled = false;
        GameObject.FindGameObjectWithTag("Player").GetComponent<CameraController>().enabled = false;
        GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<WeaponController>().weapon._audioSource.Pause();
        GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<WeaponController>().enabled = false;
        
    }

    public void CloseLvlUpMenu() //Called from itemCard button comp.
    {
        //Visual
        Debug.Log("Menu Closed!");
        levelMenu.SetActive(false);
        playerCoinBanner.SetActive(true);
        playerXPBanner.SetActive(true);

        Image[] images =  crosshair.GetComponentsInParent<Image>();
        foreach (Image img in images)
        {
            img.enabled = true;
        }
       // crosshair.enabled = true;
        playerHpBanner.SetActive(true); 
        playerWeaponBanner.SetActive(true);
        //sniperZoom.SetActive(true); 

        //Logic
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        GameObject.FindGameObjectWithTag("Player").GetComponent<AudioSource>().UnPause();
        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().enabled = true;
        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerUI_Controller>().enabled = true;
        GameObject.FindGameObjectWithTag("Player").GetComponent<CameraController>().enabled = true;
        GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<WeaponController>().enabled = true;
        GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<WeaponController>().weapon._audioSource.UnPause();
    }
}