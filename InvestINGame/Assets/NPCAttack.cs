using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCAttack : MonoBehaviour
{
    public int attackDamage = 10;
    public float attackRange = 2f;
    public float attackCooldown = 2f;

    private Transform player; // Reference player's Transform component
    private CharacterHealth playerHealth;
    private bool canAttack = true; // Flag to control attack cooldown

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerHealth = player.GetComponent<CharacterHealth>();
    }

    void Update()
    {
        if (player != null && canAttack)
        {
            // Check if the player is within attack range
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            if (distanceToPlayer <= attackRange)
            {
                // Attack the player when within range
                AttackPlayer();
                // Set attack cooldown flag to false
                canAttack = false;
                // Schedule the cooldown time using Invoke
                Invoke("ResetAttackCooldown", attackCooldown);
            }
        }
    }

    void AttackPlayer()
    {
        // Inflict damage on the player
        playerHealth.TakeDamage(attackDamage);
    }

    void ResetAttackCooldown()
    {
        // Reset the attack cooldown flag after the delay
        canAttack = true;
    }
}
