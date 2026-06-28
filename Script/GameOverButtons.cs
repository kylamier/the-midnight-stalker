using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverButtons : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string gameSceneName = "MainMenu";       // Name of your gameplay scene
    [SerializeField] private string mainMenuSceneName = "MainMenu"; // Name of your main menu scene

    // --- Assign these in the Inspector ---
    // Drag the PlayAgainButton, MainMenuButton, and ExitGameButton
    // onto each corresponding method via the Button's OnClick() event,
    // OR attach this script to a manager object and wire up via Inspector.

    public void PlayAgain()
    {
        Time.timeScale = 1f; // Reset time in case it was paused
        SceneManager.LoadScene(gameSceneName);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game..."); // Visible in Editor
        Application.Quit();
    }
}