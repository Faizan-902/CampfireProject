using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("Gun Settings")]
    public float damage = 25f;
    public float range = 100f;
    
    // Reference to the camera to aim from the center of the screen
    private Transform playerCamera;

    void Start()
    {
        // Find main camera
        if (Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }
        else
        {
            Debug.LogWarning("PlayerShooting: No Main Camera found to aim from!");
        }
    }

    void Update()
    {
        // Check for Left Mouse Button click
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (playerCamera != null)
        {
            // Draw a ray from the center of the camera straight forward
            Ray ray = new Ray(playerCamera.position, playerCamera.forward);
            RaycastHit hit;

            // Debug line so you can see where you're shooting in the Scene view
            Debug.DrawRay(playerCamera.position, playerCamera.forward * range, Color.red, 2f);

            // Perform the Raycast (instantly hit whatever is in front of the camera)
            if (Physics.Raycast(ray, out hit, range))
            {
                Debug.Log("Player shot and hit: " + hit.transform.name);

                // Look for the SharkHealth script on the object we hit (or its parent)
                SharkHealth shark = hit.transform.GetComponent<SharkHealth>();
                if (shark == null && hit.transform.parent != null)
                {
                    shark = hit.transform.parent.GetComponent<SharkHealth>();
                }

                if (shark != null)
                {
                    shark.TakeDamage(damage);
                    Debug.Log("Dealt " + damage + " damage to the Shark!");
                }
            }
        }
    }
}
