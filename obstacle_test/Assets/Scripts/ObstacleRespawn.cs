using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;

    public float spawnInterval = 1.5f;
    public float spawnWidth = 8f;
    public float spawnZ = 30f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnObstacle), 1f, spawnInterval);
    }

    void SpawnObstacle()
    {
        float randomX = Random.Range(-spawnWidth, spawnWidth);

        Vector3 spawnPosition = new Vector3(randomX, 0.5f, spawnZ);

        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
    }
}