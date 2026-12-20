using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// MANAGES all store realated logic
/// </summary>

public class StoreManager : MonoBehaviour
{
    [Header("General Refs")]
    [SerializeField] private GameObject storeMenu;
    public static bool isStoreOpened;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private GameObject playerHpBanner;
    [SerializeField] private GameObject playerWeaponBanner;
    [SerializeField] private GameObject sniperZoom;

    [Header("Economy")]
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private TextMeshProUGUI storeCoinText; //Coin text specific for store menu
    [SerializeField] private GameObject playerCoinBanner;  //In-game coin display
    [SerializeField] private GameObject playerXPBanner; //In-game xp display bar


    void Awake()
    {
        storeMenu.SetActive(false);
        isStoreOpened = false;
    }

    void Update()
    {
        if(isStoreOpened)
        {
            UpdateCoinAmount();
        }
    }


    public void OpenStore()
    {
        //Visual
        Debug.Log("Store openned");
        storeMenu.SetActive(true);
        isStoreOpened = true;
        playerCoinBanner.SetActive(false); 
        playerXPBanner.SetActive(false);

        Image[] images =  crosshair.GetComponentsInParent<Image>();
        foreach (Image img in images)
        {
            img.enabled = false;
        } 
        sniperZoom.GetComponent<Image>().enabled = false;   
        //sniperZoom.SetActive(false);
        //crosshair.enabled = false;
        playerHpBanner.SetActive(false); 
        playerWeaponBanner.SetActive(false); 


        //Logic
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameObject.FindGameObjectWithTag("Player").GetComponent<AudioSource>().Pause();
        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().enabled = false;
        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerUI_Controller>().enabled = false;
        GameObject.FindGameObjectWithTag("Player").GetComponent<CameraController>().enabled = false;
        GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<WeaponController>().enabled = false;
    }

    public void CloseStore()
    {
        //Visual
        Debug.Log("Store closed");
        storeMenu.SetActive(false);
        isStoreOpened = false;

        playerCoinBanner.SetActive(true);
        playerXPBanner.SetActive(true);

        Image[] images =  crosshair.GetComponentsInParent<Image>();
        foreach (Image img in images)
        {
            img.enabled = true;
        }   
        //sniperZoom.GetComponent<Image>().enabled = true;//SetActive(true);
        //crosshair.enabled = true;
        playerHpBanner.SetActive(true); 
        playerWeaponBanner.SetActive(true); 


        //Logic
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        GameObject.FindGameObjectWithTag("Player").GetComponent<AudioSource>().UnPause();
        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().enabled = true;
        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerUI_Controller>().enabled = true;
        GameObject.FindGameObjectWithTag("Player").GetComponent<CameraController>().enabled = true;
        GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<WeaponController>().enabled = true;

    }

    void UpdateCoinAmount()
    {
        storeCoinText.text = resourceManager.TotalRunCoins().ToString();
    }
}
