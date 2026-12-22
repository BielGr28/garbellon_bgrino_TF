using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum ESPECIALEFFECTS
{
    HIGHGER50AMMO,
    BELOW50AMMO,
    FIRSTBULLET,
    LASTBULLET,
    CLOSER5METERS,
    FURTHERMAXDISTANCE,
    LOWHEALTH,
    MAXHEALTH,
    WITHSHIELD,
    MIDAIR,
    SLIDING,
    INCREASE_SHOTGUN,
    INCREASE_SNIPER,
    INCREASE_RIFLE,
    INCREASE_PISTOL,
    CRIT_ON_5_FIRSTSHOTS,
    CRIT_ON_5_LASTSHOTS,
    CRIT_ON_MAXDISTANCE,
    CRIT_ON_10_HEALTH
}
//Manages the players upgrades that effect all weapons.
public class WeaponGeneralUpgrades : MonoBehaviour
{
    [Header("PLAYER COMPONENTS")]
    private PlayerHealth playerHealth;
    private PlayerController playerController;

    [Header("SPECIAL EFFECTS")]
    public List<ESPECIALEFFECTS> playerSpecials;
    [SerializeField] GameObject iconsHolder;
    public List<Image> specialIcons;
    public float outputDamage;
    public float outputCrit;

    [Header("WEAPONS STATS")]
    public float damageMultiplier;
    public float totalAmmoMultiplier;
    public float fireRateMultiplier;
    public float critChanceMultiplier;

    

    void Awake()
    {
        playerHealth = GetComponentInParent<PlayerHealth>();
        playerController = GetComponentInParent<PlayerController>();

    }

    void Update()
    {

    }

    public void UpdateSPIcons(Sprite iconToAdd)
    {
        iconsHolder.SetActive(true);
        for (int i = 0; i < specialIcons.Count; i++)
        {
            if(specialIcons[i].sprite == null)
            {
                specialIcons[i].enabled = true;
                specialIcons[i].sprite = iconToAdd;
                break;
            }
        }
    }

    //Calculate weapon damage based on the player current upgrades.
    public float Damage_ApplySpecialEffects(Weapon weapon,float hitDistance)
    {
        if(playerSpecials != null)
        {
            outputDamage = weapon.Damage;
            
            foreach (ESPECIALEFFECTS especial in playerSpecials)
            {
                switch(especial)
                {
                    case ESPECIALEFFECTS.HIGHGER50AMMO:
                        outputDamage = Damage_Higher50Ammo(outputDamage,weapon.CurrentAmmo,weapon.TotalAmmo);
                        break;

                    case ESPECIALEFFECTS.BELOW50AMMO:
                        outputDamage = Damage_Below50Ammo(outputDamage,weapon.CurrentAmmo,weapon.TotalAmmo);
                        break;

                    case ESPECIALEFFECTS.LASTBULLET:
                        outputDamage = Damage_LastBullet(outputDamage, weapon.CurrentAmmo);
                        break;

                    case ESPECIALEFFECTS.FIRSTBULLET:
                        outputDamage = Damage_FirstBullet(outputDamage, weapon.CurrentAmmo, weapon.TotalAmmo);
                        break;

                    case ESPECIALEFFECTS.CLOSER5METERS:
                        outputDamage = Damage_Closer5Meters(outputDamage,hitDistance);
                        break;

                    case ESPECIALEFFECTS.FURTHERMAXDISTANCE:
                        outputDamage = Damage_FurtherMaxRange(outputDamage,hitDistance,weapon.MaxDamageRange);
                        break;

                    case ESPECIALEFFECTS.MAXHEALTH:
                        outputDamage = Damage_OnMaxHealth(outputDamage,playerHealth.currentHealth,playerHealth.maxHealth);
                    break;

                    case ESPECIALEFFECTS.LOWHEALTH:
                        outputDamage = Damage_OnLowHealth(outputDamage,playerHealth.currentHealth,playerHealth.maxHealth);
                    break;

                    case ESPECIALEFFECTS.WITHSHIELD:
                        outputDamage = Damage_WithShield(outputDamage,playerHealth.currentShield);
                    break;

                    case ESPECIALEFFECTS.MIDAIR:
                        outputDamage = Damage_OnAir(outputDamage,playerController);
                    break;

                    case ESPECIALEFFECTS.SLIDING:
                        outputDamage = Damage_OnSlide(outputDamage,playerController);
                    break;

                    case ESPECIALEFFECTS.INCREASE_PISTOL:
                        outputDamage = Damage_Pistols(outputDamage,weapon.WeaponType);
                    break;

                    case ESPECIALEFFECTS.INCREASE_SHOTGUN:
                        outputDamage = Damage_Shotguns(outputDamage,weapon.WeaponType);
                    break;

                    case ESPECIALEFFECTS.INCREASE_RIFLE:
                        outputDamage = Damage_Rifles(outputDamage,weapon.WeaponType);
                    break;

                    case ESPECIALEFFECTS.INCREASE_SNIPER:
                        outputDamage = Damage_Snipers(outputDamage,weapon.WeaponType);
                    break;
                }
                Debug.Log(outputDamage);
            }
            
            return outputDamage;
        }
        else
        {
            return weapon.Damage;
        }
    }

