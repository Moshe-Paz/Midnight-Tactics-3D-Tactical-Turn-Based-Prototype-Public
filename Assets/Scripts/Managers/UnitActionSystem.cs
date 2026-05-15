using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnitActionSystem : MonoBehaviour
{
    public event EventHandler OnSelectedUnitChanged;
    public event EventHandler OnSelectedActionChanged;
    public event EventHandler OnActionStarted;
    public event EventHandler<bool> OnBusyChange;
    public static UnitActionSystem Instance {get; private set;}
    [SerializeField] Unit selectedUnit;
    [SerializeField] LayerMask unitLayerMask;

    private BaseAction selectedAction;

    private bool isBusy;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    

    void Start()
    {
        SetSelectedUnit(selectedUnit);
        TurnSystem.Instance.OnTrunChange += TurnSystem_OnTrunChange;
    }

    private void TurnSystem_OnTrunChange(object sender, EventArgs e)
    {
        selectedUnit = null;
    }

    void Update()
    {
        if(!TurnSystem.Instance.IsPlayerTrun()) return;
        if(isBusy) return;
        if(EventSystem.current.IsPointerOverGameObject()) return;
        if(TryHandleUnitSelection()) return;
        HandleSelectedAction();
    }

    private void HandleSelectedAction()
    {
        // Left mouse button
        if (InputManager.Instance.IsMouseButtonDown(0) && selectedUnit !=null)
        {
            GridPosition mouseGridPosition = LevelGrid.Instance.GetGridPosition(MouseWorld.GetPosition());
            if (selectedAction.IsValidActionGridPosition(mouseGridPosition) 
                && selectedUnit.TrySpendActionPointsToTakeAction(selectedAction))
            {
                SetBusy();
                selectedAction.TakeAction(mouseGridPosition,ClearBusy);

                OnActionStarted?.Invoke(this,EventArgs.Empty);
            }
        }
    }

    private void SetBusy()
    {
        isBusy = true;
        OnBusyChange?.Invoke(this,isBusy);
    }

    private void ClearBusy()
    {
        isBusy = false;
        OnBusyChange?.Invoke(this,isBusy);
    }

    private bool TryHandleUnitSelection()
    {
        // Right mouse button
        if (InputManager.Instance.IsMouseButtonDown(1))
        {
            Ray ray = Camera.main.ScreenPointToRay(InputManager.Instance.GetMouseScreenPosition());
            if(Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, unitLayerMask))
            {
                if (raycastHit.collider.TryGetComponent<Unit>(out Unit unit))
                {
                    if(unit == selectedUnit || unit.IsEnemy())
                    {
                        return false;
                    }
                    SetSelectedUnit(unit);
                    return true;
                }
            }
        }
        return false;
    }

    private void SetSelectedUnit(Unit unit)
    {
        selectedUnit = unit;
        SetSelectedAction(unit.GetAction<MoveAction>());

        // check there is no null ( there is a supscribe to the event) if there is fire the event
        OnSelectedUnitChanged?.Invoke(this,EventArgs.Empty);
    }

    public void SetSelectedAction(BaseAction baseAction)
    {
        selectedAction = baseAction;
        OnSelectedActionChanged?.Invoke(this,EventArgs.Empty);
    }

    public Unit GetSelectedUnit()
    {
        return selectedUnit;
    }

    public BaseAction GetSelectedAction()
    {
        return selectedAction;
    }
}
