using UnityEngine;

public class UnitActionSystem : MonoBehaviour
{
    [SerializeField] Unit selectedUnit;
    [SerializeField] LayerMask unitLayerMask;

    void Update()
    {
        // Left mouse button
        if (Input.GetMouseButtonDown(0) && selectedUnit!=null)
        {
           selectedUnit.Move(MouseWorld.GetPosition());
        }
        // Right mouse button
        if (Input.GetMouseButtonDown(1))
        {
            TryHandleUnitSelection();
        }
    }

    private void TryHandleUnitSelection()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if(Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, unitLayerMask))
        {
            if (raycastHit.collider.TryGetComponent<Unit>(out Unit unit))
            {
                selectedUnit = unit;
            }
        }


    }
}
