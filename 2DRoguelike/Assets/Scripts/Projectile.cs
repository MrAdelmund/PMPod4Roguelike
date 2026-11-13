using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float damage;
    public float pierce;
    public float inaccuracy;
    public float explosionDamage;
    private float speed;
    private float range;
    private float size;
    private float explosionSize;
    private float explosionDuration;
    private bool explosive;
    private bool homing;
    private Vector2 startPosition;
    public GameObject explosionPrefab;
    public void Initialize(float damage, float pierce, float inaccuracy, float speed, float range, float size, float explosionSize, float explosionDamage, float explosionDuration, bool explosive, GameObject explosionPrefab, Vector2 direction)
    {
        this.damage = damage;
        this.pierce = pierce;
        this.inaccuracy = inaccuracy;
        this.speed = speed;
        this.range = range;
        this.size = size;
        this.explosionSize = explosionSize;
        this.explosionDamage = explosionDamage;
        this.explosive = explosive;
        this.explosionPrefab = explosionPrefab;
        this.explosionDuration = explosionDuration;
        startPosition = transform.position;
        direction.x += Random.Range(-inaccuracy, inaccuracy);
        direction.y += Random.Range(-inaccuracy, inaccuracy);
        GetComponent<Transform>().localScale = new Vector3(size, size, 1);
        GetComponent<Rigidbody2D>().velocity = direction.normalized * speed;
    }
    void Update()
    {
        //Homing under construction
        //Ray2D targetingLine = new Ray2D(transform.position, );
        if (Vector2.Distance(startPosition, transform.position) >= range)
        {
            Destroy(gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            if (explosive)
            {
                GameObject blast = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                blast.transform.localScale = new Vector3(explosionSize, explosionSize, 1);
                blast.GetComponent<ExplosionDamage>().explosionDamage = explosionDamage;
                Destroy(blast, explosionDuration);
            }
            enemy.TakeDamage(damage);
            pierce--;
            if (pierce < 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
