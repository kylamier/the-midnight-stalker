using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class DocumentPickup : MonoBehaviour
{
    [Header("Document Content")]
    [TextArea(5, 20)]
    public string documentText;

    [Header("References")]
    public GameObject documentUI;
    public TextMeshProUGUI documentTextUI;
    public GameObject inventoryUI;

    [Header("Objective")]
    public int totalDocuments = 6;

    private static bool isReading = false;
    private static int documentsRead = 0;
    private bool hasBeenRead = false; 

    void Update()
    {
        if (isReading && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseDocument();
        }
    }

    public void ReadDocument()
    {
        if (isReading) return;

        isReading = true;
        documentUI.SetActive(true);
        documentTextUI.text = documentText;

        if (inventoryUI != null)
            inventoryUI.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;

       
        if (!hasBeenRead)
        {
            hasBeenRead = true;
            documentsRead++;

            if (documentsRead >= totalDocuments)
            {
                ObjectiveManager.Instance.CompleteDocuments();
            }
        }
    }

    public void CloseDocument()
    {
        isReading = false;
        documentUI.SetActive(false);

        if (inventoryUI != null)
            inventoryUI.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
    }

    public static bool IsReading() => isReading;
}