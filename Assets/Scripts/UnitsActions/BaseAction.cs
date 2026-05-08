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

    public static event EventHandler OnAnyActionStarted;
    public static event EventHandler OnAnyActionCompleted;

    protected virtual void Awake()
    {
        unit = GetComponent<Unit>();
        InitializeAwakeActionData();
    }

    public String GetActionName() => actionName;
    public int GetActionPointsCost() => actionPointsCost;
    public Unit GetUnit() => unit;
    public virtual bool IsValidActionGridPosition(GridPosition gridPosition)
    {
        List<GridPosition> validGridPosition = GetValidActionGridPositionList();
        return validGridPosition.Contains(gridPosition);
    }

    /// <summary>
    /// The Action Start logic set the onActionComplete delegate and set isActive true
    /// Use it when you start the Action
    /// </summary>
    /// <param name="onActionComplete">Set the Unit onActionComplete param to be used on Action Complete.</param>
    protected void ActionStart(Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        isActive = true;

        OnAnyActionStarted?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// The Action Complete logic, set isActive back to false and run the onActionComplete delegate
    /// Use it when the Action finished 
    /// </summary> 
    protected void ActionComplete()
    {
        isActive = false;
        onActionComplete();

        OnAnyActionCompleted?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Initialize two vars for the action, action name and the action point cost, 
    /// Called on the BaseAction Awake! the baseAction Awake must be called
    /// Must use it to set the actionName = string, actionPointCost = int!
    /// Can add any other Init necessarily
    /// </summary>  
    public abstract void InitializeAwakeActionData();

    /// <summary>
    /// The action behaviour, what it will do when active
    /// Use it to set the action, for example the SpinAction spin the unit and the moveAction set the Unit position
    /// </summary>
    /// <param name="gridPosition">the grid position to take the action, will be checked if a valid grid position for this action.</param>
    /// <param name="onActionComplete">when the action done run the callback delegate for completion, used to set isBusy false.</param>
    public abstract void TakeAction(GridPosition gridPosition, Action onActionComplete);


    /// <summary>
    /// Set the valid position on the grid to use this action,
    /// Use it to set the distance of this action for example SpinAction use the same unit grid position,
    /// while the MoveAction use the Unit move distance to get all the valid grid position
    /// </summary>  
    public abstract List<GridPosition> GetValidActionGridPositionList();

}
