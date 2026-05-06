using UnityEngine;

public class Unit : MonoBehaviour
{
    
    [SerializeField] private GridPosition gridPosition;
    private LevelGrid levelGrid;
    private MoveAction moveAction;
    private SpinAction spinAction;
    private BaseAction[] baseActionArray;
    [SerializeField] private int maxAtionPoints = 2;
    private int currentActionPoints;


    void Awake()
    {
        InitalizeUnitValue();
    }
    void Start()
    {
        InitalizeUnitGridValues();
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
    }

    public void ResetUnitActionPoints()
    {
        currentActionPoints = maxAtionPoints;
    }

    
}
