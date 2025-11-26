using UnityEngine;
using System.Collections;

public class EnemyCharger : MonoBehaviour
{
    [Header("Charge Settings")]
    public float restDuration = 2f;      // Time between charges
    public float chargeDuration = 1f;    // How long it charges
    public float chargeSpeed = 10f;      // Speed during charge
    public float despawnTime = 15f;      // Auto-despawn time

    private Transform player;
    private bool isCharging = false;
    private Vector3 chargeDirection;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        Destroy(gameObject, despawnTime);
        StartCoroutine(ChargeCycle());
    }

    IEnumerator ChargeCycle()
    {
        while (true)
        {
            // Rest phase
            isCharging = false;
            yield return new WaitForSeconds(restDuration);

            // Lock in charge direction
            if (player != null)
            {
                chargeDirection = (player.position - transform.position).normalized;
                transform.rotation = Quaternion.LookRotation(chargeDirection);
            }

            // Charge phase
            isCharging = true;
            yield return new WaitForSeconds(chargeDuration);
        }
    }

    void Update()
    {
        if (isCharging)
        {
            transform.position += chargeDirection * chargeSpeed * Time.deltaTime;
        }
    }
}
