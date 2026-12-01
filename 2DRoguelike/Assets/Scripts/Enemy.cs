using Pathfinding;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using TMPro;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    public static List<Enemy> ActiveEnemies = new List<Enemy>();
    IAstarAI ai;
    private EnemySO data;

    public EnemySO data;
    private EnemyBehavior behavior;
    public float currentHealth;
    private GameObject player;
    private Rigidbody2D rb;
    public float iTime = 0;
    public float iTimeDuration = 1;
    [Header("XP")]
    public GameObject xpOrbPrefab;
    public Canvas damageNumberPrefab;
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
        iTime += Time.deltaTime;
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
        if (player == null) return;

        Vector2 direction = (player.transform.position - transform.position).normalized;
        rb.MovePosition(rb.position + direction * data.moveSpeed * Time.fixedDeltaTime);
    }
    int death = 0;
    public void TakeDamage(float damage, bool critHit)
    {
        Canvas damageTaken = Instantiate(damageNumberPrefab, transform.position, Quaternion.identity);
        damageTaken.GetComponentInChildren<TextMeshProUGUI>().text = $"{Mathf.Round(damage*10)/10}";
        if (critHit)
        {
            damageTaken.GetComponentInChildren<FlashingText>().critHit = true;
        }
            currentHealth -= damage;
            if (currentHealth <= 0f)
        {
            death += 1;
            if (death == 1)
            {
                Die();
            }
        }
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
