using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{   
    //[SerializeField] private InputActionAsset _inputActions;
    //private InputAction _debugAction;
    private PlayerController _playerController;
    private WeaponController _weaponController;
    private CameraController _cameraController;
    private PlayerUI_Controller _playerUI;
    [SerializeField] private LevelXPManager _playerXP;
    [SerializeField] GameObject DeathPanel;
    [SerializeField] AudioSource GameMusic;

    [Header("PLAYER HEALTH ELEMENTS")]
    public float currentHealth;
    public float maxHealth;
    public float chipHpSpeed = 2f;
    public float lerpHealthTimer;
    private float hitTimer;
    private float hitDuration =0.75f;
    private float hitFade = 4.0f;
    [SerializeField] Image healthBarFr;
    [SerializeField] Image healthBarBck;
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] Image hitImage;
    public Color greenHealth;
    public Color orangeHealth;
    public Color redHealth;
    public Color gainHealthColor;
    public Color loseHealthColor;
    //public Color 

    [Header("PLAYER SHIELD ELEMENTS")]
    public float currentShield;
    [SerializeField] Image shieldBar;
    [SerializeField] TextMeshProUGUI shieldText;


    private void Awake() 
    {
        Time.timeScale = 1.0f;
       // _debugAction = InputSystem.actions.FindAction("Debugger");
        _playerController = GetComponent<PlayerController>();
        _playerUI = GetComponent<PlayerUI_Controller>();
        _cameraController = GetComponent<CameraController>();
        _weaponController = GetComponentInChildren<WeaponController>();

        hitImage.color = new Color(hitImage.color.r,hitImage.color.g,hitImage.color.b,0);

        UpdateUI();
    } 
    void Update()
    {
        HealthUIModify();
    }
    public void TakeDamage(float damage)
    {   
        if(currentShield > 0.0f)
        {
            currentShield -= damage;
            if(currentShield <= 0.0f)
            {
                currentHealth -= Mathf.Abs(currentShield);
            }
        }
        else
        {
            if(damage >= currentHealth)
            {
                currentHealth = 0.0f;
                Die();
            }
            else
            {
                hitTimer = 0;
                hitImage.color = new Color(hitImage.color.r,hitImage.color.g,hitImage.color.b,1);
                currentHealth -= damage;
                currentHealth = Mathf.Ceil(currentHealth);
            }
            lerpHealthTimer = 0f;
        }
        UpdateUI();
        
    }

    public void GainHealth(float healthToGain)
    {
        float totalHealthSum = currentHealth + healthToGain;
        if(totalHealthSum >= maxHealth)
        {
            currentHealth = maxHealth;
        }
        else
        {
            currentHealth = totalHealthSum;
        }
        lerpHealthTimer = 0f;
        UpdateUI();
    }

    public void GainShield(float shieldToGain)
    {
        currentShield += shieldToGain;
        UpdateUI();
    }

    public void HealthUIModify()
    {
        //Health bar
        float fillFront = healthBarFr.fillAmount;
        float fillBack = healthBarBck.fillAmount;
        float health = currentHealth / maxHealth;

        if(fillBack > health)
        {
            healthBarFr.fillAmount = health;
            healthBarBck.color = loseHealthColor;
            lerpHealthTimer += Time.deltaTime;
            float percentComplete = lerpHealthTimer/chipHpSpeed;
            percentComplete *= percentComplete; //Ease in effect
            healthBarBck.fillAmount = Mathf.Lerp(fillBack,health,percentComplete);
        }

        if(fillFront < health)
        {
            healthBarBck.color = gainHealthColor;
            healthBarBck.fillAmount = health;
            lerpHealthTimer += Time.deltaTime;
            float percentComplete = lerpHealthTimer/chipHpSpeed;
            percentComplete *= percentComplete; //Ease in effect
            healthBarFr.fillAmount = Mathf.Lerp(fillFront,healthBarBck.fillAmount, percentComplete);
        }

        //Hit Image
        if(hitImage.color.a > 0)
        {
            hitTimer+= Time.deltaTime;
            if(hitTimer > hitDuration)
            {
                float tempAlfa = hitImage.color.a;
                tempAlfa -= Time.deltaTime * hitFade;
                hitImage.color = new Color(hitImage.color.r,hitImage.color.g,hitImage.color.b,tempAlfa);
            }
        }
    }

    public void UpdateUI()
    {
        string healthString = $"{Mathf.CeilToInt(currentHealth)} / {Mathf.CeilToInt(maxHealth)}";
        healthText.text = healthString;       
        healthBarFr.color = HealthBarColor(currentHealth);

        if(currentShield > 0)
        {
            string shieldString = $"{Mathf.CeilToInt(currentShield)}";
            shieldBar.enabled = true;
            shieldText.enabled = true;
            shieldText.text = shieldString;
        }
        else
        {
            shieldText.enabled = false;
            shieldBar.enabled = false;
        }
    }

    private Color HealthBarColor(float current)
    {
        //If health is above 75% return Green.
        if(current >= (maxHealth * 0.75f))
        {
            return greenHealth;
        }
        //If health is above 15% return Orange.
        else if(current >= (maxHealth * 0.15f))
        {
            return orangeHealth;
        }
        //If health is below 15% return Red.
        else
        {
            return redHealth;
        }
    }

    public void Die()
    {
        
        DeathPanel.SetActive(true);
        _cameraController.enabled = false;
        _playerController.enabled = false;
        _playerUI.enabled = false;
        _playerXP.enabled = false;
        _weaponController.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        GetComponent<AudioSource>().Stop();
        GameMusic.Stop();
        
        
        Time.timeScale = 0.0f;

    }


    void OnTriggerEnter(Collider other)
    {   
        string tag = other.gameObject.tag;

        switch(tag)
        {
            case "StoreZone":
                other.transform.GetComponentInChildren<ActivateShop>().SetShopItems();
            break;
        }
    }
}
