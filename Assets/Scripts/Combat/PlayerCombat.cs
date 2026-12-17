using Unity.VisualScripting;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private float projectileSpeed = 12f;
    [SerializeField] private int damage = 10;

    [Header("Shooting Settings")]
    [SerializeField] private float fireCooldown = 0.3f;
    [SerializeField] private float spawnOffset = 0.6f;
    
    private float nextFireTime;
    private Health health;
    private Vector2 movement;
    private PlayerControls playerControls;

    private void Awake()
    {
        health = GetComponent<Health>();
        playerControls = new PlayerControls();
    }

    private void Update()
    {
        if(health.isDead)
            return;

        Vector2 shootDirection = GetShootDirection();

        if(shootDirection == Vector2.zero)
            return;

        if(Time.time < nextFireTime)
            return;

        Fire(shootDirection);

        nextFireTime = Time.time + fireCooldown;
    }

    private Vector2 GetShootDirection()
    {
        movement = playerControls.Movement.Shoot.ReadValue<Vector2>();

        if (Input.GetKey(KeyCode.RightArrow))
        {
            return Vector2.right;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            return Vector2.left;
        }

        return movement;
    }

    private void Fire(Vector2 direction)
    {
        Vector2 spawnPosition = (Vector2)transform.position + direction * spawnOffset;
        Projectile projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        projectile.Initialise(direction, projectileSpeed, damage, DamageTeam.Player);
    }
}
