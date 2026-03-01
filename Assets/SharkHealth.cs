using UnityEngine;
using UnityEngine.UI;

public class SharkHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 200f;
    public float currentHealth;

    [Header("UI Reference")]
    public Slider healthSlider; // Assign the Shark's health slider UI here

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
            Debug.LogWarning("No Health Slider UI assigned to the SharkHealth script!");
        }
    }

    public void TakeDamage(float damageAmount)
    {
        // Don't take damage if already dead
        if (currentHealth <= 0) return;

        currentHealth -= damageAmount;
        
        Debug.Log("Shark took " + damageAmount + " damage! Current HP: " + currentHealth);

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
        Debug.Log("Shark has died!");
        
        // Disable the movement script when dead
        SharkMovementScript movementScript = GetComponent<SharkMovementScript>();
        if (movementScript != null)
        {
            movementScript.enabled = false;
        }
        
        // Optional: play death animation or sink to the bottom
        // Destroy(gameObject, 5f);
    }
}