using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Enemy))]
public class SpawnOnDeathAddon : MonoBehaviour
{
    public GameObject prefabToSpawn;
    public Transform customSpawnPoint;
    public UnityEvent onDefeated;

    private Enemy parentEnemy;
    private bool hasTriggered = false;
    private bool isQuitting = false;

    void Awake() => parentEnemy = GetComponent<Enemy>();
    void OnApplicationQuit() => isQuitting = true;

    void Update()
    {
        if (!hasTriggered && parentEnemy != null && parentEnemy.data != null && parentEnemy.currentHealth <= 0f)
        {
            TriggerDeathSpawn();
        }
    }

    void OnDestroy()
    {
        if (!hasTriggered && !isQuitting && gameObject.scene.isLoaded)
        {
            if (parentEnemy != null && parentEnemy.data != null && parentEnemy.currentHealth <= 0f)
            {
                TriggerDeathSpawn();
            }
        }
    }

    private void TriggerDeathSpawn()
    {
        hasTriggered = true;

        if (prefabToSpawn != null)
        {
            Vector3 spawnPos = customSpawnPoint != null ? customSpawnPoint.position : transform.position;
            Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        }

        onDefeated?.Invoke();
    }
}
