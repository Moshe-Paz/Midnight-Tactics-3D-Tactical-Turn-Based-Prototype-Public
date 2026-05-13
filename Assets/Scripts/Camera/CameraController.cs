using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] CinemachineCamera cinemachineCamera;
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float rotateSpeed = 100f;
    [SerializeField] float zoomAmount = 1f;
    [SerializeField] float zoomSpeed = 5f;

    Vector3 targetFollowOffset;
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
        transform.position += Time.deltaTime * moveSpeed * moveVector;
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
}
