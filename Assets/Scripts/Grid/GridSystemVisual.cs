using System.Collections.Generic;
using UnityEngine;

public class GridSystemVisual : MonoBehaviour
{
    [SerializeField] Transform gridSystemVisualPrefab;

    private GridSystemVisualSingle[,] gridSystemVisualSingleArray;

    private LevelGrid levelGrid;
    private UnitActionSystem unitActionSystem;

    void Start()
    {
        levelGrid = LevelGrid.Instance;
        unitActionSystem = UnitActionSystem.Instance;
        SetGridSystemVisual();
    }

    void Update()
    {
        UpdateGridVisual();
    }


    private void SetGridSystemVisual()
    {
        int width = levelGrid.GetWidth();
        int height = levelGrid.GetHeight();
        gridSystemVisualSingleArray = new GridSystemVisualSingle[width,height];

        for (int x = 0; x < width ; x++)
        {
            for (int z = 0; z < height ; z++)
            {
                GridPosition gridPosition = new GridPosition(x,z);
                Transform gridSystemVisualSingleTransform = Instantiate(gridSystemVisualPrefab,
                levelGrid.GetWorldPosition(gridPosition),
                Quaternion.identity);

                GridSystemVisualSingle gridSystemVisualSingle = gridSystemVisualSingleTransform.GetComponent<GridSystemVisualSingle>();

                gridSystemVisualSingleArray[x,z] = gridSystemVisualSingle;
            }
        }
    }

    public void HideAllGridPosition()
    {
        int width = levelGrid.GetWidth();
        int height = levelGrid.GetHeight();

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                gridSystemVisualSingleArray[x,z].Hide();
            }
        }
    }

    public void ShowGridPositionList(List<GridPosition> gridPositionlist)
    {
        foreach(GridPosition gridPosition in gridPositionlist)
        {
            gridSystemVisualSingleArray[gridPosition.x,gridPosition.z].Show();
        }
    }

    private void UpdateGridVisual()
    {
        HideAllGridPosition();

        BaseAction selectedAction = unitActionSystem.GetSelectedAction();
        ShowGridPositionList(selectedAction.GetValidActionGridPositionList());
    }
}
