using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class Sniper : Weapon
{
    public override WeaponType WeaponType => WeaponType.SNIPER_RIFLE;

    public override string WeaponName => "Sniper Rifle";

    public override float Damage { get; set; }
    public override int TotalAmmo { get; set; }
    public override int CurrentAmmo { get; set ; }
    public override float ReloadSpeed { get; set; }
    public override float FireRate { get; set; }
    public override float Precision { get; set; }
    public override float SpreadResetMultiplier {set; get;}
    public override float currentSpread { set; get;}
    public override float MaxDamageRange { get; set; }
    public override float CritChance {set; get;}
    public override WeaponController _weaponController => GetComponentInParent<WeaponController>();
    public override GameObject Croshair => GameObject.FindGameObjectWithTag("CrossHair");
    public override Animator _animator => GetComponent<Animator>();
    public override AudioSource _audioSource => GetComponent<AudioSource>();

    public override Sprite Icon {set;get;}

    public Transform PSPoint;
    //[SerializeField] private GameObject _sniperCroshair;

    [Header("VFX ELEMENTS")]
    [SerializeField] private Sprite _sniperIcon;
    [SerializeField] private GameObject _sniperCroshair;
    [SerializeField] private GameObject _shootingPS;
    [SerializeField] private GameObject _impactPS;

    [SerializeField] private AudioClip _shootingClip;
    [SerializeField] private AudioClip _reloadingClip;

    /*public virtual void SetDefaultStats(float damage, int totalAmmo, float reloadSpeed, float fireRate, float precision, float maxRange, float critChance)
    {
        Damage = damage;
        TotalAmmo = totalAmmo;
        CurrentAmmo = TotalAmmo;
        ReloadSpeed = reloadSpeed;
        FireRate = fireRate;
        Precision = precision;
        MaxDamageRange = maxRange;
        CritChance = critChance;
    }*/

    void Awake()
    {
       
        //SetDefaultStats(float damage, int totalAmmo, float reloadSpeed, float fireRate, float precision, float maxRange, float critChance)
        SetDefaultStats(20.0f,5,1.5f,1.0f,0.002f, 40.0f,0.5f);
        SpreadResetMultiplier = 1.0f;
        Icon = _sniperIcon;
    }

    void Start()
    {
        _sniperCroshair = GameObject.FindGameObjectWithTag("SniperZoom").transform.gameObject;
        currentSpread = 0.0f;
    }

    void Update()
    {   
        RectTransform rect = Croshair.GetComponent<RectTransform>(); 
        Vector3 currentScale = rect.localScale;
        //
        if(currentSpread > 0.001f)
        {
            currentSpread = Mathf.Lerp(currentSpread, 0.0f,Time.deltaTime * SpreadResetMultiplier);
            //Debug.LogWarning(currentSpread);

            currentScale.x = Mathf.Lerp(currentScale.x,1.0f,0.5f * Time.deltaTime);
            currentScale.y = Mathf.Lerp(currentScale.y,1.0f,0.5f * Time.deltaTime);

            rect.localScale = currentScale;
        }
        else
        {
            rect.localScale = new Vector3(1.0f,1.0f,1.0f);
        }
        
    }

    public override void Shoot()
    {
        if(CurrentAmmo > 0)
        {
            RaycastHit hit;

            _audioSource.clip = _shootingClip;
            _audioSource.Play();

           _animator.SetTrigger(AN_SHOOT);
            //CroshairState(Croshair);

            if(Physics.Raycast(Camera.main.ViewportPointToRay(new Vector3(0.5f,0.5f,0.0f)),out hit, RANGE))
            {

                SetLineRenderer(_shootingPS.GetComponent<LineRenderer>(),PSPoint,hit.point);
                GameObject bulletTrail;
                bulletTrail = GameObject.Instantiate(_shootingPS,PSPoint.position,Quaternion.identity);
                GameObject.Destroy(bulletTrail,0.2f);
                
                GameObject bulletImpact;
                bulletImpact = GameObject.Instantiate(_impactPS,hit.point + hit.normal * 0.01f, Quaternion.FromToRotation(Vector3.forward,-hit.normal));
                GameObject.Destroy(bulletImpact,0.15f);


                EnemyLogic enemy = hit.collider.GetComponentInParent<EnemyLogic>();
                if(enemy != null)//hit.collider.transform.root.CompareTag("Enemy"))
                {
                    float distanceToTarget = Vector3.Distance(PSPoint.position,hit.point);
                    //float multiplier = _weaponController.generalUpgrades.damageMultiplier;
                    Debug.Log($"DISTANCE: {distanceToTarget} || DAMAGE: {CalculateDamage(distanceToTarget,_weaponController.generalUpgrades)}");
                    
                    hit.collider.GetComponentInParent<Enemy_Health>().EnemyDamaged(Mathf.RoundToInt(CalculateDamage(distanceToTarget,_weaponController.generalUpgrades)), hit);
                }
                //Debug.Log(Vector3.Distance(PSPoint.position,hit.point));
            }

            CurrentAmmo -= 1;
            UpdateWeaponUI(CurrentAmmo);
            IEnumerator coroutine = ShootingDelay(FireRate);
            StartCoroutine(coroutine);
        }
        else
        {
            Debug.Log("OUT OF AMMO");
            Reload();
        }    
    }
    public override void Special()
    {
        
       _sniperCroshair.GetComponentInChildren<Image>().enabled = !_sniperCroshair.GetComponentInChildren<Image>().enabled;
       //Croshair.SetActive(!Croshair.activeSelf);
       Image[] images =  Croshair.GetComponentsInParent<Image>();
       foreach (Image img in images)
       {
         img.enabled = !img.enabled;
       }

       //Activate/Deactivate Sniper Mesh
       MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>();
       foreach (var render in renderers)
       {
         render.enabled = !render.enabled;
       }
        _weaponController.isAimming = !_weaponController.isAimming;
    }

    public override void Reload()
    {
        StopAllCoroutines();
        if(CurrentAmmo < TotalAmmo)
        {
            _animator.SetTrigger(AN_RELOAD);
            _audioSource.clip = _reloadingClip;
            _audioSource.Play();
            IEnumerator coroutine = ReloadingDelay(ReloadSpeed);
            StartCoroutine(coroutine);
        }
    }


}
