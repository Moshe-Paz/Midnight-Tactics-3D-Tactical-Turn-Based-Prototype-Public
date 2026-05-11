using System.Collections.Generic;
using UnityEngine;

public class TestScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            GridPosition mouseGridPosition = LevelGrid.Instance.GetGridPosition(MouseWorld.GetPosition());
            GridPosition startGridPosition = new GridPosition(0,0);
            List<GridPosition> gridPostionList = Pathfinding.Instance.FindPath(startGridPosition,mouseGridPosition);

            for (int i = 0; i < gridPostionList.Count -1; i++)
            {
                Debug.DrawLine(
                    LevelGrid.Instance.GetWorldPosition(gridPostionList[i]),
                    LevelGrid.Instance.GetWorldPosition(gridPostionList[i + 1]),
                    Color.red,
                    10f
                );
            }
        }
    }
}
