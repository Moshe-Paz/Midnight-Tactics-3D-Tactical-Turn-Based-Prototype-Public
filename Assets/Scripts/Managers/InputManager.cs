#define USE_NEW_INPUT_SYSTEM
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;
    private PlayerInputAction playerInputAction;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        playerInputAction = new PlayerInputAction();
        playerInputAction.Player.Enable();
    }

    void Start()
    {
        WinIntructible.OnAnyClick += WinIntructible_OnAnyClick;
    }

    void OnDestroy()
    {
        WinIntructible.OnAnyClick -= WinIntructible_OnAnyClick;
    }

    private void WinIntructible_OnAnyClick(object sender, EventArgs e)
    {
        playerInputAction.Player.Disable();
    }

    public Vector2 GetMouseScreenPosition()
    {
#if USE_NEW_INPUT_SYSTEM

        return Mouse.current.position.ReadValue();
#else
        return Input.mousePosition;
#endif
    }

    public bool IsMouseButtonDown(int mouseButton)
    {
#if USE_NEW_INPUT_SYSTEM

        if(mouseButton == 0)
        {
            return playerInputAction.Player.MouseClickLeft.WasPressedThisFrame();
        }
        else
        {
            return playerInputAction.Player.MouseClickRight.WasPressedThisFrame();
        }
#else
        return Input.GetMouseButtonDown(mouseButton);
#endif
    }

    public Vector2 GetCameraControllVector()
    {
#if USE_NEW_INPUT_SYSTEM

        return playerInputAction.Player.CameraMovement.ReadValue<Vector2>();
#else
        Vector2 inputMoveDir = new(0,0);

        if (Input.GetKey(KeyCode.W))
        {
            inputMoveDir.y = 1f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            inputMoveDir.y = -1f;
        }
        if (Input.GetKey(KeyCode.A))
        {
            inputMoveDir.x = -1f;
        }
        if (Input.GetKey(KeyCode.D))
        {
            inputMoveDir.x = 1f;
        }

        return inputMoveDir;
#endif
    }

    public float GetCameraRotateAmount()
    {
#if USE_NEW_INPUT_SYSTEM

        return playerInputAction.Player.CameraRotate.ReadValue<float>();
#else
        float rotateAmount = 0;
        if (Input.GetKey(KeyCode.Q))
        {
            rotateAmount = 1f;
        }
        if (Input.GetKey(KeyCode.E))
        {
            rotateAmount = -1f;
        }

        return rotateAmount;
#endif
    }

    public float GetCameraZoomAmount()
    {
#if USE_NEW_INPUT_SYSTEM

        return playerInputAction.Player.CameraZoom.ReadValue<float>();
#else
        float zoomAmount = 0;
        float scrollYDelta = Input.mouseScrollDelta.y;
        if(scrollYDelta > 0)
        {
            zoomAmount = 1;
        }
        if(scrollYDelta < 0)
        {
            zoomAmount = -1;

        }

        return zoomAmount;
#endif
    }
}
