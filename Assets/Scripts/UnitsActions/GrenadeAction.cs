using System;
using System.Collections.Generic;
using UnityEngine;

public class GrenadeAction : BaseAction
{
    [SerializeField] private int maxThrowDistance = 4;
    [SerializeField] private Transform grenadeProjectilePrefab;
    [SerializeField] private float grenadeRotateToTargetTime = 20f;
    [SerializeField] LayerMask obstaclesLayerMask;

    private GridPosition targetGridPosition;
    public event EventHandler onGrenadeAction;
    
    public override void InitializeAwakeActionData()
    {
        actionName = "Grenade";
        actionPointsCost = 1;
    }
    void Update()
    {
        if(!isActive) return;
        RotateToTarget();
    }


    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        targetGridPosition = gridPosition;

        print("Grenade action started");
        ActionStart(onActionComplete);
        onGrenadeAction?.Invoke(this, EventArgs.Empty);
    }

    private void RotateToTarget()
    {
        // Rotate to the target for throwing
        Vector3 targetPosition = LevelGrid.Instance.GetWorldPosition(targetGridPosition);
        Vector3 aimDir = (targetPosition - unit.GetUnitWorldPosition()).normalized;
        transform.forward = Vector3.Lerp(transform.forward,
        aimDir,
        Time.deltaTime * grenadeRotateToTargetTime); 
    }

    public void ThrowGrenade()
    {
        Transform grenadeProjectileTransform = Instantiate(grenadeProjectilePrefab,
        unit.GetUnitWorldPosition(),
        Quaternion.identity);

        GrenadeProjectile grenadeProjectile = grenadeProjectileTransform.GetComponent<GrenadeProjectile>();
        grenadeProjectile.Setup(targetGridPosition,this,OnGrenadeComplete);
    }

    private void OnGrenadeComplete()
    {
        ActionComplete();
    }

    public override List<GridPosition> GetValidActionGridPositionList()
    {
        GridPosition unitGridPosition = unit.GetUnitGridPosition();
        return GetValidActionGridPositionList(unitGridPosition);
    }

    public List<GridPosition> GetValidActionGridPositionList(GridPosition unitGridPosition)
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();
        LevelGrid levelGrid = unit.GetUnitLevelGrid();

        for (int x = -maxThrowDistance; x < maxThrowDistance; x++)
        {
            for (int z = -maxThrowDistance; z < maxThrowDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x,z);
                GridPosition testGridPosition = unitGridPosition + offsetGridPosition;

                int testDistance = Mathf.Abs(x) + Mathf.Abs(z);
                if(testDistance > maxThrowDistance)
                {
                    // set the Shoot range from square to dimond shape
                    continue;
                }

                if (!levelGrid.IsValidGridPosition(testGridPosition))
                {
                    // check if the testGridPosition inside the grid bounds
                    continue;
                }


                validGridPositionList.Add(testGridPosition);
            }
        }

        return validGridPositionList;
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            actionValue = 0 
        };
    }
}
