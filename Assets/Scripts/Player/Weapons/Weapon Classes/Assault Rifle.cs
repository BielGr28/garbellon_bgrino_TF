using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AssaultRifle : Weapon
{

    public override WeaponType WeaponType => WeaponType.ASSAULT_RIFLE;

    public override string WeaponName => "Assault Rifle";

    public override float Damage { get; set; }
    public override int TotalAmmo { get; set; }
    public override int CurrentAmmo { get; set ; }
    public override float ReloadSpeed { get; set; }
    public override float FireRate { get; set; }
    public override float Precision { get; set; }
    public override float SpreadResetMultiplier {set; get;}
    public override float currentSpread { set; get;}
    public override float CritChance {set; get;}
    public override float MaxDamageRange { get; set; }

    public override WeaponController _weaponController => GetComponentInParent<WeaponController>();
    public override GameObject Croshair => GameObject.FindGameObjectWithTag("CrossHair");
    public override Animator _animator => GetComponent<Animator>();
    public override AudioSource _audioSource => GetComponent<AudioSource>();

    public override Sprite Icon {set;get;}


    public Transform PSPoint;
    
    [Header("VFX ELEMENTS")]
    [SerializeField] private Sprite _rifleIcon;
    [SerializeField] private Animator _pistolAnimator;
    [SerializeField] private GameObject _shootingPS;
    [SerializeField] private GameObject _impactPS;


    [SerializeField] private AudioClip _shootingClip;
    [SerializeField] private AudioClip _reloadingClip;

    //public float currentSpread = 0.0f;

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
        SetDefaultStats(8.0f,32,1.5f,0.2f,0.02f,25.0f,0.1f);
        SpreadResetMultiplier = 0.35f;
        Icon = _rifleIcon;
    }

    void Start()
    {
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
            // /Debug.LogWarning(currentSpread);

            currentScale.x = Mathf.Lerp(currentScale.x,1.0f,0.5f * Time.deltaTime);
            currentScale.y = Mathf.Lerp(currentScale.y,1.0f,0.5f * Time.deltaTime);

            rect.localScale = currentScale;
        }
        else
        {
            rect.localScale = new Vector3(1.0f,1.0f,1.0f);
        }  
        
        if(currentSpread >= Precision-0.001f)
        {
            Debug.Log(rect.localScale);
        }
        
    }

    public override void Special()
    {
        return;
    }    
    
    public override void Shoot()
    {
        if(CurrentAmmo > 0)
        {
            RaycastHit hit;

           _audioSource.clip = _shootingClip;
           _audioSource.Play();
            
            _animator.SetTrigger(AN_SHOOT);
            CroshairState(Croshair, SpreadResetMultiplier);

            currentSpread = Mathf.Min(Precision, currentSpread + 0.002f);

            //float spreadOnShot = Mathf.Min(Precision, currentSpread);
            float spreadX = Random.Range(-currentSpread,currentSpread);
            float spreadY = Random.Range(-currentSpread,currentSpread);
            if(Physics.Raycast(Camera.main.ViewportPointToRay(new Vector3(0.5f +spreadX,0.5f + spreadY,0.0f)),out hit, RANGE))
            {
                //VFX bullet shot
                SetLineRenderer(_shootingPS.GetComponent<LineRenderer>(),PSPoint,hit.point);
                GameObject bulletTrail = Instantiate(_shootingPS,PSPoint.position,Quaternion.identity);
                Destroy(bulletTrail,0.2f);
                
                //Vfx bullet impact
                GameObject bulletImpact = Instantiate(_impactPS,hit.point + hit.normal * 0.01f, Quaternion.FromToRotation(Vector3.forward,-hit.normal));
                Destroy(bulletImpact,0.15f);
                
                EnemyLogic enemy = hit.collider.GetComponentInParent<EnemyLogic>();
                if(enemy != null)//hit.collider.transform.root.CompareTag("Enemy"))
                {
                    float distanceToTarget = Vector3.Distance(PSPoint.position,hit.point);
                    //float multiplier = _weaponController.generalUpgrades.damageMultiplier;
                    //Debug.Log($"DISTANCE: {distanceToTarget} || DAMAGE: {CalculateDamage(distanceToTarget,_weaponController.generalUpgrades)}");
                    
                    hit.collider.GetComponentInParent<Enemy_Health>().EnemyDamaged(Mathf.RoundToInt(CalculateDamage(distanceToTarget,_weaponController.generalUpgrades)), hit);
                }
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

    public override void Reload()
    {
        StopAllCoroutines();
        if(CurrentAmmo < TotalAmmo)
        {
            currentSpread = 0.0f;
            _animator.SetTrigger(AN_RELOAD);
            _audioSource.clip = _reloadingClip;
            _audioSource.Play();
            IEnumerator coroutine = ReloadingDelay(ReloadSpeed);
            StartCoroutine(coroutine);
        }
    }
}

