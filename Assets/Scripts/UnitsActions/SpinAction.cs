using System;
using System.Collections.Generic;
using UnityEngine;

public class SpinAction : BaseAction
{
    private float totalSpingAmount;

    void Update()
    {
        if(!isActive) return;
        HandleSpin();
    }
    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        isActive = true;
        totalSpingAmount = 0f;
    }

    private void HandleSpin()
    {
        float spinAmount = Time.deltaTime * 360f;
        transform.eulerAngles += new Vector3(0,spinAmount,0);

        totalSpingAmount += spinAmount;

        if(totalSpingAmount > 360f)
        {
            // made one full spin
            isActive = false;
            onActionComplete();  
        }
    }

    public override string GetActionName()
    {
        actionName = "Spin";
        return actionName;
    }

    public override List<GridPosition> GetValidActionGridPositionList()
    {
        GridPosition unitGridPosition = unit.GetUnitGridPosition();

        return new List<GridPosition>
        {
            unitGridPosition
        };

    }
}
