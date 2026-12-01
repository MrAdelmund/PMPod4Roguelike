using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthbar : MonoBehaviour
{
    public Image healthbarImage;
    private float health;
    private float maxHealth;

    // Start is called before the first frame update
    void Start()
    {
        maxHealth = GetComponentInParent<Enemy>().data.maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        health = GetComponentInParent<Enemy>().currentHealth;
        healthbarImage.fillAmount = health / maxHealth;
    }
}
