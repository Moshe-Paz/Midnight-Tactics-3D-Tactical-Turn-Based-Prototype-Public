using System;
using System.Collections.Generic;
using NUnit.Framework.Internal;
using UnityEngine;

public class MoveAction : BaseAction
{
    [SerializeField] private List<Vector3> positionList;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotateSpeed = 20f;
    [SerializeField] int maxMoveDistance = 4;

    private LevelGrid levelGrid;
    private Pathfinding pathfinding;
    private int currentPositionIndex;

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
        levelGrid = LevelGrid.Instance;
        pathfinding = Pathfinding.Instance;
    }

    public override void TakeAction(GridPosition targetPosition,Action onActionComplete)
    {
        List<GridPosition> pathGridPositionList = pathfinding.FindPath(unit.GetUnitGridPosition(),targetPosition, out int pathLength);
        currentPositionIndex =0;
        positionList = new List<Vector3>();

        foreach (GridPosition pathGridPosition in pathGridPositionList)
        {
            positionList.Add(levelGrid.GetWorldPosition(pathGridPosition));
        }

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
        Vector3 targetPosition = positionList[currentPositionIndex];
        if (Vector3.Distance(transform.position, targetPosition) > stopDistance)
        {
            
            Vector3 distance = (targetPosition - transform.position).normalized;
            transform.forward = Vector3.Lerp(transform.forward,distance,Time.deltaTime*rotateSpeed);

            transform.position += Time.deltaTime*moveSpeed*distance;
            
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
            
            currentPositionIndex++;
            if(currentPositionIndex >= positionList.Count)
            {
                OnMoveAnimation?.Invoke(this,false);
                ActionComplete();
            }

        }
    }

    public override List<GridPosition> GetValidActionGridPositionList()
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();
        GridPosition unitGridPosition = unit.GetUnitGridPosition();
        
        for (int x = -maxMoveDistance; x <= maxMoveDistance; x++)
        {
            for (int z = -maxMoveDistance; z <= maxMoveDistance; z++)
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
                
                if (!pathfinding.IsWalkableGridPosition(testGridPosition))
                {
                    // The grid position is not walkable for the Unit
                    continue;
                }

                if (!pathfinding.HasPath(unitGridPosition, testGridPosition))
                {
                    // there is no path for this Grid Position, the grid position is blocked by obstacles
                    continue;
                }
                
                // the Pathfinding scores are multiplier by 10 so we can work with int numbers, 10 and 14
                int pathfindingDistanceMultiplier = 10;
                if(pathfinding.GetPathLength(unitGridPosition,testGridPosition) > maxMoveDistance * pathfindingDistanceMultiplier)
                {
                    // The length to this Grid position is to far away, 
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
