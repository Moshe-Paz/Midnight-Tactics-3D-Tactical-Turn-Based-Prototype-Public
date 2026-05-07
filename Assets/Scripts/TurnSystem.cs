using System;
using UnityEngine;

public class TurnSystem : MonoBehaviour
{
    public static TurnSystem Instance{get; private set;}
    public event EventHandler OnTrunChange;
    private int turnNumber = 1;
    private bool isPlayerTrun = true;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void NextTurn()
    {
        turnNumber++;
        isPlayerTrun = !isPlayerTrun;
        OnTrunChange?.Invoke(this, EventArgs.Empty);
    }

    public int GetTurnNumber()
    {
        return turnNumber;
    }

    public bool IsPlayerTrun()
    {
        return isPlayerTrun;
    }
}
