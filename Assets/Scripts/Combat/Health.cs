using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    // Create a serialized field for maximum health with a minimum value of 1
    [SerializeField, Min(1)] private int maxHealth = 100;
    // Create a serialized field for the damage team, which can be either Player or Enemy
    [SerializeField] private DamageTeam damageTeam;
    // Public properties for maximum health, current health, death status, and damage team
    public int MaxHealth => maxHealth;
    public int currentHealth { get; private set; }
    public bool isDead { get; private set; }
    public DamageTeam Team => damageTeam;

    // Events to notify when health changes or when the entity dies
    public event Action<int, int> OnHealthChanged;
    public event Action OnDeath;

    private void Awake()
    {
        // Initialize current health to maximum health
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        // If the entity is dead or the damage is less than or equal to zero, do nothing
        if (isDead || damage <= 0)
            return;

        // Reduce current health by the damage amount, ensuring it does not go below zero
        currentHealth = Mathf.Max(0, currentHealth - damage);

        // Check if the entity is dead after taking damage
        isDead = currentHealth == 0;

        // Invoke the OnHealthChanged event to notify listeners of the health change
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}
