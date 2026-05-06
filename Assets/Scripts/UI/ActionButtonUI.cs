using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActionButtonUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI actionButtonTMP;
    [SerializeField] Button button;

    private UnitActionSystem unitActionSystem;

    void Awake()
    {
        actionButtonTMP = GetComponentInChildren<TextMeshProUGUI>();
        button = GetComponent<Button>();
    }

    void Start()
    {
        unitActionSystem = UnitActionSystem.Instance;
    }


    public void SetBaseAction(BaseAction baseAction)
    {
        actionButtonTMP.text = baseAction.GetActionName().ToUpper();

        button.onClick.AddListener(() =>
        {
            unitActionSystem.SetSelectedAction(baseAction);
        });
    }

}
