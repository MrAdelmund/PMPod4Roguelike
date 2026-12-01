using UnityEngine;

public class Lava : MonoBehaviour
{
    // Amount of damage taken
    public float damageAmount = 10f;
    // Time in seconds between hits
    public float damageInterval = 1f; 
    private float nextDamageTime;

    // Runs when the player first touches the floor
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            nextDamageTime = Time.time + damageInterval;
        }
    }

    // Runs every frame the player stays on the floor
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player") && Time.time >= nextDamageTime)
        {
            PlayerStats player = other.GetComponent<PlayerStats>();
            player.TakeDamage(damageAmount);
            nextDamageTime = Time.time + damageInterval;
        }
    }

  
}
