using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovementScript : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 8f;
    public float sprintSpeed = 12f;
    public float swimSpeed = 4f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;
    public float rotationSmoothTime = 0.1f;
    private float turnSmoothVelocity;

    [Header("Camera Look (Third Person)")]
    public Transform playerCamera;
    public float mouseSensitivity = 1.5f;
    public float cameraDistance = 5f;
    public Vector3 cameraOffset = new Vector3(0, 1.5f, 0); // Target offset (e.g. at head height)
    public float minPitch = -85f; // Allowed to look steeper for swimming down/up
    public float maxPitch = 85f;

    [Header("Camera Collision")]
    public float cameraCollisionRadius = 0.2f;
    public LayerMask cameraCollisionLayers = 1; // Default to layer 0 (Default)

    
    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Water Settings")]
    public Transform seaLevel;
    public bool isSwimming = false;
    public float waterGravity = -4.5f; // Slower negative pull

    [Header("Underwater Visuals")]
    public bool enableUnderwaterFog = true;
    public Color underwaterFogColor = new Color(0f, 0.4f, 0.7f, 1f); // Deep blue look
    public float underwaterFogDensity = 0.05f;

    // Original fog state tracker
    private bool defaultFogState;
    private Color defaultFogColor;
    private float defaultFogDensity;
    private FogMode defaultFogMode;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private bool wasSwimmingLastFrame = false;
    private Animator anim;
    
    // Camera state
    private float yaw = 0f;
    private float pitch = 15f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
        
        // Lock cursor to center of screen and hide it
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // Find main camera if not assigned
        if (playerCamera == null)
        {
            if (Camera.main != null) 
                playerCamera = Camera.main.transform;
            else
                Debug.LogWarning("Player Camera is not assigned!");
        }

        // UNPARENT the camera!
        if (playerCamera != null && playerCamera.parent == transform)
        {
            playerCamera.parent = null;
        }

        if (playerCamera != null)
        {
            // Initialize camera rotation based on its starting position
            yaw = transform.eulerAngles.y;
        }

        // Find SeaLevel automatically if not assigned
        if (seaLevel == null)
        {
            GameObject sl = GameObject.Find("SeaLevel");
            if (sl != null) seaLevel = sl.transform;
        }

        // Save original fog settings so we can revert when we leave the water
        defaultFogState = RenderSettings.fog;
        defaultFogColor = RenderSettings.fogColor;
        defaultFogDensity = RenderSettings.fogDensity;
        defaultFogMode = RenderSettings.fogMode;
    }

    void Update()
    {
        HandleWaterCheck();

        // 1. Calculate character movement (WASD)
        Vector3 characterMovement = HandleMovement();
        
        // --- ANIMATION UPDATE ---
        if (anim != null)
        {
            // Calculate horizontal speed (ignoring vertical velocity)
            float horizontalSpeed = characterMovement.magnitude;
            anim.SetFloat("Speed", horizontalSpeed);
            
            // Pass the swimming state to the animator
            anim.SetBool("isSwimming", isSwimming);
        }
        
        // 2. Calculate vertical movement (Gravity & Jumping)
        HandleJumpAndGravity();
        
        // 3. Combine both and Move ONCE per frame
        Vector3 finalMove = characterMovement + velocity;
        controller.Move(finalMove * Time.deltaTime);
    }

    void LateUpdate()
    {
        // We move the camera in LateUpdate so it moves AFTER the player has finished moving this frame.
        HandleCameraOrbit();
    }

    private void HandleWaterCheck()
    {
        wasSwimmingLastFrame = isSwimming;

        if (seaLevel != null && transform.position.y < seaLevel.position.y - 1.5f)
        {
            isSwimming = true;
        }
        else
        {
            isSwimming = false;
        }

        if (controller != null)
        {
            controller.height = isSwimming ? 1.0f : 2.0f;
            controller.center = new Vector3(0, controller.height / 2f, 0);
        }

        // Apply visual changes on transition into or out of water
        if (isSwimming && !wasSwimmingLastFrame)
        {
            if (enableUnderwaterFog)
            {
                RenderSettings.fog = true;
                RenderSettings.fogColor = underwaterFogColor;
                RenderSettings.fogMode = FogMode.Exponential;
                RenderSettings.fogDensity = underwaterFogDensity;
            }
        }
        else if (!isSwimming && wasSwimmingLastFrame)
        {
            if (enableUnderwaterFog)
            {
                // Restore old settings
                RenderSettings.fog = defaultFogState;
                RenderSettings.fogColor = defaultFogColor;
                RenderSettings.fogDensity = defaultFogDensity;
                RenderSettings.fogMode = defaultFogMode;
            }
        }
    }

    private void HandleCameraOrbit()
    {
        if (playerCamera == null || Mouse.current == null) return;

        // Read raw mouse movement delta
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        
        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Target position to look at (Player position + offset up)
        Vector3 targetPosition = transform.position + cameraOffset;
        
        // Calculate camera rotation
        Quaternion camRotation = Quaternion.Euler(pitch, yaw, 0);
        
        // Calculate desired camera position (distance away from the target)
        Vector3 desiredCamPosition = targetPosition - (camRotation * Vector3.forward * cameraDistance);

        // --- Camera Collision Logic ---
        Vector3 finalCamPosition = desiredCamPosition;
        Vector3 direction = desiredCamPosition - targetPosition;
        float distance = direction.magnitude;
        
        // SphereCast from the player's head towards the desired camera position
        if (Physics.SphereCast(targetPosition, cameraCollisionRadius, direction.normalized, out RaycastHit hit, distance, cameraCollisionLayers))
        {
            // Make sure we didn't just hit our own Player Capsule by accident
            if (hit.transform != transform)
            {
                // Position the camera right before the wall
                finalCamPosition = targetPosition + direction.normalized * hit.distance;
            }
        }

        // Apply position and rotation to final camera
        playerCamera.position = finalCamPosition;
        playerCamera.rotation = camRotation;
    }

    private Vector3 HandleMovement()
    {
        if (Keyboard.current == null || playerCamera == null) return Vector3.zero;

        float x = 0f;
        float z = 0f;

        if (Keyboard.current.dKey.isPressed) x += 1f;
        if (Keyboard.current.aKey.isPressed) x -= 1f;
        if (Keyboard.current.wKey.isPressed) z += 1f;
        if (Keyboard.current.sKey.isPressed) z -= 1f;

        Vector3 inputDirection = new Vector3(x, 0f, z).normalized;

        if (inputDirection.magnitude >= 0.1f)
        {
            if (isSwimming)
            {
                // In water: Free 3D movement. Right vector stays horizontal to avoid rolling.
                Vector3 camForward = playerCamera.forward;
                Vector3 camRight = playerCamera.right;
                camRight.y = 0f;
                camRight.Normalize();

                Vector3 moveDirection = (camForward * z + camRight * x).normalized;

                // Smoothly rotate the character to face horizontal movement (ignore pitch for rotation visual)
                Vector3 horizontalMove = new Vector3(moveDirection.x, 0f, moveDirection.z);
                if (horizontalMove.magnitude > 0.1f)
                {
                    float targetAngle = Mathf.Atan2(horizontalMove.x, horizontalMove.z) * Mathf.Rad2Deg;
                    float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, rotationSmoothTime);
                    transform.rotation = Quaternion.Euler(0f, angle, 0f);
                }

                return moveDirection * swimSpeed;
            }
            else
            {
                // On ground: Strictly horizontal movement relative to camera yaw
                float targetAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + playerCamera.eulerAngles.y;
                float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, rotationSmoothTime);
                transform.rotation = Quaternion.Euler(0f, angle, 0f);

                Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

                float currentMoveSpeed = speed;
                if (Keyboard.current.leftShiftKey.isPressed)
                {
                    currentMoveSpeed = sprintSpeed;
                }

                return moveDirection * currentMoveSpeed;
            }
        }

        return Vector3.zero;
    }

    private void HandleJumpAndGravity()
    {
        // Check if grounded
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        }
        else
        {
            // Fallback if no groundCheck object is assigned
            isGrounded = controller.isGrounded;
        }

        if (isSwimming)
        {
            // The exact frame we enter the water from a high fall, kill any massive vertical velocity 
            // so we don't break the CharacterController collision math and "glide/bounce" on the surface
            if (!wasSwimmingLastFrame && velocity.y < -5f)
            {
                velocity.y = -2f; // Splash!
            }

            bool isVerticalInput = false;

            if (Keyboard.current != null)
            {
                // Hold Space to swim straight UP
                if (Keyboard.current.spaceKey.isPressed)
                {
                    velocity.y = swimSpeed;
                    isVerticalInput = true;
                }
                // Hold Shift to swim straight DOWN
                else if (Keyboard.current.leftShiftKey.isPressed)
                {
                    velocity.y = -swimSpeed;
                    isVerticalInput = true;
                }
            }

            // Apply water gravity
            if (!isVerticalInput)
            {
                // Apply the exact waterGravity value
                velocity.y += waterGravity * Time.deltaTime;
                
                // Add water drag to terminal velocity so they sink slowly
                velocity.y = Mathf.Max(velocity.y, -swimSpeed); 
            }
        }
        else
        {
            // Normal gravity
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f; 
            }

            // Jump using Spacebar
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            // Apply normal gravity
            velocity.y += gravity * Time.deltaTime;
        }
    }
}