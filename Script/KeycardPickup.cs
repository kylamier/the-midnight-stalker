using UnityEngine;

public class KeycardPickup : MonoBehaviour
{
    [Header("Keycard Settings")]
    public string keycardID = "Keycard_01";
    public GameObject pickupPrompt;

    [Header("Drawer Reference")]
    public DrawerController parentDrawer;

    [Header("Objective")]
    public int totalKeycards = 4; // total keycards in the scene

    public void Pickup()
    {
        Debug.Log($"Pickup called — parentDrawer: {parentDrawer}, isOpen: {(parentDrawer != null ? parentDrawer.isOpen.ToString() : "N/A (no drawer)")}");

        if (parentDrawer != null && !parentDrawer.isOpen)
        {
            Debug.Log("Blocked — drawer is closed.");
            return;
        }

        InventoryManager.Instance.AddKeycard(keycardID);
        Debug.Log("Picked up: " + keycardID);

        // check if all keycards have been collected
        if (InventoryManager.Instance.GetKeycardCount() >= totalKeycards)
        {
            ObjectiveManager.Instance.CompleteKeycards();
        }

        gameObject.SetActive(false);
    }
}