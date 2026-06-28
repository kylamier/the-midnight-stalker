using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEnding : MonoBehaviour
{
    [SerializeField] private float delaySeconds = 5f; // how long to show this screen

    void Start()
    {
        StartCoroutine(ReturnToMenu());
    }

    private System.Collections.IEnumerator ReturnToMenu()
    {
        yield return new WaitForSecondsRealtime(delaySeconds); // use Realtime in case timeScale is still 0
        Time.timeScale = 1f;   // reset just in case
        AudioListener.pause = false;
        SceneManager.LoadScene("MainMenu");
    }
}