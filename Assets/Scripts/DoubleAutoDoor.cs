using UnityEngine;

public class DoubleAutoDoor : MonoBehaviour
{
    [Header("왼쪽 / 오른쪽 문 연결")]
    public Transform leftDoor;          // MainDoor_L 연결
    public Transform rightDoor;         // MainDoor_R 연결

    [Header("문 열리는 방식 선택")]
    public bool isSlidingDoor = false;  // 체크 해제: 회전 여닫이문 / 체크: 양옆 미닫이문
    public float openAngle = 90f;       // 여닫이문 회전 각도 (반대면 -90으로 변경)
    public float slideDistance = 1.0f;  // 미닫이문 옆으로 열리는 거리
    public float smoothSpeed = 4f;      // 열리고 닫히는 부드러움 속도

    [Header("감지 태그")]
    public string playerTag = "Player"; // Cat_05의 Tag 이름

    private Quaternion leftClosedRot, leftOpenRot;
    private Quaternion rightClosedRot, rightOpenRot;

    private Vector3 leftClosedPos, leftOpenPos;
    private Vector3 rightClosedPos, rightOpenPos;

    private bool isOpen = false;

    void Start()
    {
        if (leftDoor != null)
        {
            leftClosedRot = leftDoor.rotation;
            leftOpenRot = Quaternion.AngleAxis(-openAngle, Vector3.up) * leftClosedRot;

            leftClosedPos = leftDoor.localPosition;
            leftOpenPos = leftClosedPos + Vector3.left * slideDistance;
        }

        if (rightDoor != null)
        {
            rightClosedRot = rightDoor.rotation;
            rightOpenRot = Quaternion.AngleAxis(openAngle, Vector3.up) * rightClosedRot;

            rightClosedPos = rightDoor.localPosition;
            rightOpenPos = rightClosedPos + Vector3.right * slideDistance;
        }
    }

    void Update()
    {
        if (isSlidingDoor)
        {
            if (leftDoor != null)
                leftDoor.localPosition = Vector3.Lerp(leftDoor.localPosition, isOpen ? leftOpenPos : leftClosedPos, smoothSpeed * Time.deltaTime);
            if (rightDoor != null)
                rightDoor.localPosition = Vector3.Lerp(rightDoor.localPosition, isOpen ? rightOpenPos : rightClosedPos, smoothSpeed * Time.deltaTime);
        }
        else
        {
            // localRotation 대신 rotation(월드 회전) 사용
            if (leftDoor != null)
                leftDoor.rotation = Quaternion.Slerp(leftDoor.rotation, isOpen ? leftOpenRot : leftClosedRot, smoothSpeed * Time.deltaTime);
            if (rightDoor != null)
                rightDoor.rotation = Quaternion.Slerp(rightDoor.rotation, isOpen ? rightOpenRot : rightClosedRot, smoothSpeed * Time.deltaTime);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isOpen = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isOpen = false;
        }
    }
}