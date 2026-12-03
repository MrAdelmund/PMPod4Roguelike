using System.Collections;
using Pathfinding; // Required for IAstarAI
using UnityEngine;

[RequireComponent(typeof(Enemy))]
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyDashAddon : MonoBehaviour
{
    [Header("Dash Settings")]
    public float attackRange = 5f;
    public float telegraphTime = 0.5f;
    public float dashSpeed = 15f;
    public float dashDuration = 0.25f;
    public float dashCooldown = 2f;

    [Header("Damage Settings")]
    public bool overrideBaseDamage = false;
    public float customDashDamage = 15f;

    private Enemy enemy;
    private Rigidbody2D rb;
    private IAstarAI ai;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    public Color dashWarningColor;

    private bool isDashing = false;
    private bool canDash = true;
    private bool hasHitPlayerThisDash = false;

    void Awake()
    {
        enemy = GetComponent<Enemy>();
        rb = GetComponent<Rigidbody2D>();
        ai = GetComponent<IAstarAI>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    void FixedUpdate()
    {
        if (isDashing || !canDash) return;

        GameObject player = enemy.GetPlayerObject();
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

        if (distanceToPlayer <= attackRange)
        {
            StartCoroutine(PerformDash(player.transform));
        }
    }

    private IEnumerator PerformDash(Transform target)
    {
        canDash = false;
        isDashing = true;
        hasHitPlayerThisDash = false;

        // 1. Pause A* pathfinding so it doesn't override Rigidbody velocity
        if (ai != null) ai.canMove = false;
        rb.linearVelocity = Vector2.zero;

        // Lock onto the player's position at the start of the telegraph
        Vector2 dashDirection = (target.position - transform.position).normalized;

        // 2. Telegraph warning
        if (spriteRenderer != null) spriteRenderer.color = dashWarningColor;
        yield return new WaitForSeconds(telegraphTime);
        if (spriteRenderer != null) spriteRenderer.color = originalColor;

        // 3. Lunge forward
        rb.linearVelocity = dashDirection * dashSpeed;
        yield return new WaitForSeconds(dashDuration);

        // 4. Stop lunge and hand control back to A* pathfinding
        rb.linearVelocity = Vector2.zero;
        isDashing = false;
        if (ai != null) ai.canMove = true;

        // 5. Cooldown
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isDashing || hasHitPlayerThisDash) return;

        PlayerStats playerStats = other.GetComponent<PlayerStats>();
        if (playerStats != null)
        {
            hasHitPlayerThisDash = true;

            // Use custom damage if checked, otherwise pull from EnemySO
            float damageToDeal = overrideBaseDamage ? customDashDamage : enemy.GetData().damage;
            playerStats.TakeDamage(damageToDeal);
        }
    }
}