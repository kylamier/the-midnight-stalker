using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    public static GameOver Instance;

    [Header("UI References")]
    public GameObject gameOverPanel;
    public GameObject jumpscareImage;
    public TextMeshProUGUI deathText;
    public GameObject buttonGroup;

    [Header("Settings")]
    public float jumpscareDuration = 1.5f;
    public string mainMenuSceneName = "MainMenu";

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip jumpscareSound;

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
        jumpscareImage.SetActive(false);
        deathText.gameObject.SetActive(false);
        buttonGroup.SetActive(false);
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        gameOverPanel.SetActive(true);
        jumpscareImage.SetActive(true);

        if (audioSource != null && jumpscareSound != null)
        {
            audioSource.ignoreListenerPause = true;
            audioSource.PlayOneShot(jumpscareSound);
        }

        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(jumpscareDuration);

        jumpscareImage.SetActive(false);
        deathText.gameObject.SetActive(true);
        buttonGroup.SetActive(true);
    }

    public void OnPlayAgainPressed()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnMainMenuPressed()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void OnExitPressed()
    {
        Application.Quit();
    }
}