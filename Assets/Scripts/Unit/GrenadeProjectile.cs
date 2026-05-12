using System;
using UnityEngine;

public class GrenadeProjectile : MonoBehaviour
{
    public static event EventHandler OnAnyGrenadeExploded;

    [SerializeField] private float dmageRadius = 2f;
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private int damageAmount = 30;
    [SerializeField] private Transform grenadeHitVFX;
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private AnimationCurve arcYAnimationCurve;

    private Vector3 targetPosition;
    private float totalDistance;
    private Vector3 positionXZ;
    private BaseAction baseAction;
    private Action onGrenadeComplete;


    void Awake()
    {
        trailRenderer = GetComponentInChildren<TrailRenderer>();
    }
    void Update()
    {
        HandleGrenadeMovment();
    }
    private void HandleGrenadeMovment()
    {
        Vector3 moveDir = (targetPosition - positionXZ).normalized;
        positionXZ += Time.deltaTime * moveSpeed * moveDir;

        float distance = Vector3.Distance(positionXZ,targetPosition);
        float distanceNormalized = 1 - (distance/totalDistance);

        float maxHeight = totalDistance/4f;
        float positionY = arcYAnimationCurve.Evaluate(distanceNormalized) * maxHeight;
        transform.position = new Vector3(positionXZ.x,positionY,positionXZ.z);

        float reachedTargetPosition = 0.2f;
        if(Vector3.Distance(positionXZ, targetPosition) < reachedTargetPosition)
        {
            Collider[] colliderArry = Physics.OverlapSphere(targetPosition,dmageRadius);
            foreach (Collider collider in colliderArry)
            {
                if(collider.TryGetComponent<Unit>(out Unit targetUnit))
                {
                    // the grenade damage radius hit a Unit
                    targetUnit.Damage(damageAmount,baseAction);
                }
                if(collider.TryGetComponent<DestructibleCrate>(out DestructibleCrate destructibleCrate))
                {
                    // the grenade damage radius hit a destructibleCrate
                    destructibleCrate.Damage();
                }

            }
            
            trailRenderer.transform.parent = null;
            Instantiate(grenadeHitVFX,targetPosition + Vector3.up * 1,Quaternion.identity);
            OnAnyGrenadeExploded?.Invoke(this, EventArgs.Empty);
            Destroy(gameObject);
            onGrenadeComplete();
        }
    }
    public void Setup(GridPosition targetGridPosition, BaseAction baseAction, Action onGrenadeComplete)
    { 
        this.onGrenadeComplete = onGrenadeComplete;
        this.baseAction = baseAction;
        targetPosition = LevelGrid.Instance.GetWorldPosition(targetGridPosition);
        positionXZ = transform.position;
        positionXZ.y = 0;
        totalDistance = Vector3.Distance(positionXZ,targetPosition);
    }
}
