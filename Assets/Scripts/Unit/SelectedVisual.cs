using System;
using UnityEngine;

public class SelectedVisual : MonoBehaviour
{
    [SerializeField] private Unit unit;
    private MeshRenderer meshRenderer;
    private UnitActionSystem unitActionSystem;

    void Awake()
    {
        unit = GetComponentInParent<Unit>();
        meshRenderer = GetComponent<MeshRenderer>();
    }

    void Start()
    {
        unitActionSystem = UnitActionSystem.Instance;
        unitActionSystem.OnSelectedUnitChanged += UnitActionSystem_OnSelectedUnitChanged;
        TurnSystem.Instance.OnTrunChange += TurnSystem_OnTrunChange;
        UpdateVisual();
    }

    private void TurnSystem_OnTrunChange(object sender, EventArgs e)
    {
        meshRenderer.enabled = false;
    }


    private void UnitActionSystem_OnSelectedUnitChanged(object sender, EventArgs empty)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if(unitActionSystem.GetSelectedUnit() == null) return;
        if(unit == unitActionSystem.GetSelectedUnit())
        {
            meshRenderer.enabled = true;
        }
        else
        {
            meshRenderer.enabled = false;
        }
    }

    private void OnDestroy()
    {
        unitActionSystem.OnSelectedUnitChanged -= UnitActionSystem_OnSelectedUnitChanged;
        TurnSystem.Instance.OnTrunChange -= TurnSystem_OnTrunChange;
    }
}
