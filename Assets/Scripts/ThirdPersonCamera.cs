using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 0.7f, 0f);

    public float distance = 3.5f;
    public float minDistance = 1.2f;
    public float maxDistance = 8.0f;
    public float zoomSpeed = 2.0f;

    public float mouseSensitivity = 0.2f; 
    public float minPitch = -15f;
    public float maxPitch = 70f;
    public bool requireRightClick = false;

    public LayerMask collisionMask = ~0; 
    public float cameraRadius = 0.2f;

    private float yaw = 0f; 
    private float pitch = 15f;
    private float currentDistance;

    void Start()
    {
        currentDistance = distance;

        if (!requireRightClick)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (Time.timeScale == 0f) return;

        if (Mouse.current != null)
        {
            bool canRotate = !requireRightClick || Mouse.current.rightButton.isPressed;
            if (canRotate)
            {
                Vector2 mouseDelta = Mouse.current.delta.ReadValue();
                yaw += mouseDelta.x * mouseSensitivity;
                pitch -= mouseDelta.y * mouseSensitivity;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }

            float scrollY = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scrollY) > 0.01f)
            {
                distance -= Mathf.Sign(scrollY) * zoomSpeed * 0.3f;
                distance = Mathf.Clamp(distance, minDistance, maxDistance);
            }
        }

        Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = target.position + offset;
        Vector3 direction = orbitRotation * Vector3.back;

        float targetDist = distance;
        if (Physics.SphereCast(focusPoint, cameraRadius, direction, out RaycastHit hit, distance, collisionMask, QueryTriggerInteraction.Ignore))
        {
            if (!hit.collider.transform.IsChildOf(target))
            {
                targetDist = Mathf.Max(0.4f, hit.distance - 0.1f);
            }
        }

        currentDistance = Mathf.Lerp(currentDistance, targetDist, Time.deltaTime * 15f);

        transform.position = focusPoint + direction * currentDistance;
        transform.LookAt(focusPoint);
    }
}