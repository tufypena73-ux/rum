using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private GameObject groundTilePrefab;
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private GameObject powerUpPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float tileLength = 10f;
    [SerializeField] private int initialTiles = 10;
    [SerializeField] private float obstacleSpawnRate = 0.4f;
    [SerializeField] private float coinSpawnRate = 0.3f;
    [SerializeField] private float powerUpSpawnRate = 0.05f;
    
    [SerializeField] private float safeDistance = 20f;

    private readonly Queue<Transform> activeSegments = new Queue<Transform>();
    private float nextTileZ;

    private void Start()
    {
        nextTileZ = -tileLength;
        for (int i = 0; i < initialTiles; i++)
        {
            SpawnTile();
        }
    }

    private void Update()
    {
        // Keep the track well ahead of the player
        while (nextTileZ < player.position.z + tileLength * initialTiles)
        {
            SpawnTile();
        }

        // Destroy segments (ground and items) behind the player
        if (activeSegments.Count > 0 && activeSegments.Peek().position.z < player.position.z - 30f)
        {
            Destroy(activeSegments.Dequeue().gameObject);
        }
    }

    private void SpawnTile()
    {
        float z = nextTileZ;
        nextTileZ += tileLength;

        Transform segment = new GameObject("Segment").transform;
        segment.SetParent(transform);
        segment.position = new Vector3(0f, 0f, z);
        activeSegments.Enqueue(segment);

        // The ground surface is at y = 0
        Instantiate(groundTilePrefab, new Vector3(0f, -0.5f, z), Quaternion.identity, segment);

        if (z < safeDistance) return;

        // Spawn obstacles (at most two lanes, so one is always free)
        if (Random.value < obstacleSpawnRate)
        {
            int count = Random.Range(1, 3);
            int firstLane = Random.Range(0, 3);
            for (int i = 0; i < count; i++)
            {
                Spawn(obstaclePrefab, (firstLane + i) % 3, 0.5f, z + Random.Range(-3f, 3f), segment);
            }
        }

        // Spawn coins
        if (Random.value < coinSpawnRate)
        {
            int count = Random.Range(1, 4);
            for (int i = 0; i < count; i++)
            {
                Spawn(coinPrefab, Random.Range(0, 3), 0.7f, z + Random.Range(-3f, 3f), segment);
            }
        }

        // Spawn power-ups
        if (Random.value < powerUpSpawnRate)
        {
            Spawn(powerUpPrefab, Random.Range(0, 3), 0.75f, z, segment);
        }
    }

    private void Spawn(GameObject prefab, int lane, float height, float z, Transform parent)
    {
        Instantiate(prefab, new Vector3(lane * 1.5f - 1.5f, height, z), Quaternion.identity, parent);
    }
}
