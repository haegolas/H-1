using UnityEngine;
using UnityEngine.InputSystem;

public class TitleCanvasManager : MonoBehaviour
{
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

    void Awake()
    {
        isGameStarted = false;
        isPaused = false;
        Time.timeScale = 1f;
        SwingDoor.hasKey = false;
        RatNPC.isRatCaughtInSession = false;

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

    public void StartGame()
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
        if (SubtitleManager.instance != null)
        {
            SubtitleManager.instance.PlayIntroSubtitles();
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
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
    }

    public void SaveGame()
    {
        if (playerTransform != null)
        {
            PlayerPrefs.SetFloat("CatPosX", playerTransform.position.x);
            PlayerPrefs.SetFloat("CatPosY", playerTransform.position.y);
            PlayerPrefs.SetFloat("CatPosZ", playerTransform.position.z);
            PlayerPrefs.SetFloat("CatRotY", playerTransform.eulerAngles.y);
        }

        PlayerPrefs.SetInt("HasKey", SwingDoor.hasKey ? 1 : 0);
        PlayerPrefs.SetInt("IsRatDead", RatNPC.isRatCaughtInSession ? 1 : 0);

        if (swingDoors != null)
        {
            foreach (SwingDoor door in swingDoors)
            {
                if (door != null)
                {
                    PlayerPrefs.SetInt("IsDoorOpen_" + door.doorID, door.isOpen ? 1 : 0);
                }
            }
        }

        PlayerPrefs.SetInt("HasSaveData", 1);
        PlayerPrefs.Save();

        Debug.Log("게임 데이터가 저장되었습니다!");
    }

    public void LoadGame()
    {
        if (PlayerPrefs.GetInt("HasSaveData", 0) == 0)
        {
            Debug.Log("저장된 데이터가 없습니다. 새 게임을 시작합니다.");
            StartGame();
            return;
        }

        StartGame();
        StartCoroutine(ApplyLoadedDataRoutine());
    }

    System.Collections.IEnumerator ApplyLoadedDataRoutine()
    {
        yield return null;

        if (playerTransform != null)
        {
            float x = PlayerPrefs.GetFloat("CatPosX", playerTransform.position.x);
            float y = PlayerPrefs.GetFloat("CatPosY", playerTransform.position.y);
            float z = PlayerPrefs.GetFloat("CatPosZ", playerTransform.position.z);
            Vector3 savedPos = new Vector3(x, y, z);

            CharacterController cc = playerTransform.GetComponent<CharacterController>();
            Rigidbody rb = playerTransform.GetComponent<Rigidbody>();

            if (cc != null) cc.enabled = false;
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.position = savedPos;
            }

            playerTransform.position = savedPos;

            float rotY = PlayerPrefs.GetFloat("CatRotY", playerTransform.eulerAngles.y);
            playerTransform.rotation = Quaternion.Euler(0f, rotY, 0f);

            Physics.SyncTransforms();

            if (cc != null) cc.enabled = true;
        }

        bool savedHasKey = PlayerPrefs.GetInt("HasKey", 0) == 1;
        SwingDoor.hasKey = savedHasKey;

        if (savedHasKey && CatMiniHUDController.instance != null)
        {
            CatMiniHUDController.instance.OnKeyAcquired();
        }

        bool savedRatDead = PlayerPrefs.GetInt("IsRatDead", 0) == 1;
        RatNPC.isRatCaughtInSession = savedRatDead;

        if (savedRatDead && ratNPC != null)
        {
            ratNPC.gameObject.SetActive(false);
        }

        if (swingDoors != null)
        {
            foreach (SwingDoor door in swingDoors)
            {
                if (door != null)
                {
                    bool savedDoorOpen = PlayerPrefs.GetInt("IsDoorOpen_" + door.doorID, 0) == 1;
                    if (savedDoorOpen)
                    {
                        door.ForceOpenImmediately();
                    }
                }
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