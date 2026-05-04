using TMPro;
using UnityEngine;

public class GridDebugObject : MonoBehaviour
{
    [SerializeField] TextMeshPro textMeshPro;
    private GridObject gridObject;

    void Awake()
    {
        textMeshPro = GetComponentInChildren<TextMeshPro>();
    }

    void Update()
    {
        SetGridDebugText();
    }

    public void SetGridObject(GridObject gridObject)
    {
        this.gridObject = gridObject;
    }

    private void SetGridDebugText()
    {
        textMeshPro.text = gridObject.ToString();
    }
}
