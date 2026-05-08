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

    public event EventHandler OnShootAnimation;

    float stateTimer;
    private Unit targetUnit;
    private bool canShootBullet;

    private int maxShootDistance =7;
    private State state;

    public override void InitializeAwakeActionData()
    {
        actionName = "Shoot";
        actionPointsCost = 2;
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
        targetUnit.Damage(damageAmount,this);
    }

    public Unit GetTargetUnit()
    {
        return targetUnit;
    }

    public override List<GridPosition> GetValidActionGridPositionList()
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();
        GridPosition unitGridPosition = unit.GetUnitGridPosition();
        LevelGrid levelGrid = unit.GetUnitLevelGrid();

        for (int x = -maxShootDistance; x < maxShootDistance; x++)
        {
            for (int z = -maxShootDistance; z < maxShootDistance; z++)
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
}
