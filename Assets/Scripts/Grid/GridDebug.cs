using UnityEngine;

public class GridDebug : MonoBehaviour
{
    private GridSystem gridSystem;
    private void Start()
    {
       gridSystem = new GridSystem(10,10,2f);
    }


    private void Update()
    {
        Debug.Log(gridSystem.GetGridPosition(MouseWorld.GetPosition()));
    }
}
