using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionDamage : MonoBehaviour
{
    public float explosionDamage;
    public float critChance;
    public float critMult;
    public bool critHit;
    void OnTriggerStay2D (Collider2D other)
    {
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null) 
        {
            if (critChance >= Random.Range(0, 100))
            {
                explosionDamage *= critMult;
                critHit = true;
            }
            else
            {
                critHit = false;
            }
            if (enemy.iTime > enemy.iTimeDuration)
            {
                enemy.TakeDamage(explosionDamage, critHit);
                enemy.iTime = 0;
            }
            else
            {
                Debug.Log("Incincible");
            }
        }
    }
}
