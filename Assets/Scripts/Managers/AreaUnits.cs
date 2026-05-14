using System.Collections.Generic;
using UnityEngine;

public class AreaUnits : MonoBehaviour
{
    private List<Transform> objectList;
    void Start()
    {
        DisableAreaUnits();
    }

    public void EnableObjectList()
    {
        foreach (Transform unitTransform in objectList)
        {
            unitTransform.gameObject.SetActive(true);
        }
    }
    private void DisableAreaUnits()
    {
        objectList = new List<Transform>();
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform unitTransform = transform.GetChild(i);
            objectList.Add(unitTransform);
            unitTransform.gameObject.SetActive(false);
        }
    }

}
