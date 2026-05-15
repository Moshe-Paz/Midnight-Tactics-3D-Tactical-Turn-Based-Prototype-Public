using System;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private float timer = 2f;
    private TurnSystem turnSystem;

    private enum State
    {
        WaitingForEnemyTurn,
        TakingTurn,
        Busy,
    }

    private State state;

    void Awake()
    {
        // the first turn is the player
        state = State.WaitingForEnemyTurn;
    }

    void Start()
    {
        turnSystem = TurnSystem.Instance;
        turnSystem.OnTrunChange += turnSystem_OnTrunChange;
    }

    void OnDestroy()
    {
        turnSystem.OnTrunChange -= turnSystem_OnTrunChange;
    }

    void Update()
    {
        if(turnSystem.IsPlayerTrun()) return;
        EnemyStates();
    }

    private void EnemyStates()
    {
        switch (state)
        {
            
            case State.WaitingForEnemyTurn:
                break;

            case State.TakingTurn:
                timer -= Time.deltaTime;
                if(timer <= 0f)
                {
                    
                    if (TryTakeEnemyAIAction(SetStateTakingTurn))
                    {
                        state = State.Busy;
                    }
                    else
                    {
                        // No more enemies have action they can take, end enemy turn
                        turnSystem.NextTurn();
                    }
                }
                break;

            case State.Busy:
                break;
        }
    }
    
    private void SetStateTakingTurn()
    {
        timer = 0.5f;
        state = State.TakingTurn;
    }

    private void turnSystem_OnTrunChange(object sender, EventArgs empty)
    {
        if (!turnSystem.IsPlayerTrun())
        {
            state = State.TakingTurn;
            timer = 2f;
        }
    }

    /// <summary>
    /// Try to take enemies action, cycle throw the enemyList
    /// </summary>
    /// <param name="onEnemyAIActionComplete">run when the action completed</param>
    /// <returns>retun bool if there more enemies </returns>

    private bool TryTakeEnemyAIAction(Action onEnemyAIActionComplete)
    {
        foreach (Unit unit in UnitManager.Instance.GetEnemyUnitList())
        {
            if (TryTakeEnemyUnitAIAction(unit, onEnemyAIActionComplete))
            {
                return true;
            }
            
        }

        return false;
    }

/// <summary>
/// for each enemy, Try to take action
/// </summary>
/// <param name="enemyUnit">the enemy unit that will try to take an action </param>
/// <param name="onEnemyAIActionComplete">run when the action completed</param>
/// <returns>retun bool if can take action</returns>
    private bool TryTakeEnemyUnitAIAction(Unit enemyUnit, Action onEnemyAIActionComplete)
    {
        EnemyAIAction bestEnemyAIAction = null;
        BaseAction bestBaseAction = null;

        // cycle throw all the actions the enemy can take
        foreach (BaseAction baseAction in enemyUnit.GetBaseActionArray())
        {
            // test if the enemy have the action points to take an action
            if (!enemyUnit.CanSpendActionPointsToTakeAction(baseAction.GetActionPointsCost()))
            {
                // Enemy cannot afford this action
                continue;
            }
            // if its the first action we set it as the best one
            if(bestEnemyAIAction == null)
            {
                bestEnemyAIAction = baseAction.GetBestEnemyAIAction();
                bestBaseAction = baseAction;
            }
            // if its not the first action, we check each one is the best based on the action score
            else
            {
                EnemyAIAction testEnemyAIAction = baseAction.GetBestEnemyAIAction();
                if (testEnemyAIAction != null)
                {
                    if(testEnemyAIAction.actionValue > bestEnemyAIAction.actionValue)
                    {
                        bestEnemyAIAction = testEnemyAIAction;
                        bestBaseAction = baseAction;
                    }
                }

            }
        }

        // the enemy have the best Action and he can spent action points to use it
        if(bestEnemyAIAction !=null && enemyUnit.TrySpendActionPointsToTakeAction(bestBaseAction))
        {
            bestBaseAction.TakeAction(bestEnemyAIAction.gridPosition,onEnemyAIActionComplete);
            return true;
        }
        else
        {
            return false;
        }
    }
}
