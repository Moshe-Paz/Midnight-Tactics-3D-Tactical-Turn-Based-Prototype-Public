using TMPro;
using UnityEngine;

public class PathFindingGridDebugObject : GridDebugObject
{
    [SerializeField] private TextMeshPro gCostText;
    [SerializeField] private TextMeshPro hCostText;
    [SerializeField] private TextMeshPro fCostText;

    private PathNode pathNode;
    public override void SetGridObject(object gridObject)
    {
        base.SetGridObject(gridObject);
        pathNode = (PathNode)gridObject;
    }

    protected override void Update()
    {
        base.Update();
        // SetGridDebugText();
    }

    public override void SetGridDebugText()
    {
        base.SetGridDebugText();
        gCostText.text = pathNode.GetGcost().ToString();
        fCostText.text = pathNode.GetFcost().ToString();
        hCostText.text = pathNode.GetHcost().ToString();
    }
}
