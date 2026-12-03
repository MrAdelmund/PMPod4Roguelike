using Unity.VisualScripting;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float FinalDamage;
    public float pierce;
    public float FinalCritChance;
    public float FinalCritMult;
    public bool critHit;
    public float projectileLifetime;
    public float inaccuracy;
    public float explosionDamage;
    private float FinalSpeed;
    private float range;
    private float FinalSize;
    private float explosionSize;
    private float explosionDuration;
    private bool explosive;
    private bool homing;
    private Vector2 startPosition;
    public GameObject explosionPrefab;
    public Sprite projectileSprite;
    public void Initialize(float FinalDamage, float pierce, float FinalCritChance, float FinalCritMult, float projectileLifetime, float inaccuracy, float FinalSpeed, float range, float FinalSize, float explosionSize, float explosionDamage, float explosionDuration, bool explosive, GameObject explosionPrefab, Sprite projectileSprite, Vector2 direction)
    {
        this.FinalDamage = FinalDamage;
        this.pierce = pierce;
        this.FinalCritChance = FinalCritChance - 50;
        this.FinalCritMult = FinalCritMult - 50;
        this.projectileLifetime = projectileLifetime;
        this.inaccuracy = inaccuracy;
        this.FinalSpeed = FinalSpeed;
        this.range = range;
        this.FinalSize = FinalSize;
        this.explosionSize = explosionSize;
        this.explosionDamage = explosionDamage;
        this.explosive = explosive;
        this.explosionPrefab = explosionPrefab;
        this.projectileSprite = projectileSprite;
        this.explosionDuration = explosionDuration;
        startPosition = transform.position;
        direction.x += Random.Range(-inaccuracy, inaccuracy);
        direction.y += Random.Range(-inaccuracy, inaccuracy);
        GetComponent<SpriteRenderer>().sprite = projectileSprite;
        GetComponent<Transform>().localScale = new Vector3(FinalSize, FinalSize, 1);
        GetComponent<Rigidbody2D>().linearVelocity = direction.normalized * FinalSpeed;
    }
    void Start()
    {

        Destroy(gameObject, projectileLifetime);
    }
    void Update()
    {
        //Homing under construction
        //Ray2D targetingLine = new Ray2D(transform.position, );
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            if(FinalCritChance >= Random.Range(0, 100))
            {
                FinalDamage *= FinalCritMult;
                critHit = true;
            }
            else
            {
                critHit = false;
            }
            if (explosive)
            {
                GameObject blast = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                blast.transform.localScale = new Vector3(explosionSize, explosionSize, 1);
                blast.GetComponent<ExplosionDamage>().explosionDamage = explosionDamage;
                blast.GetComponent<ExplosionDamage>().critChance = FinalCritChance;
                blast.GetComponent<ExplosionDamage>().critMult = FinalCritMult;
                Destroy(blast, explosionDuration);
            }
            enemy.TakeDamage(FinalDamage, critHit);
            pierce--;
            if (pierce < 0)
            {
                Destroy(gameObject);
            }
        }
        if (other.tag == "Wall")
        {
            Destroy(gameObject);
        }
    }
}
