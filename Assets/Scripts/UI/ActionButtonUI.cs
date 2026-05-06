using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActionButtonUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI actionButtonTMP;
    [SerializeField] Button button;
    [SerializeField] GameObject selectedVisualTransform;

    private UnitActionSystem unitActionSystem;
    private BaseAction baseAction;

    void Awake()
    {
        actionButtonTMP = GetComponentInChildren<TextMeshProUGUI>();
        button = GetComponent<Button>();
        unitActionSystem = UnitActionSystem.Instance;
    }


    public void SetBaseAction(BaseAction baseAction)
    {
        this.baseAction = baseAction;
        actionButtonTMP.text = baseAction.GetActionName().ToUpper();

        button.onClick.AddListener(() =>
        {
            unitActionSystem.SetSelectedAction(baseAction);
        });
    }
    public void UpdateSelectedVisual()
    {
        BaseAction selectedBaseAction  = unitActionSystem.GetSelectedAction();
        
        selectedVisualTransform.SetActive(selectedBaseAction == baseAction);
    }

}
