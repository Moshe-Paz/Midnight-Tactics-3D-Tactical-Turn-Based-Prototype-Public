public class GridObject
{
    
    private GridSystem gridSystem;
    private GridPosition gridPosition;

    public GridObject(GridSystem gridSystem, GridPosition gridPosition)
    {
        this.gridPosition = gridPosition;
        this.gridSystem = gridSystem;
    }

    public override string ToString()
    {
        return $"{gridPosition.x},{gridPosition.z}";
    }

}
