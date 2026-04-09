using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;   // игрок
    public float smoothSpeed = 5f;
    public Vector3 offset;     // смещение камеры

    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = target.position + offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

            transform.position = smoothedPosition;
        }
    }
}