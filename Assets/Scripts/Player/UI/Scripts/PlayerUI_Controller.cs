using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerUI_Controller : MonoBehaviour
{
    [SerializeField] InputActionAsset _inputActions;
    private InputAction _pauseAction;
    [SerializeField] GameObject pauseMenu;
    [SerializeField] AudioSource gameMusic;
    private GameObject player;
    [Header("Set Event UI On Pause")]
    [SerializeField] private List<GameObject> eventUI;
    private List<GameObject> savedUI = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _pauseAction = InputSystem.actions.FindAction("Esc");
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if(_pauseAction.WasPressedThisFrame() && !StoreManager.isStoreOpened)
        {
            PauseMenu();
        }   
    }

    //Handels Pause Menu.
    public void PauseMenu()
    {
        pauseMenu.SetActive(!pauseMenu.activeSelf);
        CheckForEventUI();

        //Enable or Dissable Menu and player controllers.
        if(pauseMenu.activeSelf == true)
        {
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            gameMusic.Pause();
            player.GetComponent<PlayerController>().enabled = false;
            player.GetComponent<CameraController>().enabled = false;
            player.GetComponentInChildren<WeaponController>().enabled = false;
        }
        else
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            gameMusic.UnPause();
            player.GetComponent<PlayerController>().enabled = true;
            player.GetComponent<CameraController>().enabled = true;
            player.GetComponentInChildren<WeaponController>().enabled = true; 
        }
    }

    private void CheckForEventUI()
    {
        if(pauseMenu.activeSelf)
        {
            foreach(GameObject ui in eventUI)
            {
                if(ui.activeSelf && ui!=null)
                {
                    ui.SetActive(false);
                    savedUI.Add(ui);
                }
            }
        }
        else
        {
            foreach(GameObject ui in savedUI)
            {
                if(ui!=null)
                {
                    ui.SetActive(true);
                }
            }
            savedUI.Clear();
        }
    }
}
