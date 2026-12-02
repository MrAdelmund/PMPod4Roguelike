using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemySpawnerAddon : MonoBehaviour
{
    [Header("Minion Setup")]
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private EnemySO minionData;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 4f;
    [SerializeField] private int maxActiveMinions = 4;
    [SerializeField] private float spawnRadius = 1.5f;
    [SerializeField] private bool spawnOnDeath = false;
    [SerializeField] private int deathSpawnCount = 2;

    private Enemy parentEnemy;
    private readonly List<Enemy> activeMinions = new List<Enemy>();
    private float spawnTimer;
    private bool hasSpawnedDeathMinions;

    private void Awake()
    {
        parentEnemy = GetComponent<Enemy>();
        spawnTimer = spawnInterval;
    }

    private void Update()
    {
        // Remove destroyed minions from the tracking list
        activeMinions.RemoveAll(minion => minion == null);

        if (activeMinions.Count >= maxActiveMinions) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnMinion();
            SpawnMinion();
            SpawnMinion();
            SpawnMinion();
            SpawnMinion();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnMinion()
    {
        if (enemyPrefab == null || minionData == null)
        {
            Debug.LogWarning("Missing enemyPrefab or minionData on " + gameObject.name);
            return;
        }

        Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPos = transform.position + new Vector3(randomOffset.x, randomOffset.y, 0f);

        // Grab the player GameObject from the parent enemy (or find by tag as a fallback)
        GameObject playerObj = parentEnemy.GetPlayerObject();
        if (playerObj == null)
        {
            playerObj = GameObject.FindGameObjectWithTag("Player");
        }

        Enemy newMinion = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        newMinion.Initialize(minionData, playerObj);
        activeMinions.Add(newMinion);
    }

    // Call this from your main Enemy script's Die() method if using spawnOnDeath
    public void TriggerDeathSpawn()
    {
        if (!spawnOnDeath || hasSpawnedDeathMinions) return;

        hasSpawnedDeathMinions = true;
        for (int i = 0; i < deathSpawnCount; i++)
        {
            SpawnMinion();
        }
    }
}
