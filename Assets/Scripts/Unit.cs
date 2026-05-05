using UnityEngine;

public class Unit : MonoBehaviour
{
    
    [SerializeField] private GridPosition gridPosition;
    private LevelGrid levelGrid;
    private MoveAction moveAction;

    void Start()
    {
        InitalizeUnitValue();
    }

    public MoveAction GetMoveAction()
    {
        return moveAction;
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
        levelGrid = LevelGrid.Instance;
        gridPosition = levelGrid.GetGridPosition(transform.position);
        levelGrid.AddUnitAtGridPosition(gridPosition,this);
    }

    
}
