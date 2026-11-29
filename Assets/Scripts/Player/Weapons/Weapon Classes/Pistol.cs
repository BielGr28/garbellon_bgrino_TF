using System.Collections;
//using System.Numerics;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;

public class Pistol : Weapon
{

    public override WeaponType WeaponType => WeaponType.PISTOL;
    public override string WeaponName => "Pistol";
    public override float Damage {set;  get;}
    public override int TotalAmmo {set;  get;}

    public override int CurrentAmmo { set;  get;}

    public override float ReloadSpeed { set;  get;}
    public override float FireRate { set; get;}

    public override float Precision { set; get;}
    public override float MaxDamageRange { set; get; }
    public override GameObject Croshair => GameObject.FindGameObjectWithTag("CrossHair");

    public override WeaponController _weaponController => GetComponentInParent<WeaponController>();

    public override Sprite Icon {set;get;}

    public override Animator _animator => GetComponent<Animator>();
    public override AudioSource _audioSource => GetComponent<AudioSource>();

    public Transform PSPoint;

 
    [Header("VFX ELEMENTS")]
    [SerializeField] private Sprite _pistolIcon;
    [SerializeField] private GameObject _shootingPS;
    [SerializeField] private GameObject _impactPS;

    [SerializeField] private AudioClip _shootingClip;
    [SerializeField] private AudioClip _reloadingClip;

    /*public override void SetDefaultStats(float damage, int totalAmmo, float reloadSpeed, float fireRate, float precision, float maxRange)
    {
        Damage = damage;
        TotalAmmo = totalAmmo;
        CurrentAmmo = TotalAmmo;
        ReloadSpeed = reloadSpeed;
        FireRate = fireRate;
        Precision = precision;
        MaxDamageRange = maxRange;
    }*/

    void Awake()
    {
        SetDefaultStats(4.0f,16,1.1f,0.5f,2f,20.0f);
        Icon = _pistolIcon;
    }

    //Not used in this weapon
    public override void Special()
    {
        return;
    }

     public override void Shoot()
    {
        if(CurrentAmmo > 0)
        {
            RaycastHit hit;

           // _audioSource.clip = _shootingClip;
           // _audioSource.Play();
            
            _animator.SetTrigger(AN_SHOOT);
            CroshairState(Croshair);

            //Debug.Log(Precision);
                  

            if(Physics.Raycast(Camera.main.ViewportPointToRay(new Vector3(0.5f ,0.5f ,0.0f)),out hit, Range))
            {
       
                SetLineRenderer(_shootingPS.GetComponent<LineRenderer>(),PSPoint,hit.point);
                GameObject bulletTrail;
                bulletTrail = GameObject.Instantiate(_shootingPS,PSPoint.position,Quaternion.identity);
                GameObject.Destroy(bulletTrail,0.2f);
                
                GameObject bulletImpact;
                bulletImpact = GameObject.Instantiate(_impactPS,hit.point + hit.normal * 0.01f, Quaternion.FromToRotation(Vector3.forward,-hit.normal));
                GameObject.Destroy(bulletImpact,0.15f);

                if(hit.collider.gameObject.CompareTag("Enemy"))
                {
                    float distanceToTarget = Vector3.Distance(PSPoint.position,hit.point);
                    //float multiplier = _weaponController.generalUpgrades.damageMultiplier;
                    Debug.Log($"DISTANCE: {distanceToTarget} || DAMAGE: {CalculateDamage(distanceToTarget,_weaponController.generalUpgrades)}");
                    
                    //hit.collider.GetComponent<Enemy_Health>().EnemyDamaged(Damage);
                }
            }
            //Spawn ps even if we dont hit.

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
