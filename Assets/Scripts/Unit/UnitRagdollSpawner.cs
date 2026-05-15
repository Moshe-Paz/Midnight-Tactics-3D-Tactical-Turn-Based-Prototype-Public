using System;
using UnityEngine;

public class UnitRagdollSpawner : MonoBehaviour
{
    [SerializeField] Transform unitRagdollPrefab;
    [SerializeField] Material unitMaterial;
    [SerializeField] private Transform originalRootBone;

    private HealthSystem healthSystem;
    private bool isSpawn;
    

    void Awake()
    {
        healthSystem = GetComponent<HealthSystem>();
        healthSystem.OnDeathRagdoll += HealthSystem_OnDeathRagdoll;
    }

    void OnDestroy()
    {
        healthSystem.OnDeathRagdoll -= HealthSystem_OnDeathRagdoll;
    }

    private void HealthSystem_OnDeathRagdoll(object sender, HealthSystem.OnDeathRagdollEventArgs e)
    {
        if(isSpawn) return;
        isSpawn = true;
        Transform unitRagdollTransform = Instantiate(unitRagdollPrefab, transform.position, transform.rotation);
        UnitRagdoll unitRagdoll = unitRagdollTransform.GetComponent<UnitRagdoll>();

        unitRagdoll.Setup(unitMaterial,originalRootBone,e.explosionForce,e.explosionRadius);
    }

    

}
