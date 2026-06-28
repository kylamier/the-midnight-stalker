using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    // removed volumeSlider since you're deleting it

    private bool isPaused = false;

    void Start()
    {
        pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ClosePause();
            else
                OpenPause();
        }
    }

    public void OpenPause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;   // pauses all audio
        pausePanel.SetActive(true);
    }

    public void ClosePause()
    {
        isPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;  // resumes all audio
        pausePanel.SetActive(false);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;      // important! reset before loading
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}