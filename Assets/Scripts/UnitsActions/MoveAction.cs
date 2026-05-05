using System.Collections.Generic;
using UnityEngine;

public class MoveAction : MonoBehaviour
{

    [SerializeField] private Vector3 targetPosition;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotateSpeed = 20f;
    [SerializeField] int maxMoveDistance = 4;

    private Animator animator;
    private Unit unit;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        unit = GetComponent<Unit>();
    }

    void Start()
    {
        targetPosition = transform.position;
    }

    public void Move(Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
    }

    void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        float stopDistance = .1f;
        if (Vector3.Distance(transform.position, targetPosition) > stopDistance)
        {
            Vector3 distance = (this.targetPosition - transform.position).normalized;
            transform.position += Time.deltaTime*moveSpeed*distance;
            animator.SetBool("IsWalking", true);

            transform.forward = Vector3.Lerp(transform.forward,distance,Time.deltaTime*rotateSpeed);
        }
        else
        {
            transform.position = targetPosition;
            animator.SetBool("IsWalking", false);

            LevelGrid levelGrid = unit.GetUnitLevelGrid();
            GridPosition gridPosition  = unit.GetUnitGridPosition();

            GridPosition newGridPosition = levelGrid.GetGridPosition(transform.position);
            if(newGridPosition != gridPosition)
            {
            levelGrid.UnitMovedGridPosition(unit,gridPosition,newGridPosition);
            unit.SetUnitGridPosition(newGridPosition);
            }
            
        }
    }

    public List<GridPosition> GetValidActionGridPositionList()
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();
        GridPosition unitGridPosition = unit.GetUnitGridPosition();

        for (int x = -maxMoveDistance; x < maxMoveDistance; x++)
        {
            for (int z = -maxMoveDistance; z < maxMoveDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x,z);
                GridPosition testGridPosition = unitGridPosition + offsetGridPosition;
            }
        }


        return validGridPositionList;

    }
}
