using UnityEngine;

public class DropsType : MonoBehaviour
{
    public enum Drop 
    { XP, Coin, HealthKit, Shield}
    public Drop currentDrop;
    [SerializeReference] private int resourceValue;
    private ResourceManager resourceManager;


    void Awake()
    {
        resourceManager = GameObject.Find("ResourceManager").GetComponent<ResourceManager>();
    }

    public void InitializeValue(int value)
    {
        resourceValue = value;
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            switch(currentDrop)
            {
                case Drop.XP:
                    Debug.Log("<ADDED XP> "+resourceValue);
                    resourceManager.AddXP(resourceValue);
                    resourceManager.XpFlowDisplayer(resourceValue);
                    Destroy(gameObject, 0.2f);
                break;

                case Drop.Coin:
                    Debug.Log("<ADDED COINS> "+resourceValue);
                    resourceManager.AddCoins(resourceValue);
                    resourceManager.CoinFlowDisplayer(resourceValue);
                    Destroy(gameObject, 0.2f);
                break;
                
                case Drop.Shield:
                    //Debug.Log("<PICKED> Shield"); 
                    Debug.Log("SEX: "+other);
                   
                    float shield = gameObject.GetComponent<Shield>().CalcultateShieldPoints(other.GetComponent<PlayerHealth>().maxHealth);
                    other.GetComponent<PlayerHealth>().GainShield(shield);

                    Destroy(gameObject, 0.2f);
                break;

                case Drop.HealthKit:
                    //Debug.Log("<PICKED> HealthKit"); 
                    Debug.Log("SEX: "+other);
                    
                    float heal = gameObject.GetComponent<Medkit>().CalcultateHealingPoints(other.GetComponent<PlayerHealth>().maxHealth);
                    other.GetComponent<PlayerHealth>().GainHealth(heal);

                    Destroy(gameObject, 0.2f);
                break;
            }
        }
    }
}
