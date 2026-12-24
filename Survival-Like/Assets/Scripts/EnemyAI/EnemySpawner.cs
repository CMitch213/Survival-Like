using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject enemyPrefab;

    [Header("Spawn Settings")]
    public float spawnInterval = 5f;
    public float spawnRadius = 15f;

    void Start()
    {
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        while (true)
        {
            // Wait for the given amount of time
            yield return new WaitForSeconds(spawnInterval);

            // Generate random position around spawner
            Vector3 randomPosition = transform.position + new Vector3(
                Random.Range(-spawnRadius, spawnRadius),
                0,
                Random.Range(-spawnRadius, spawnRadius)
            );

            // Spawn enemy
            Instantiate(enemyPrefab, randomPosition, Quaternion.identity);
        }
    }
}
