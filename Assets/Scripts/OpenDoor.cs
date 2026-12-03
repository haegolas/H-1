using UnityEngine;

public class OpenDoor : MonoBehaviour
{
    [Header("문 회전 설정")]
    public Transform doorTransform;     // 실제 회전할 문 오브젝트 (비워두면 이 스크립트가 붙은 오브젝트)
    public float openAngle = 90f;       // 열리는 각도 (반대 방향으로 열리면 -90으로 변경)
    public float smoothSpeed = 4f;      // 문이 열리고 닫히는 부드러움 속도

    [Header("감지 설정")]
    public string playerTag = "Player"; // Cat_05에 설정된 Tag 이름

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isOpen = false;

    void Start()
    {
        // doorTransform을 따로 지정하지 않았으면 자기 자신을 회전 대상으로 설정
        if (doorTransform == null)
        {
            doorTransform = transform;
        }

        // 시작할 때의 닫힌 각도와 열렸을 때의 목표 각도 저장
        closedRotation = doorTransform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }

    void Update()
    {
        // 현재 상태(isOpen)에 맞춰 부드럽게 회전
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;
        doorTransform.localRotation = Quaternion.Slerp(doorTransform.localRotation, targetRotation, smoothSpeed * Time.deltaTime);
    }

    // 트리거 영역 안에 들어왔을 때
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isOpen = true;
        }
    }

    // 트리거 영역 밖으로 나갔을 때
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isOpen = false;
        }
    }
}