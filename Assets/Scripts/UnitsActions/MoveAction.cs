using System;
using System.Collections.Generic;
using UnityEngine;

public class MoveAction : BaseAction
{
    [SerializeField] private Vector3 targetPosition;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotateSpeed = 20f;
    [SerializeField] int maxMoveDistance = 4;

    private LevelGrid levelGrid;

    /// <summary>
    /// Event to controll Unit Move animation, send bool for the IsWalking.
    /// </summary>
    public event EventHandler<bool> OnMoveAnimation;

    public override void InitializeAwakeActionData()
    {
        actionPointsCost = 1;
        actionName = "Move";
    }

    void Start()
    {
        targetPosition = transform.position;
        levelGrid = LevelGrid.Instance;
    }

    public override void TakeAction(GridPosition targetPosition,Action onActionComplete)
    {
        this.targetPosition = levelGrid.GetWorldPosition(targetPosition);
        OnMoveAnimation?.Invoke(this,true);
        ActionStart(onActionComplete);
    }

    void Update()
    {
        if(!isActive) return;
        HandleMovement();
    }

    private void HandleMovement()
    {
        float stopDistance = .1f;
        if (Vector3.Distance(transform.position, targetPosition) > stopDistance)
        {
            Vector3 distance = (this.targetPosition - transform.position).normalized;
            transform.position += Time.deltaTime*moveSpeed*distance;

            transform.forward = Vector3.Lerp(transform.forward,distance,Time.deltaTime*rotateSpeed);
        }
        else
        {
            transform.position = targetPosition;
            GridPosition gridPosition  = unit.GetUnitGridPosition();

            GridPosition newGridPosition = levelGrid.GetGridPosition(transform.position);
            if(newGridPosition != gridPosition)
            {
            unit.SetUnitGridPosition(newGridPosition);
            levelGrid.UnitMovedGridPosition(unit,gridPosition,newGridPosition);
            }

            OnMoveAnimation?.Invoke(this,false);
            ActionComplete();
        }
    }

    public override List<GridPosition> GetValidActionGridPositionList()
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();
        GridPosition unitGridPosition = unit.GetUnitGridPosition();
        
        for (int x = -maxMoveDistance; x < maxMoveDistance; x++)
        {
            for (int z = -maxMoveDistance; z < maxMoveDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x,z);
                GridPosition testGridPosition = unitGridPosition + offsetGridPosition;

                if (!levelGrid.IsValidGridPosition(testGridPosition))
                {
                    // check if the testGridPosition inside the grid bounds
                    continue;
                }

                if(unitGridPosition == testGridPosition)
                {
                    // check if the testGridPosition is the same one the unit already stand on 
                    continue;
                }

                if (levelGrid.HasAnyUnitOnGridPosition(testGridPosition))
                {
                    // Grid position have already Unit on itת Grid position occupied
                    continue;
                }

                validGridPositionList.Add(testGridPosition);
            }
        }
        return validGridPositionList;
    }


    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        ShootAction shootAction = unit.GetAction<ShootAction>();
        int targetCountAtGridPosition = shootAction.GetTargetCountAtPosition(gridPosition);
        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            // if there is a position with one target the score will be 10,
            // if there is a position with two targets the score will be 20
            // this way the enemy will choose the grid position with more targets 
            actionValue = targetCountAtGridPosition * 10,
        };
    }

}
