using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

public class TitleCanvasManager : MonoBehaviour
{
    public static string currentQuestMessage = "";

    public GameObject titleCamera;
    public GameObject mainCamera;

    public GameObject titleCanvas;
    public GameObject pauseCanvas;
    public GameObject catInventoryUI;

    public Transform playerTransform;
    public MonoBehaviour cameraControlScript;
    public RatNPC ratNPC;
    public SwingDoor[] swingDoors;

    bool isGameStarted = false;
    bool isPaused = false;

    string SaveFilePath => Path.Combine(Application.persistentDataPath, "saveData.json");

    [Serializable]
    public class GameSaveData
    {
        public float catPosX;
        public float catPosY;
        public float catPosZ;
        public float catRotY;
        public bool hasKey;
        public bool isRatDead;
        public string questMessage = "";
        public List<string> openDoorIDs = new List<string>();
        public List<string> collectedKeyIDs = new List<string>();
        public List<string> triggeredFakeDoorIDs = new List<string>();
        public List<string> triggeredOneTimeIDs = new List<string>();
        public List<string> activatedPowerBoxIDs = new List<string>();
        public List<string> caughtSwarmRatIDs = new List<string>();
        public string swarmKeyHolderID = "";
    }

    void Awake()
    {
        isGameStarted = false;
        isPaused = false;
        Time.timeScale = 1f;
        SwingDoor.hasKey = false;
        RatNPC.isRatCaughtInSession = false;
        RatNPC.ResetSwarmState();
        KeyItem.collectedKeyIDs.Clear();
        OneTimeDialogueTrigger.triggeredIDs.Clear();
        PowerBoxInteract.activatedIDs.Clear();
        currentQuestMessage = "";

        if (titleCamera != null) titleCamera.SetActive(true);
        if (mainCamera != null) mainCamera.SetActive(false);

        if (titleCanvas != null) titleCanvas.SetActive(true);
        if (pauseCanvas != null) pauseCanvas.SetActive(false);
        if (catInventoryUI != null) catInventoryUI.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    void Update()
    {
        if (isGameStarted && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }
    void EnterGameplayView(string dialogueID)
    {
        CatAttack.attackBlockTimer = 0.2f;
        isGameStarted = true;
        isPaused = false;
        Time.timeScale = 1f;

        if (titleCamera != null) titleCamera.SetActive(false);
        if (mainCamera != null) mainCamera.SetActive(true);
        if (cameraControlScript != null) cameraControlScript.enabled = true;

        if (titleCanvas != null) titleCanvas.SetActive(false);
        if (pauseCanvas != null) pauseCanvas.SetActive(false);
        if (catInventoryUI != null) catInventoryUI.SetActive(true);

        if (SubtitleManager.instance != null && !string.IsNullOrEmpty(dialogueID))
        {
            SubtitleManager.instance.PlayDialogueByID(dialogueID);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void StartGame()
    {
        EnterGameplayView("Intro");
    }
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        if (cameraControlScript != null) cameraControlScript.enabled = false;

        if (pauseCanvas != null) pauseCanvas.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        CatAttack.attackBlockTimer = 0.2f;
        isPaused = false;
        Time.timeScale = 1f;

        if (cameraControlScript != null) cameraControlScript.enabled = true;

        if (pauseCanvas != null) pauseCanvas.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SaveGame()
    {
        GameSaveData data = new GameSaveData();

        if (playerTransform != null)
        {
            data.catPosX = playerTransform.position.x;
            data.catPosY = playerTransform.position.y;
            data.catPosZ = playerTransform.position.z;
            data.catRotY = playerTransform.eulerAngles.y;
        }

        data.hasKey = SwingDoor.hasKey;
        data.isRatDead = RatNPC.isRatCaughtInSession;
        data.questMessage = currentQuestMessage;
        data.collectedKeyIDs = new List<string>(KeyItem.collectedKeyIDs);
        data.triggeredOneTimeIDs = new List<string>(OneTimeDialogueTrigger.triggeredIDs);
        data.activatedPowerBoxIDs = new List<string>(PowerBoxInteract.activatedIDs);
        data.caughtSwarmRatIDs = new List<string>(RatNPC.caughtSwarmRatIDs);
        data.swarmKeyHolderID = RatNPC.assignedSwarmKeyHolderID;

        SwingDoor[] allDoors = FindObjectsByType<SwingDoor>();
        foreach (SwingDoor door in allDoors)
        {
            if (door == null) continue;

            if (door.isOpen)
            {
                data.openDoorIDs.Add(door.doorID);
            }

            if (door.isFakeDoor && door.isTrapTriggered && !string.IsNullOrEmpty(door.doorID))
            {
                data.triggeredFakeDoorIDs.Add(door.doorID);
            }
        }

        string directory = Path.GetDirectoryName(SaveFilePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SaveFilePath, json);

        Debug.Log($"외부 파일로 저장 완료: {SaveFilePath}");
    }

    public void LoadGame()
    {
        if (!File.Exists(SaveFilePath))
        {
            Debug.Log("저장된 세이브 파일이 없습니다. 새 게임을 시작합니다.");
            StartGame();
            return;
        }

        string json = File.ReadAllText(SaveFilePath);
        GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

        if (data == null)
        {
            StartGame();
            return;
        }

        EnterGameplayView("LoadGame");
        StartCoroutine(ApplyLoadedDataRoutine(data));
    }

    System.Collections.IEnumerator ApplyLoadedDataRoutine(GameSaveData data)
    {
        yield return null;

        if (playerTransform != null)
        {
            Vector3 savedPos = new Vector3(data.catPosX, data.catPosY, data.catPosZ);

            CharacterController cc = playerTransform.GetComponent<CharacterController>();
            Rigidbody rb = playerTransform.GetComponent<Rigidbody>();

            if (cc != null) cc.enabled = false;
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.position = savedPos;
            }

            playerTransform.position = savedPos;
            playerTransform.rotation = Quaternion.Euler(0f, data.catRotY, 0f);

            Physics.SyncTransforms();

            if (cc != null) cc.enabled = true;
        }

        SwingDoor.hasKey = data.hasKey;
        RatNPC.isRatCaughtInSession = data.isRatDead;

        if (data.isRatDead && ratNPC != null)
        {
            ratNPC.gameObject.SetActive(false);
        }
        RatNPC.caughtSwarmRatIDs = new HashSet<string>(data.caughtSwarmRatIDs ?? new List<string>());
        if (!string.IsNullOrEmpty(data.swarmKeyHolderID))
        {
            RatNPC.assignedSwarmKeyHolderID = data.swarmKeyHolderID;
        }

        RatNPC[] allRats = FindObjectsByType<RatNPC>();
        foreach (RatNPC rat in allRats)
        {
            if (rat == null || !rat.isSwarmRat) continue;

            if (RatNPC.caughtSwarmRatIDs.Contains(rat.ratID))
            {
                Destroy(rat.gameObject);
            }
            else
            {
                rat.ApplySwarmKeyHolderRole();
            }
        }
        KeyItem.collectedKeyIDs = new HashSet<string>(data.collectedKeyIDs ?? new List<string>());
        KeyItem[] sceneKeys = FindObjectsByType<KeyItem>();
        foreach (KeyItem key in sceneKeys)
        {
            if (key != null && !string.IsNullOrEmpty(key.keyID) && KeyItem.collectedKeyIDs.Contains(key.keyID))
            {
                Destroy(key.gameObject);
            }
        }
        OneTimeDialogueTrigger.triggeredIDs = new HashSet<string>(data.triggeredOneTimeIDs ?? new List<string>());
        OneTimeDialogueTrigger[] triggers = FindObjectsByType<OneTimeDialogueTrigger>();
        foreach (OneTimeDialogueTrigger trigger in triggers)
        {
            if (trigger != null && !string.IsNullOrEmpty(trigger.triggerID) && OneTimeDialogueTrigger.triggeredIDs.Contains(trigger.triggerID))
            {
                trigger.RestoreTriggeredState();
            }
        }

        // 배전함 작동 상태 복원
        PowerBoxInteract.activatedIDs = new HashSet<string>(data.activatedPowerBoxIDs ?? new List<string>());
        PowerBoxInteract[] powerBoxes = FindObjectsByType<PowerBoxInteract>();
        foreach (PowerBoxInteract box in powerBoxes)
        {
            if (box != null && !string.IsNullOrEmpty(box.powerBoxID) && PowerBoxInteract.activatedIDs.Contains(box.powerBoxID))
            {
                box.RestoreActivatedState();
            }
        }

        bool isDoor1Open = false;
        bool isFakeDoorTriggered = false;
        SwingDoor[] allDoors = FindObjectsByType<SwingDoor>();
        foreach (SwingDoor door in allDoors)
        {
            if (door == null) continue;

            if (data.openDoorIDs != null && data.openDoorIDs.Contains(door.doorID))
            {
                door.ForceOpenImmediately();
                if (door.doorID == "Door_1") isDoor1Open = true;
            }

            if (door.isFakeDoor && data.triggeredFakeDoorIDs != null && data.triggeredFakeDoorIDs.Contains(door.doorID))
            {
                door.RestoreFakeDoorTrapState();
                isFakeDoorTriggered = true;
            }
        }

        if (CatMiniHUDController.instance != null)
        {
            if (data.hasKey)
            {
                CatMiniHUDController.instance.AddItem("공장 열쇠", CatMiniHUDController.instance.keyIconSprite);
            }

            // 저장된 최신 퀘스트 문구가 있으면 그대로 복원
            if (!string.IsNullOrEmpty(data.questMessage))
            {
                CatMiniHUDController.instance.SetQuestMessage(data.questMessage);
                SubtitleManager.nextArrowStage = data.hasKey ? TargetArrowIndicator.ArrowStage.Door : TargetArrowIndicator.ArrowStage.None;
            }
            else if (data.hasKey)
            {
                CatMiniHUDController.instance.SetQuestMessage("잠긴 문 앞에서 [E] 키를 눌러 탈출하세요!");
                SubtitleManager.nextArrowStage = TargetArrowIndicator.ArrowStage.Door;
            }
            else if (isFakeDoorTriggered)
            {
                CatMiniHUDController.instance.SetQuestMessage("함정이었다! 뒤쪽에 나타난 부유 발판을 타고 건너가세요!");
                SubtitleManager.nextArrowStage = TargetArrowIndicator.ArrowStage.None;
            }
            else if (isDoor1Open)
            {
                CatMiniHUDController.instance.SetQuestMessage("문밖으로 나가 다음 열쇠와 탈출구를 찾으세요!");
                SubtitleManager.nextArrowStage = TargetArrowIndicator.ArrowStage.None;
            }
            else if (data.isRatDead)
            {
                CatMiniHUDController.instance.SetQuestMessage("떨어진 열쇠 앞에서 [E] 키를 눌러 주우세요!");
                SubtitleManager.nextArrowStage = TargetArrowIndicator.ArrowStage.Door;
            }
        }
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}