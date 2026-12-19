using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

//ATTACH TO PLAYER 

public class InteractionManager : MonoBehaviour
{

    [Header("Interaction Settings")]
    [SerializeField] private InputActionAsset _inputActions;
    private InputAction _interactAction;
    [SerializeField] private float distance = 3f;
    [SerializeField] private LayerMask mask;
    private Camera cam;

    [Header("Interactable references")]
    [SerializeReference] private TextMeshProUGUI promptText;
    [SerializeReference] private StoreManager storeManager;
    [SerializeField] private ShopManager shopManager;
    

    void Awake()
    {
        cam = Camera.main;
        promptText = GameObject.Find("Prompt_text").GetComponent<TextMeshProUGUI>();
        storeManager = GameObject.Find("StoreManager").GetComponent<StoreManager>();
        _interactAction = InputSystem.actions.FindAction("Interact");
    }

    void Update()
    {
        StoreInteraction();
    }

    void StoreInteraction()
    {
        promptText.text = string.Empty; //Resets prompt text

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hitInfo;

        if(Physics.Raycast(ray, out hitInfo, distance, mask))
        {
            if(hitInfo.collider.GetComponent<Interactable>() != null) //checks if is interactable and its a store
            {
                promptText.text =  hitInfo.collider.GetComponent<Interactable>().promptMessage;
                
                if(StoreManager.isStoreOpened == false && _interactAction.WasPressedThisFrame())
                {
                    WeaponController weaponController =  GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<WeaponController>();
                    if(weaponController.isAimming)
                    {
                        weaponController.weapon.Special();
                    }
                    storeManager.OpenStore();
                }
                else if (StoreManager.isStoreOpened == true && _interactAction.WasPressedThisFrame())
                {
                    storeManager.CloseStore();
                }
            }
        }
    }

}
