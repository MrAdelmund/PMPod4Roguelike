using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class InvisibleBullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 20f;
    public float maxDistance = 10f;
    public int damage = 10;

    private Vector2 _startPosition;
    private Rigidbody2D _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        // Ensure the bullet is invisible even if a SpriteRenderer is attached
        if (TryGetComponent(out SpriteRenderer spriteRenderer))
        {
            spriteRenderer.enabled = false;
        }
    }

    void Start()
    {
        // Record the exact spawn location
        _startPosition = transform.position;

        // Move the bullet along its local right (red) axis
        _rb.linearVelocity = transform.right * speed;
    }

    void Update()
    {
        // Check how far the bullet has traveled from its start point
        float distanceTraveled = Vector2.Distance(_startPosition, transform.position);

        if (distanceTraveled >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        // Ignore the player/shooter if they share a tag
        if (hitInfo.CompareTag("Player")) return;

        // Example: Deal damage if the hit object has a health script
        // if (hitInfo.TryGetComponent(out EnemyHealth enemy))
        // {
        //     enemy.TakeDamage(damage);
        // }

        // Destroy the bullet on impact with walls or enemies
        Destroy(gameObject);
    }
}