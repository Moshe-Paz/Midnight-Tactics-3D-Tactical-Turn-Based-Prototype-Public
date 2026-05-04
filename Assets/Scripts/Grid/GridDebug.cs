using UnityEngine;

public class GridDebug : MonoBehaviour
{
    [SerializeField] private Transform gridDebugObjectPrefab;
    private GridSystem gridSystem;
    private void Start()
    {
       gridSystem = new GridSystem(10,10,2f);
       gridSystem.CreateDebugObject(gridDebugObjectPrefab);
    }


    private void Update()
    {
        Debug.Log(gridSystem.GetGridPosition(MouseWorld.GetPosition()));
    }
}
