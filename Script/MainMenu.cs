using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject buttonsGroup;   // assign "Buttons" 
    public GameObject titleText;      // assign "TitleText"
    public GameObject gameCanvas;     // assign "GameCanvas"
    public GameObject howToPlayPanel; // assign "HTP"
    public Slider volumeSlider;

    void Start()
    {
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);

        if (gameCanvas != null)
            gameCanvas.SetActive(false);

        if (volumeSlider != null)
            volumeSlider.value = AudioListener.volume;
    }

    public void StartGame()
    {
        buttonsGroup.SetActive(false);
        titleText.SetActive(false);
        gameCanvas.SetActive(true);
    }

    public void OpenHowToPlay()
    {
        Debug.Log("OpenHowToPlay called");
        Debug.Log("howToPlayPanel is: " + howToPlayPanel.name);

        howToPlayPanel.SetActive(true);
        buttonsGroup.SetActive(false);
        titleText.SetActive(false);

        Debug.Log("HTP active state after: " + howToPlayPanel.activeSelf);
    }

    public void CloseHowToPlay()
    {
        howToPlayPanel.SetActive(false);
        buttonsGroup.SetActive(true);
        titleText.SetActive(true);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}