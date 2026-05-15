using System;
using UnityEngine;

public class Unit : MonoBehaviour
{
    
    [SerializeField] private GridPosition gridPosition;
    [SerializeField] private int maxAtionPoints = 2;
    [SerializeField] private bool isEnemy;
    [SerializeField] private bool isActive = false;
    public static event EventHandler OnAnyActionPointsChanged;
    public static event EventHandler OnAnyUnitSpawned;
    public static event EventHandler OnAnyUnitDead;
    public event EventHandler OnActionPointsChangedUI;
    private LevelGrid levelGrid;
    private BaseAction[] baseActionArray;
    private int currentActionPoints;
    private TurnSystem turnSystem;
    private HealthSystem healthSystem;

    void Awake()
    {
        InitalizeUnitValue();
        
    }
    void Start()
    {
        InitalizeUnitGridValues();
        SubscribeToEvents();

        if(IsEnemy() && isActive)
        {
            UnitManager.Instance.AddActiveEnemyToList(this);
        }
    }

    private void InitalizeUnitValue()
    {
        baseActionArray = GetComponents<BaseAction>();
        healthSystem = GetComponent<HealthSystem>();
        currentActionPoints = maxAtionPoints;
    }

    private void InitalizeUnitGridValues()
    {
        levelGrid = LevelGrid.Instance;
        gridPosition = levelGrid.GetGridPosition(transform.position);
        levelGrid.AddUnitAtGridPosition(gridPosition,this);
    }

    private void SubscribeToEvents()
    {
        turnSystem = TurnSystem.Instance;
        turnSystem.OnTrunChange += TurnSystem_OnTrunChange;
        healthSystem.OnDeath += HealthSystem_OnDeath;

        OnAnyUnitSpawned?.Invoke(this, EventArgs.Empty);
    }

    public int GetMaxActionPoints()
    {
        return maxAtionPoints;
    }

    public T GetAction<T>() where T : BaseAction
    {
        foreach (BaseAction baseAction in baseActionArray)
        {
            if(baseAction is T)
            {
                return (T)baseAction;
            }
        }
        return null;
    }

    public BaseAction[] GetBaseActionArray()
    {
        return baseActionArray;
    }

    public GridPosition GetUnitGridPosition()
    {
        return gridPosition;
    }

    public Vector3 GetUnitWorldPosition()
    {
        return transform.position;
    }

    public LevelGrid GetUnitLevelGrid()
    {
        return levelGrid;
    }

    public void SetUnitGridPosition(GridPosition gridPosition)
    {
        this.gridPosition = gridPosition;
    }

    public int GetCurrentActionPoints()
    {
        return currentActionPoints;
    }

    public int GetBaseActionCost(BaseAction baseAction)
    {
       return baseAction.GetActionPointsCost();
    }

    public bool IsEnemy()
    {
        return isEnemy;
    }
    public bool IsActive()
    {
        return isActive;
    }
    public void SetIsActive(bool isActive)
    {
        if (IsEnemy()&& !this.isActive && isActive)
        {
            this.isActive = isActive;
            UnitManager.Instance.AddActiveEnemyToList(this);
        }
    }

    public bool TrySpendActionPointsToTakeAction(BaseAction baseAction)
    {
        int actionPointCost = baseAction.GetActionPointsCost();

        if (CanSpendActionPointsToTakeAction(actionPointCost))
        {
            SpendActionPoints(actionPointCost);
            return true;
        }
        else
        {
            return false;
        }
    }
    
    public bool CanSpendActionPointsToTakeAction(int actionPointCost)
    {
        if(currentActionPoints >= actionPointCost)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void SpendActionPoints(int amount)
    {
        currentActionPoints -= amount;
        OnAnyActionPointsChanged?.Invoke(this, EventArgs.Empty);
        OnActionPointsChangedUI?.Invoke(this, EventArgs.Empty);
    }

    private void ResetUnitActionPoints()
    {
        currentActionPoints = maxAtionPoints;
        OnAnyActionPointsChanged?.Invoke(this, EventArgs.Empty);
        OnActionPointsChangedUI?.Invoke(this, EventArgs.Empty);
    }

    private void TurnSystem_OnTrunChange(object sender, EventArgs empty)
    {
        if((IsEnemy() && !turnSystem.IsPlayerTrun()) || 
            !IsEnemy() && turnSystem.IsPlayerTrun())
        {
            ResetUnitActionPoints();
        }
        
    }

    private void HealthSystem_OnDeath(object sender, EventArgs empty)
    {
        levelGrid.RemoveUnitAtGridPosition(gridPosition, this);
        Destroy(gameObject);

        OnAnyUnitDead?.Invoke(this, EventArgs.Empty);
    }
    public void Damage(int damageAmount, BaseAction baseAction)
    {
        healthSystem.Damage(damageAmount,baseAction);
    }
    public void DamageByExplosionBarrier(int damageAmount)
    {
        healthSystem.DamageByExplosionBarrier(damageAmount);
    }

    public float GetHealthNormalized()
    {
        return healthSystem.GetHealthNormalized();
    }

    
}
