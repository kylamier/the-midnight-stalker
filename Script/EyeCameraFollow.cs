using UnityEngine;

public class EyeCameraFollow : MonoBehaviour
{
    [SerializeField] public Animator animator;
    [SerializeField] public float smoothSpeed = 5f;
    [SerializeField] public float yOffset = 0f; // ← tune this in Play mode

    private Transform headBone;

    void Start()
    {
        headBone = animator.GetBoneTransform(HumanBodyBones.Head);

        if (headBone != null)
            SnapToHead();
    }

    void SnapToHead()
    {
        // Convert head world position to local space of Player parent
        Vector3 headLocalPos = transform.parent.InverseTransformPoint(headBone.position);

        Vector3 pos = transform.localPosition;
        pos.y = headLocalPos.y + yOffset;
        transform.localPosition = pos;
    }

    void LateUpdate()
    {
        if (headBone == null) return;

        // Convert head world Y into parent's local space properly
        float headLocalY = transform.parent.InverseTransformPoint(headBone.position).y;
        float targetY = headLocalY + yOffset;

        if (Mathf.Abs(transform.localPosition.y - targetY) < 0.001f) return;

        Vector3 pos = transform.localPosition;
        pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * smoothSpeed);
        transform.localPosition = pos;
    }
}