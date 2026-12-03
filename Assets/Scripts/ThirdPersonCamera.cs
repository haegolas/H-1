using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("추적 대상")]
    public Transform target;                    // Cat_05 연결
    public Vector3 offset = new Vector3(0f, 0.7f, 0f); // 고양이 몸통/머리 높이 보정

    [Header("오빗(공전) 및 줌 설정")]
    public float distance = 3.5f;               // 기본 카메라 거리
    public float minDistance = 1.2f;            // 최소 줌인 거리
    public float maxDistance = 8.0f;            // 최대 줌아웃 거리
    public float zoomSpeed = 2.0f;              // 휠 줌 속도

    [Header("마우스 회전 설정")]
    public float mouseSensitivity = 0.2f;       // 마우스 회전 감도
    public float minPitch = -15f;               // 아래쪽 시점 각도 제한
    public float maxPitch = 70f;                // 위쪽 시점 각도 제한
    public bool requireRightClick = false;      // 체크하면 마우스 우클릭 드래그 시에만 회전

    [Header("벽 충돌 방지 (카메라 뚫림 방지)")]
    public LayerMask collisionMask = ~0;        // 카메라가 부딪힐 벽 레이어 (기본: 전체)
    public float cameraRadius = 0.2f;           // 카메라 충돌 여유 반경

    private float yaw = 0f;                     // 좌우 회전 각도
    private float pitch = 15f;                  // 상하 회전 각도
    private float currentDistance;

    void Start()
    {
        currentDistance = distance;

        // 우클릭 드래그 모드가 아닐 때만 마우스 커서 잠금
        if (!requireRightClick)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (Mouse.current != null)
        {
            // 1. 마우스 회전 입력 처리 (상시 회전 또는 우클릭 누른 상태에서만 회전)
            bool canRotate = !requireRightClick || Mouse.current.rightButton.isPressed;
            if (canRotate)
            {
                Vector2 mouseDelta = Mouse.current.delta.ReadValue();
                yaw += mouseDelta.x * mouseSensitivity;
                pitch -= mouseDelta.y * mouseSensitivity;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }

            // 2. 마우스 휠로 줌인 / 줌아웃
            float scrollY = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scrollY) > 0.01f)
            {
                distance -= Mathf.Sign(scrollY) * zoomSpeed * 0.3f;
                distance = Mathf.Clamp(distance, minDistance, maxDistance);
            }
        }

        // 3. 오빗 회전 각도 및 목표 위치 계산
        Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = target.position + offset;
        Vector3 direction = orbitRotation * Vector3.back; // 타겟에서 카메라를 향하는 방향

        // 4. 건물 벽이나 바닥에 카메라가 파고들지 않도록 거리 보정
        float targetDist = distance;
        if (Physics.SphereCast(focusPoint, cameraRadius, direction, out RaycastHit hit, distance, collisionMask, QueryTriggerInteraction.Ignore))
        {
            // 자기 자신(Cat_05) 콜라이더는 무시
            if (!hit.collider.transform.IsChildOf(target))
            {
                targetDist = Mathf.Max(0.4f, hit.distance - 0.1f);
            }
        }

        currentDistance = Mathf.Lerp(currentDistance, targetDist, Time.deltaTime * 15f);

        // 5. 최종 위치 및 시선 적용
        transform.position = focusPoint + direction * currentDistance;
        transform.LookAt(focusPoint);
    }
}