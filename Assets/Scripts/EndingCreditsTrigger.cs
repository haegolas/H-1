using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class EndingCreditsTrigger : MonoBehaviour
{
    public GameObject creditsCanvas;
    public RectTransform creditsTextTransform;
    public GameObject catInventoryUI;
    public MonoBehaviour cameraControlScript;
    public float scrollSpeed = 60f;
    public float endPauseDelay = 0.8f;
    public float fallbackDuration = 10f;

    bool hasTriggered = false;
    bool isReturning = false;
    float finishY = 1000f;

    void Update()
    {
        if (!hasTriggered || isReturning) return;

        if (creditsTextTransform != null)
        {
            creditsTextTransform.anchoredPosition += Vector2.up * (scrollSpeed * Time.unscaledDeltaTime);

            if (creditsTextTransform.anchoredPosition.y >= finishY)
            {
                isReturning = true;
                StartCoroutine(ReturnAfterEndPause());
                return;
            }
        }
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ReturnToTitle();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true;
            StartCredits();
        }
    }

    void StartCredits()
    {
        if (CatMiniHUDController.instance != null)
        {
            CatMiniHUDController.instance.SetQuestVisible(false);
        }
        if (catInventoryUI != null)
        {
            catInventoryUI.SetActive(false);
        }

        if (cameraControlScript != null)
        {
            cameraControlScript.enabled = false;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (creditsCanvas != null)
        {
            creditsCanvas.SetActive(true);
        }

        if (creditsTextTransform != null)
        {
            CalculateFinishY();
        }
        else
        {
            StartCoroutine(FallbackReturnRoutine());
        }
    }

    void CalculateFinishY()
    {
        Canvas.ForceUpdateCanvases();

        RectTransform parentRect = creditsTextTransform.parent as RectTransform;
        float screenHalfHeight = (parentRect != null && parentRect.rect.height > 0f)
            ? parentRect.rect.height * 0.5f
            : 540f;

        TMP_Text tmpText = creditsTextTransform.GetComponent<TMP_Text>();
        float contentHeight = (tmpText != null)
            ? Mathf.Max(creditsTextTransform.rect.height, tmpText.preferredHeight)
            : creditsTextTransform.rect.height;

        float bottomOffsetFromPivot = contentHeight * creditsTextTransform.pivot.y;
        finishY = screenHalfHeight + bottomOffsetFromPivot + 40f;
    }

    IEnumerator ReturnAfterEndPause()
    {
        yield return new WaitForSecondsRealtime(endPauseDelay);
        ReturnToTitle();
    }

    IEnumerator FallbackReturnRoutine()
    {
        yield return new WaitForSecondsRealtime(fallbackDuration);
        ReturnToTitle();
    }

    public void ReturnToTitle()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}