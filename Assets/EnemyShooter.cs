using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    public float fireRate = 1.5f;
    public float projectileSpeed = 10f;
    public GameObject projectilePrefab;
    public float despawnTime = 12f;

    private Transform player;
    private float nextFireTime = 0f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        Destroy(gameObject, despawnTime);
    }

    void Update()
    {
        if (!player) return;

        // Face player
        Vector3 direction = (player.position - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(direction);

        // Fire projectile at intervals
        if (Time.time >= nextFireTime)
        {
            Shoot(direction);
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot(Vector3 direction)
    {
        if (!projectilePrefab) return;

        GameObject bullet = Instantiate(projectilePrefab, transform.position + direction, Quaternion.LookRotation(direction));
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = direction * projectileSpeed;

        Destroy(bullet, 5f); // destroy projectile after 5 seconds
    }
}
