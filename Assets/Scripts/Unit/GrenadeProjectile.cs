using System;
using UnityEngine;

public class GrenadeProjectile : MonoBehaviour
{
    private Vector3 targetPosition;
    [SerializeField] private float dmageRadius = 2f;
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private int damageAmount = 30;
    private BaseAction baseAction;
    private Action onGrenadeComplete;
    


    void Update()
    {
        HandleGrenadeMovment();
    }
    private void HandleGrenadeMovment()
    {
        Vector3 moveDir = (targetPosition - transform.position).normalized;
        transform.position += Time.deltaTime * moveSpeed * moveDir;

        float reachedTargetPosition = 0.2f;
        if(Vector3.Distance(transform.position, targetPosition) < reachedTargetPosition)
        {
            Collider[] colliderArry = Physics.OverlapSphere(targetPosition,dmageRadius);
            foreach (Collider collider in colliderArry)
            {
                if(collider.TryGetComponent<Unit>(out Unit targetUnit))
                {
                    // the grenade damage radius hit a Unit
                    targetUnit.Damage(damageAmount,baseAction);
                }

            }
            
            Destroy(gameObject);
            onGrenadeComplete();
        }
    }
    public void Setup(GridPosition targetGridPosition, BaseAction baseAction, Action onGrenadeComplete)
    { 
        this.onGrenadeComplete = onGrenadeComplete;
        this.baseAction = baseAction;
        targetPosition = LevelGrid.Instance.GetWorldPosition(targetGridPosition);
    }
}