    public float CriticalChance_ApplySpecialEffects(Weapon weapon, float hitDistance)
    {
        if(playerSpecials != null)
        {
            outputCrit = weapon.CritChance;
            foreach (ESPECIALEFFECTS special in playerSpecials)
            {
                switch(special)
                {
                    case ESPECIALEFFECTS.CRIT_ON_10_HEALTH:
                    outputCrit = Crit_On10Health(outputCrit, playerHealth.currentHealth, playerHealth.maxHealth);
                    break;

                    case ESPECIALEFFECTS.CRIT_ON_5_FIRSTSHOTS:
                    outputCrit = Crit_5FirstBullets(outputCrit, weapon.CurrentAmmo, weapon.TotalAmmo);
                    break;
                    case ESPECIALEFFECTS.CRIT_ON_5_LASTSHOTS:
                    outputCrit = Crit_5LastBullets(outputCrit, weapon.CurrentAmmo);
                    break;

                    case ESPECIALEFFECTS.CRIT_ON_MAXDISTANCE:
                    outputCrit = Crit_MaxRange(outputCrit, hitDistance, weapon.MaxDamageRange);
                    break;
                }
            }
            return outputCrit;
        }
        else
        {
            return weapon.CritChance;
        }
    }

    public void AppplyMultipliers(Weapon weapon)
    {
        if(damageMultiplier > 0.0f)
        {
            float value = weapon.Damage * damageMultiplier;
            weapon.Damage += value;
        }
            
        if(fireRateMultiplier > 0.0f)
        {
            float value = weapon.FireRate * fireRateMultiplier; 
            weapon.FireRate = Mathf.Max(UPGRADES_LIMITS.MAX_FR, weapon.FireRate - value);;
        }

        if(totalAmmoMultiplier > 0.0f)
        {
            //Total Ammo 
            float totalAmmoValue = (float)weapon.TotalAmmo;
            float totalAmmoPercentage = totalAmmoValue * totalAmmoMultiplier;
            totalAmmoValue += totalAmmoPercentage;         

            //Current Ammo
            float currentAmmoPercentage = (float)weapon.CurrentAmmo/totalAmmoValue;
            float currentAmmoOutput = totalAmmoValue * currentAmmoPercentage;

            //Apply
            weapon.TotalAmmo = Mathf.RoundToInt(totalAmmoValue);
            weapon.CurrentAmmo = Mathf.RoundToInt(currentAmmoOutput);
        }

        if(critChanceMultiplier > 0.0f)
        {
            weapon.CritChance = Mathf.Min(UPGRADES_LIMITS.MAX_CRIT, weapon.CritChance + critChanceMultiplier);
        }           
    }

#region ESPECIAL EFFECTS

    #region AMMO BASED
    public float Damage_Higher50Ammo(float baseDamage, int currentAmmo, int totalAmmo)
    {
        if(currentAmmo > totalAmmo/2)
        {
            float value = baseDamage * 1.5f;
            return value;
        }
        else
        {
            return baseDamage;
        }
    }

    public float Damage_Below50Ammo(float baseDamage, int currentAmmo, int totalAmmo)
    {
        if(currentAmmo <= totalAmmo/2)
        {
            float value = baseDamage * 1.5f;
            return value;
        }
        else
        {
            return baseDamage;
        }
    }

    public float Damage_FirstBullet(float baseDamage, int currentAmmo, int totalAmmo)
    {
        if(currentAmmo == totalAmmo)
        {
            float value= baseDamage *2.0f;
            return value;
        }
        else
        {
            return baseDamage;
        }
    }

    public float Damage_LastBullet(float baseDamage, int currentAmmo)
    {   
        if(currentAmmo == 1)
        {
            float value = baseDamage * 2.0f;
            return value;
        }
        else
        {
            return baseDamage;
        }
    }

