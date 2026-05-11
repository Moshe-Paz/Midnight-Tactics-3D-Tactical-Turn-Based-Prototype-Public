using UnityEngine;

public class PathNode
{
    private int gCost;
    private int fCost;
    private int hCost;
    private PathNode cameFromPathNode;
    private GridPosition gridPosition;
    private bool isWalkable = true;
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

    public void SetGCost(int gCost)
    {
        this.gCost = gCost;
    }
    public void SetHCost(int hCost)
    {
        this.hCost = hCost;
    }
    public void CalculateFCost()
    {
        fCost = gCost + hCost;
    }
    public void ResetCameFromPathNode()
    {
        cameFromPathNode = null;
    }
    public void SetCameFromPathNode( PathNode pathNode)
    {
        cameFromPathNode = pathNode;
    }
    public PathNode GetCameFromPathNode()
    {
        return cameFromPathNode;
    }
    public GridPosition GetGridPosition()
    {
        return gridPosition;
    }
    public bool IsWalkable()
    {
        return isWalkable;
    }
    public void SetIsWalkable(bool isWalkable)
    {
        this.isWalkable = isWalkable;
    }
}
