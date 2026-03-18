using TopDown.Audio;
using UnityEngine;

public class HealingStation : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject interactionPrompt;

    [Header("Settings")]
    [SerializeField] private AudioClip healSound;

    private SoundManager soundManager;
    private bool playerIsInRange = false;

    private void Awake()
    {
        if (soundManager == null)
        {
            GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
            if (audioObj != null)
            {
                soundManager = audioObj.GetComponent<SoundManager>();
            }
        }

        interactionPrompt.SetActive(false);
    }

    private void Update()
    {
        if (playerIsInRange && Input.GetKeyDown(KeyCode.E))
        {
            HealthController playerHealth = FindObjectOfType<HealthController>();
            if (playerHealth != null)
            {
                playerHealth.AddHealth(9999);

                if (healSound != null)
                    soundManager?.PlaySfx(healSound);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsInRange = true;
            interactionPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsInRange = false;
            interactionPrompt.SetActive(false);
        }
    }
}
