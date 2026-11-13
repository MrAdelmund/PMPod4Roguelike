using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionDamage : MonoBehaviour
{
    public float explosionDamage;
    void OnTriggerStay2D (Collider2D other)
    {
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null) 
        {
            if (enemy.iTime > enemy.iTimeDuration)
            {
                Debug.Log(explosionDamage);
                enemy.TakeDamage(explosionDamage);
                enemy.iTime = 0;
                enemy.iTime = 0;
            }
            else
            {
                Debug.Log("Incincible");
            }
        }
    }
}
