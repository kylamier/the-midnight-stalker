using UnityEngine;

public class DrawerController : MonoBehaviour
{
    public bool isOpen = false;
    private Vector3 closedPosition;
    public float openDistance = 1f;
    public float speed = 2f;
    private Vector3 targetPosition;

    void Start()
    {
        closedPosition = transform.localPosition;
        targetPosition = closedPosition;
        Debug.Log($"{gameObject.name} start localPos={closedPosition}");
    }

    void Update()
    {
        transform.localPosition = Vector3.Lerp(
            transform.localPosition, targetPosition, Time.deltaTime * speed);
    }

    public void ToggleDrawer()
    {
        isOpen = !isOpen;
        Debug.Log($"{gameObject.name} ToggleDrawer called, isOpen={isOpen}, closedPos={closedPosition}, targetPos={targetPosition}");
        targetPosition = isOpen
            ? closedPosition - transform.forward * openDistance
            : closedPosition;
    }
}