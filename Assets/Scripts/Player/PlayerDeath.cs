using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerDeath : MonoBehaviour
{
    [SerializeField] private PlayerController movementController;
    
    private Health health;
    private Rigidbody2D rb;

    private void Awake()
    {
        health = GetComponent<Health>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        Debug.Log("Player has died. Handling death logic.");

        if (movementController != null)
        {
            movementController.enabled = false;
            Debug.Log("Player has died. Movement disabled.");
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
            Debug.Log("Player has died. Rigidbody2D simulation disabled.");
        }

        Time.timeScale = 0f;
    }
}
