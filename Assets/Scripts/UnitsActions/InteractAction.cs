using System;
using System.Collections.Generic;
using UnityEngine;

public class InteractAction : BaseAction
{
    private int maxInteractDistance = 1;
    public override void InitializeAwakeActionData()
    {
        actionName = "Interact";
        actionPointsCost = 0;
    }

    void Update()
    {
        if(!isActive) return;
        
    }


    public override List<GridPosition> GetValidActionGridPositionList()
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();
        GridPosition unitGridPosition = unit.GetUnitGridPosition();
        LevelGrid levelGrid = unit.GetUnitLevelGrid();

        for (int x = -maxInteractDistance; x <= maxInteractDistance; x++)
        {
            for (int z = -maxInteractDistance; z <= maxInteractDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x,z);
                GridPosition testGridPosition = unitGridPosition + offsetGridPosition;

                int testDistance = Mathf.Abs(x) + Mathf.Abs(z);
                if(testDistance > maxInteractDistance)
                {
                    // set the Interact range from square to dimond shape
                    continue;
                }

                if (!levelGrid.IsValidGridPosition(testGridPosition))
                {
                    // check if the testGridPosition inside the grid bounds
                    continue;
                }
                if(levelGrid.HasAnyUnitOnGridPosition(testGridPosition))
                {
                    // there is a unit at door position
                    continue;
                }
                if (!levelGrid.IsValidGridPosition(testGridPosition))
                {
                    // check if the testGridPosition inside the grid bounds
                    continue;
                }

                IInteractable interectable = levelGrid.GetInterectableAtGridPosition(testGridPosition);
                if(interectable == null)
                {
                    // No interectable on this grid position
                    continue;
                }


                validGridPositionList.Add(testGridPosition);
            }
        }

        return validGridPositionList;
    }



    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        IInteractable interectable = LevelGrid.Instance.GetInterectableAtGridPosition(gridPosition);
        interectable.Interact(OnInteractionComplete);
        ActionStart(onActionComplete);
    }

    private void OnInteractionComplete()
    {
        ActionComplete();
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
