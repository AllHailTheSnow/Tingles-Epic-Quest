using UnityEngine;

//Require the GameObject to have a Rigidbody2D component
[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    //Serialized field for lifetime of the projectile
    [SerializeField] private float lifetime = 2f;
    //Private field for Rigidbody2D component
    private Rigidbody2D rb;

    //Private fields for damage, owner team, and hit status
    private int damage;
    private DamageTeam ownerTeam;
    private bool hasHit;

    private void Awake()
    {
        //Set the Rigidbody2D component
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialise(Vector2 direction, float speed, int damageAmount, DamageTeam team)
    {
        //Set the damage and owner team
        damage = damageAmount;
        ownerTeam = team;
        //Set the velocity of the Rigidbody2D component
        rb.linearVelocity = direction.normalized * speed;
        //Destroy the projectile after its lifetime expires
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //If the projectile has already hit something, do nothing
        if (hasHit)
            return;

        //Get the Health component from the collided object or its parent
        Health targetHealth = collision.GetComponentInParent<Health>();

        //If the target has a Health component, check if it is on the same team or dead, and apply damage if applicable
        if (targetHealth != null)
        {
            if (targetHealth.Team == ownerTeam)
                return; ;

            if (targetHealth.isDead)
                return;

            hasHit = true;

            targetHealth.TakeDamage(damage);

            Destroy(gameObject);
            return;
        }

        //If the projectile collides with a wall, set hasHit to true and destroy the projectile
        if (collision.CompareTag("Wall"))
        {
            hasHit = true;
            Destroy(gameObject);
        }
    }
}
