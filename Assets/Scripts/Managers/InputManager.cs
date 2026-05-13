using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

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
    }

    public Vector2 GetMouseScreenPosition()
    {
        return Input.mousePosition;
    }

    public bool IsMouseButtonDown(int mouseButton)
    {
        return Input.GetMouseButtonDown(mouseButton);
    }

    public Vector2 GetCameraControllVector()
    {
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
    }

    public float GetCameraRotateAmount()
    {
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
    }

    public float GetCameraZoomAmount()
    {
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
    }
}
