using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotateSpeed = 20f;
    [SerializeField] private Vector3 targetPosition;
    [SerializeField] private GridPosition gridPosition;
    private LevelGrid levelGrid;
    private Animator animator;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        InitalizeUnitValue();
    }
    void Update()
    {
        HandleMovement();
    }
    public void Move(Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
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

            GridPosition newGridPosition = levelGrid.GetGridPosition(transform.position);
            if(newGridPosition != gridPosition)
            {
            levelGrid.UnitMovedGridPosition(this,gridPosition,newGridPosition);
            gridPosition = newGridPosition;
            }
            
        }


    }

    private void InitalizeUnitValue()
    {
        targetPosition = transform.position;
        levelGrid = LevelGrid.Instance;
        gridPosition = levelGrid.GetGridPosition(transform.position);
        levelGrid.AddUnitAtGridPosition(gridPosition,this);
    }

    
}
