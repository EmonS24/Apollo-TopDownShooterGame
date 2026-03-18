using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth;
    [SerializeField] private int currentHealth;

    [Header("Key Settings")]
    [SerializeField] private bool isKeyGuardian = false;

    [Header("Item Drop Settings")]
    [SerializeField] private GameObject healthDropPrefab;
    [SerializeField] private int dropChancePercentage = 15;
    
    private LockedDoor lockedDoor;
    private Animator animator;
    private Rigidbody2D rb;

    private void Awake()
    {
        currentHealth = maxHealth;
        lockedDoor = FindObjectOfType<LockedDoor>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isKeyGuardian)
        {
            if (lockedDoor != null)
            {
                lockedDoor.DeliverKey();
            }
        }
        
        TryDropHealth();

        animator.SetTrigger("Death");
        
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }
        
        GetComponent<Collider2D>().enabled = false;
        
        EnemyFollow enemyFollow = GetComponent<EnemyFollow>();
        if (enemyFollow != null)
        {
            enemyFollow.enabled = false;
        }
        
        this.enabled = false; 
    }

    private void TryDropHealth()
    {
        if (healthDropPrefab == null) return;

        if (Random.Range(0, 100) < dropChancePercentage)
        {
            Instantiate(healthDropPrefab, transform.position, Quaternion.identity);
        }
    }

    public void OnDeathAnimationFinished()
    {
        Destroy(gameObject);
    }
}