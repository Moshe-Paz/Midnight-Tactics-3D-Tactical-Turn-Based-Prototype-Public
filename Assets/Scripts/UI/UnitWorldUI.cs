using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UnitWorldUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI actionPointsTMP;
    [SerializeField] private Image healthBarImage;

    private HealthSystem healthSystem;
    private Unit unit;


    void Start()
    {
        UpdateActionPointsText();
        UpdateHealthBar();
    }
    void Awake()
    {
        unit = GetComponentInParent<Unit>();
        unit.OnActionPointsChangedUI += Unit_OnActionPointsChangedUI;
        healthSystem = GetComponentInParent<HealthSystem>();
        healthSystem.OnDamged += HealthSystem_OnDamged;
    }

    void OnDestroy()
    {
        unit.OnActionPointsChangedUI -= Unit_OnActionPointsChangedUI;
        healthSystem.OnDamged -= HealthSystem_OnDamged;
    }

    private void UpdateActionPointsText()
    {
        actionPointsTMP.text = unit.GetCurrentActionPoints().ToString();
    }

    private void Unit_OnActionPointsChangedUI(object sender, EventArgs empty)
    {
        UpdateActionPointsText();
    }

    private void UpdateHealthBar()
    {
        healthBarImage.fillAmount = healthSystem.GetHealthNormalized();
    }

    private void HealthSystem_OnDamged(object sender, EventArgs empty)
    {
        UpdateHealthBar();
    }
}
