using UnityEngine;

public class EnemyChaser : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float despawnTime = 10f;

    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        Destroy(gameObject, despawnTime); // Auto-despawn after set time
    }

    void Update()
    {
        if (!player) return;

        // Move toward player
        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;

        // Face player
        transform.rotation = Quaternion.LookRotation(direction);
    }
}
