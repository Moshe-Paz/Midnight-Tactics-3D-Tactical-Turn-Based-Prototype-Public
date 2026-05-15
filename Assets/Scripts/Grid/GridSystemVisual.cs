using System;
using System.Collections.Generic;
using UnityEngine;

public class GridSystemVisual : MonoBehaviour
{
    [SerializeField] Transform gridSystemVisualPrefab;

    [Serializable] public struct GridVisualTypeMaterial
    {
        public GridVisualType gridVisualType;
        public Material material;
    }
    public enum GridVisualType
    {
        White,
        Blue,
        Red,
        RedSoft,
        Yellow
    }

    [SerializeField] private List<GridVisualTypeMaterial> gridVisualTypeMaterialList;

    private GridSystemVisualSingle[,] gridSystemVisualSingleArray;

    private LevelGrid levelGrid;
    private UnitActionSystem unitActionSystem;

    void Start()
    {
        levelGrid = LevelGrid.Instance;
        unitActionSystem = UnitActionSystem.Instance;
        unitActionSystem.OnSelectedActionChanged += UnitActionSystem_OnSelectedActionChanged;
        levelGrid.OnUnitMoveChange += LevelGrid_OnUnitMoveChange;
        Unit.OnAnyUnitDead += Unit_OnAnyUnitDead;
        TurnSystem.Instance.OnTrunChange += TurnSystem_OnTrunChange;
        SetGridSystemVisual();
        UpdateGridVisual();
    }

    void OnDestroy()
    {
        unitActionSystem.OnSelectedActionChanged -= UnitActionSystem_OnSelectedActionChanged;
        levelGrid.OnUnitMoveChange -= LevelGrid_OnUnitMoveChange;
        Unit.OnAnyUnitDead -= Unit_OnAnyUnitDead;
        TurnSystem.Instance.OnTrunChange -= TurnSystem_OnTrunChange;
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

    private void ShowGridPositionRange(GridPosition gridPosition, int range, GridVisualType gridVisualType)
    {
        List<GridPosition> gridPositionList = new List<GridPosition>();
        for(int x = -range; x<=range; x++)
        {
            for (int z = -range; z <= range; z++)
            {
                GridPosition testGridPosition = gridPosition + new GridPosition(x,z);
                if (!levelGrid.IsValidGridPosition(testGridPosition))
                {
                    // check if the testGridPosition inside the grid bounds
                    continue;
                }

                int testDistance = Mathf.Abs(x) + Mathf.Abs(z);
                if(testDistance > range)
                {
                    // set the Shoot range from square to dimond shape
                    continue;
                }

                gridPositionList.Add(testGridPosition);

            }
        }

        ShowGridPositionList(gridPositionList,gridVisualType);
    }

    private void ShowGridPositionRangeSquare(GridPosition gridPosition, int range, GridVisualType gridVisualType)
    {
        List<GridPosition> gridPositionList = new List<GridPosition>();
        for(int x = -range; x<=range; x++)
        {
            for (int z = -range; z <= range; z++)
            {
                GridPosition testGridPosition = gridPosition + new GridPosition(x,z);
                if (!levelGrid.IsValidGridPosition(testGridPosition))
                {
                    // check if the testGridPosition inside the grid bounds
                    continue;
                }

                gridPositionList.Add(testGridPosition);

            }
        }

        ShowGridPositionList(gridPositionList,gridVisualType);
    }

    public void ShowGridPositionList(List<GridPosition> gridPositionlist, GridVisualType gridVisualType)
    {
        foreach(GridPosition gridPosition in gridPositionlist)
        {
            gridSystemVisualSingleArray[gridPosition.x,gridPosition.z].Show(GetGridVisualTypeMaterial(gridVisualType));
        }
    }

    private void UpdateGridVisual()
    {
        HideAllGridPosition();


        Unit selectedUnit = unitActionSystem.GetSelectedUnit();
        if(selectedUnit == null) return;
        GridPosition selectedUnitGridPosition = selectedUnit.GetUnitGridPosition();
        BaseAction selectedAction = unitActionSystem.GetSelectedAction();

        if(selectedUnit == null)
        {
            HideAllGridPosition();
            return;
        }

        GridVisualType gridVisualType;

        switch (selectedAction)
        {
            default:
            case MoveAction moveAction:
                gridVisualType = GridVisualType.White;
            break;
            case SpinAction spinAction:
                gridVisualType = GridVisualType.Blue;
            break;
            case InteractAction interactAction:
                gridVisualType = GridVisualType.Blue;
            break;
            case GrenadeAction grenadeAction:
                gridVisualType = GridVisualType.Yellow;
            break;
            case ShootAction shootAction:
                gridVisualType = GridVisualType.Red;
                int unitActionShootRange = shootAction.GetShootRange();
                ShowGridPositionRange(selectedUnitGridPosition,unitActionShootRange,GridVisualType.RedSoft);
            break;
            case SwordAction swordAction:
                gridVisualType = GridVisualType.Red;
                int unitActionSwordRange = swordAction.GetSwordAttackRange();
                ShowGridPositionRangeSquare(selectedUnitGridPosition,unitActionSwordRange,GridVisualType.RedSoft);
            break;
        }

        ShowGridPositionList(selectedAction.GetValidActionGridPositionList(),gridVisualType);
    }

    private void UnitActionSystem_OnSelectedActionChanged(object sender, EventArgs empty)
    {
        UpdateGridVisual();
    }
    private void LevelGrid_OnUnitMoveChange(object sender, EventArgs empty)
    {
        UpdateGridVisual();
    }
    private void Unit_OnAnyUnitDead(object sender, EventArgs empty)
    {
        Unit unit = sender as Unit;
        if (!unit.IsEnemy())
        {
            HideAllGridPosition();
        }
    }
    private void TurnSystem_OnTrunChange(object sender, EventArgs empty)
    {
        if (!TurnSystem.Instance.IsPlayerTrun())
        {
            HideAllGridPosition();
        }
        // else
        // {
        //     UpdateGridVisual();
        // }  
    }

    private Material GetGridVisualTypeMaterial(GridVisualType gridVisualType)
    {
        foreach(GridVisualTypeMaterial gridVisualTypeMaterial in gridVisualTypeMaterialList)
        {
            if(gridVisualTypeMaterial.gridVisualType == gridVisualType)
            {
                return gridVisualTypeMaterial.material;
            }
        }
        Debug.LogError("Could not find GridVisualTypeMaterial for GridVisualType " + gridVisualType);
        return null;
    }
}
