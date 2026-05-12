using System;
using UnityEngine;

public class UnitAnimator : MonoBehaviour
{

    [Header("Shooting vars")]
    [SerializeField] Transform bulletProjectilePrefab;
    [SerializeField] Transform firePoint;

    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
    private static readonly int Shoot = Animator.StringToHash("Shoot");
    private static readonly int GrenadeHash = Animator.StringToHash("Grenade");
    private Animator animator;
    private MoveAction moveAction;
    private ShootAction shootAction;
    private GrenadeAction grenadeAction;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        if(TryGetComponent<MoveAction>(out MoveAction moveAction))
        {
            this.moveAction = moveAction;
            this.moveAction.OnMoveAnimation += MoveAction_OnMoveAction;
        }
        if(TryGetComponent<ShootAction>(out ShootAction shootAction))
        {
            this.shootAction = shootAction;
            this.shootAction.OnShootAnimation += ShootAction_OnShootAnimation;
        }
        if(TryGetComponent<GrenadeAction>(out GrenadeAction grenadeAction))
        {
            this.grenadeAction = grenadeAction;
            this.grenadeAction.onGrenadeAction += GrenadeAction_onGrenadeAction;
        }
    }

    private void GrenadeAction_onGrenadeAction(object sender, EventArgs empty)
    {
        animator.SetTrigger(GrenadeHash);
    }

    private void MoveAction_OnMoveAction(object sender, bool IsWalking)
    {
        animator.SetBool(IsWalkingHash, IsWalking);
    }
    private void ShootAction_OnShootAnimation(object sender, EventArgs empty)
    {
        animator.SetTrigger(Shoot);

        Transform bulletProjectileTransform = Instantiate(bulletProjectilePrefab,
        firePoint.position,
        Quaternion.identity);

        BulletProjectile bulletProjectile = bulletProjectileTransform.GetComponent<BulletProjectile>();
        // return the Unit world position pivot (feet)
        Vector3 targetUnitWorldPosition = shootAction.GetTargetUnit().GetUnitWorldPosition();

        // setting the Y of the position to be the same as the firePoint
        // In the future can Add diffrent points on the target like head, body, hands for different damage amount
        // and shoot succsess %
        targetUnitWorldPosition.y = firePoint.position.y;

        bulletProjectile.Setup(targetUnitWorldPosition);
    }

}
