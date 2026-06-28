using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;

public class EscapeDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public float interactRange = 3f;
    public Camera playerCamera;

    [Header("Requirements")]
    public string[] requiredKeycardIDs;

    [Header("UI")]
    public GameObject keypadPanel;
    public GameObject insertPrompt;
    public GameObject keypadPrompt;
    public TextMeshProUGUI statusText;
    public GameObject victoryScreen;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip insertClip;
    public AudioClip allInsertedClip;

    private List<string> insertedKeycards = new List<string>();
    private PlayerLook playerLook;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
            playerLook = player.GetComponent<PlayerLook>();

        if (keypadPanel != null)
            keypadPanel.SetActive(false);

        if (insertPrompt != null)
            insertPrompt.SetActive(false);

        if (keypadPrompt != null)
            keypadPrompt.SetActive(false);

        if (statusText != null)
            statusText.gameObject.SetActive(false);

        if (victoryScreen != null)
            victoryScreen.SetActive(false);
    }

    void Update()
    {
       
        if (keypadPanel != null && keypadPanel.activeSelf)
        {
            if (insertPrompt != null)
                insertPrompt.SetActive(false);

            if (keypadPrompt != null)
                keypadPrompt.SetActive(false);

            return;
        }

        bool looking = IsLookingAtDoor();

        if (looking)
        {
            if (AllKeycardsInserted())
            {
                if (insertPrompt != null)
                    insertPrompt.SetActive(false);

                if (keypadPrompt != null)
                    keypadPrompt.SetActive(true);
            }
            else
            {
                if (insertPrompt != null)
                    insertPrompt.SetActive(true);

                if (keypadPrompt != null)
                    keypadPrompt.SetActive(false);
            }
        }
        else
        {
            if (insertPrompt != null)
                insertPrompt.SetActive(false);

            if (keypadPrompt != null)
                keypadPrompt.SetActive(false);
        }

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame && looking)
        {
            if (AllKeycardsInserted())
            {
                OpenKeypad();
            }
            else
            {
                TryInsertNextKeycard();
            }
        }
    }

    bool IsLookingAtDoor()
    {
        if (playerCamera == null)
            return false;

        Ray ray = playerCamera.ScreenPointToRay(
            new Vector3(Screen.width / 2, Screen.height / 2, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            return hit.collider.gameObject == gameObject ||
                   hit.collider.transform.IsChildOf(transform);
        }

        return false;
    }

    void TryInsertNextKeycard()
    {
        string nextCard = null;

        foreach (string id in requiredKeycardIDs)
        {
            if (!insertedKeycards.Contains(id))
            {
                nextCard = id;
                break;
            }
        }

        if (nextCard == null)
            return;

        if (InventoryManager.Instance.HasKeycard(nextCard))
        {
            insertedKeycards.Add(nextCard);

            if (audioSource != null && insertClip != null)
                audioSource.PlayOneShot(insertClip);

            UpdateCounter();

            if (AllKeycardsInserted())
            {
                if (audioSource != null && allInsertedClip != null)
                    audioSource.PlayOneShot(allInsertedClip);
            }
        }
    }

    void UpdateCounter()
    {
        if (statusText != null)
        {
            statusText.gameObject.SetActive(true);
            statusText.text = insertedKeycards.Count + "/" + requiredKeycardIDs.Length;
        }
    }

    bool AllKeycardsInserted()
    {
        return insertedKeycards.Count >= requiredKeycardIDs.Length;
    }

    void OpenKeypad()
    {
        if (keypadPanel != null)
            keypadPanel.SetActive(true);

        Keypad keypad = keypadPanel.GetComponent<Keypad>();

        if (keypad != null)
            keypad.Clear();

        if (insertPrompt != null)
            insertPrompt.SetActive(false);

        if (keypadPrompt != null)
            keypadPrompt.SetActive(false);

        if (playerLook != null)
            playerLook.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseKeypad()
    {
        if (keypadPanel != null)
            keypadPanel.SetActive(false);

        if (playerLook != null)
            playerLook.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void TriggerVictory()
    {
        if (keypadPanel != null)
            keypadPanel.SetActive(false);

        if (insertPrompt != null)
            insertPrompt.SetActive(false);

        if (keypadPrompt != null)
            keypadPrompt.SetActive(false);

        if (victoryScreen != null)
            victoryScreen.SetActive(true);

        if (playerLook != null)
            playerLook.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }
}