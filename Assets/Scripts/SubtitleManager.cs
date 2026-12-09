using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

public class SubtitleManager : MonoBehaviour
{
    public static SubtitleManager instance;
    public static bool isSubtitleActive = false;
    public static TargetArrowIndicator.ArrowStage nextArrowStage = TargetArrowIndicator.ArrowStage.Rat;

    PanelRenderer renderer;
    VisualElement root;
    VisualElement subtitleBox;
    Label subtitleLabel;

    public string xmlFileName = "Dialogues";

    Dictionary<string, string[]> dialogueDict = new Dictionary<string, string[]>();

    public float typingSpeed = 0.04f;
    public float displayDuration = 2.5f;

    Coroutine currentRoutine;
    bool skipRequested = false;
    Action onDialogueCompleteCallback;

    void Awake()
    {
        instance = this;
        isSubtitleActive = false;
        nextArrowStage = TargetArrowIndicator.ArrowStage.Rat;
        TargetArrowIndicator.currentStage = TargetArrowIndicator.ArrowStage.None;
        LoadDialoguesFromXML();
    }

    void LoadDialoguesFromXML()
    {
        dialogueDict.Clear();

        TextAsset xmlAsset = Resources.Load<TextAsset>(xmlFileName);
        if (xmlAsset == null)
        {
            return;
        }

        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.LoadXml(xmlAsset.text);

        XmlNodeList dialogueNodes = xmlDoc.SelectNodes("/Dialogues/Dialogue");
        if (dialogueNodes == null) return;

        foreach (XmlNode node in dialogueNodes)
        {
            string id = node.Attributes?["id"]?.Value;
            if (string.IsNullOrEmpty(id)) continue;

            XmlNodeList lineNodes = node.SelectNodes("Line");
            List<string> lines = new List<string>();
            if (lineNodes != null)
            {
                foreach (XmlNode lineNode in lineNodes)
                {
                    lines.Add(lineNode.InnerText.Trim());
                }
            }

            dialogueDict[id] = lines.ToArray();
        }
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

    public void PlayDialogueByID(string dialogueID, Action onComplete = null)
    {
        if (!dialogueDict.TryGetValue(dialogueID, out string[] lines))
        {
            onComplete?.Invoke();
            return;
        }

        PlaySubtitles(lines, onComplete);
    }

    public void PlayIntroSubtitles()
    {
        nextArrowStage = TargetArrowIndicator.ArrowStage.Rat;
        PlayDialogueByID("Intro");
    }

    public void PlaySubtitles(string[] messages, Action onComplete = null)
    {
        TargetArrowIndicator.currentStage = TargetArrowIndicator.ArrowStage.None;

        if (CatMiniHUDController.instance != null)
        {
            CatMiniHUDController.instance.SetQuestVisible(false);
        }

        StopAllCoroutines();
        onDialogueCompleteCallback = onComplete;
        currentRoutine = StartCoroutine(PlaySequenceRoutine(messages));
    }

    public void ShowSingleSubtitle(string message, float duration = 2.5f)
    {
        TargetArrowIndicator.currentStage = TargetArrowIndicator.ArrowStage.None;

        if (CatMiniHUDController.instance != null)
        {
            CatMiniHUDController.instance.SetQuestVisible(false);
        }

        StopAllCoroutines();
        onDialogueCompleteCallback = null;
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

        TargetArrowIndicator.currentStage = nextArrowStage;

        if (CatMiniHUDController.instance != null)
        {
            CatMiniHUDController.instance.SetQuestVisible(true);
        }

        if (onDialogueCompleteCallback != null)
        {
            Action callback = onDialogueCompleteCallback;
            onDialogueCompleteCallback = null;
            callback.Invoke();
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