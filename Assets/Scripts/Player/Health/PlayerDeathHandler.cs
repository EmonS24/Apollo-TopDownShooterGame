using TopDown.Movement;
using TopDown.Shooting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDeathHandler : MonoBehaviour
{
    [Header("Death Settings")]
    [SerializeField] private GameObject deathPanel;
    
    private Animator animator;
    private Rigidbody2D rb;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        if (deathPanel != null)
        {
            deathPanel.SetActive(false);
        }
    }

    public void HandleDeath()
    {
        if (animator != null)
        {
            animator.SetTrigger("Death");
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        GetComponent<PlayerMovement>().enabled = false;
        GetComponentInChildren<GunController>().enabled = false;
        GetComponent<PlayerRotation>().enabled = false;
        GetComponent<PlayerInput>().enabled = false;
    }

    public void OnDeathAnimationFinished()
    {
        if (deathPanel != null)
        {
            deathPanel.SetActive(true);
        }
        Time.timeScale = 0f;
    }
}