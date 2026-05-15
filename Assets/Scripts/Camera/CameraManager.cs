using System;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] GameObject actionCamera;
    [SerializeField] float cameraHeight = 1.7f;
    [SerializeField] float shoulderOffsetAmount = 0.5f;

    private void Start()
    {
        BaseAction.OnAnyActionStarted += BaseAction_OnAnyActionStarted;
        BaseAction.OnAnyActionCompleted += BaseAction_OnAnyActionCompleted;

        HideActionCamera();
    }

    void OnDestroy()
    {
        BaseAction.OnAnyActionStarted -= BaseAction_OnAnyActionStarted;
        BaseAction.OnAnyActionCompleted -= BaseAction_OnAnyActionCompleted;
    }
    private void ShowActionCamera()
    {
        actionCamera.SetActive(true);
    }

    private void HideActionCamera()
    {
        actionCamera.SetActive(false);
    }

    private void SetUpActionCamera(Unit shooterUnit, Unit targetUnit)
    {
        Vector3 cameraUnitHeight = Vector3.up * cameraHeight;
        Vector3 shootDir = (targetUnit.GetUnitWorldPosition() - shooterUnit.GetUnitWorldPosition()).normalized;

        Vector3 shoulderOffset = Quaternion.Euler(0,90,0) * shootDir * shoulderOffsetAmount;
        Vector3 actionCameraPosition = shooterUnit.GetUnitWorldPosition() +
            cameraUnitHeight + 
            shoulderOffset + 
            (shootDir * -1);
        actionCamera.transform.position = actionCameraPosition;
        actionCamera.transform.LookAt(targetUnit.GetUnitWorldPosition() + cameraUnitHeight);
    }

    private void BaseAction_OnAnyActionStarted(object sender, EventArgs empty)
    {
        switch (sender)
        {
            case ShootAction shootAction:
            SetUpActionCamera(shootAction.GetUnit(), shootAction.GetTargetUnit());
            ShowActionCamera();
            break;
            
        }
    }
        private void BaseAction_OnAnyActionCompleted(object sender, EventArgs empty)
    {
        switch (sender)
        {
            case ShootAction shootAction:
            HideActionCamera();
            break;
            
        }
    }
}
