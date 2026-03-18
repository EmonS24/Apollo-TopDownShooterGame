using TopDown.Audio;
using UnityEngine;

public class HealthCollectible : MonoBehaviour
{
    private SoundManager soundManager;
    [SerializeField] private int healthToRestore = 1;
    [SerializeField] private AudioClip pickupSound;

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
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            HealthController playerHealth = other.GetComponent<HealthController>();
            if (playerHealth != null)
            {
                playerHealth.AddHealth(healthToRestore);

                if (pickupSound != null && soundManager != null)
                {
                    soundManager.PlaySfx(pickupSound);
                }

                Destroy(gameObject);
            }
        }
    }
}
