using UnityEngine;

public class BlockedPathTrigger : MonoBehaviour
{
    public string dialogueID = "BlockedPath";
    public float cooldown = 3.0f;

    float lastTriggerTime = -999f;
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            TryPlayBlockedDialogue();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TryPlayBlockedDialogue();
        }
    }

    void TryPlayBlockedDialogue()
    {
        if (SubtitleManager.isSubtitleActive) return;
        if (Time.time - lastTriggerTime < cooldown) return;

        lastTriggerTime = Time.time;

        if (SubtitleManager.instance != null && !string.IsNullOrEmpty(dialogueID))
        {
            SubtitleManager.instance.PlayDialogueByID(dialogueID);
        }
    }
}