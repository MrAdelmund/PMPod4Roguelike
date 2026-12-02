using System.Collections;
using UnityEngine;

public class EnemySpawnerArea : MonoBehaviour
{
    public static EnemySpawnerArea Instance;

    [Header("Spawner Settings")]
    public GameObject Enemy;
    public float minSpawnTime;
    public float maxSpawnTime;
    private float timeUntilSpawn;

    [Header("Wave & Kill Counter")]
    public int currentWave = 1;
    public int killsThisWave = 0;
    public int killsNeededForNextWave = 5;
    public int extraKillsPerWave = 3;
    public float timeBetweenWaves = 3f;

    private int enemiesSpawnedThisWave = 0;
    private bool waveActive = true;

    void Awake()
    {
        Instance = this;
        TimeUntilSpawn();
    }

    void Update()
    {
        if (!waveActive || enemiesSpawnedThisWave >= killsNeededForNextWave) return;

        timeUntilSpawn -= Time.deltaTime;
        if (timeUntilSpawn == killsNeededForNextWave)
        {
            StartCoroutine(StartNextWaveRoutine());
        }
    }

    private IEnumerator StartNextWaveRoutine()
    {
        waveActive = false;
        Debug.Log($"Wave {currentWave} complete! Next wave starting in {timeBetweenWaves} seconds...");

        yield return new WaitForSeconds(timeBetweenWaves);

        currentWave++;
        killsThisWave = 0;
        enemiesSpawnedThisWave = 0;
        killsNeededForNextWave += extraKillsPerWave;

        TimeUntilSpawn();
        waveActive = true;
        Debug.Log($"Wave {currentWave} started! Kill {killsNeededForNextWave} enemies.");
    }
    private void TimeUntilSpawn()
    {
        timeUntilSpawn = Random.Range(minSpawnTime, maxSpawnTime);
    }
}
