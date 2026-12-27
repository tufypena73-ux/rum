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
    private const float LaneWidth = 2.4f;

    private void Start()
    {
        new GameObject("Map").AddComponent<MapScroller>().Init(player);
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
        // Invisible collider: the visible track comes from the map
        GameObject ground = Instantiate(groundTilePrefab, new Vector3(0f, -0.5f, z), Quaternion.identity, segment);
        ground.GetComponent<Renderer>().enabled = false;

        if (z < safeDistance) return;

        // Spawn obstacles (at most two lanes, so one is always free)
        if (Random.value < obstacleSpawnRate)
        {
            int count = Random.Range(1, 3);
            int firstLane = Random.Range(0, 3);
            for (int i = 0; i < count; i++)
            {
                bool train = i == 0 && Random.value < 0.3f;
                float offset = train ? 0f : Random.Range(-3f, 3f);
                SpawnObstacle((firstLane + i) % 3, z + offset, train, segment);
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

    private GameObject Spawn(GameObject prefab, int lane, float height, float z, Transform parent)
    {
        return Instantiate(prefab, new Vector3((lane - 1) * LaneWidth, height, z), Quaternion.identity, parent);
    }

    private void SpawnObstacle(int lane, float z, bool train, Transform parent)
    {
        GameObject obstacle = Spawn(obstaclePrefab, lane, 0.5f, z, parent);
        GameObject model = Resources.Load<GameObject>(train ? "Map/Train" : "Map/Barrier");
        if (model == null) return; // the plain cube stays visible

        obstacle.GetComponent<Renderer>().enabled = false;
        BoxCollider box = obstacle.GetComponent<BoxCollider>();
        box.size = train ? new Vector3(1.9f, 2.4f, 6.2f) : new Vector3(1.9f, 1f, 0.5f);
        box.center = train ? new Vector3(0f, 0.7f, 0f) : Vector3.zero;
        obstacle.GetComponent<Obstacle>().Solid = train;
        Instantiate(model, obstacle.transform.position + Vector3.down * 0.5f, model.transform.rotation, obstacle.transform);
    }
}
