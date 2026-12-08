using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

public class SubtitleManager : MonoBehaviour
{
    public static SubtitleManager instance;
    public static bool isSubtitleActive = false;

    PanelRenderer renderer;
    VisualElement root;
    VisualElement subtitleBox;
    Label subtitleLabel;

    [TextArea(2, 4)]
    public string[] introMessages = new string[]
    {
        "어두운 폐공장에 갇혀버렸다...",
        "[WASD]로 이동하고 [Space]로 점프할 수 있다.",
        "주변을 돌아다니는 쥐를 [좌클릭]으로 잡아 열쇠를 찾아보자!"
    };

    public float typingSpeed = 0.04f;
    public float displayDuration = 2.5f;

    Coroutine currentRoutine;
    bool skipRequested = false;

    void Awake()
    {
        instance = this;
        isSubtitleActive = false;
        TargetArrowIndicator.currentStage = TargetArrowIndicator.ArrowStage.None;
    }

    void OnEnable()
    {
        instance = this;
        if (renderer == null) renderer = GetComponent<PanelRenderer>();
        if (renderer != null)
        {
            renderer.RegisterUIReloadCallback(OnUIReload);
        }
    }

    void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        this.root = root;

        this.root.style.width = Length.Percent(100);
        this.root.style.height = Length.Percent(100);

        subtitleBox = root.Q<VisualElement>("SubtitleBox");
        subtitleLabel = root.Q<Label>("SubtitleLabel");

        if (subtitleBox == null)
        {
            subtitleBox = new VisualElement();
            subtitleBox.name = "SubtitleBox";
            subtitleBox.style.position = Position.Absolute;
            subtitleBox.style.bottom = 60;
            subtitleBox.style.left = Length.Percent(20);
            subtitleBox.style.right = Length.Percent(20);
            subtitleBox.style.minHeight = 80;
            subtitleBox.style.paddingLeft = 24;
            subtitleBox.style.paddingRight = 24;
            subtitleBox.style.paddingTop = 16;
            subtitleBox.style.paddingBottom = 16;
            subtitleBox.style.backgroundColor = new Color(0f, 0f, 0f, 0.78f);
            subtitleBox.style.borderTopLeftRadius = 12;
            subtitleBox.style.borderTopRightRadius = 12;
            subtitleBox.style.borderBottomLeftRadius = 12;
            subtitleBox.style.borderBottomRightRadius = 12;
            subtitleBox.style.alignItems = Align.Center;
            subtitleBox.style.justifyContent = Justify.Center;
            subtitleBox.pickingMode = PickingMode.Ignore;

            subtitleLabel = new Label();
            subtitleLabel.name = "SubtitleLabel";
            subtitleLabel.style.color = Color.white;
            subtitleLabel.style.fontSize = 24;
            subtitleLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            subtitleLabel.style.whiteSpace = WhiteSpace.Normal;
            subtitleLabel.pickingMode = PickingMode.Ignore;

            subtitleBox.Add(subtitleLabel);
            root.Add(subtitleBox);
        }
        else if (subtitleLabel == null)
        {
            subtitleLabel = subtitleBox.Q<Label>();
        }

        subtitleBox.style.display = isSubtitleActive ? DisplayStyle.Flex : DisplayStyle.None;
    }

    void Update()
    {
        if (!isSubtitleActive || Time.timeScale == 0f) return;

        CatAttack.attackBlockTimer = 0.25f;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            skipRequested = true;
        }
    }

    public void PlayIntroSubtitles()
    {
        TargetArrowIndicator.currentStage = TargetArrowIndicator.ArrowStage.None;

        if (CatMiniHUDController.instance != null)
        {
            CatMiniHUDController.instance.SetQuestVisible(false);
        }

        if (currentRoutine != null) StopCoroutine(currentRoutine);
        currentRoutine = StartCoroutine(PlaySequenceRoutine(introMessages));
    }

    public void ShowSingleSubtitle(string message, float duration = 2.5f)
    {
        TargetArrowIndicator.currentStage = TargetArrowIndicator.ArrowStage.None;

        if (CatMiniHUDController.instance != null)
        {
            CatMiniHUDController.instance.SetQuestVisible(false);
        }

        if (currentRoutine != null) StopCoroutine(currentRoutine);
        currentRoutine = StartCoroutine(PlaySingleRoutine(message, duration));
    }

    IEnumerator PlaySequenceRoutine(string[] messages)
    {
        isSubtitleActive = true;
        if (subtitleBox != null) subtitleBox.style.display = DisplayStyle.Flex;

        foreach (string msg in messages)
        {
            yield return StartCoroutine(TypeText(msg));
            yield return StartCoroutine(WaitWithClickSkip(displayDuration));
        }

        CloseSubtitle();
    }

    IEnumerator PlaySingleRoutine(string message, float duration)
    {
        isSubtitleActive = true;
        if (subtitleBox != null) subtitleBox.style.display = DisplayStyle.Flex;

        yield return StartCoroutine(TypeText(message));
        yield return StartCoroutine(WaitWithClickSkip(duration));

        CloseSubtitle();
    }

    void CloseSubtitle()
    {
        if (subtitleBox != null) subtitleBox.style.display = DisplayStyle.None;
        isSubtitleActive = false;
        CatAttack.attackBlockTimer = 0.25f;
        currentRoutine = null;

        TargetArrowIndicator.currentStage = TargetArrowIndicator.ArrowStage.Rat;

        if (CatMiniHUDController.instance != null)
        {
            CatMiniHUDController.instance.SetQuestVisible(true);
        }
    }

    IEnumerator TypeText(string fullText)
    {
        if (subtitleLabel == null) yield return null;
        if (subtitleLabel == null) yield break;

        skipRequested = false;
        subtitleLabel.text = "";

        foreach (char letter in fullText)
        {
            if (skipRequested)
            {
                skipRequested = false;
                subtitleLabel.text = fullText;
                yield break;
            }

            subtitleLabel.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    IEnumerator WaitWithClickSkip(float duration)
    {
        skipRequested = false;
        float timer = 0f;

        while (timer < duration)
        {
            if (skipRequested)
            {
                skipRequested = false;
                yield break;
            }
            timer += Time.deltaTime;
            yield return null;
        }
    }
}