    public float Crit_5LastBullets(float critChance, int currentAmmo)
    {
        if(currentAmmo <= 5)
        {
            //float critPercentage = critChance * 0.15f;
            float value = critChance + 0.10f;
            return Mathf.Min(value, UPGRADES_LIMITS.MAX_CRIT);
        }
        else
        {
            return critChance;
        }
    }

    public float Crit_5FirstBullets(float critChance, int currentAmmo, int totalAmmo)
    {
        if(currentAmmo >= (totalAmmo-5))
        {
            //float critPercentage = critChance * 0.10f;
            float value = critChance + 0.10f;
            return Mathf.Min(value, UPGRADES_LIMITS.MAX_CRIT);
        }
        else
        {
            return critChance;
        }
    }  
    #endregion

    #region DISTANCE BASED
    public float Damage_Closer5Meters(float baseDamage, float hitDistance)
    {
        if(hitDistance <= 5.5f)
        {
            float value = baseDamage *1.5f;
            return value;
        }
        else
        {
            return baseDamage;
        }
    }

    public float Damage_FurtherMaxRange(float baseDamage,float hitDistance, float maxRange)
    {
        if(hitDistance >= maxRange)
        {
            float value;
            value = baseDamage * 1.5f;
            return value;
        }
        else
        {
            return baseDamage;
        }
    }

    public float Crit_MaxRange(float critChance, float hitDistance, float maxRange)
    {
        if(hitDistance >= maxRange)
        {
            //loat critPercentage = critChance * 0.25f;
            float value = critChance + 0.25f;
            return Mathf.Min(value, UPGRADES_LIMITS.MAX_CRIT);
        }
        else
        {
            return critChance;
        }
    }
    #endregion

    #region HEALTH & SHIELD BASED
    public float Damage_OnLowHealth(float baseDamage, float currentHealth, float maxHealth)
    {

        float limit = maxHealth * 0.2f;
        if(currentHealth <= limit)
        {
            float outdamage = baseDamage * 2.0f;
            return outdamage;
        }
        else
        {
            return baseDamage;
        }
    }

    public float Damage_OnMaxHealth(float baseDamage, float currentHealth ,float maxHealth)
    {
        if(currentHealth == maxHealth)
        {
            float outdamage = baseDamage * 1.75f;
            return outdamage;
        }
        else
        {
            return baseDamage;
        }
    }

    public float Damage_WithShield(float baseDamage, float shield)
    {
        if(shield > 0.0f)
        {
            float outdamage = baseDamage * 1.25f;
            return outdamage;
        }
        else
        {
            return baseDamage;
        }
    }

    public float Crit_On10Health(float critChance, float currentHealth, float maxHealth)
    {
        float hpThreshold = maxHealth * 0.9f;
        if(currentHealth <= hpThreshold)
        {
            //float critPercentage = critChance * 0.5f;
            float value = critChance + 0.5f;
            return Mathf.Min(value, UPGRADES_LIMITS.MAX_CRIT);
        }
        else
        {
            return critChance;
        }
    }
    #endregion

    #region PLAYER BASED
    public float Damage_OnAir(float baseDamage,PlayerController controller)
    {

        if(!controller.Grounded)
        {
            float outdamage = baseDamage * 1.25f;
            return outdamage;
        }
        else
        {
            return baseDamage;
        }
    }

    public float Damage_OnSlide(float baseDamage, PlayerController controller)
    {
        if(controller.Crouching)
        {
            float outdamage = baseDamage * 1.5f;
            return outdamage;
        }
        else
        {
            return baseDamage;
        }
    }
    #endregion

    #region WEAPONS BASED
    public float Damage_Shotguns(float baseDamage, WeaponType weaponType)
    {
        if(weaponType == WeaponType.SHOTGUN)
        {
            float outdamage = baseDamage * 1.15f;
            return outdamage;
        }
        else
        {
            return baseDamage;
        }
        
    }

    public float Damage_Snipers(float baseDamage, WeaponType weaponType)
    {
        if(weaponType == WeaponType.SNIPER_RIFLE)
        {
            float outdamage = baseDamage * 1.15f;
            return outdamage;
        }
        else
        {
            return baseDamage;
        }
    }

    public float Damage_Pistols(float baseDamage, WeaponType weaponType)
    {
        if(weaponType == WeaponType.PISTOL)
        {
            float outdamage = baseDamage * 1.15f;
            return outdamage;
        }
        else
        {
            return baseDamage;
        }
    }

    public float Damage_Rifles(float baseDamage, WeaponType weaponType)
    {
        if(weaponType == WeaponType.ASSAULT_RIFLE)
        {
            float outdamage = baseDamage * 1.15f;
            return outdamage;
        }
        else
        {
            return baseDamage;
        }
    }
    #endregion


#endregion

}
