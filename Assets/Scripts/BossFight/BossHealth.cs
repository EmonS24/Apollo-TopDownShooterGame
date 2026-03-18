using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Events;

public class BossHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;

    [Header("Death Sequence")]
    [SerializeField] private float postAnimationDelay = 5f;
    [SerializeField] private float fadeToBlackDuration = 2f;
    [SerializeField] private string finalCutsceneName;
    
    [Header("Events")]
    public UnityEvent<BossHealth> OnHealthChanged;

    private Animator animator;
    private Rigidbody2D rb;
    private BossController bossController;
    private Collider2D myCollider;

    public float RemainingHealthPercentage
    {
        get { return (float)currentHealth / maxHealth; }
    }

    private void Awake()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        bossController = GetComponent<BossController>();
        myCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        OnHealthChanged.Invoke(this);
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;
        OnHealthChanged.Invoke(this);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (bossController != null)
        {
            bossController.enabled = false;
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        if (myCollider != null)
        {
            myCollider.enabled = false;
        }
        
        if (animator != null)
        {
            animator.SetTrigger("Death");
        }
        
        this.enabled = false; 
    }

    public void OnDeathAnimationFinished()
    {
        StartCoroutine(EndGameSequence());
    }

    private IEnumerator EndGameSequence()
    {
        yield return new WaitForSeconds(postAnimationDelay);

        ScreenFader fader = FindObjectOfType<ScreenFader>();
        if (fader != null)
        {
            yield return fader.FadeToBlack(fadeToBlackDuration);
        }

        if (!string.IsNullOrEmpty(finalCutsceneName))
        {
            SceneManager.LoadScene(finalCutsceneName);
        }
    }
}