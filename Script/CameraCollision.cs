using UnityEngine;

public class CameraCollision : MonoBehaviour
{
    [SerializeField] private float minDistance = 0.1f;
    [SerializeField] private float maxDistance = 0f; 
    [SerializeField] private LayerMask collisionLayers; 
    [SerializeField] private Transform playerHead;

    private Vector3 defaultLocalPos;

    void Start()
    {
        defaultLocalPos = transform.localPosition;
    }

    void LateUpdate()
    {
        if (playerHead == null) return;

        Vector3 desiredPos = playerHead.position + transform.parent.TransformDirection(defaultLocalPos);
        Vector3 direction = desiredPos - playerHead.position;
        float distance = direction.magnitude;

        
        if (Physics.SphereCast(
            playerHead.position,
            0.1f,               
            direction.normalized,
            out RaycastHit hit,
            distance,
            collisionLayers))
        {
            
            transform.position = hit.point + hit.normal * 0.05f;
        }
        else
        {
            transform.position = desiredPos;
        }
    }
}