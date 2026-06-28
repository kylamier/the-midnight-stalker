using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BedHideController : MonoBehaviour
{
    [Header("Bed Settings")]
    public float interactRange = 3f;

    [Header("References")]
    public Transform hideSpot;
    public Transform exitSpot;
    public Camera playerCamera; 

    private bool isHiding = false;
    private Transform player;
    private CharacterController charController;
    private PlayerLook playerLook; 
    private Quaternion originalRotation;

    public static bool PlayerIsHidden { get; private set; }

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            charController = playerObj.GetComponent<CharacterController>();
            playerLook = playerObj.GetComponent<PlayerLook>();
            originalRotation = player.rotation;
        }
        else
        {
            Debug.LogError("BedHideController: No GameObject with tag 'Player' found!");
        }
    }

    void Update()
    {
        if (player == null) return;
        if (Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (isHiding)
            {
                StartCoroutine(ExitBed());
                return;
            }

            if (IsLookingAtBed())
            {
                StartCoroutine(EnterBed());
            }
        }
    }

    bool IsLookingAtBed()
    {
        if (playerCamera == null) return false;

        Ray ray = playerCamera.ScreenPointToRay(
            new Vector3(Screen.width / 2, Screen.height / 2, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            if (hit.collider.gameObject == this.gameObject)
            {
                return true;
            }
        }
        return false;
    }

    IEnumerator EnterBed()
    {
        isHiding = true;
        PlayerIsHidden = true;

        if (charController != null)
            charController.enabled = false;

        if (playerLook != null)
            playerLook.enabled = false;

        if (hideSpot != null)
        {
            player.position = hideSpot.position;
            player.rotation = hideSpot.rotation; 
        }

        Debug.Log("Player is hiding under the bed!");
        yield return null;
    }

    IEnumerator ExitBed()
    {
        player.rotation = originalRotation;

        if (exitSpot != null)
            player.position = exitSpot.position;

        if (charController != null)
            charController.enabled = true;

        if (playerLook != null)
            playerLook.enabled = true; 

        isHiding = false;
        PlayerIsHidden = false;

        Debug.Log("Player exited from under the bed!");
        yield return null;
    }
}