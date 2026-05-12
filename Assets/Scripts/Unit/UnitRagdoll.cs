using UnityEngine;

public class UnitRagdoll : MonoBehaviour
{
    [SerializeField] Transform unitProps;
    [SerializeField] SkinnedMeshRenderer skinnedMeshRenderer;
    [SerializeField] private Transform ragdollRootBone;

/// <summary>
/// Set the spawned ragdoll on Instantiate
/// </summary>
/// <param name="unitMaterial"> the material used by the Unit </param>
/// <param name="originalRootBone"> the root bone of the Unit</param>
/// <param name="explosionForce"> the force amount for the explosion effect </param>
/// <param name="explosionRadius"> the explosion radius amount for the explosion effect</param>
    public void Setup( Material unitMaterial, Transform originalRootBone, float explosionForce, float explosionRadius)
    {
        skinnedMeshRenderer.material = unitMaterial;

        MatchAllChildTransforms(originalRootBone,ragdollRootBone);
        Vector3 randomDir = new Vector3(Random.Range(-1f,1f),0,Random.Range(-1f,1f));
        ApplyExplosionToRagdoll(ragdollRootBone,explosionForce, transform.position + randomDir ,explosionRadius);
        ApplyExplosionToProp(explosionForce/3f,unitProps.position,explosionRadius/10f);
    }


    private void MatchAllChildTransforms(Transform root, Transform clone)
    {
        foreach (Transform child in root)
        {
            Transform cloneChild = clone.Find(child.name);
            if(cloneChild != null)
            {
                cloneChild.position = child.position;
                cloneChild.rotation = child.rotation;

                MatchAllChildTransforms(child, cloneChild);
            }
        }
    }

    private void ApplyExplosionToRagdoll(Transform root, float explosionForce, Vector3 explosionPosition, float explosionRadius)
    {
        foreach (Transform child in root)
        {
            if(child.TryGetComponent<Rigidbody>(out Rigidbody childRigidbody))
            {
                childRigidbody.AddExplosionForce(explosionForce,explosionPosition,explosionRadius);
            }

            ApplyExplosionToRagdoll(child, explosionForce, explosionPosition, explosionRadius);
        }
    }

    private void ApplyExplosionToProp(float explosionForce, Vector3 explosionPosition, float explosionRadius)
    {
        if(unitProps.TryGetComponent<Rigidbody>(out Rigidbody rigidbody))
        {
            rigidbody.AddExplosionForce(explosionForce,explosionPosition,explosionRadius);
        }
    }

}
