using UnityEngine;
using UnityEngine.InputSystem;

public class Unit : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private Vector3 targetPosition;

    private InputAction moveDebug;

    void Awake()
    {
        moveDebug = InputSystem.actions.FindAction("MoveDebug");
    }

    void OnEnable()
    {
        moveDebug.Enable();
    }

    void OnDisable()
    {
        moveDebug.Disable();
    }

    void Update()
    {
        // .triggered == Input.GetKeyDown 
        if (moveDebug.triggered)
        {
            Move(new Vector3(3,0,4));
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
        }
        else
        {
            transform.position = targetPosition;
            
        }
    }
}
