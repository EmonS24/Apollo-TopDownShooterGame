using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TopDown.Audio;

public class PauseMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] GameObject optionsPanel;
    [SerializeField] GameObject confirmationPanel;

    public static bool isPaused = false;
    private SoundManager soundManager;
    private System.Action onConfirmAction;
    [SerializeField] private string nextSceneName;

    private void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            soundManager = audioObj.GetComponent<SoundManager>();
        }
    }

    void Start()
    {
        optionsPanel.SetActive(false);
        confirmationPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Continue();
            else
                Pause();
        }
    }

    public void Pause()
    {
        optionsPanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void Continue()
    {
        soundManager?.PlaySfx(soundManager.buttonClick);
        optionsPanel.SetActive(false);
        confirmationPanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void AskToGoToMainMenu()
    {
        soundManager?.PlaySfx(soundManager.buttonClick);
        confirmationPanel.SetActive(true);
        onConfirmAction = GoToMainMenu;
    }

    public void AskToQuit()
    {
        soundManager?.PlaySfx(soundManager.buttonClick);
        confirmationPanel.SetActive(true);
        onConfirmAction = QuitGame;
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

    private void GoToMainMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadSceneAsync(nextSceneName);
    }

    private void QuitGame()
    {
        Debug.Log("Quitting Game!");
        Application.Quit();
    }
}
