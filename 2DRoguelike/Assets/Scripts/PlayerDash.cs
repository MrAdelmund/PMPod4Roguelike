using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerDash : MonoBehaviour
{
    [Header("Dash Settings")]
    public KeyCode dashKey = KeyCode.LeftShift;
    public float dashSpeed = 16f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1.0f;

   
    public string invulnerableLayerName = "Invulnerable";

    [Header("Visual Feedback")]
    [Range(0f, 1f)]
    public float dashAlpha = 0.45f; // 0 = invisible, 1 = fully opaque
    public SpriteRenderer spriteRenderer; // Auto-detected if left empty

    public bool IsDashing { get; private set; } = false;

    private Rigidbody2D rb;
    private Vector2 lastMoveDir = Vector2.down;
    private float dashCooldownTimer = 0f;
    private float defaultAlpha = 1f;
    private int defaultLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        defaultLayer = gameObject.layer;

        // Auto-detect SpriteRenderer if not assigned in the Inspector
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        // Save the player's normal opacity
        if (spriteRenderer != null)
        {
            defaultAlpha = spriteRenderer.color.a;
        }
    }

    void Update()
    {
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        // Track movement input so the player dashes in the direction they are moving/facing
        Vector2 moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        if (moveInput != Vector2.zero)
        {
            lastMoveDir = moveInput;
        }

        if (Input.GetKeyDown(dashKey) && !IsDashing && dashCooldownTimer <= 0f)
        {
            StartCoroutine(PerformDash());
        }
    }

    private IEnumerator PerformDash()
    {
        IsDashing = true;
        dashCooldownTimer = dashCooldown;


        // 2. Make Sprite Slightly Transparent
        SetSpriteAlpha(dashAlpha);

        // 3. Apply Dash Velocity
        rb.linearVelocity = lastMoveDir * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        // 4. Restore Opacity & Invulnerability
        SetSpriteAlpha(defaultAlpha);
        

        IsDashing = false;
    }

  

    private void SetSpriteAlpha(float alpha)
    {
        if (spriteRenderer == null) return;

        Color c = spriteRenderer.color;
        c.a = alpha;
        spriteRenderer.color = c;
    }
}