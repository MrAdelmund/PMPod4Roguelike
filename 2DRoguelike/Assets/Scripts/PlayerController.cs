using UnityEngine;
using UnityEngine.SceneManagement;

public class TopDownIceMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;

    [Header("Ground vs. Ice Grip")]
    public float groundAcceleration = 50f; // High = snappy stops and turns 
    public float iceAcceleration = 6f;     // Low = long slides and wide turns 

    [Header("Lava Burn Settings")]
    public int burnDamage = 10;
    public float burnInterval = 0.5f;      // Time in seconds between damage ticks


    private bool isOnLava = false;
    private float burnTimer = 0f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool isOnIce = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // Ensure no gravity for top-down 

    }

    void Update()
    {
        // Get normalized 8-directional input 
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(moveX, moveY).normalized;


    }

    void FixedUpdate()
    {
        Vector2 targetVelocity = moveInput * moveSpeed;
        float currentAccel = isOnIce ? iceAcceleration : groundAcceleration;

        // Smoothly transition velocity
        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, currentAccel * Time.fixedDeltaTime);
    }




    // Trigger detection for Ice and Lava Tilemaps
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ice"))
        {
            isOnIce = true;

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ice"))
        {
            isOnIce = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "portal")
        {
            SceneManager.LoadScene("HeberTestScene2");
        }
    }
}


