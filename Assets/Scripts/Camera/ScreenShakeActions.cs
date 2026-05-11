using System;
using UnityEngine;

public class ScreenShakeActions : MonoBehaviour
{
    [SerializeField] float shakeIntensity = 5f;
    private void Start()
    {
        ShootAction.OnAnyShoot += ShootAction_OnAnyShoot;
    }

    private void ShootAction_OnAnyShoot(object sender, EventArgs empty)
    {
        ScreenShake.Instance.Shake(shakeIntensity);
    }
}
