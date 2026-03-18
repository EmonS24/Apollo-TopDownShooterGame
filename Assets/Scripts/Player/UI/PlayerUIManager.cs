using UnityEngine;
using TMPro; 

public class PlayerUIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject keyNotificationPanel;
    [SerializeField] private TextMeshProUGUI keyNotificationText;

    private void Start()
    {
        if (keyNotificationPanel != null)
        {
            keyNotificationPanel.SetActive(false);
        }
    }

    public void ShowKeyNotification(int keysCollected, int keysRequired)
    {
        if (keyNotificationPanel != null && keyNotificationText != null)
        {
            keyNotificationText.text = "Key Obtained! (" + keysCollected + "/" + keysRequired + ")";
            StartCoroutine(KeyNotificationCoroutine());
        }
    }

    private System.Collections.IEnumerator KeyNotificationCoroutine()
    {
        keyNotificationPanel.SetActive(true);
        yield return new WaitForSeconds(3f);
        keyNotificationPanel.SetActive(false);
    }
}