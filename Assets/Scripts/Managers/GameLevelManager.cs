using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLevelManager : MonoBehaviour
{
    public static GameLevelManager Instance;
    [SerializeField] private List<HideAreaManager> hideAreaManagerList;
    [SerializeField] string gameOver = "GameOver";
    private Coroutine gameOverCoroutine;
    private HideAreaManager selectedHideAreaManager;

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
    void Start()
    {
        hideAreaManagerList = new List<HideAreaManager>();
        Door.OnFirstTimeDoorOpen += Door_OnFirstTimeDoorOpen;
        WinIntructible.OnAnyClick += WinIntructible_OnAnyClick;
        UnitManager.OnAllPlayerUnitsDeath += WinIntructible_OnAnyClick;
    }

    void OnDestroy()
    {
        UnitManager.OnAllPlayerUnitsDeath -= WinIntructible_OnAnyClick;
        Door.OnFirstTimeDoorOpen -= Door_OnFirstTimeDoorOpen;
        WinIntructible.OnAnyClick -= WinIntructible_OnAnyClick;
    }


    private void WinIntructible_OnAnyClick(object sender, EventArgs e)
    {
        if(gameOverCoroutine == null)
        {
            gameOverCoroutine = StartCoroutine(GameOverIE());
        }
    }

    IEnumerator GameOverIE()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(gameOver);
    }

    public void AddHideAreaToList(HideAreaManager hideAreaManager)
    {
        hideAreaManagerList.Add(hideAreaManager);
    }
    private void RemoveHideAreaToList(HideAreaManager hideAreaManager)
    {
        hideAreaManagerList.Remove(hideAreaManager);
    }

    private void Door_OnFirstTimeDoorOpen(object sender, int doorIndex)
    {
        foreach (HideAreaManager hideAreaManager in hideAreaManagerList)
        {
            if(hideAreaManager.GetAreaIndex() == doorIndex)
            {
                hideAreaManager.SetHiddenAreaActive();
                selectedHideAreaManager = hideAreaManager;
            }
        }

        RemoveHideAreaToList(selectedHideAreaManager);
        selectedHideAreaManager = null;
    }
}
