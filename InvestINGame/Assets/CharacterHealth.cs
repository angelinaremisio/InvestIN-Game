using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharacterHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    public Slider healthSlider; // Reference health bar
    public Canvas deathText; // Reference text
    public SC_FPSController move;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        deathText.gameObject.SetActive(false); // Hide "You died" message initially
    }

    // Method to take damage and reduce health
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); // Make sure health doesn't go below 0 or above maxHealth
        UpdateHealthBar();

        // Check if the character has died (health reached 0)
        if (currentHealth == 0)
        {
            Die();
        }
    }

    // Method to handle character death
    private void Die()
    {   
        
        // Display "You died" message
        deathText.gameObject.SetActive(true);

        move.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }

    // Update the health bar UI
    private void UpdateHealthBar()
    {
        healthSlider.value = (float)currentHealth / maxHealth;
    }

}
