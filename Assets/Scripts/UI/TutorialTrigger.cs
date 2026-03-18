using UnityEngine;
using System.Collections; 

public class TutorialTrigger : MonoBehaviour
{
    [Header("UI Element")]
    [SerializeField] private GameObject tutorialPrompt;

    [Header("Settings")]
    [SerializeField] private float displayDuration = 4f;
    [SerializeField] private bool showOnlyOnce = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (tutorialPrompt != null)
            {
                StartCoroutine(ShowPromptCoroutine());
            }

            if (showOnlyOnce)
            {
                GetComponent<Collider2D>().enabled = false;
            }
        }
    }

    private IEnumerator ShowPromptCoroutine()
    {
        tutorialPrompt.SetActive(true);

        yield return new WaitForSeconds(displayDuration);

        tutorialPrompt.SetActive(false);

        if (showOnlyOnce)
        {
            Destroy(gameObject);
        }
    }
}