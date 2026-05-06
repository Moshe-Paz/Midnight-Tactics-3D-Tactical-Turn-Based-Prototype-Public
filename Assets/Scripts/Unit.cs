using System;
using UnityEngine;

public class Unit : MonoBehaviour
{
    
    [SerializeField] private GridPosition gridPosition;
    public static event EventHandler OnAnyActionPointsChanged;
    private LevelGrid levelGrid;
    private MoveAction moveAction;
    private SpinAction spinAction;
    private BaseAction[] baseActionArray;
    [SerializeField] private int maxAtionPoints = 2;
    private int currentActionPoints;
    private TurnSystem turnSystem;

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
        baseActionArray = GetComponents<BaseAction>();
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
    }

    public MoveAction GetMoveAction()
    {
        return moveAction;
    }

    public SpinAction GetSpinAction()
    {
        return spinAction;
    }

    public BaseAction[] GetBaseActionArray()
    {
        return baseActionArray;
    }

    public GridPosition GetUnitGridPosition()
    {
        return gridPosition;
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
    
    private bool CanSpendActionPointsToTakeAction(int actionPointCost)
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
    }

    private void ResetUnitActionPoints()
    {
        currentActionPoints = maxAtionPoints;
        OnAnyActionPointsChanged?.Invoke(this, EventArgs.Empty);
    }

    private void TurnSystem_OnTrunChange(object sender, EventArgs empty)
    {
        ResetUnitActionPoints();
    }

    
}
