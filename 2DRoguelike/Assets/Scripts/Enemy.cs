using Pathfinding;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    public static List<Enemy> ActiveEnemies = new List<Enemy>();
    IAstarAI ai;
    private EnemySO data;
    private EnemyBehavior behavior;
    public float currentHealth;
    private GameObject player;
    private Rigidbody2D rb;

    [Header("XP")]
    public GameObject xpOrbPrefab;
    public int xpValue = 1;
    public int goldValue = 1;
    public GameObject goldOrbPrefab;

    [HideInInspector] public GameObject GetPlayerObject() => player;
    [HideInInspector] public Rigidbody2D GetRigidbody() => rb;
    [HideInInspector] public EnemySO GetData() => data;

    public void Initialize(EnemySO enemyData, GameObject playerTransform)
    {
        data = enemyData;
        currentHealth = data.maxHealth;
        player = playerTransform;

        GetComponent<SpriteRenderer>().sprite = data.sprite;

        // Attach behavior if it exists
        if (data.behaviorPrefab != null)
        {
            behavior = Instantiate(data.behaviorPrefab, transform);
            behavior.Initialize(this);
        }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ActiveEnemies.Add(this);
        if (player != null && ai != null) ai.destination = player.transform.position;
    }

    void OnDestroy()
    {
        ActiveEnemies.Remove(this);
    }

    void FixedUpdate()
    {
        if (behavior != null)
        {
            behavior.Tick();
            return;
        }
        if (!player)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        DefaultMovement();
        if (player != null && ai != null) ai.destination = player.transform.position;

    }
    void DefaultMovement()
        {
            ai = GetComponent<IAstarAI>();
        }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0f)
            Die();
    }

    void Die()
    {
        if (xpOrbPrefab != null)
        {
            Instantiate(
                xpOrbPrefab,
                (transform.position + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), 0)),
                Quaternion.identity
            );
        }
        // Drop Gold
        if (goldOrbPrefab != null)
            Instantiate(
                goldOrbPrefab, 
                (transform.position + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), 0)), 
                Quaternion.identity);

        if (behavior != null)
        {
            WaveManager wave = GameObject.FindGameObjectWithTag("GameManager").GetComponent<WaveManager>();

            if (wave != null)
            {
                wave.EndRound();
            }
        }

        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    { 
        PlayerStats player = other.GetComponent<PlayerStats>();
        Debug.Log("foo");

        if (player != null && behavior == null)
        {
            Debug.Log("bar");
            player.TakeDamage(data.damage);
        }
    }
}
