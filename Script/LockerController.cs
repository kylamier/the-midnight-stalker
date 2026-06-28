using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class LockerController : MonoBehaviour
{
    [Header("Locker Settings")]
    public float openAngle = 90f;
    public float animationDuration = 0.4f;
    public float interactRange = 2f;

    [Header("References")]
    public Transform hideSpot;        // empty GameObject inside locker where player stands
    public GameObject playerObject;   // drag your Player here in Inspector

    private bool isOpen = false;
    private bool isHiding = false;
    private bool isAnimating = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Transform player;
    private CharacterController charController;

    // NEW: lets MonsterAI know the player is concealed and fully untrackable
    public static bool PlayerIsHidden { get; private set; }

    void Start()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.AngleAxis(openAngle, Vector3.forward);

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            charController = playerObj.GetComponent<CharacterController>();
        }
    }

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            float distance = Vector3.Distance(player.position, transform.position);
            if (distance <= interactRange)
            {
                if (!isHiding)
                    EnterLocker();
                else
                    ExitLocker();
            }
        }
    }

    void EnterLocker()
    {
        if (isAnimating) return;

        StartCoroutine(EnterSequence());
    }

    IEnumerator EnterSequence()
    {
        isHiding = true;
        PlayerIsHidden = true; // monster can no longer sense the player

        if (charController != null)
            charController.enabled = false;

        if (hideSpot != null)
            player.position = hideSpot.position;

        yield return Animate(openRotation);
        yield return Animate(closedRotation);

        Debug.Log("Player is hiding!");
    }

    void ExitLocker()
    {
        if (isAnimating) return;

        StartCoroutine(ExitSequence());
    }

    IEnumerator ExitSequence()
    {
        yield return Animate(openRotation);

        if (charController != null)
            charController.enabled = true;

        isHiding = false;
        PlayerIsHidden = false; // monster can sense/see the player again

        yield return Animate(closedRotation);

        Debug.Log("Player exited locker!");
    }

    IEnumerator Animate(Quaternion target)
    {
        isAnimating = true;
        Quaternion start = transform.localRotation;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / animationDuration);
            transform.localRotation = Quaternion.Slerp(start, target, t);
            yield return null;
        }

        transform.localRotation = target;
        isOpen = !isOpen;
        isAnimating = false;
    }
}