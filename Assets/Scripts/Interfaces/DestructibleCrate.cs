using UnityEngine;
using System;

public class DestructibleCrate : MonoBehaviour,IDestructible
{
    // public static event EventHandler OnAnyDestroyed;
    [SerializeField] private Transform crateDestroyedPrefab;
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
        Transform crateDestroyedTransform = Instantiate(crateDestroyedPrefab,
            transform.position,
            Quaternion.identity);

        ApplyExplosionToCrate(crateDestroyedTransform,150f,transform.position,10f);
        Destroy(gameObject);
        OnAnyDestroyed?.Invoke(this, EventArgs.Empty);
        
        Destroy(crateDestroyedTransform.gameObject,5f);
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
