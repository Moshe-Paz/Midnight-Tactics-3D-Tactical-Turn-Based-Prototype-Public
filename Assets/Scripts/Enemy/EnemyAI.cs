using System;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private float timer = 2f;
    private TurnSystem turnSystem;


    void Start()
    {
        turnSystem = TurnSystem.Instance;
        turnSystem.OnTrunChange += turnSystem_OnTrunChange;
    }

    void Update()
    {
        if(turnSystem.IsPlayerTrun()) return;

        timer -= Time.deltaTime;
        if(timer <= 0f)
        {
            turnSystem.NextTurn();
        }
    }

    private void turnSystem_OnTrunChange(object sender, EventArgs empty)
    {
        timer = 2f;
    }
}
