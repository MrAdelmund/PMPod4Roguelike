using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyTeleportDash : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Teleport Settings")]
    [SerializeField] private float detectionRange = 12f;
    [SerializeField] private float teleportDistanceFromPlayer = 3.5f;
    [SerializeField] private float telegraphDelay = 0.5f; // Pause after teleport before dashing

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.25f;
    [SerializeField] private float attackCooldown = 2.5f;

    private Rigidbody2D rb;
    private bool isAttacking = false;
    private float cooldownTimer = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Automatically find the player by tag if not assigned in the Inspector
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
    }

    private void Update()
    {
        if (player == null || isAttacking) return;

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            return;
        }

        // Check if player is within range to trigger the attack
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        if (distanceToPlayer <= detectionRange)
        {
            StartCoroutine(TeleportAndDashRoutine());
        }
    }

    private IEnumerator TeleportAndDashRoutine()
    {
        isAttacking = true;
        rb.linearVelocity = Vector2.zero;

        // 1. Pick a random direction around the player to teleport to
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        if (randomDirection == Vector2.zero) randomDirection = Vector2.right;

        Vector2 teleportPosition = (Vector2)player.position + (randomDirection * teleportDistanceFromPlayer);
        transform.position = teleportPosition;

        // Optional: Flip sprite to face the player
        FacePlayer();

        // 2. Telegraph pause so the player has time to react
        yield return new WaitForSeconds(telegraphDelay);

        // 3. Lock onto the player's current position and dash
        Vector2 dashDirection = ((Vector2)player.position - (Vector2)transform.position).normalized;
        rb.linearVelocity = dashDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        // 4. Stop dashing and start cooldown
        rb.linearVelocity = Vector2.zero;
        cooldownTimer = attackCooldown;
        isAttacking = false;
    }

    private void FacePlayer()
    {
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    // Visualize detection range in the Unity Editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
