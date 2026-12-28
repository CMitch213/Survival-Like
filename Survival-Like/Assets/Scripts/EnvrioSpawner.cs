using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnvrioSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] prefabs;

    [Header("Spawn Settings")]
    public int objectCount = 100;
    public float spawnRadius = 50f;

    [Header("Randomization")]
    public Vector2 scaleRange = new Vector2(0.8f, 1.5f);

    void Start()
    {
        SpawnObjects();
    }

    void SpawnObjects()
    {
        for (int i = 0; i < objectCount; i++)
        {
            // Random position
            Vector3 position = transform.position + new Vector3(
                Random.Range(-spawnRadius, spawnRadius),
                100f,
                Random.Range(-spawnRadius, spawnRadius)
            );

            // Raycast down to find ground
            if (Physics.Raycast(position, Vector3.down, out RaycastHit hit, 200f))
            {
                // Random prefab
                GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];

                // Random rotation
                Quaternion rotation = Quaternion.Euler(
                    0,
                    Random.Range(0f, 360f),
                    0
                );

                // Spawn
                GameObject obj = Instantiate(
                    prefab,
                    hit.point,
                    rotation,
                    transform
                );

                // Random scale
                float scale = Random.Range(scaleRange.x, scaleRange.y);
                obj.transform.localScale *= scale;
            }
        }
    }
}
