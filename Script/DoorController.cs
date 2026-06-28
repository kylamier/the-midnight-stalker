using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DoorController : MonoBehaviour
{
    public float openAngle = 90f;
    public float animationDuration = 0.6f;
    public float interactRange = 3f;

    private bool isOpen = false;
    private bool isAnimating = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private BoxCollider boxCollider;
    private Transform player;

    void Start()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.AngleAxis(openAngle, Vector3.forward);

        boxCollider = GetComponent<BoxCollider>();

       
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            
            if (player != null)
            {
                float distance = Vector3.Distance(player.position, transform.position);
                if (distance <= interactRange)
                {
                    ToggleDoor();
                }
            }
        }
    }

    public void ToggleDoor()
    {
        if (isAnimating) return;

        if (isOpen)
            StartCoroutine(Animate(closedRotation));
        else
            StartCoroutine(Animate(openRotation));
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

        if (boxCollider != null)
            boxCollider.enabled = !isOpen;
    }
}