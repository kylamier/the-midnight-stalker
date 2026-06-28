using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Keypad : MonoBehaviour
{
    [Header("Display")]
    [SerializeField] TMP_Text Ans;

    [Header("Password")]
    [SerializeField] string Answer = "481623";

    [Header("Door")]
    [SerializeField] EscapeDoor door;

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip correctClip;
    [SerializeField] AudioClip wrongClip;

    void Update()
    {
        if (Keyboard.current != null &&
           Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            door.CloseKeypad();
        }
    }

    public void Number(int number)
    {
        if (Ans.text.Length < Answer.Length)
            Ans.text += number.ToString();
    }

    public void Erase()
    {
        if (Ans.text.Length > 0)
            Ans.text = Ans.text.Substring(0, Ans.text.Length - 1);
    }

    public void Clear()
    {
        Ans.text = "";
    }

    public void Execute()
    {
        if (Ans.text == Answer)
        {
            if (audioSource != null && correctClip != null)
                audioSource.PlayOneShot(correctClip);

            door.TriggerVictory();
        }
        else
        {
            if (audioSource != null && wrongClip != null)
                audioSource.PlayOneShot(wrongClip);

            Clear();
        }
    }
}