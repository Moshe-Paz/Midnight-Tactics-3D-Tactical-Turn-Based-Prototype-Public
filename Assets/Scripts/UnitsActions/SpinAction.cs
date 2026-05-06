using System;
using System.Collections.Generic;
using UnityEngine;

public class SpinAction : BaseAction
{
    private float totalSpingAmount;

    protected override void Awake()
    {
        base.Awake();
        InitalizeActionData();
    }

    public override void InitalizeActionData()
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
    public override List<GridPosition> GetValidActionGridPositionList()
    {
        GridPosition unitGridPosition = unit.GetUnitGridPosition();

        return new List<GridPosition>
        {
            unitGridPosition
        };

    }

}
