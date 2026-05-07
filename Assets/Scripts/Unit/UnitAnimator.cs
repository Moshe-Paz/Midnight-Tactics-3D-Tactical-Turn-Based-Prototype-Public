using System;
using UnityEngine;

public class UnitAnimator : MonoBehaviour
{
    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
    private static readonly int Shoot = Animator.StringToHash("Shoot");
    private Animator animator;
    private MoveAction moveAction;
    private ShootAction shootAction;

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
    }

    private void MoveAction_OnMoveAction(object sender, bool IsWalking)
    {
        animator.SetBool(IsWalkingHash, IsWalking);
    }
    private void ShootAction_OnShootAnimation(object sender, EventArgs empty)
    {
        animator.SetTrigger(Shoot);
    }

}
