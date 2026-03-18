using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LockedDoor : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string bossSceneName;
    [SerializeField] private int keysRequired = 2;

    [Header("Interaction UI")]
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private GameObject feedbackPanel;
    [SerializeField] private TextMeshProUGUI feedbackText;
    [SerializeField] private float fadeToBlackDuration = 2f;

    private int keysDelivered = 0;
    private bool playerIsInRange = false;

    private PlayerUIManager playerUIManager;

    private void Awake()
    {
        playerUIManager = FindObjectOfType<PlayerUIManager>();

        if (interactionPrompt != null) interactionPrompt.SetActive(false);
        if (feedbackPanel != null) feedbackPanel.SetActive(false);
    }

    private void Update()
    {
        if (playerIsInRange && Input.GetKeyDown(KeyCode.E))
        {
            TryToOpenDoor();
        }
    }

    public void DeliverKey()
    {
        keysDelivered++;

        if (playerUIManager != null)
        {
            playerUIManager.ShowKeyNotification(keysDelivered, keysRequired);
        }
    }

    private void TryToOpenDoor()
    {
        if (interactionPrompt != null) interactionPrompt.SetActive(false);

        if (keysDelivered >= keysRequired)
        {
            GetComponent<Collider2D>().isTrigger = true;
            StartCoroutine(FadeAndLoadBossScene());
        }
        else
        {
            if (feedbackPanel != null && feedbackText != null)
            {
                feedbackText.text = "Door is locked. " + keysDelivered + "/" + keysRequired + " keys found.";
                StartCoroutine(ShowFeedbackPanel());
            }
        }
    }

    private System.Collections.IEnumerator ShowFeedbackPanel()
    {
        feedbackPanel.SetActive(true);
        yield return new WaitForSeconds(2.5f);
        feedbackPanel.SetActive(false);

        if (playerIsInRange)
        {
            interactionPrompt.SetActive(true);
        }
    }

    private System.Collections.IEnumerator FadeAndLoadBossScene()
    {
        ScreenFader fader = FindObjectOfType<ScreenFader>();
        if (fader != null)
        {
            yield return fader.FadeToBlack(fadeToBlackDuration);
        }

        SceneManager.LoadScene(bossSceneName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsInRange = true;
            if (interactionPrompt != null) interactionPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsInRange = false;
            if (interactionPrompt != null) interactionPrompt.SetActive(false);
            if (feedbackPanel != null) feedbackPanel.SetActive(false);
        }
    }
}
