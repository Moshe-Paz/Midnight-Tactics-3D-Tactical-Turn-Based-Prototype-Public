using System;
using UnityEngine;

public class PathfindingUpdater : MonoBehaviour
{
    private Pathfinding pathfinding;

    void Awake()
    {
        pathfinding = FindAnyObjectByType<Pathfinding>();
    }

    void Start()
    {
        DestructibleCrate.OnAnyDestroyed += DestructibleCrate_OnAnyDestroiedCrate;
        ExplosionBarrier.OnAnyDestroyed += ExplosionBarrier_OnAnyDestroyed;
    }

    void OnDestroy()
    {
        DestructibleCrate.OnAnyDestroyed -= DestructibleCrate_OnAnyDestroiedCrate;
        ExplosionBarrier.OnAnyDestroyed -= ExplosionBarrier_OnAnyDestroyed;
    }

    private void DestructibleCrate_OnAnyDestroiedCrate(object sender, EventArgs empty)
    {
        DestructibleCrate destructibleCrate = sender as DestructibleCrate;
        GridPosition gridPosition = destructibleCrate.GetGridPosition();
        pathfinding.SetIsWalkableGridPosition(gridPosition,true);
    }
    private void ExplosionBarrier_OnAnyDestroyed(object sender, EventArgs empty)
    {
        ExplosionBarrier explosionBarrier = sender as ExplosionBarrier;
        GridPosition gridPosition = explosionBarrier.GetGridPosition();
        pathfinding.SetIsWalkableGridPosition(gridPosition,true);
    }
}
