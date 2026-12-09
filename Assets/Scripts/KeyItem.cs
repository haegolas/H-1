using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class KeyItem : MonoBehaviour
{
    public static int lastKeyPickupFrame = -1;
    public static HashSet<string> collectedKeyIDs = new HashSet<string>();

    public string keyID = "";

    public float rotateSpeed = 90f;
    public float bobHeight = 0.08f;
    public float bobSpeed = 3f;
    public float minIntensity = 1.5f;
    public float maxIntensity = 4.5f;
    public float pulseSpeed = 5f;

    public string customDialogueID = "KeyAcquired";
    public string customQuestMessage = "잠긴 문 앞에서 [E] 키를 눌러 탈출하세요!";
    public bool showDoorArrow = false;

    bool isPlayerNear = false;
    Vector3 startPos;
    Light sparkleLight;

    void Start()
    {
        if (!string.IsNullOrEmpty(keyID) && collectedKeyIDs.Contains(keyID))
        {
            Destroy(gameObject);
            return;
        }

        startPos = transform.position;
        sparkleLight = GetComponentInChildren<Light>();
    }

    void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);

        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        if (sparkleLight != null)
        {
            float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            sparkleLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
        }

        if (isPlayerNear && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            SwingDoor.hasKey = true;
            lastKeyPickupFrame = Time.frameCount;

            if (!string.IsNullOrEmpty(keyID))
            {
                collectedKeyIDs.Add(keyID);
            }

            if (CatMiniHUDController.instance != null)
            {
                CatMiniHUDController.instance.OnKeyAcquired(customDialogueID, customQuestMessage, showDoorArrow);
            }
            Destroy(gameObject);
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