using UnityEngine;
using UnityEngine.InputSystem;

public class SwingDoor : MonoBehaviour
{
    public static bool hasKey = false;
    public string doorID = "Door_1";
    public bool needKey = true;

    public float openAngle = 90f;
    public float openSpeed = 5f;

    [HideInInspector] public bool isOpen;
    bool isPlayerNear;
    Quaternion closedRotation;
    Quaternion openRotation;

    void Awake()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }

    void Update()
    {
        if (isPlayerNear && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (needKey)
            {
                if (!hasKey)
                {
                    Debug.Log("문이 잠겨 있습니다! 쥐를 잡아 열쇠를 먼저 구하세요.");
                    return;
                }
                hasKey = false;
                needKey = false;

                if (CatMiniHUDController.instance != null)
                {
                    CatMiniHUDController.instance.OnKeyUsed();
                    CatMiniHUDController.instance.OnDoorOpened();
                }

                TargetArrowIndicator.currentStage = TargetArrowIndicator.ArrowStage.None;

                Debug.Log("열쇠를 사용하여 문 잠금을 해제했습니다! (열쇠 소모됨)");
            }

            isOpen = !isOpen;
        }

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            isOpen ? openRotation : closedRotation,
            Time.deltaTime * openSpeed
        );
    }

    public void ForceOpenImmediately()
    {
        isOpen = true;
        needKey = false;
        transform.localRotation = openRotation;

        if (doorID == "Door_1")
        {
            TargetArrowIndicator.currentStage = TargetArrowIndicator.ArrowStage.None;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) isPlayerNear = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) isPlayerNear = false;
    }
}