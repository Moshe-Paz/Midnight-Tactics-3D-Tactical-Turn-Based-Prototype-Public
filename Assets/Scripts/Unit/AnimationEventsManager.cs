using UnityEngine;

public class AnimationEventsManager : MonoBehaviour
{
    private GrenadeAction grenadeAction;

    void Awake()
    {
        if(GetComponentInParent<GrenadeAction>() != null)
        {
            grenadeAction = GetComponentInParent<GrenadeAction>();
        }
    }
    public void ThrowGrenade()
    {
        grenadeAction.ThrowGrenade();
    }
}
