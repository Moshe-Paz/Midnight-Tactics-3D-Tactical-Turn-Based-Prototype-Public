using TMPro;
using UnityEngine;

public class PathFindingGridDebugObject : GridDebugObject
{
    [SerializeField] private TextMeshPro gCostText;
    [SerializeField] private TextMeshPro hCostText;
    [SerializeField] private TextMeshPro fCostText;
    [SerializeField] private SpriteRenderer isWalkableSprite;
    private bool show = true;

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
        ShowIsWalkable();
    }

    private void ShowIsWalkable()
    {
        isWalkableSprite.color = pathNode.IsWalkable() ? Color.green: Color.red;
        if (Input.GetKeyDown(KeyCode.P))
        {
            show = !show;
            isWalkableSprite.gameObject.SetActive(show);
        }
    }
}
