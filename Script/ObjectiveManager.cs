using UnityEngine;
using TMPro;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance;

    [Header("Objective Texts")]
    public TextMeshProUGUI collectKeycardsText;
    public TextMeshProUGUI readDocumentsText;

    private bool keycardsCompleted = false;
    private bool documentsCompleted = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (collectKeycardsText != null)
        {
            collectKeycardsText.text = "Collect all 4 keycards";
            collectKeycardsText.fontStyle = FontStyles.Normal;
            collectKeycardsText.color = Color.white;
        }

        if (readDocumentsText != null)
        {
            readDocumentsText.text = "Read all 6 documents";
            readDocumentsText.fontStyle = FontStyles.Normal;
            readDocumentsText.color = Color.white;
        }
    }

    // Call this when all 4 keycards are collected
    public void CompleteKeycards()
    {
        if (keycardsCompleted) return;
        keycardsCompleted = true;
        CrossOut(collectKeycardsText);
    }

    // Call this when all 6 documents are read
    public void CompleteDocuments()
    {
        if (documentsCompleted) return;
        documentsCompleted = true;
        CrossOut(readDocumentsText);
    }

    void CrossOut(TextMeshProUGUI tmp)
    {
        if (tmp == null) return;
        tmp.fontStyle = FontStyles.Strikethrough;
        tmp.color = new Color(0.5f, 0.5f, 0.5f, 1f); // grey out
    }
}