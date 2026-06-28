using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int totalKeycards = 3;
    private int collectedKeycards = 0;
    public bool exitUnlocked = false;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    public void CollectKeycard()
    {
        collectedKeycards++;
        Debug.Log("Keycards: " + collectedKeycards + "/" + totalKeycards);
        if (collectedKeycards >= totalKeycards) UnlockExit();
    }

    void UnlockExit()
    {
        exitUnlocked = true;
        Debug.Log("Exit Unlocked!");
    }

    public void GameOver() => SceneManager.LoadScene("GameOver");
    public void Victory() => SceneManager.LoadScene("Victory");
}