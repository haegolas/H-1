using UnityEngine;
using UnityEngine.InputSystem;

public class SwingDoor : MonoBehaviour
{
    public static bool hasKey = false;
    public string doorID = "Door_1";
    public bool needKey = true;
    public bool isFakeDoor = false;
    public SwingDoor partnerDoor;
    public string openDialogueID = "Door1_Open";
    public string lockedDialogueID = "DoorLocked";
    public string brokenKeyDialogueID = "RustedKeyBroken";
    public string nextQuestMessage = "문밖으로 나가 다음 열쇠와 탈출구를 찾으세요!";
    public GameObject objectToActivateWhenLocked;
    public string lockedQuestMessage = "";
    public GameObject[] platformsToRevealAfterTrap;
    public float openAngle = 90f;
    public float openSpeed = 5f;
    [HideInInspector] public bool isOpen;
    [HideInInspector] public bool isTrapTriggered = false;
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
        if (isPlayerNear && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame && Time.frameCount != KeyItem.lastKeyPickupFrame)
        {
            if (isFakeDoor)
            {
                if (hasKey)
                {
                    hasKey = false;
                    if (CatMiniHUDController.instance != null)
                    {
                        CatMiniHUDController.instance.OnKeyUsed();
                    }

                    if (SubtitleManager.instance != null && !string.IsNullOrEmpty(brokenKeyDialogueID))
                    {
                        SubtitleManager.instance.PlayDialogueByID(brokenKeyDialogueID, RevealHiddenPlatforms);
                    }
                    else
                    {
                        RevealHiddenPlatforms();
                    }
                }
                else
                {
                    if (SubtitleManager.instance != null && !string.IsNullOrEmpty(lockedDialogueID))
                    {
                        SubtitleManager.instance.PlayDialogueByID(lockedDialogueID);
                    }
                }
                return;
            }

            if (needKey)
            {
                if (!hasKey)
                {
                    if (objectToActivateWhenLocked != null && !objectToActivateWhenLocked.activeSelf)
                    {
                        objectToActivateWhenLocked.SetActive(true);
                    }

                    if (!string.IsNullOrEmpty(lockedQuestMessage) && CatMiniHUDController.instance != null)
                    {
                        CatMiniHUDController.instance.SetQuestMessage(lockedQuestMessage);
                    }

                    if (SubtitleManager.instance != null && !string.IsNullOrEmpty(lockedDialogueID))
                    {
                        SubtitleManager.instance.PlayDialogueByID(lockedDialogueID);
                    }
                    return;
                }

                hasKey = false;
                needKey = false;

                if (CatMiniHUDController.instance != null)
                {
                    CatMiniHUDController.instance.OnKeyUsed();
                    CatMiniHUDController.instance.OnDoorOpened(nextQuestMessage);
                }

                if (SubtitleManager.instance != null && !string.IsNullOrEmpty(openDialogueID))
                {
                    SubtitleManager.instance.PlayDialogueByID(openDialogueID);
                }
            }

            isOpen = !isOpen;

            if (partnerDoor != null)
            {
                partnerDoor.needKey = false;
                partnerDoor.isOpen = isOpen;
            }
        }

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            isOpen ? openRotation : closedRotation,
            Time.deltaTime * openSpeed
        );
    }

    void RevealHiddenPlatforms()
    {
        isTrapTriggered = true;

        if (platformsToRevealAfterTrap != null)
        {
            foreach (GameObject platform in platformsToRevealAfterTrap)
            {
                if (platform != null)
                {
                    platform.SetActive(true);
                }
            }
        }

        if (CatMiniHUDController.instance != null && !string.IsNullOrEmpty(lockedQuestMessage))
        {
            CatMiniHUDController.instance.SetQuestMessage(lockedQuestMessage);
        }
    }

    public void ForceOpenImmediately()
    {
        isOpen = true;
        needKey = false;
        transform.localRotation = openRotation;

        if (partnerDoor != null)
        {
            partnerDoor.isOpen = true;
            partnerDoor.needKey = false;
            partnerDoor.transform.localRotation = partnerDoor.openRotation;
        }
    }

    public void RestoreFakeDoorTrapState()
    {
        isTrapTriggered = true;

        if (platformsToRevealAfterTrap != null)
        {
            foreach (GameObject platform in platformsToRevealAfterTrap)
            {
                if (platform != null)
                {
                    platform.SetActive(true);
                }
            }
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