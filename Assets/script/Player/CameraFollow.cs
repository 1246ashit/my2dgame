using UnityEngine;

public class CameraFollow: MonoBehaviour
{
    [SerializeField] private Transform target;       // 角色
    [SerializeField] private float smoothSpeed = 0.125f; // 跟隨平滑速度
    [SerializeField] private Vector3 offset;         // 鏡頭偏移量（例如 new Vector3(0, 0, -10)）
    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
