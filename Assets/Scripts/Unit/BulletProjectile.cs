using UnityEngine;

public class BulletProjectile : MonoBehaviour
{
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private Transform bulletHitVFXPrefab;
    [SerializeField] private float moveSpeed = 200f;
    private Vector3 targetPosition;

    void Awake()
    {
        trailRenderer = GetComponentInChildren<TrailRenderer>();
    }
    public void Setup(Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
    }

    void Update()
    {
        ShootBullet();
    }

    private void ShootBullet()
    {
        Vector3 moveDir = (targetPosition - transform.position).normalized;

        float distanceBeforeMoving = Vector3.Distance(transform.position,targetPosition);
        transform.position += Time.deltaTime * moveSpeed * moveDir;
        float distanceAfterMoving = Vector3.Distance(transform.position,targetPosition);

        if(distanceBeforeMoving < distanceAfterMoving)
        {
            transform.position = targetPosition;
            Instantiate(bulletHitVFXPrefab,targetPosition,Quaternion.identity);

            trailRenderer.transform.parent = null;
            Destroy(gameObject);
        }
    }
}
