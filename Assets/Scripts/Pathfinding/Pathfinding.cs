using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Pathfinding : MonoBehaviour
{
    [SerializeField] private Transform gridDebugObjectPrefab;
    [SerializeField] private LayerMask obstaclesLayerMask;
    public static Pathfinding Instance {get; private set;}

    private const int MOVE_STRAIGHT_COST = 10;
    private const int MOVE_DIAGONAL_COST = 14;
    private int width;
    private int height;
    private float cellSize;
    private GridSystem<PathNode> gridSystem;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

    }

    public void Setup(int width, int height, float cellSize)
    {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;

        gridSystem = new GridSystem<PathNode>(width,height,cellSize,
            (GridSystem<PathNode> g, GridPosition gridPosition) => new PathNode(gridPosition));

        //gridSystem.CreateDebugObject(gridDebugObjectPrefab);

        SetupWalkableObjects();
    }

    private void SetupWalkableObjects()
    {
        for(int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                GridPosition gridPosition = new GridPosition(x,z);
                Vector3 worldPosition = LevelGrid.Instance.GetWorldPosition(gridPosition);
                float raycastOffsetDistance = 5f;
                if(Physics.Raycast(worldPosition + Vector3.down * raycastOffsetDistance
                    ,Vector3.up,
                    raycastOffsetDistance * 2,
                    obstaclesLayerMask))
                {
                    // there is a obstacle on this GridPosition
                    PathNode pathNode = GetNode(x,z);
                    pathNode.SetIsWalkable(false);
                }
            }
        }
    }

    public List<GridPosition> FindPath(GridPosition startGridPosition, GridPosition endGridPosition, out int pathLength)
    {
        List<PathNode> openList = new List<PathNode>();
        List<PathNode> closeList = new List<PathNode>();

        PathNode startNode = gridSystem.GetGridObject(startGridPosition);
        PathNode endNode = gridSystem.GetGridObject(endGridPosition);
        openList.Add(startNode);

        for (int x = 0; x < gridSystem.GetWidth(); x++)
        {
            for (int z = 0; z < gridSystem.GetHeight(); z++)
            {
                GridPosition gridPosition = new GridPosition(x,z);
                PathNode pathNode = gridSystem.GetGridObject(gridPosition);

                pathNode.SetGCost(int.MaxValue);
                pathNode.SetHCost(0);
                pathNode.CalculateFCost();
                pathNode.ResetCameFromPathNode();
            }
        }

        startNode.SetGCost(0);
        startNode.SetHCost(CalculateDistance(startGridPosition,endGridPosition));
        startNode.CalculateFCost();

        while(openList.Count > 0)
        {
            PathNode currentNode = GetLowestFCostPathNode(openList);

            if(currentNode == endNode)
            {
                //Reach final node
                pathLength = endNode.GetFcost();
                return CalculatePath(endNode);
            }

            openList.Remove(currentNode);
            closeList.Add(currentNode);

            foreach (PathNode neighbourNode in GetNeighbourList(currentNode))
            {
                // check if we already checked the neighbourNode
                if (closeList.Contains(neighbourNode))
                {
                    continue;
                }
                // check if the neighbourNode is walkable
                if (!neighbourNode.IsWalkable())
                {
                    closeList.Add(neighbourNode);
                    continue;
                }

                int tentativeGCost = currentNode.GetGcost() +
                    CalculateDistance(currentNode.GetGridPosition() ,neighbourNode.GetGridPosition());
                if(tentativeGCost < neighbourNode.GetGcost())
                {
                    neighbourNode.SetCameFromPathNode(currentNode);
                    neighbourNode.SetGCost(tentativeGCost);
                    neighbourNode.SetHCost(CalculateDistance(neighbourNode.GetGridPosition(), endGridPosition));
                    neighbourNode.CalculateFCost();

                    if (!openList.Contains(neighbourNode))
                    {
                        openList.Add(neighbourNode);
                    }
                }
            }
        }

        // No path found
        pathLength = 0;
        return null;
    }


    public int CalculateDistance(GridPosition a, GridPosition b)
    {
        GridPosition gridPositionDistance = a - b;
        int xDistance = Mathf.Abs(gridPositionDistance.x);
        int zDistance = Mathf.Abs(gridPositionDistance.z);
        int remaining = Mathf.Abs(xDistance - zDistance);
        return MOVE_DIAGONAL_COST * Mathf.Min(xDistance,zDistance) + MOVE_STRAIGHT_COST * remaining;
    }

    private PathNode GetLowestFCostPathNode(List<PathNode> pathNodeList)
    {
        PathNode lowesFCostPathNode = pathNodeList[0];
        for (int i = 0; i < pathNodeList.Count; i++)
        {
            if(pathNodeList[i].GetFcost() < lowesFCostPathNode.GetFcost())
            {
                lowesFCostPathNode = pathNodeList[i];
            }
        }

        return lowesFCostPathNode;
    }

    private PathNode GetNode(int x, int z)
    {
        return gridSystem.GetGridObject(new GridPosition(x,z));
    }

    private List<PathNode> GetNeighbourList(PathNode currentNode)
    {
        List<PathNode> neighbourList = new List<PathNode>();

        GridPosition gridPosition = currentNode.GetGridPosition();

        // check the grid position is valid
        if(gridPosition.x -1 >= 0)
        {
            // Add left neighbour
            neighbourList.Add(GetNode(gridPosition.x - 1, gridPosition.z));
            if(gridPosition.z -1 >= 0)
            {
                // Add left down neighbour
                neighbourList.Add(GetNode(gridPosition.x -1, gridPosition.z - 1)); 
            }
            if(gridPosition.z + 1 < gridSystem.GetHeight())
            {
                // Add left up neighbour
                neighbourList.Add(GetNode(gridPosition.x -1, gridPosition.z + 1));
            }
        }

        // check the grid position is valid
        if(gridPosition.x + 1 < gridSystem.GetWidth())
        {
            // Add right neighbour
            neighbourList.Add(GetNode(gridPosition.x + 1, gridPosition.z));
            if(gridPosition.z -1 >= 0)
            {
                // Add right down neighbour
                neighbourList.Add(GetNode(gridPosition.x + 1, gridPosition.z - 1)); 
            }
            if(gridPosition.z + 1 < gridSystem.GetHeight())
            {
                // Add right up neighbour
                neighbourList.Add(GetNode(gridPosition.x + 1, gridPosition.z + 1));               
            }
        }
        if(gridPosition.z -1 >= 0)
        {
            // Add down neighbour
            neighbourList.Add(GetNode(gridPosition.x, gridPosition.z - 1));            
        }
        if(gridPosition.z + 1 < gridSystem.GetHeight())
        {
            // Add up neighbour
            neighbourList.Add(GetNode(gridPosition.x, gridPosition.z + 1));          
        }

        return neighbourList;
    }

    private List<GridPosition> CalculatePath(PathNode endNode)
    {
        List<PathNode> pathNodeList = new List<PathNode>();
        pathNodeList.Add(endNode);

        PathNode currentNode = endNode;
        while(currentNode.GetCameFromPathNode() != null)
        {
            pathNodeList.Add(currentNode.GetCameFromPathNode());
            currentNode = currentNode.GetCameFromPathNode();
        }

        pathNodeList.Reverse();

        List<GridPosition> gridPositionList = new List<GridPosition>();
        foreach (PathNode pathNode in pathNodeList)
        {
            gridPositionList.Add(pathNode.GetGridPosition());
        }

        return gridPositionList;
    }

    public bool IsWalkableGridPosition(GridPosition gridPosition)
    {
        return gridSystem.GetGridObject(gridPosition).IsWalkable();
    }

    public void SetIsWalkableGridPosition(GridPosition gridPosition, bool isWalkable)
    {
        gridSystem.GetGridObject(gridPosition).SetIsWalkable(isWalkable);
    }

    public bool HasPath(GridPosition startGridPosition, GridPosition endGridPosition)
    {
       return FindPath(startGridPosition,endGridPosition, out int pathLength) != null;
    }

    public int GetPathLength(GridPosition startGridPosition, GridPosition endGridPosition)
    {
        FindPath(startGridPosition,endGridPosition, out int pathLength);
        return pathLength;
    }
}
