using UnityEngine;

public class ActionBusyUI : MonoBehaviour
{

    void Start()
    {
        UnitActionSystem.Instance.OnBusyChange += UnitActionSystem_OnBusyChange;
        HandleBusyVisible(false);
    }


    private void HandleBusyVisible(bool isBusy)
    {
        gameObject.SetActive(isBusy);
    }

    private void UnitActionSystem_OnBusyChange(object sender,bool isBusy)
    {
        HandleBusyVisible(isBusy);
    }


}
