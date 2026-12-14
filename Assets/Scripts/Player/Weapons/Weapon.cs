using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public enum WeaponType
{
    PISTOL,
    ASSAULT_RIFLE,
    SHOTGUN,
    SNIPER_RIFLE
}
public abstract class Weapon : MonoBehaviour
{   
    public abstract WeaponController _weaponController{get;}
    public abstract Sprite Icon{set;get;}
    public abstract GameObject Croshair {get;}
    public abstract WeaponType WeaponType {get;}
    public abstract string WeaponName {get;}
    public abstract float Damage {set; get;}
    public abstract int TotalAmmo {set; get;}
    public abstract int CurrentAmmo { set; get;}
    public abstract float ReloadSpeed {set; get;}
    public abstract float FireRate {set; get;}
    public abstract float Precision {set; get;}
    public abstract float SpreadResetMultiplier {set; get;}
    public abstract float CritChance{set; get;}
    public const float RANGE = 50.0f;
    public abstract float MaxDamageRange {set; get;}
    private const float MAXDISTANCEDAMAGE = 0.8f;
    public const float MAX_CRITCHANCE = 1.0f;
    public const float CRIT_MULTIPLIER = 1.5f;
    public abstract Animator _animator{get;}
    public abstract AudioSource _audioSource {get;}
    public const string AN_SHOOT = "Shoot";
    public const string AN_RELOAD = "Reload";
    public const string AN_SPRINTING = "IsSprinting";
    public const string AN_GROUNDED = "IsGrounded";
    private Color DefaultCrossColor = new Color(255f, 255f, 255f, 0.6f);
    private Color EnemyCrossColor = new Color(255f, 0f, 0f, 0.6f);
    
    

    //Sets weapon's base stats.
    public virtual void SetDefaultStats(float damage, int totalAmmo, float reloadSpeed, float fireRate, float precision, float maxRange, float critChance)
    {
        Damage = damage;
        TotalAmmo = totalAmmo;
        CurrentAmmo = TotalAmmo;
        ReloadSpeed = reloadSpeed;
        FireRate = fireRate;
        Precision = precision;
        MaxDamageRange = maxRange;
        CritChance = critChance;
    }
    public virtual float CalculateDamage(float hitDistance, WeaponGeneralUpgrades generalUpgrades )
    { 
        //Debug.Log(hitDistance); 
        //Damage Applying Efects
        float damageWithEffects = generalUpgrades.Damage_ApplySpecialEffects(this,hitDistance);
        //ESPECIALEFFECTS ignoreDistance = ESPECIALEFFECTS.FURTHERMAXDISTANCE;

        //Float used to output final damage.
        float outputDamage;
        
        //Check distance to target condition.
        if(generalUpgrades.playerSpecials.Contains(ESPECIALEFFECTS.FURTHERMAXDISTANCE))
        {
            outputDamage = damageWithEffects;
        }
        else
        {
            if(hitDistance <= MaxDamageRange)
            {
                outputDamage = damageWithEffects;
            }
            else
            {
                outputDamage = damageWithEffects * MAXDISTANCEDAMAGE;
            }
        }
        
        //Random number to check if damage crits or no.
        float critRnd = Random.Range(0.01f,MAX_CRITCHANCE);

        float outputCrit = generalUpgrades.CriticalChance_ApplySpecialEffects(this,hitDistance);
        Debug.Log($"Base Crit = {CritChance} || Effects Crit = {outputCrit}");
        
        //Check for crit chance.
        if(critRnd <= outputCrit)
        {
            outputDamage *= CRIT_MULTIPLIER;
            return outputDamage;
        }
        else
        {
            return outputDamage;
        }

                      
    }

    void FixedUpdate()
    {
        RaycastHit detectEnemy;
        if(Physics.Raycast(Camera.main.ViewportPointToRay(new Vector3(0.5f,0.5f,0.0f)),out detectEnemy, 100.0f))
        {
            EnemyLogic enemy = detectEnemy.collider.GetComponentInParent<EnemyLogic>();
            Image[] images =  Croshair.GetComponentsInParent<Image>();

            if(enemy != null)//detectEnemy.collider.transform.root.CompareTag("Enemy"))
            {
                foreach (var img in images)
                {
                    img.color = EnemyCrossColor;
                }
            }
            else
            {
                foreach (var img in images)
                {
                    img.color = DefaultCrossColor;
                }
            }
        }

       
    }

    /*void Update()
    {
        RectTransform rect = Croshair.GetComponent<RectTransform>(); 
        Vector3 currentScale = rect.localScale;
        //
        if(currentSpread > 0.001f)
        {
            currentSpread = Mathf.Lerp(currentSpread, 0.0f,Time.deltaTime * SpreadResetMultiplier);
            Debug.LogWarning(currentSpread);

            currentScale.x = Mathf.Lerp(currentScale.x,1.0f,0.5f * Time.deltaTime);
            currentScale.y = Mathf.Lerp(currentScale.y,1.0f,0.5f * Time.deltaTime);

            rect.localScale = currentScale;
        }
        else
        {
            rect.localScale = new Vector3(1.0f,1.0f,1.0f);
        }
    }*/
    public abstract void Shoot();
    //public abstract void Reload();

    public abstract void Reload();

    public virtual IEnumerator ShootingDelay(float delay)
    {
       
        _weaponController.canShoot = false;
        yield return new WaitForSeconds(delay);
        _weaponController.canShoot = true;
    }
    public virtual IEnumerator ReloadingDelay(float delay)
    {
        
        _weaponController.canShoot = false;
        _weaponController.canReload = false;
        yield return new WaitForSeconds(delay);
        CurrentAmmo = TotalAmmo;
        UpdateWeaponUI(CurrentAmmo);
        _weaponController.canShoot = true;
        _weaponController.canReload = true;
    }
    public abstract void Special();
    public virtual void CroshairState(GameObject croshair, float scaleMultiplier)
    {
        RectTransform rect = croshair.GetComponent<RectTransform>();
        Vector3 currecntScale = rect.localScale;
    

        currecntScale.x += Mathf.Min(scaleMultiplier, 4.0f);
        currecntScale.y += Mathf.Min(scaleMultiplier, 4.0f);

        rect.localScale = currecntScale;
    }

    public virtual void UpdateWeaponUI(int ammoUI)
    {
        string UiString = $"{ammoUI} / {TotalAmmo}";
        _weaponController._gunAmmo.text = UiString; 
    }
    public virtual void SetLineRenderer(LineRenderer lineRenderer, Transform startPos, Vector3 endPos)
    {
        lineRenderer.startColor = new Color(0.0f,0.0f,1.0f,0.45f);
        lineRenderer.endColor = Color.lightBlue;

        lineRenderer.SetPosition(0,startPos.position);
        lineRenderer.SetPosition(1,endPos);
    }


}



