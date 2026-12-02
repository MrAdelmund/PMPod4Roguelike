using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    private GameObject player;
    public GameObject bullet;
    public Transform bulletpos;
    public float shootDelay;
    public int totalDistance;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {


        float distance = Vector2.Distance(transform.position, player.transform.position);

        if (distance < totalDistance)
        {
            timer += Time.deltaTime;

            if (timer > shootDelay)
            {
                timer = 0;
                shoot();
            }
        }

    }
    void shoot()
    {
        Instantiate(bullet, bulletpos.position, Quaternion.identity);
    }
}
