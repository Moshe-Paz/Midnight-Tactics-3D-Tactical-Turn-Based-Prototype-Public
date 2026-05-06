using System;
using UnityEngine;

public abstract class BaseAction : MonoBehaviour
{
    protected bool isActive;
    protected Unit unit;
    protected Action onActionComplete;
    protected String actionName;

    protected virtual void Awake()
    {
        unit = GetComponent<Unit>();
    }

    public abstract String GetActionName();
}
