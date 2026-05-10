using System;
using UnityEngine;

public class Unit : MonoBehaviour
{
    
    [SerializeField] private GridPosition gridPosition;
    [SerializeField] private int maxAtionPoints = 2;
    [SerializeField] bool isEnemy;
    public static event EventHandler OnAnyActionPointsChanged;
    public static event EventHandler OnAnyUnitSpawned;
    public static event EventHandler OnAnyUnitDead;
    public event EventHandler OnActionPointsChangedUI;
    private LevelGrid levelGrid;
    private MoveAction moveAction;
    private SpinAction spinAction;
    private ShootAction shootAction;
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
    }

    private void InitalizeUnitValue()
    {
        moveAction = GetComponent<MoveAction>();
        spinAction = GetComponent<SpinAction>();
        shootAction = GetComponent<ShootAction>();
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

    public MoveAction GetMoveAction()
    {
        return moveAction;
    }
    public SpinAction GetSpinAction()
    {
        return spinAction;
    }
    public ShootAction GetShootAction()
    {
        return shootAction;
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

    public float GetHealthNormalized()
    {
        return healthSystem.GetHealthNormalized();
    }

    
}
