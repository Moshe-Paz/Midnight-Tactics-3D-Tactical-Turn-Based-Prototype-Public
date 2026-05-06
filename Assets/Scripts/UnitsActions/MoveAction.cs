using System;
using System.Collections.Generic;
using UnityEngine;

public class MoveAction : BaseAction
{
    [SerializeField] private Vector3 targetPosition;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotateSpeed = 20f;
    [SerializeField] int maxMoveDistance = 4;


    private Animator animator;

    protected override void Awake()
    {
        base.Awake();
        animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        targetPosition = transform.position;
    }

    public void Move(GridPosition targetPosition,Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        this.targetPosition = LevelGrid.Instance.GetWorldPosition(targetPosition);
        isActive = true;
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
            animator.SetBool("IsWalking", true);

            transform.forward = Vector3.Lerp(transform.forward,distance,Time.deltaTime*rotateSpeed);
        }
        else
        {
            transform.position = targetPosition;
            animator.SetBool("IsWalking", false);

            LevelGrid levelGrid = unit.GetUnitLevelGrid();
            GridPosition gridPosition  = unit.GetUnitGridPosition();

            GridPosition newGridPosition = levelGrid.GetGridPosition(transform.position);
            if(newGridPosition != gridPosition)
            {
            levelGrid.UnitMovedGridPosition(unit,gridPosition,newGridPosition);
            unit.SetUnitGridPosition(newGridPosition);
            }
            isActive = false;
            onActionComplete();
            
        }
    }

    public bool IsValidActionGridPosition(GridPosition gridPosition)
    {
        List<GridPosition> validGridPosition = GetValidActionGridPositionList();
        return validGridPosition.Contains(gridPosition);
    }

    private List<GridPosition> GetValidActionGridPositionList()
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();
        GridPosition unitGridPosition = unit.GetUnitGridPosition();
        LevelGrid levelGrid = unit.GetUnitLevelGrid();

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
                    // check if the testGridPosition dosent have any Units on it
                    continue;
                }

                validGridPositionList.Add(testGridPosition);
            }
        }


        return validGridPositionList;

    }

    public override string GetActionName()
    {
        actionName = "Move";
        return actionName;
    }
}
