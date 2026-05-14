using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public event EventHandler OnDeath;
    public event EventHandler OnDamged;
    public event EventHandler<OnDeathRagdollEventArgs> OnDeathRagdoll;

    public class OnDeathRagdollEventArgs : EventArgs
    {
        public float explosionForce;
        public float explosionRadius;
    }

    [SerializeField] int maxHealth = 100;
    private int currentHealth;
    private float explosionForce;
    private float explosionRadius;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void Damage(int damageAmount, BaseAction baseAction)
    {
        currentHealth -= damageAmount;

        if(currentHealth < 0)
        {
            currentHealth = 0;
        }

        OnDamged?.Invoke(this, EventArgs.Empty);

        if(currentHealth == 0)
        {
            switch (baseAction)
            {
                case ShootAction:
                explosionForce = 300f;
                explosionRadius = 10f;
                break;

                case GrenadeAction:
                explosionForce = 600f;
                explosionRadius = 20f;
                break;
                case SwordAction:
                explosionForce = 100f;
                explosionRadius = 5f;
                break;
            }

            Die();
        }

    }
    public void DamageByExplosionBarrier(int damageAmount)
    {
        currentHealth -= damageAmount;

        if(currentHealth < 0)
        {
            currentHealth = 0;
        }

        OnDamged?.Invoke(this, EventArgs.Empty);

        if(currentHealth == 0)
        {
            explosionForce = 800f;
            explosionRadius = 30f;
            Die();
        }

    }

    private void Die()
    {
        OnDeath?.Invoke(this, EventArgs.Empty);
        OnDeathRagdoll?.Invoke(this, new OnDeathRagdollEventArgs
        {
            explosionForce = this.explosionForce,
            explosionRadius = this.explosionRadius
        });
    }

    public float GetHealthNormalized()
    {
        return (float)currentHealth/maxHealth;
    }


}
