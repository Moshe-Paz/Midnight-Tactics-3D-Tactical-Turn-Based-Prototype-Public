using System;
using UnityEngine;

public class UnitAnimator : MonoBehaviour
{
    
    [Header("Shooting vars")]
    [SerializeField] Transform bulletProjectilePrefab;
    [SerializeField] Transform firePoint;

    [Header("Unit Props")]
    [SerializeField] Transform unitRifle;
    [SerializeField] Transform unitSword;

    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
    private static readonly int Shoot = Animator.StringToHash("Shoot");
    private static readonly int GrenadeHash = Animator.StringToHash("Grenade");
    private static readonly int SwordHash = Animator.StringToHash("Sword");
    private Animator animator;
    private ShootAction shootAction;
    private MoveAction moveAction;
    private GrenadeAction grenadeAction;
    private SwordAction swordAction;


    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        if(TryGetComponent<MoveAction>(out MoveAction moveAction))
        {
            this.moveAction = moveAction;
            moveAction.OnMoveAnimation += MoveAction_OnMoveAction;
        }
        if(TryGetComponent<ShootAction>(out ShootAction shootAction))
        {
            this.shootAction = shootAction;
            this.shootAction.OnShootAnimation += ShootAction_OnShootAnimation;
        }
        if(TryGetComponent<GrenadeAction>(out GrenadeAction grenadeAction))
        {
            this.grenadeAction = grenadeAction;
            grenadeAction.OnGrenadeActionStart += GrenadeAction_OnGrenadeActionStart;
            grenadeAction.OnGrenadeActionEnd += GrenadeAction_OnGrenadeActionEnd;
        }
        if(TryGetComponent<SwordAction>(out SwordAction swordAction))
        {
            this.swordAction = swordAction;
            swordAction.OnSwordActionStart += SwordAction_OnSwordActionStart;
            swordAction.OnSwordActionEnd += SwordAction_OnSwordActionEnd;
        }
    }

    void Start()
    {
        EquipRifle();
    }

    void OnDestroy()
    {
        moveAction.OnMoveAnimation -= MoveAction_OnMoveAction;
        shootAction.OnShootAnimation -= ShootAction_OnShootAnimation;
        grenadeAction.OnGrenadeActionStart -= GrenadeAction_OnGrenadeActionStart;
        grenadeAction.OnGrenadeActionEnd -= GrenadeAction_OnGrenadeActionEnd;
        swordAction.OnSwordActionStart -= SwordAction_OnSwordActionStart;
        swordAction.OnSwordActionEnd -= SwordAction_OnSwordActionEnd;
    }

    private void GrenadeAction_OnGrenadeActionStart(object sender, EventArgs empty)
    {
        HideAllProps();
        animator.SetTrigger(GrenadeHash);
        
    }
    private void GrenadeAction_OnGrenadeActionEnd(object sender, EventArgs empty)
    {
        EquipRifle();
    }

    private void SwordAction_OnSwordActionStart(object sender, EventArgs empty)
    {
        EquipSword();
        animator.SetTrigger(SwordHash);
    }
    private void SwordAction_OnSwordActionEnd(object sender, EventArgs empty)
    {
        EquipRifle();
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

    private void EquipRifle()
    {
        unitRifle.gameObject.SetActive(true);
        unitSword.gameObject.SetActive(false);
    }
    private void EquipSword()
    {
        unitRifle.gameObject.SetActive(false);
        unitSword.gameObject.SetActive(true);
    }

    private void HideAllProps()
    {
        unitRifle.gameObject.SetActive(false);
        unitSword.gameObject.SetActive(false);
    }

}
