using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int attackDamage = 20;
    public float attackRange = 2f;
    public float attackCooldown = 1f;

    private bool canAttack = true; // Flag to control attack cooldown

    void Update()
    {
        // Check for player input to initiate the attack
        if (Input.GetMouseButtonDown(0) && canAttack) // 0 corresponds to the left mouse button
        {
            Attack();
        }
    }

    void Attack()
    {
        // Detect and damage enemies within attack range
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, attackRange);
        foreach (Collider hitCollider in hitColliders)
        {
            // Check if the collided object has an NPCHealth script attached
            NPCHealth enemyHealth = hitCollider.GetComponent<NPCHealth>();
            if (enemyHealth != null)
            {
                // Inflict damage on the enemy based on its tag
                if (hitCollider.CompareTag("NPC") || hitCollider.CompareTag("NPC2") || hitCollider.CompareTag("Boss"))
                {
                    enemyHealth.TakeDamage(attackDamage);
                }
            }
        }

        // Set attack cooldown flag
        canAttack = false;
        // Schedule the cooldown time using Invoke
        Invoke("ResetAttackCooldown", attackCooldown); // Set the cooldown duration (1 second in this example)
    }

    void ResetAttackCooldown()
    {
        // Reset the attack cooldown flag after the delay
        canAttack = true;
    }
}
