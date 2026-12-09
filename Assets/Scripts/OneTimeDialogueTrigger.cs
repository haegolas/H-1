using System.Collections.Generic;
using UnityEngine;

public class OneTimeDialogueTrigger : MonoBehaviour
{
    public static HashSet<string> triggeredIDs = new HashSet<string>();

    public string triggerID = "";

    public string dialogueID = "NewPathFound";

    public string nextQuestMessage = "더 위로 올라가 탈출 단서를 찾으세요!";

    public bool onlyWhenStandingOnTop = false;

    bool hasTriggered = false;

    void Awake()
    {
        if (string.IsNullOrEmpty(triggerID))
        {
            triggerID = gameObject.name;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasTriggered || onlyWhenStandingOnTop) return;

        if (other.CompareTag("Player"))
        {
            TriggerDialogueAndQuest();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasTriggered) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            if (onlyWhenStandingOnTop)
            {
                if (collision.contacts.Length > 0 && collision.contacts[0].normal.y < -0.5f)
                {
                    TriggerDialogueAndQuest();
                }
            }
            else
            {
                TriggerDialogueAndQuest();
            }
        }
    }

    void TriggerDialogueAndQuest()
    {
        hasTriggered = true;
        if (!string.IsNullOrEmpty(triggerID))
        {
            triggeredIDs.Add(triggerID);
        }

        if (SubtitleManager.instance != null && !string.IsNullOrEmpty(dialogueID))
        {
            SubtitleManager.instance.PlayDialogueByID(dialogueID, UpdateQuestHUD);
        }
        else
        {
            UpdateQuestHUD();
        }
    }

    void UpdateQuestHUD()
    {
        if (CatMiniHUDController.instance != null && !string.IsNullOrEmpty(nextQuestMessage))
        {
            CatMiniHUDController.instance.SetQuestMessage(nextQuestMessage);
        }
    }

    public void RestoreTriggeredState()
    {
        hasTriggered = true;
    }
}