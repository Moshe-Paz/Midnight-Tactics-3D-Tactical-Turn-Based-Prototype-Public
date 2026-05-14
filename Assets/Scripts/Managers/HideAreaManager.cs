using UnityEngine;

public class HideAreaManager : MonoBehaviour
{
    [SerializeField] private Transform hiddenPlanesParentTransform;
    [SerializeField] private Transform areaUnitsParentTransform;
    [SerializeField] private int areaIndex;
    private AreaUnits areaUnits;

    void Awake()
    {
        areaUnits = GetComponentInChildren<AreaUnits>();
    }

    void Start()
    {
        GameLevelManager.Instance.AddHideAreaToList(this);
    }

    public int GetAreaIndex()
    {
        return areaIndex;
    }


    private void SetAreaUnitsActive()
    {
        for (int i = 0; i < areaUnitsParentTransform.childCount; i++)
        {
            Transform areaUnit = areaUnitsParentTransform.GetChild(i);
            if(areaUnit.TryGetComponent<Unit>(out Unit unit))
            {
                unit.SetIsActive(true);
            }
        }
    }

    public void SetHiddenAreaActive()
    {
        for (int i = 0; i < hiddenPlanesParentTransform.childCount; i++)
        {
            Transform hiddenArea = hiddenPlanesParentTransform.GetChild(i);
            hiddenArea.gameObject.SetActive(false);
        }
        areaUnits.EnableObjectList();
        SetAreaUnitsActive();
    }
}
