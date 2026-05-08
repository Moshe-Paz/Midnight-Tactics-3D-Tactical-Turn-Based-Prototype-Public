using System;
using System.Collections.Generic;
using UnityEngine;

public class SpinAction : BaseAction
{
    private float totalSpingAmount;

    public override void InitializeAwakeActionData()
    {
        actionPointsCost = 1;
        actionName = "Spin";
    }

    void Update()
    {
        if(!isActive) return;
        HandleSpin();
    }
    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        totalSpingAmount = 0f;
        ActionStart(onActionComplete);
    }

    private void HandleSpin()
    {
        float spinAmount = Time.deltaTime * 360f;
        transform.eulerAngles += new Vector3(0,spinAmount,0);

        totalSpingAmount += spinAmount;

        if(totalSpingAmount > 360f)
        {
            // made one full spin
            ActionComplete();  
        }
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
