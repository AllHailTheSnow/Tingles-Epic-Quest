using Unity.VisualScripting;
using UnityEngine;

//Makes sure rigidbody2D and Health components are attached to the GameObject
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Health))]
public class EnemyController : MonoBehaviour
{
    // Enemy movement speed in units per second
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;

    // Enemy contact damage and attack cooldown in seconds
    [Header("Combat")]
    [SerializeField] private int contactDamage = 10;
    [SerializeField] private float attackCooldown = 1f;

    // Private fields for Rigidbody2D, Health, target Transform, and next attack time
    private Rigidbody2D rb;
    private Health health;
    private Transform target;
    private float nextAttackTime;

    private void Awake()
    {
        // Get references to Rigidbody2D and Health components  
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        // Subscribe to the OnDeath event of the Health component
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        // Unsubscribe from the OnDeath event of the Health component
        health.OnDeath -= HandleDeath;

        // Reset the Rigidbody2D's linear velocity to zero when the enemy is disabled
        rb.linearVelocity = Vector2.zero;
    }

    public void Initialise(Transform player)
    {
        // Set the target Transform to the player's Transform
        target = player;
    }

    private void FixedUpdate()
    {
        // If there is no target or the enemy is dead, do not move
        if (target == null || health.isDead)
        {
            return;
        }

        // Calculate the direction towards the target and set the Rigidbody2D's linear velocity to move towards the target
        Vector2 direction = ((Vector2)target.position - rb.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // If the enemy is dead, do not process collisions
        if (health.isDead)
            return;

        // If the current time is less than the next attack time, do not process collisions
        if (Time.time < nextAttackTime)
            return;

        // If the collided object is not tagged as "Player", do not process collisions
        if (!collision.gameObject.CompareTag("Player"))
            return;

        // Get the Health component of the collided object (player)
        Health playerhealth = collision.gameObject.GetComponent<Health>();

        // If the player does not have a Health component or is dead, do not process collisions
        if (playerhealth == null || playerhealth.isDead)
            return;

        // Deal contact damage to the player and set the next attack time
        playerhealth.TakeDamage(contactDamage);

        // Set the next attack time to the current time plus the attack cooldown
        nextAttackTime = Time.time + attackCooldown;
    }

    private void HandleDeath()
    {
        // Destroy the enemy GameObject when it dies
        Destroy(gameObject);
    }
}
