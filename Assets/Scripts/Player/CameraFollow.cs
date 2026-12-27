using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 3.5f, -6f);

    private void LateUpdate()
    {
        if (target == null) return;
        // Fixed height and X keep the camera steady during jumps and lane changes.
        transform.position = new Vector3(offset.x, offset.y, target.position.z + offset.z);
    }
}
