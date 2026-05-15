using System;
using UnityEngine;

public class ScreenShakeActions : MonoBehaviour
{
    [SerializeField] float shakeIntensity = 1f;
    private void Start()
    {
        ShootAction.OnAnyShoot += ShootAction_OnAnyShoot;
        GrenadeProjectile.OnAnyGrenadeExploded += GrenadeProjectile_OnAnyGrenadeExploded;
        SwordAction.OnAnySwordDamage +=  SwordAction_OnAnySwordDamage;
    }

    void OnDestroy()
    {
        ShootAction.OnAnyShoot -= ShootAction_OnAnyShoot;
        GrenadeProjectile.OnAnyGrenadeExploded -= GrenadeProjectile_OnAnyGrenadeExploded;
        SwordAction.OnAnySwordDamage -=  SwordAction_OnAnySwordDamage;
    }

    private void GrenadeProjectile_OnAnyGrenadeExploded(object sender, EventArgs empty)
    {
        ScreenShake.Instance.Shake(shakeIntensity * 5f);
    }

    private void ShootAction_OnAnyShoot(object sender, EventArgs empty)
    {
        ScreenShake.Instance.Shake(shakeIntensity);
    }

    private void SwordAction_OnAnySwordDamage(object sender, EventArgs empty)
    {
        ScreenShake.Instance.Shake(shakeIntensity *2f);
    }

    
}
