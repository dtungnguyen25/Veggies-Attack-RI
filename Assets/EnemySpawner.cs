using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpawnRate
{
    public float startTime;       // Time (in seconds) when this rate starts
    public float endTime;         // Time (in seconds) when this rate ends
    public float spawnPerMinute;  // Enemies per minute for this time window
}

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public GameObject[] enemyPrefabs; // 0 = Chaser, 1 = Shooter, 2 = Charger
    public GameObject spawnVFX;

    [Header("Spawn Settings")]
    public float spawnRadius = 10f;
    public List<SpawnRate> spawnSchedule;

    [Header("Lifetime")]
    public float vfxDuration = 1.0f;  // How long before enemy spawns after VFX
    public float enemyLifetime = 10f; // How long before despawn

    private float elapsedTime = 0f;
    private bool isSpawning = false;
    private Coroutine spawnCoroutine;

    void Update()
    {
        if (isSpawning)
        {
            elapsedTime += Time.deltaTime;
        }
    }

    // 🟢 Called by GameManager when pressing "Start"
    public void StartSpawning()
    {
        if (!isSpawning)
        {
            isSpawning = true;
            elapsedTime = 0f;
            spawnCoroutine = StartCoroutine(SpawnLoop());
        }
    }

    // 🔴 Called by GameManager when the game ends (win or lose)
    public void StopSpawning()
    {
        if (isSpawning)
        {
            isSpawning = false;

            if (spawnCoroutine != null)
                StopCoroutine(spawnCoroutine);
        }
    }

    IEnumerator SpawnLoop()
    {
        while (isSpawning)
        {
            float rate = GetCurrentSpawnRate();

            if (rate > 0)
            {
                float delay = 60f / rate; // Convert "enemies per minute" to seconds per spawn
                yield return new WaitForSeconds(delay);
                SpawnEnemy();
            }
            else
            {
                yield return null;
            }
        }
    }

    void SpawnEnemy()
    {
        if (player == null) return;

        const int maxAttempts = 10;
        int attempts = 0;
        Vector3 validSpawnPos = Vector3.zero;
        bool foundValidSpot = false;

        while (attempts < maxAttempts && !foundValidSpot)
        {
            // Random horizontal position around player
            Vector3 randomPos = player.position + Random.insideUnitSphere * spawnRadius;
            randomPos.y = player.position.y + Random.Range(2f, 5f); // spawn slightly above ground

            // Check if there’s ground BELOW this point (so we don’t spawn over the void)
            if (Physics.Raycast(randomPos, Vector3.down, out RaycastHit hit, 20f))
            {
                // Found ground — valid spawn
                foundValidSpot = true;
                validSpawnPos = randomPos;
            }

            attempts++;
        }

        if (!foundValidSpot)
        {
            Debug.LogWarning("⚠️ No valid spawn point found (above ground).");
            return;
        }

        // Spawn VFX first
        if (spawnVFX != null)
        {
            GameObject vfx = Instantiate(spawnVFX, validSpawnPos, Quaternion.identity);
            Destroy(vfx, vfxDuration + 1f);
        }

        // Spawn enemy after delay
        StartCoroutine(SpawnAfterDelay(validSpawnPos));
    
    }

    IEnumerator SpawnAfterDelay(Vector3 pos)
    {
        yield return new WaitForSeconds(vfxDuration);

        // Randomly select enemy type
        int index = Random.Range(0, enemyPrefabs.Length);
        GameObject enemy = Instantiate(enemyPrefabs[index], pos, Quaternion.identity);

        // Auto-despawn
        Destroy(enemy, enemyLifetime);
    }

    float GetCurrentSpawnRate()
    {
        foreach (var rate in spawnSchedule)
        {
            if (elapsedTime >= rate.startTime && elapsedTime <= rate.endTime)
            {
                return rate.spawnPerMinute;
            }
        }
        return 0f;
    }
}
