using UnityEngine;

//Heals 5% total health.
public class Medkit : MonoBehaviour
{
    public float CalcultateHealingPoints(float maxPlayerHealth)
    {
        float healthToGive = maxPlayerHealth * 0.1f;
        return healthToGive;
    }
}
