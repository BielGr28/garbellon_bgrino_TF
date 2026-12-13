using System;
using UnityEngine;

public class DefenseObjective : MonoBehaviour
{
    public int maxHealth = 100;
    [HideInInspector] public int currentHealth;
    [HideInInspector] public bool isDestroyed;
    public event Action OnObjectiveDestroyed;


    private void Awake()
    {
        currentHealth = maxHealth;
        isDestroyed = false;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if(currentHealth <= 0)
        {
            isDestroyed = true;
            OnObjectiveDestroyed?.Invoke();
        }
    }

    public void ResetHealthOnFail()
    {
        currentHealth = maxHealth;
    }
}
