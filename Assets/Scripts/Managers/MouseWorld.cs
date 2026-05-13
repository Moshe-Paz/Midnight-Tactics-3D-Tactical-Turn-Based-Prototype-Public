using UnityEngine;

public class MouseWorld : MonoBehaviour
{
    private static MouseWorld instance;
    [SerializeField] private LayerMask mousePlaneLayer;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public static Vector3 GetPosition()
    {
        Vector3 position;
        Ray ray = Camera.main.ScreenPointToRay(InputManager.Instance.GetMouseScreenPosition());
        Physics.Raycast(ray,out RaycastHit raycastHit,float.MaxValue,instance.mousePlaneLayer);
        position = raycastHit.point;
        return position;

    }
}
