using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotateSpeed = 20f;
    [SerializeField] private Vector3 targetPosition;
    private Animator animator;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }
    void Update()
    {
        // Left mouse button
        if (Input.GetMouseButtonDown(0))
        {
            Move(MouseWorld.GetPosition());
        }
        HandleMovement();
    }
    private void Move(Vector3 targetPosition)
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
            
        }
    }
}
