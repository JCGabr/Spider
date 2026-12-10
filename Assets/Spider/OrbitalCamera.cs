using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.6f, 0f);
    [SerializeField] private float sensitivity = 0.15f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 70f;

    [Header("Zoom")]
    [SerializeField] private float distance = 5f;
    [SerializeField] private float minDistance = 2f;
    [SerializeField] private float maxDistance = 12f;
    [SerializeField] private float zoomSpeed = 0.5f;
    [SerializeField] private float zoomSmoothing = 10f;

    private float yaw;
    private float pitch = 15f;
    private float targetDistance;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        yaw = transform.eulerAngles.y;
        targetDistance = Mathf.Clamp(distance, minDistance, maxDistance);
        distance = targetDistance;
    }

    private void LateUpdate()
    {
        if (target == null || Mouse.current == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue();
        yaw += delta.x * sensitivity;
        pitch = Mathf.Clamp(pitch - delta.y * sensitivity, minPitch, maxPitch);

        float scroll = Mouse.current.scroll.ReadValue().y / 120f;
        targetDistance = Mathf.Clamp(targetDistance - scroll * zoomSpeed * 2f, minDistance, maxDistance);
        distance = Mathf.Lerp(distance, targetDistance, zoomSmoothing * Time.deltaTime);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + targetOffset;

        transform.rotation = rotation;
        transform.position = pivot - rotation * Vector3.forward * distance;
    }
}