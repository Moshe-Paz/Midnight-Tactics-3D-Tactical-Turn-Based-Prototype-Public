using System;
using UnityEngine;

public class ExplosionBarrier : MonoBehaviour,IDestructible
{
    [SerializeField] private Transform barrierDestroyedPrefab;
    [SerializeField] private float dmageRadius = 2f;
    [SerializeField] private int damageAmount = 100;
    private bool isDestroyed;
    
    public static event EventHandler OnAnyDestroyed;
    
    private GridPosition gridPosition;


    void Start()
    {
        gridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        
    }
    public GridPosition GetGridPosition()
    {
        return gridPosition;
    }


    public void Damage()
    {
        if(isDestroyed) return;
        isDestroyed = true;
        Explode();

        Transform crateDestroyedTransform = Instantiate(barrierDestroyedPrefab,
            transform.position,
            Quaternion.identity);

        ApplyExplosionToCrate(crateDestroyedTransform,150f,transform.position,10f);
        
        Destroy(gameObject);

        OnAnyDestroyed?.Invoke(this, EventArgs.Empty);
        
        Destroy(crateDestroyedTransform.gameObject,5f);
    }

    private void Explode()
    {
        Collider[] colliderArry = Physics.OverlapSphere(transform.position,dmageRadius);
            foreach (Collider collider in colliderArry)
            {

                if(collider.TryGetComponent<Unit>(out Unit targetUnit))
                {
                    // the grenade damage radius hit a Unit
                    targetUnit.DamageByExplosionBarrier(damageAmount);

                }
                if(collider.TryGetComponent<IDestructible>(out IDestructible destructible))
                {
                    // the grenade damage radius hit a destructible object
                    if(destructible == (object)this)
                    {
                       continue; 
                    }
                    destructible.Damage();

                }
            }
    }

    private void ApplyExplosionToCrate(Transform root, float explosionForce, Vector3 explosionPosition, float explosionRadius)
    {
        foreach (Transform child in root)
        {
            if(child.TryGetComponent<Rigidbody>(out Rigidbody childRigidbody))
            {
                childRigidbody.AddExplosionForce(explosionForce,explosionPosition,explosionRadius);
            }

            ApplyExplosionToCrate(child, explosionForce, explosionPosition, explosionRadius);
        }
    }

}
