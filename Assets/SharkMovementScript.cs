using UnityEngine;

public class SharkMovementScript : MonoBehaviour
{
    public enum SharkState { Wander, Chase, Attack }
    
    [Header("State")]
    public SharkState currentState = SharkState.Wander;
    
    [Header("Targeting")]
    public Transform player;
    public Transform seaLevel;
    public float triggerDepth = 15f; // How far below sea level until shark becomes aggressive
    public float aggroRadius = 40f;  // Shark chases if player gets this close, even in shallow water

    [Header("Movement Speeds")]
    public float wanderSpeed = 5f;
    public float chaseSpeed = 12f;
    public float rotationSpeed = 3f;

    [Header("Wander Settings")]
    public float wanderRadius = 50f;
    public float changeTargetTime = 5f;
    private Vector3 wanderTarget;
    private float wanderTimer;

    [Header("Attack Settings")]
    public float attackDistance = 6f; // Distance from player before biting
    public float attackDamage = 20f;
    public float attackCooldown = 2f; // Time between bites
    private float lastAttackTime;

    private PlayerHealth playerHealth;

    void Start()
    {
        // Auto-find player and sealevel if not assigned
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
            else Debug.LogError("Shark.cs: Could not find Player! Make sure Player has the 'Player' tag.");
        }

        if (seaLevel == null)
        {
            GameObject sl = GameObject.Find("SeaLevel");
            if (sl != null) seaLevel = sl.transform;
            else Debug.LogError("Shark.cs: Could not find SeaLevel!");
        }

        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth == null)
            {
                Debug.LogWarning("Shark.cs: Player found but missing PlayerHealth component! Shark attacks will do nothing.");
            }
        }

        GetNewWanderTarget();
    }

    void Update()
    {
        if (player == null) 
        {
            Debug.LogWarning("Shark is waiting for Player to be assigned or tagged 'Player'!");
            return;
        }
        if (seaLevel == null)
        {
            Debug.LogWarning("Shark is waiting for SeaLevel to be assigned!");
            return;
        }

        // Check player depth to determine aggressiveness
        float currentDepth = seaLevel.position.y - player.position.y;
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        bool playerIsDeep = currentDepth >= triggerDepth;
        bool playerIsTooClose = distanceToPlayer <= aggroRadius;
        
        // State Machine Logic
        switch (currentState)
        {
            case SharkState.Wander:
                HandleWander();
                
                // If player dives too deep OR gets too close, shark wakes up and chases
                if (playerIsDeep || playerIsTooClose)
                {
                    currentState = SharkState.Chase;
                    Debug.Log("Shark has detected player! Chasing...");
                }
                break;

            case SharkState.Chase:
                HandleChase();
                
                // If player escapes shallow enough AND is outside aggro radius, shark gives up
                if (!playerIsDeep && !playerIsTooClose)
                {
                    currentState = SharkState.Wander;
                    GetNewWanderTarget();
                    Debug.Log("Player escaped to shallow water and gained distance. Shark lost interest.");
                }
                
                // If close enough, switch to attack
                if (distanceToPlayer <= attackDistance)
                {
                    currentState = SharkState.Attack;
                }
                break;

            case SharkState.Attack:
                HandleAttack();
                
                // If player runs away, go back to chasing
                if (Vector3.Distance(transform.position, player.position) > attackDistance)
                {
                    currentState = SharkState.Chase;
                }
                break;
        }
    }

    private void HandleWander()
    {
        // Move towards the random wander target
        MoveTowards(wanderTarget, wanderSpeed);

        // Timer to pick a new spot
        wanderTimer += Time.deltaTime;
        if (wanderTimer >= changeTargetTime || Vector3.Distance(transform.position, wanderTarget) < 2f)
        {
            GetNewWanderTarget();
        }
    }

    private void HandleChase()
    {
        // relentless pursuit
        MoveTowards(player.position, chaseSpeed);
    }

    private void HandleAttack()
    {
        // Keep facing player but don't move inside their body
        LookAt(player.position);

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            // Double check distance to ensure they didn't just barely slip away
            if (Vector3.Distance(transform.position, player.position) <= attackDistance + 1f)
            {
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(attackDamage);
                    Debug.Log("Shark bit the player!");
                }
                else
                {
                    Debug.LogWarning("Shark tried to bite, but PlayerHealth component is missing from the Player object!");
                }
            }
            lastAttackTime = Time.time;
        }
    }

    private void MoveTowards(Vector3 targetPosition, float speed)
    {
        // Look towards target smoothly
        LookAt(targetPosition);

        // Actually move towards the target using Unity's MoveTowards math
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
    }

    private void LookAt(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            
            // Force the Z rotation (roll) to be 0 so the shark always stays upright!
            Vector3 eulerAngles = targetRotation.eulerAngles;
            eulerAngles.z = 0f;
            targetRotation = Quaternion.Euler(eulerAngles);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void GetNewWanderTarget()
    {
        wanderTimer = 0f;
        
        // Pick random direction in a sphere
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        
        // Start from shark's current pos
        Vector3 potentialTarget = transform.position + randomDirection;

        // Force the wander target to always be strictly UNDER the sea water level so the shark doesn't fly out 
        float minDepthUnderSeaLevel = 5f; // keeping it at least 5 units submerged 
        float maxAllowedHeight = seaLevel.position.y - minDepthUnderSeaLevel;

        if (potentialTarget.y > maxAllowedHeight)
        {
            potentialTarget.y = maxAllowedHeight;
        }
        
        // Optional: you can add a limit so the shark doesn't dig into the sea floor terrain here using a Raycast downwards
        
        wanderTarget = potentialTarget;
    }
}