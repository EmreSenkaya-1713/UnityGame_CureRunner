using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject settingsPanel;

    private bool isPaused = false;

    void Start()
    {
        pausePanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        Time.timeScale = 0f;
        isPaused = true;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSound();
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSound();
    }

    public void OpenSettings()
    {
        pausePanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(true);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSound();
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        pausePanel.SetActive(true);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSound();
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSound();

        SceneManager.LoadScene("MainMenu");
    }
}