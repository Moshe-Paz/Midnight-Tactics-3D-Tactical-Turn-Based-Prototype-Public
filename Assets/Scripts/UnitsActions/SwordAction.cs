using System;
using System.Collections.Generic;
using UnityEngine;

public class SwordAction : BaseAction
{
    [Header("SwordAction State vars ")]
    [SerializeField] private int maxSwordAttackDistance = 1;
    [SerializeField] private float beforHitStateTimer = 0.7f;
    [SerializeField] private float afterHitStateTimer = 0.5f;
    [SerializeField] private int damageAmount = 100;
    [SerializeField] private float RotateToTargetTime = 50f;

    public event EventHandler OnSwordActionStart;
    public event EventHandler OnSwordActionEnd;
    public static event EventHandler OnAnySwordDamage;

    private enum State
    {
        SwingingSwordBeforeHit,
        SwingingSwordAfterHit
    }
    private State state;
    private float stateTimer;
    private Unit targetUnit;

    public override void InitializeAwakeActionData()
    {
        actionName = "Sword";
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
            case State.SwingingSwordBeforeHit:
                RotateToTarget();
            break;

            case State.SwingingSwordAfterHit:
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
            case State.SwingingSwordBeforeHit:
                state = State.SwingingSwordAfterHit;
                stateTimer = afterHitStateTimer;
                targetUnit.Damage(damageAmount,this);
                OnAnySwordDamage?.Invoke(this, EventArgs.Empty);
            break;

            case State.SwingingSwordAfterHit:
                OnSwordActionEnd.Invoke(this, EventArgs.Empty);
                ActionComplete();
            break;
        }

    }

    private void RotateToTarget()
    {
        // Rotate to the target for shooting
        Vector3 aimDir = (targetUnit.GetUnitWorldPosition() - unit.GetUnitWorldPosition()).normalized;
        transform.forward = Vector3.Lerp(transform.forward,
        aimDir,
        Time.deltaTime * RotateToTargetTime);       
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        targetUnit = LevelGrid.Instance.GetUnitAtGridPosition(gridPosition);
        state = State.SwingingSwordBeforeHit;
        stateTimer = beforHitStateTimer;
        OnSwordActionStart?.Invoke(this, EventArgs.Empty);
        ActionStart(onActionComplete);
    }

    public int GetSwordAttackRange()
    {
        return maxSwordAttackDistance;
    }

    public override List<GridPosition> GetValidActionGridPositionList()
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();
        GridPosition unitGridPosition = unit.GetUnitGridPosition();
        LevelGrid levelGrid = unit.GetUnitLevelGrid();

        for (int x = -maxSwordAttackDistance; x <= maxSwordAttackDistance; x++)
        {
            for (int z = -maxSwordAttackDistance; z <= maxSwordAttackDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x,z);
                GridPosition testGridPosition = unitGridPosition + offsetGridPosition;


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
    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            actionValue = 200
        };
    }
}
