using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TopDown.Audio;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject confirmationPanel;

    [Header("Loading Screen")]
    [SerializeField] private GameObject loadingScreenPanel;
    [SerializeField] private Slider loadingSlider;

    [Header("Scene To Load")]
    [SerializeField] private string nextSceneName;

    private SoundManager soundManager;
    private System.Action onConfirmAction;

    private void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            soundManager = audioObj.GetComponent<SoundManager>();
        }
    }

    private void Start()
    {
        mainMenuPanel.SetActive(true);
        optionsPanel.SetActive(false);
        loadingScreenPanel.SetActive(false);
        confirmationPanel.SetActive(false); 
    }

    public void StartGame()
    {
        soundManager?.PlaySfx(soundManager.buttonClick);
        loadingScreenPanel.SetActive(true);
        StartCoroutine(LoadLevelAsync(nextSceneName));
    }

    private IEnumerator LoadLevelAsync(string sceneToLoad)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneToLoad);
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            if (loadingSlider != null)
            {
                loadingSlider.value = progress;
            }
            yield return null;
        }
    }

    public void ShowOptionsMenu()
    {
        soundManager?.PlaySfx(soundManager.buttonClick);
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void HideOptionsMenu()
    {
        soundManager?.PlaySfx(soundManager.buttonClick);
        mainMenuPanel.SetActive(true);
        optionsPanel.SetActive(false);
    }

    public void AskToQuit()
    {
        soundManager?.PlaySfx(soundManager.buttonClick);
        confirmationPanel.SetActive(true);
        onConfirmAction = PerformQuit;
    }

    public void ConfirmAction()
    {
        soundManager?.PlaySfx(soundManager.buttonClick);
        onConfirmAction?.Invoke();
    }

    public void CancelAction()
    {
        soundManager?.PlaySfx(soundManager.buttonClick);
        confirmationPanel.SetActive(false);
    }

    private void PerformQuit()
    {
        Debug.Log("Quitting Game!");
        Application.Quit();
    }
}