using UnityEngine;

public class PathNode
{
    private int gCost;
    private int fCost;
    private int hCost;
    private PathNode cameFromPathNode;
    private GridPosition gridPosition;
    public PathNode(GridPosition gridPosition)
    {
        this.gridPosition = gridPosition;
    }


    public override string ToString()
    {
        return gridPosition.ToString();
    }

    public int GetGcost()
    {
        return gCost;
    }
    public int GetFcost()
    {
        return fCost;
    }
    public int GetHcost()
    {
        return hCost;
    }
}
