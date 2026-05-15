using System;
using System.Collections.Generic;
using UnityEngine;

public class UnitManager : MonoBehaviour
{
    private List<Unit> unitList;
    [SerializeField] private List<Unit> friendlyUnitList;
    [SerializeField] private List<Unit> enemyUnitList;
    public static event EventHandler OnAllPlayerUnitsDeath;

    public static UnitManager Instance {get; private set;}

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        unitList = new List<Unit>();
        friendlyUnitList = new List<Unit>();
        enemyUnitList = new List<Unit>();
    }
    private void Start()
    {
        Unit.OnAnyUnitSpawned += Unit_OnAnyUnitSpawned;
        Unit.OnAnyUnitDead += Unit_OnAnyUnitDead;
    }
    void OnDestroy()
    {
        Unit.OnAnyUnitSpawned -= Unit_OnAnyUnitSpawned;
        Unit.OnAnyUnitDead -= Unit_OnAnyUnitDead;
    }

    private void Unit_OnAnyUnitSpawned(object sender, EventArgs empty)
    {
        Unit unit = sender as Unit;

        unitList.Add(unit);

        if(!unit.IsEnemy())
        {
            friendlyUnitList.Add(unit);
        }

    }
    private void Unit_OnAnyUnitDead(object sender, EventArgs empty)
    {
        Unit unit = sender as Unit;
        unitList.Remove(unit);

        if (unit.IsEnemy())
        {
            enemyUnitList.Remove(unit);
        }
        else
        {
            friendlyUnitList.Remove(unit);
            if (friendlyUnitList.Count <= 0)
            {
                OnAllPlayerUnitsDeath?.Invoke(this, EventArgs.Empty);
            }
        }

        unitList.Remove(unit);
    }

    public List<Unit> GetUnitList()
    {
        return unitList;
    }
    public List<Unit> GetFriendlyUnitList()
    {
        return friendlyUnitList;
    }
    public List<Unit> GetEnemyUnitList()
    {
        return enemyUnitList;
    }
    public void AddActiveEnemyToList(Unit enemyUnit)
    {
        if (!enemyUnitList.Contains(enemyUnit))
        {
            enemyUnitList.Add(enemyUnit);
        }

    }
}
