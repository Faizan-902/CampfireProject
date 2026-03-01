using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("UI Reference")]
    public Slider healthSlider; // Assign this in the Inspector!

    void Start()
    {
        currentHealth = maxHealth;

        // Initialize UI slider if one is attached
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
        else
        {
            Debug.LogWarning("No Health Slider UI assigned to the PlayerHealth script!");
        }
    }

    // Call this function whenever the shark (or anything else) bites the player
    public void TakeDamage(float damageAmount)
    {
        // Don't take damage if already dead
        if (currentHealth <= 0) return;

        currentHealth -= damageAmount;
        
        Debug.Log("Player took " + damageAmount + " damage! Current HP: " + currentHealth);

        // Update UI
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        // Check for death
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        currentHealth = 0;
        Debug.Log("Player has died!");
        
        // Add game over logic, respawning, or animation triggers here
        // e.g., SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}