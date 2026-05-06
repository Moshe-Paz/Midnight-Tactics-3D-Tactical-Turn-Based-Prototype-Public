using UnityEngine;

public class Unit : MonoBehaviour
{
    
    [SerializeField] private GridPosition gridPosition;
    private LevelGrid levelGrid;
    private MoveAction moveAction;
    private SpinAction spinAction;
    private BaseAction[] baseActionArray;


    void Awake()
    {
        InitalizeUnitValue();
    }
    void Start()
    {
        
        InitalizeUnitGridValues();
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

    private void InitalizeUnitValue()
    {
        moveAction = GetComponent<MoveAction>();
        spinAction = GetComponent<SpinAction>();
        baseActionArray = GetComponents<BaseAction>();
    }

    private void InitalizeUnitGridValues()
    {
        levelGrid = LevelGrid.Instance;
        gridPosition = levelGrid.GetGridPosition(transform.position);
        levelGrid.AddUnitAtGridPosition(gridPosition,this);
    }

    
}
