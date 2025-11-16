using UnityEngine;
using System.Collections.Generic;

public class GroundSpawner : MonoBehaviour
{
    [Header("Ground Settings")]
    public GameObject groundPrefab;
    public GameObject waterPrefab;
    public GameObject spikePrefab;
    public Transform groundParent;
    public Transform obstacleParent;
    public Transform player;

    public float groundLength = 0.64f;
    public int totalGroundCount = 20;
    public int behindGroundCount = 7;
    public int safeStartBlocks = 10;

    [Header("Bonus Settings")]
    public GameObject coinPrefab;
    public float coinChance = 0.05f;
    public GameObject heartPrefab;
    public float heartChance = 0.02f;

    [Header("Difficulty Settings")]
    public float baseObstacleChance = 0.2f;
    public float baseWaterChance = 0.1f;
    public float difficultyIncreaseRate = 2f;
    public float speedIncreaseRate = 3f;

    private List<GameObject> activeGrounds = new List<GameObject>();
    private float nextSpawnX;
    private float elapsedTime = 0f;
    private bool lastWasWater = false;
    private bool lastWasSpike = false;
    private PlayerController playerController;

    void Start()
    {
        playerController = player.GetComponent<PlayerController>();

        float startX = player.position.x - (groundLength * behindGroundCount);

        for (int i = 0; i < totalGroundCount; i++)
        {
            Vector3 spawnPos = new Vector3(startX + i * groundLength, 0, 0);

            if (i < safeStartBlocks + behindGroundCount)
            {
                GameObject ground = Instantiate(groundPrefab, spawnPos, Quaternion.identity, groundParent);
                activeGrounds.Add(ground);
            }
            else
            {
                SpawnGround(spawnPos.x);
            }
        }

        nextSpawnX = activeGrounds[activeGrounds.Count - 1].transform.position.x + groundLength;
    }

    void Update()
    {
        float maxSpeed = 8f;
        playerController.moveSpeed = Mathf.Min(playerController.moveSpeed + speedIncreaseRate * Time.deltaTime, maxSpeed);

        // neuen Ground spawnen
        if (player.position.x > nextSpawnX - (totalGroundCount * groundLength) / 2)
        {
            SpawnGround(nextSpawnX);
            RemoveOldGround();
            nextSpawnX += groundLength;
        }
    }

    void SpawnGround(float spawnX)
    {
        List<float> occupiedPositions = new List<float>();

        // ==== DIFFICULTY SCALING ====
        float maxObstacleChance = 0.45f;  
        float maxWaterChance = 0.25f;     

        float obstacleChance = Mathf.Clamp(baseObstacleChance + Mathf.Pow(elapsedTime, 0.8f) * 0.02f, baseObstacleChance, maxObstacleChance);
        float waterChance = Mathf.Clamp(baseWaterChance + Mathf.Pow(elapsedTime, 0.8f) * 0.015f, baseWaterChance, maxWaterChance);

        // ==== WASSER ====
        if (!lastWasWater && Random.value < waterChance)
        {
            int waterBlocks = Random.Range(2, 4);
            for (int i = 0; i < waterBlocks; i++)
            {
                float posX = spawnX + i * groundLength;
                GameObject water = Instantiate(waterPrefab, new Vector3(spawnX + i * groundLength, 0, 0), Quaternion.identity, obstacleParent);
                activeGrounds.Add(water);
                occupiedPositions.Add(posX);
            }

            lastWasWater = true;
            lastWasSpike = false;
            nextSpawnX += (waterBlocks - 1) * groundLength;
            return;
        }

        // ==== SPIKES ====
        if (!lastWasSpike && Random.value < obstacleChance)
        {
            int spikeCount = Random.Range(1, 3);
            for (int i = 0; i < spikeCount; i++)
            {
                float posX = spawnX + i * groundLength;
                if (!occupiedPositions.Contains(posX))
                {
                    GameObject spike = Instantiate(spikePrefab, new Vector3(posX, -0.11f, 0), Quaternion.identity, obstacleParent);
                    activeGrounds.Add(spike);
                    occupiedPositions.Add(posX);
                }
            }

            lastWasSpike = true;
        }
        else
        {
            lastWasSpike = false;
        }

        // ==== GROUND ====
        GameObject ground = Instantiate(groundPrefab, new Vector3(spawnX, 0, 0), Quaternion.identity, groundParent);
        activeGrounds.Add(ground);
        lastWasWater = false;

        // ==== COINS ====
        if (Random.value < coinChance)
        {
            if (!occupiedPositions.Contains(spawnX))
            {
                Vector3 coinPos = new Vector3(spawnX, 0, 0);
                Instantiate(coinPrefab, coinPos, Quaternion.identity, obstacleParent);
                occupiedPositions.Add(spawnX);
            }
        }

        // ==== HEART ====
        if (Random.value < heartChance)
        {
            if (!occupiedPositions.Contains(spawnX))
            {
                Vector3 heartPos = new Vector3(spawnX, 0, 0);
                Instantiate(heartPrefab, heartPos, Quaternion.identity, obstacleParent);
                occupiedPositions.Add(spawnX);
            }
        }
    }

    void RemoveOldGround()
    {
        while (activeGrounds.Count > totalGroundCount)
        {
            GameObject first = activeGrounds[0];

            if (first.transform.position.x < player.position.x - 30f * groundLength)
            {
                Destroy(first);
                activeGrounds.RemoveAt(0);
            }
            else
            {
                break;
            }
        }
    }
}