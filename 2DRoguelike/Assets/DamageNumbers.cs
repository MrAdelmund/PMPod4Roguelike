using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageNumbers : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(Random.Range(-3f, 3f), Random.Range(1f, 5f));
        GetComponent<Rigidbody2D>().angularVelocity = Random.Range(-45, 45);
        Destroy(gameObject, 1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
