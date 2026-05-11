using TMPro;
using UnityEngine;

public class GridDebugObject : MonoBehaviour
{
    [SerializeField] TextMeshPro textMeshPro;
    private object gridObject;

    void Awake()
    {
        textMeshPro = GetComponentInChildren<TextMeshPro>();
    }

    protected virtual void Update()
    {
        SetGridDebugText();
    }

    public virtual void SetGridObject(object gridObject)
    {
        this.gridObject = gridObject;
    }

    public virtual void SetGridDebugText()
    {
        textMeshPro.text = gridObject.ToString();
    }
}
