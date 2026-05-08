using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public event EventHandler OnDeath;
    [SerializeField] int maxHealth = 100;
    private int currentHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void Damage(int damageAmount)
    {
        currentHealth -= damageAmount;

        if(currentHealth < 0)
        {
            currentHealth = 0;
        }
        if(currentHealth == 0)
        {
            Die();
        }

        print("CurentHealth: " + currentHealth);
    }

    private void Die()
    {
        OnDeath?.Invoke(this, EventArgs.Empty);
    }


}
