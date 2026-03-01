using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Setup")]
    public Transform target; // Drag your Player into this slot in the Inspector

    [Header("Camera Positioning")]
    public Vector3 offset = new Vector3(0f, 3f, -6f); // Adjust these to move the camera higher or further back
    public float smoothSpeed = 10f;

    void LateUpdate()
    {
        if (target == null) return;

        // Calculate where the camera should hover
        Vector3 desiredPosition = target.position + offset;
        
        // Smoothly move the camera to that position
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // Make the camera look at the player
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}