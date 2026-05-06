using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActionButtonUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI actionButtonTMP;
    [SerializeField] Button button;

    void Awake()
    {
        actionButtonTMP = GetComponentInChildren<TextMeshProUGUI>();
        button = GetComponent<Button>();
    }


    public void SetBaseAction(BaseAction baseAction)
    {
        actionButtonTMP.text = baseAction.GetActionName().ToUpper();
    }

}
