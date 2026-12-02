using UnityEngine;

[CreateAssetMenu(menuName = "Roguelite/Weapon")]
public class WeaponSO : ScriptableObject
{
    [Header("Identity")]
    public string weaponName;
    public Sprite sprite;

    [Header("Combat Stats")]
    public float minDamage = 10f;
    public float maxDamage = 20f;
    public float pierce;
    public float critChance;
    public float critMult;
    public float projectileLifetime = 5f; //how many seconds a bullet lasts before despawning
    public float projectileAmount;
    public float inaccuracy;
    public float fireRate = 1f; // shots per second
    public float minSpeed = 10f;
    public float maxSpeed = 20f;
    public float range = 5f;
    public float minSize = 2;
    public float maxSize = 3;
    public bool explosive = false;
    public bool homing = false;
    public float explosionSize = 1;
    public float explosionDamage = 1;
    public float explosionDuration = 0.1f;
    [Header("Prefabs")]
    public Projectile projectilePrefab;
    public Sprite projectileSprite;
    public GameObject explosionPrefab;
    internal Vector2 projectileSpeed;
}
