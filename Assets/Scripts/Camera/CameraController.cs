using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] CinemachineCamera cinemachineCamera;
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float rotateSpeed = 100f;
    [SerializeField] float zoomAmount = 1f;
    [SerializeField] float zoomSpeed = 5f;
    [SerializeField] private Transform groundTransform;

    Vector3 targetFollowOffset;
    private Bounds groundBounds;
    private CinemachineFollow cinemachineFollow;

    const float MIN_FOLLOW_Y_AMOUNT = 2f;
    const float MAX_FOLLOW_Y_AMOUNT = 12f;


    void Awake()
    {
        cinemachineCamera = FindAnyObjectByType<CinemachineCamera>();
        cinemachineFollow = cinemachineCamera.GetComponent<CinemachineFollow>();
    }
    void Start()
    { 
        targetFollowOffset = cinemachineFollow.FollowOffset;
        groundBounds = groundTransform.GetComponent<MeshRenderer>().bounds;
    }
    void Update()
    {
        MoveCamera();
        RotateCamera();
        ZoomCamera();
    }

    private void MoveCamera()
    {
        Vector2 inputMoveDir = InputManager.Instance.GetCameraControllVector();

        Vector3 moveVector = transform.forward*inputMoveDir.y + transform.right*inputMoveDir.x;
        moveVector.y = 0f;
        moveVector.Normalize();
        transform.position += Time.deltaTime * moveSpeed * moveVector;

        ClampCameraPosition();
    }

    private void RotateCamera()
    {
        Vector3 inputRotateDir = new(0,0,0);
        inputRotateDir.y = InputManager.Instance.GetCameraRotateAmount();

        transform.eulerAngles += Time.deltaTime * rotateSpeed * inputRotateDir;
    }

    private void ZoomCamera()
    {
        targetFollowOffset.y += InputManager.Instance.GetCameraZoomAmount() * zoomAmount;

        targetFollowOffset.y = Mathf.Clamp(targetFollowOffset.y,MIN_FOLLOW_Y_AMOUNT,MAX_FOLLOW_Y_AMOUNT);
        cinemachineFollow.FollowOffset = Vector3.Lerp(cinemachineFollow.FollowOffset,
        targetFollowOffset,
        Time.deltaTime*zoomSpeed);
    }

    private void ClampCameraPosition()
    {
        Vector3 position = transform.position;

        float cameraPaddingX = 10f;
        float camePaddingZ = 8f;

        position.x = Mathf.Clamp(
            position.x,
            groundBounds.min.x + cameraPaddingX,
            groundBounds.max.x - cameraPaddingX
        );

        position.z = Mathf.Clamp(
            position.z,
            groundBounds.min.z + camePaddingZ,
            groundBounds.max.z - camePaddingZ 
        );

        transform.position = position;
    }
}
