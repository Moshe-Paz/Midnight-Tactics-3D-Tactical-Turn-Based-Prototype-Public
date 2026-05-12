using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UnitActionSystemUI : MonoBehaviour
{
    [SerializeField] private Transform actionButtonUIPrefab;
    [SerializeField] private Transform actionButtonContainerTransform;
    [SerializeField] private TextMeshProUGUI actionPointsTMP;

    private UnitActionSystem unitActionSystem;
    private List<ActionButtonUI> actionButtonUIList;
    // private TurnSystem turnSystem;

    void Awake()
    {
        actionButtonUIList = new List<ActionButtonUI>();
        unitActionSystem = UnitActionSystem.Instance;
        // turnSystem = TurnSystem.Instance;
        
    }

    private void Start()
    {
        SubscribeToEvents();
        CreateUnitActionButtons();
        UpdateSelectedVisual();
        UpdateActionPoints();
    }

    private void SubscribeToEvents()
    {
        unitActionSystem.OnSelectedUnitChanged += UnitActionSystem_OnSelectedUnitChanged;
        unitActionSystem.OnSelectedActionChanged += UnitActionSystem_OnSelectedActionChanged;
        Unit.OnAnyUnitDead += Unit_OnAnyUnitDead;
        // unitActionSystem.OnActionStarted += UnitActionSystem_OnActionStarted;  
        // turnSystem.OnTrunChange += TurnSystem_OnTrunChange;
        // Unit.OnAnyActionPointsChanged += Unit_OnAnyActionPointsChanged;
        
    }

    private void ClearUnitActionUI()
    {
        foreach(Transform buttonTransform in actionButtonContainerTransform)
        {
            Destroy(buttonTransform.gameObject);
        }
        actionPointsTMP.gameObject.SetActive(false);
        actionButtonUIList.Clear();
    }

    private void CreateUnitActionButtons()
    {
        foreach(Transform buttonTransform in actionButtonContainerTransform)
        {
            Destroy(buttonTransform.gameObject);
        }

        actionButtonUIList.Clear();
        actionPointsTMP.gameObject.SetActive(true);
        
        Unit selectedUnit = unitActionSystem.GetSelectedUnit();

        foreach(BaseAction baseAction in selectedUnit.GetBaseActionArray())
        {
            Transform actionButtonTransform = Instantiate(actionButtonUIPrefab,actionButtonContainerTransform);
            ActionButtonUI actionButtonUI = actionButtonTransform.GetComponent<ActionButtonUI>();

            actionButtonUI.SetBaseAction(baseAction);
            actionButtonUIList.Add(actionButtonUI);
        }
    }

    private void UnitActionSystem_OnSelectedUnitChanged(object sender, EventArgs empty)
    {
        CreateUnitActionButtons();
        UpdateSelectedVisual();
        //UpdateActionPoints();
    }

    private void UnitActionSystem_OnSelectedActionChanged(object sender, EventArgs empty)
    {
        UpdateSelectedVisual();
        UpdateActionPoints();
    }

    private void Unit_OnAnyUnitDead(object sender, EventArgs empty)
    {
        Unit unit = sender as Unit;
        if (!unit.IsEnemy())
        {
            ClearUnitActionUI();
        }
    }

    // private void UnitActionSystem_OnActionStarted(object sender, EventArgs empty)
    // {
    //     UpdateActionPoints();
    // }

    private void UpdateSelectedVisual()
    {
        
        foreach(ActionButtonUI actionButtonUI in actionButtonUIList)
        {
            actionButtonUI.UpdateSelectedVisual();
        }
    }

    private void UpdateActionPoints()
    {
        Unit selectedUnit = unitActionSystem.GetSelectedUnit();
        BaseAction baseAction = unitActionSystem.GetSelectedAction();

        actionPointsTMP.text = "Action Points: " + selectedUnit.GetBaseActionCost(baseAction);
    }

    // private void TurnSystem_OnTrunChange(object sender, EventArgs empty)
    // {
    //     UpdateActionPoints();
    // }

    // private void Unit_OnAnyActionPointsChanged(object sender, EventArgs empty)
    // {
    //     UpdateActionPoints();
    // }

}
