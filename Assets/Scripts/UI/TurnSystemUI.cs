using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurnSystemUI : MonoBehaviour
{
    [SerializeField] Button endTurnButton;
    [SerializeField] TextMeshProUGUI currentTurnTMP;
    [SerializeField] TextMeshProUGUI instructionTMP;
    [SerializeField] GameObject enemyTurnUI;

    private TurnSystem turnSystem;


    void Start()
    {
        turnSystem = TurnSystem.Instance;
        turnSystem.OnTrunChange += TurnSystem_OnTrunChange;
        SetEndTurnButton();
        SetCurrentTurnTMP();
        UpdateEnemyTurnUI();
        UpdateEndTurnButtonVisibilty();
    }

    private void SetEndTurnButton()
    {
        endTurnButton.onClick.AddListener(() =>
            turnSystem.NextTurn()
        );
    }

    private void SetCurrentTurnTMP()
    {
        int currentTurn = turnSystem.GetTurnNumber();
        currentTurnTMP.text = "Turn: " + currentTurn;
    }

    private void TurnSystem_OnTrunChange(object sender, EventArgs empty)
    {
        SetCurrentTurnTMP();
        UpdateEnemyTurnUI();
        UpdateEndTurnButtonVisibilty();
    }

    private void UpdateEnemyTurnUI()
    {
        enemyTurnUI.SetActive(!turnSystem.IsPlayerTrun());
    }

    private void UpdateEndTurnButtonVisibilty()
    {
        endTurnButton.gameObject.SetActive(turnSystem.IsPlayerTrun());
        instructionTMP.gameObject.SetActive(turnSystem.IsPlayerTrun());
    }

}
