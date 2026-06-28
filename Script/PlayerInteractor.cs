using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRange = 5f;
    public float pickupRange = 3f;
    public Camera playerCamera;

    private KeycardPickup currentKeycard;
    private DrawerController currentDrawer;
    private DocumentPickup currentDocument;

    void Update()
    {
        CheckForDrawer();
        CheckForKeycard();
        CheckForDocument();

        if (Input.GetMouseButtonDown(0) && currentDrawer != null)
        {
            currentDrawer.ToggleDrawer();
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (currentDocument != null && !DocumentPickup.IsReading())
            {
                currentDocument.ReadDocument();
                currentDocument = null;
            }
            else if (currentKeycard != null)
            {
                currentKeycard.Pickup();
                currentKeycard = null;
            }
        }
    }

    void CheckForDrawer()
    {
        currentDrawer = null;

        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            Debug.Log($"Raycast hit: {hit.collider.gameObject.name}");

            DrawerController drawer = hit.collider.GetComponent<DrawerController>();
            if (drawer != null)
            {
                currentDrawer = drawer;
                Debug.Log($"Aiming at drawer: {drawer.gameObject.name}");
            }
        }
    }

    void CheckForKeycard()
    {
        currentKeycard = null;

        Collider[] nearby = Physics.OverlapSphere(transform.position, pickupRange);
        float closestDist = Mathf.Infinity;

        foreach (Collider col in nearby)
        {
            if (!col.CompareTag("Interactable")) continue;

            KeycardPickup keycard = col.GetComponent<KeycardPickup>()
                                 ?? col.GetComponentInParent<KeycardPickup>();
            if (keycard == null) continue;

            bool drawerIsOpen = keycard.parentDrawer == null || keycard.parentDrawer.isOpen;
            if (!drawerIsOpen) continue;

            float dist = Vector3.Distance(transform.position, col.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                currentKeycard = keycard;
            }
        }
    }

    void CheckForDocument()
    {
        currentDocument = null;

        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            if (hit.collider.CompareTag("Document"))
            {
                DocumentPickup doc = hit.collider.GetComponent<DocumentPickup>()
                                   ?? hit.collider.GetComponentInParent<DocumentPickup>();
                if (doc != null)
                {
                    currentDocument = doc;
                    Debug.Log($"Aiming at document: {hit.collider.gameObject.name}");
                }
            }
        }
    }
}