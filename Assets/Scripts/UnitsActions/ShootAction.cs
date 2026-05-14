using System;
using System.Collections.Generic;
using UnityEngine;

public class ShootAction : BaseAction
{
    private enum State
    {
        Aiming,
        Shooting,
        Cooloff,
    }
    
    [Header("ShootAction State vars")]
    [SerializeField] float aimingStateTimer = 1f;
    [SerializeField] float shootingStateTimer = 0.1f;
    [SerializeField] float cooloffStateTimer = 0.5f;
    [SerializeField] float shootRotateToTargetTime = 0.1f;
    [SerializeField] int damageAmount = 40;
    [SerializeField] LayerMask obstaclesLayerMask;

    public event EventHandler OnShootAnimation;
    public static event EventHandler OnAnyShoot;

    float stateTimer;
    private Unit targetUnit;
    private bool canShootBullet;

    private int maxShootDistance =7;
    private State state;

    public override void InitializeAwakeActionData()
    {
        actionName = "Shoot";
        actionPointsCost = 1;
    }

    void Update()
    {
        if(!isActive) return;
        HandleShoothingStates();
    }

    private void HandleShoothingStates()
    {
        stateTimer -= Time.deltaTime;
        switch (state)
        { 
            case State.Aiming:
                Aim();
            break;

            case State.Shooting:
                if (canShootBullet)
                {
                    Shoot();
                    canShootBullet = false;
                }
            break;

            case State.Cooloff:
            break;
        }

        if(stateTimer <= 0f)
        {
            NextState();
        }
    }

    private void NextState()
    {
        switch (state)
        {
            case State.Aiming:
                state = State.Shooting;
                stateTimer = shootingStateTimer;
            break;

            case State.Shooting:
                state = State.Cooloff;
                stateTimer = cooloffStateTimer;
            break;

            case State.Cooloff:
                ActionComplete();
            break;
        }

    }

    private void Aim()
    {
        // Rotate to the target for shooting
        Vector3 aimDir = (targetUnit.GetUnitWorldPosition() - unit.GetUnitWorldPosition()).normalized;
        transform.forward = Vector3.Lerp(transform.forward,
        aimDir,
        Time.deltaTime * shootRotateToTargetTime);       
    }

    private void Shoot()
    {
        OnShootAnimation?.Invoke(this, EventArgs.Empty);
        OnAnyShoot?.Invoke(this, EventArgs.Empty);
        targetUnit.Damage(damageAmount,this);
    }

    public Unit GetTargetUnit()
    {
        return targetUnit;
    }

    public override List<GridPosition> GetValidActionGridPositionList()
    {
        GridPosition unitGridPosition = unit.GetUnitGridPosition();
        return GetValidActionGridPositionList(unitGridPosition);
    }

    public List<GridPosition> GetValidActionGridPositionList(GridPosition unitGridPosition)
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();
        LevelGrid levelGrid = unit.GetUnitLevelGrid();

        for (int x = -maxShootDistance; x <= maxShootDistance; x++)
        {
            for (int z = -maxShootDistance; z <= maxShootDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x,z);
                GridPosition testGridPosition = unitGridPosition + offsetGridPosition;

                int testDistance = Mathf.Abs(x) + Mathf.Abs(z);
                if(testDistance > maxShootDistance)
                {
                    // set the Shoot range from square to dimond shape
                    continue;
                }

                if (!levelGrid.IsValidGridPosition(testGridPosition))
                {
                    // check if the testGridPosition inside the grid bounds
                    continue;
                }

                if (!levelGrid.HasAnyUnitOnGridPosition(testGridPosition))
                {
                    // Grid position is empty, no Unit
                    continue;
                }

                Unit targetUnit = levelGrid.GetUnitAtGridPosition(testGridPosition);
                if (targetUnit.IsEnemy() == unit.IsEnemy())
                {
                    // the target Unit on the grid is on the same 'team' as the Unit
                    continue;
                }

                // Obstacle check, to prevent the Unit to shoot throw walls
                Vector3 unitWorldPosition = levelGrid.GetWorldPosition(unitGridPosition);
                Vector3 shootDir = (targetUnit.GetUnitWorldPosition() - unitWorldPosition).normalized;
                float shootDistance = Vector3.Distance(targetUnit.GetUnitWorldPosition(), unitWorldPosition);
                float unitShoulderHeight = 1.7f;
                if(
                    Physics.Raycast(unitWorldPosition + Vector3.up * unitShoulderHeight,
                        shootDir,
                        shootDistance,
                        obstaclesLayerMask))
                {
                    // Blocked by Obstacle
                    continue;
                }

                validGridPositionList.Add(testGridPosition);
            }
        }

        return validGridPositionList;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        targetUnit = LevelGrid.Instance.GetUnitAtGridPosition(gridPosition);
        canShootBullet = true;

        state = State.Aiming;
        stateTimer = aimingStateTimer;

        ActionStart(onActionComplete);
    }

    public int GetShootRange()
    {
        return maxShootDistance;
    }

/// <summary>
/// Gives the amount of target to Shoot at given gridPosition,
/// used for the enemy AI moveAction, so the enemy will move to a grid position where we can shoot at the player Unit
/// </summary>
/// <param name="gridPosition">the target grid Position to check</param>
/// <returns>number of target on a grid position</returns>
    public int GetTargetCountAtPosition(GridPosition gridPosition)
    {
        return GetValidActionGridPositionList(gridPosition).Count;
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        Unit targetUnit = LevelGrid.Instance.GetUnitAtGridPosition(gridPosition);
        float targetUnitHealthNormalized = targetUnit.GetHealthNormalized();
        // set the lowest health target as the highes score
        int targetUnitHealth = Mathf.RoundToInt((1 - targetUnitHealthNormalized) * 100);

        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            actionValue = 100 + targetUnitHealth,
        };
    }
}
