using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseAction : MonoBehaviour
{
    protected bool isActive;
    protected Unit unit;
    protected Action onActionComplete;
    [SerializeField] protected String actionName;
    [SerializeField] protected int actionPointsCost;

    protected virtual void Awake()
    {
        unit = GetComponent<Unit>();
    }

    public String GetActionName() => actionName;
    public int GetActionPointsCost() => actionPointsCost;
     
    public abstract void InitalizeActionData();

    public abstract void TakeAction(GridPosition gridPosition, Action onActionComplete);

    public virtual bool IsValidActionGridPosition(GridPosition gridPosition)
    {
        List<GridPosition> validGridPosition = GetValidActionGridPositionList();
        return validGridPosition.Contains(gridPosition);
    }

    public abstract List<GridPosition> GetValidActionGridPositionList();

}
