using UnityEngine;
using System;
using System.Collections.Generic;
/// <summary>
/// This is a Template of the basic action
/// Use this to see the most simple way to implement a new Action
/// </summary>
public class TemplateActionExample : BaseAction
{
     public override void InitializeAwakeActionData()
    {
        actionName = "Example";
        actionPointsCost = 1;
    }
    void Update()
    {
        if(!isActive) return;
        ActionComplete();
        print("Example action completed");
    }


    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        print("Example action Start");
        ActionStart(onActionComplete);
    }

    public override List<GridPosition> GetValidActionGridPositionList()
    {
        // Use the Unit grid position as a valid position to take this action
        GridPosition unitGridPosition = unit.GetUnitGridPosition();

        return new List<GridPosition>
        {
            unitGridPosition
        };
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        // Low prority action for the AI to take
        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            actionValue = 0 
        };
    }
}
