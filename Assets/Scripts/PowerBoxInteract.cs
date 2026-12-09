using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PowerBoxInteract : MonoBehaviour
{
    public static HashSet<string> activatedIDs = new HashSet<string>();

    [Header("세이브 연동용 고유 ID (비워두면 오브젝트 이름 자동 사용)")]
    public string powerBoxID = "";

    [Header("XML 자막 및 퀘스트 설정")]
    public string dialogueID = "PowerBoxActivated";
    public string nextQuestMessage = "공장 안쪽에 새로 생긴 발판을 찾아 이동하세요!";

    [Header("작동 완료 후 활성화할 발판들 (선택 사항)")]
    public GameObject[] platformsToActivate;

    bool isPlayerNear = false;
    bool isActivated = false;

    void Awake()
    {
        if (string.IsNullOrEmpty(powerBoxID))
        {
            powerBoxID = gameObject.name;
        }
    }

    void Update()
    {
        if (isActivated) return;

        if (isPlayerNear && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            isActivated = true;
            if (!string.IsNullOrEmpty(powerBoxID))
            {
                activatedIDs.Add(powerBoxID);
            }

            if (SubtitleManager.instance != null && !string.IsNullOrEmpty(dialogueID))
            {
                SubtitleManager.instance.PlayDialogueByID(dialogueID, ActivatePlatformsAndQuest);
            }
            else
            {
                ActivatePlatformsAndQuest();
            }
        }
    }

    void ActivatePlatformsAndQuest()
    {
        if (platformsToActivate != null)
        {
            foreach (GameObject platform in platformsToActivate)
            {
                if (platform != null)
                {
                    platform.SetActive(true);
                }
            }
        }

        if (CatMiniHUDController.instance != null && !string.IsNullOrEmpty(nextQuestMessage))
        {
            CatMiniHUDController.instance.SetQuestMessage(nextQuestMessage);
        }
    }

    public void RestoreActivatedState()
    {
        isActivated = true;
        if (platformsToActivate != null)
        {
            foreach (GameObject platform in platformsToActivate)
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
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
        }
    }
}