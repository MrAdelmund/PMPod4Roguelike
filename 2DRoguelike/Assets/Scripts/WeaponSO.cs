using UnityEngine;

[CreateAssetMenu(menuName = "Roguelite/Weapon")]
public class WeaponSO : ScriptableObject
{
    [Header("Identity")]
    public string weaponName;
    public Sprite sprite;

    [Header("Combat Stats")]
    public float damage = 10f;
    public float pierce;
    public float projectileAmount;
    public float inaccuracy;
    public float fireRate = 1f; // shots per second
    public float speed = 10f;
    public float range = 5f;
    public float size = 2;
    public bool explosive = false;
    public bool homing = false;
    public float explosionSize = 1;
    public float explosionDamage = 1;
    public float explosionDuration = 0.1f;
    [Header("Prefabs")]
    public Projectile projectilePrefab;
    public GameObject explosionPrefab;
}
