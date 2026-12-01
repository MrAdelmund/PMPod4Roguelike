using UnityEngine;

public class Lavadmg : MonoBehaviour
{
    private EnemySO data;
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerStats player = other.GetComponent<PlayerStats>();

            player.TakeDamage(data.damage);
        
    }
}

