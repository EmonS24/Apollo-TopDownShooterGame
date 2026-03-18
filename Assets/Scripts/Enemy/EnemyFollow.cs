using TopDown.Audio;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyFollow : MonoBehaviour
{
    [Header("Player Settings")]
    public string playerTag = "Player";
    private Rigidbody2D rb;
    private Transform playerTransform;

    [Header("Movement Settings")]
    public float speed = 3f;
    public float awarenessDistance = 10f;
    public float rotationSpeed = 200f;

    [Header("Wander Settings")]
    public float wanderSpeed = 1.5f;
    public float directionChangeInterval = 3f;
    private bool isPlayerInRange = false;
    private bool wasPlayerInRange = false;
    private Vector2 wanderDirection;
    private float wanderTimer;
    
    [Header("Audio")]
    private SoundManager soundManager;
    [SerializeField] private AudioClip alertGrowlSound;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObject = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }

        if (soundManager == null)
        {
            GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
            if (audioObj != null)
            {
                soundManager = audioObj.GetComponent<SoundManager>();
            }
        }

        wanderTimer = directionChangeInterval;
    }

    private void FixedUpdate()
    {
        if (playerTransform == null)
        {
            Wander();
            return;
        }
        
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        isPlayerInRange = distanceToPlayer <= awarenessDistance;

        if (isPlayerInRange && !wasPlayerInRange)
        {
            if (alertGrowlSound != null)
            {
                soundManager?.PlaySfx(alertGrowlSound);
            }
        }
        
        if (isPlayerInRange)
        {
            FollowPlayer();
        }
        else
        {
            Wander();
        }

        wasPlayerInRange = isPlayerInRange;
    }

    public void ObstacleDetected()
    {
        if (!isPlayerInRange)
        {
            ChooseNewWanderDirection();
        }
    }

    private void FollowPlayer()
    {
        Vector2 directionToPlayer = (playerTransform.position - transform.position).normalized;
        RotateTowards(directionToPlayer);
        rb.velocity = transform.up * speed;
    }

    private void Wander()
    {
        wanderTimer += Time.fixedDeltaTime;

        if (wanderTimer >= directionChangeInterval)
        {
            ChooseNewWanderDirection();
            wanderTimer = 0f;
        }

        RotateTowards(wanderDirection);
        rb.velocity = transform.up * wanderSpeed;
    }

    private void ChooseNewWanderDirection()
    {
        wanderDirection = Random.insideUnitCircle.normalized;
    }

    private void RotateTowards(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
    }
}
