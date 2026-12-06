using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum ESPECIALEFFECTS
{
    HIGHGER50AMMO,
    BELOW50AMMO,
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
    INCREASE_PISTOL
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
    public float ApplySpecialEffects(Weapon weapon,float hitDistance)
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
                        //Debug.Log("Higher 50 Ammo");
                        break;

                    case ESPECIALEFFECTS.BELOW50AMMO:
                        outputDamage = Damage_Below50Ammo(outputDamage,weapon.CurrentAmmo,weapon.TotalAmmo);
                        //Debug.Log("Below 50 Ammo");
                        break;

                    case ESPECIALEFFECTS.CLOSER5METERS:
                        outputDamage = Damage_Closer5Meters(outputDamage,hitDistance);
                        //Debug.Log("Closer 5 ");
                        break;

                    case ESPECIALEFFECTS.FURTHERMAXDISTANCE:
                        outputDamage = Damage_FurtherMaxRange(outputDamage,hitDistance,weapon.MaxDamageRange);
                        //Debug.Log("Furtehr Max");
                        break;
                    case ESPECIALEFFECTS.MAXHEALTH:
                        outputDamage = Damage_OnMaxHealth(outputDamage,playerHealth.currentHealth,playerHealth.maxHealth);
                        //Debug.Log("Max Health");
                    break;

                    case ESPECIALEFFECTS.LOWHEALTH:
                        outputDamage = Damage_OnLowHealth(outputDamage,playerHealth.currentHealth,playerHealth.maxHealth);
                        //Debug.Log("Low Health");
                    break;

                    case ESPECIALEFFECTS.WITHSHIELD:
                        outputDamage = Damage_WithShield(outputDamage,playerHealth.currentShield);
                        //Debug.Log("With Shield");
                    break;

                    case ESPECIALEFFECTS.MIDAIR:
                        outputDamage = Damage_OnAir(outputDamage,playerController);
                        //Debug.Log("Mid Air");
                    break;

                    case ESPECIALEFFECTS.SLIDING:
                        outputDamage = Damage_OnSlide(outputDamage,playerController);
                        //Debug.Log("SLiding");
                    break;

                    case ESPECIALEFFECTS.INCREASE_PISTOL:
                        outputDamage = Damage_Pistols(outputDamage,weapon.WeaponType);
                        //Debug.Log("Pistols Multiplier");
                    break;

                    case ESPECIALEFFECTS.INCREASE_SHOTGUN:
                        outputDamage = Damage_Shotguns(outputDamage,weapon.WeaponType);
                        //Debug.Log("Shotguns Multiplier");
                    break;

                    case ESPECIALEFFECTS.INCREASE_RIFLE:
                        outputDamage = Damage_Rifles(outputDamage,weapon.WeaponType);
                        //Debug.Log("Rifles Multiplier");
                    break;

                    case ESPECIALEFFECTS.INCREASE_SNIPER:
                        outputDamage = Damage_Snipers(outputDamage,weapon.WeaponType);
                        //Debug.Log("Snipers Multiplier");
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
            float totalAmmoValue = (float)weapon.TotalAmmo;
            float currentAmmoPercentage = (float)weapon.CurrentAmmo/totalAmmoValue;

            totalAmmoValue *= totalAmmoMultiplier;
            float currentAmmoOutput = totalAmmoValue * currentAmmoPercentage;

            weapon.TotalAmmo = Mathf.RoundToInt(totalAmmoValue);
            weapon.CurrentAmmo = Mathf.RoundToInt(currentAmmoOutput);
        }

        if(critChanceMultiplier > 0.0f)
        {
            weapon.CritChance = Mathf.Min(UPGRADES_LIMITS.MAX_CRIT, weapon.CritChance + critChanceMultiplier);
        }           
    }

    public void ApplyEffectsOnRunTime()
    {
        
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
    #endregion

    #region HEALTH & SHIELD BASED
    public float Damage_OnLowHealth(float baseDamage, float currentHealth, float maxHealth)
    {

        float limit = maxHealth * 0.2f;
        if(currentHealth >= limit)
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
        if(weaponType.Equals("Shotgun"))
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
        if(weaponType.Equals("Sniper"))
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
        if(weaponType.Equals("Pistol"))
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
        if(weaponType.Equals("Rifle"))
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
