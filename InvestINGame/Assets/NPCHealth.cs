using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth; // Initialize current health to max health
    }

    // Method to take damage
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;

        // Check if the NPC is defeated
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Method to handle NPC death
    private void Die()
    {
        // Destroy the NPC GameObject when it is defeated
        Destroy(gameObject);
    }
}
