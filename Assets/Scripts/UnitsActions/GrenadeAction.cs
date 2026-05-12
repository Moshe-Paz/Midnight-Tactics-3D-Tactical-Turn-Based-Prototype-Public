using System;
using System.Collections.Generic;
using UnityEngine;

public class GrenadeAction : BaseAction
{
    [SerializeField] private int maxThrowDistance = 4;
    [SerializeField] private Transform grenadeProjectilePrefab;
    [SerializeField] LayerMask obstaclesLayerMask;
    
    public override void InitializeAwakeActionData()
    {
        actionName = "Grenade";
        actionPointsCost = 1;
    }
    void Update()
    {
        if(!isActive) return;
    }


    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        Transform grenadeProjectileTransform = Instantiate(grenadeProjectilePrefab,
        unit.GetUnitWorldPosition(),
        Quaternion.identity);

        GrenadeProjectile grenadeProjectile = grenadeProjectileTransform.GetComponent<GrenadeProjectile>();
        grenadeProjectile.Setup(gridPosition,this,OnGrenadeComplete);
        print("Grenade action started");
        ActionStart(onActionComplete);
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
