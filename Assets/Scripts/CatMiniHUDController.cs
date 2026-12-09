using UnityEngine;
using UnityEngine.UIElements;
using System;

public class CatMiniHUDController : MonoBehaviour
{
    public static CatMiniHUDController instance;

    PanelRenderer renderer;
    VisualElement root;

    VisualElement[] slotElements = new VisualElement[2];
    VisualElement questContainer;
    Label questLabel;
    bool isQuestVisible = false;

    public Sprite keyIconSprite;

    MiniEquipItem[] slots = new MiniEquipItem[2];
    bool isInit = false;

    VisualElement dragGhostIcon;
    bool isDragging = false;
    int dragStartIndex = -1;
    int dragEndIndex = -1;

    string currentQuestMessage = "쥐를 사냥해 열쇠를 얻으세요!";

    void Awake()
    {
        instance = this;
        InitSlotData();
    }

    void InitSlotData()
    {
        if (isInit) return;
        for (int i = 0; i < 2; i++)
        {
            slots[i] = new MiniEquipItem();
        }
        isInit = true;
    }

    void Start()
    {
        renderer = GetComponent<PanelRenderer>();
        if (renderer != null)
        {
            renderer.RegisterUIReloadCallback(OnUIReload);
        }
    }

    void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        this.root = root;

        slotElements[0] = root.Q<VisualElement>("Inventory");
        slotElements[1] = root.Q<VisualElement>("Inventory2");
        questLabel = root.Q<Label>("QuestLabel");

        if (questLabel != null)
        {
            questLabel.text = currentQuestMessage;

            questContainer = (questLabel.parent != null && questLabel.parent != root)
                ? questLabel.parent
                : questLabel;

            questContainer.style.display = isQuestVisible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        for (int i = 0; i < 2; i++)
        {
            if (slotElements[i] != null)
            {
                slotElements[i].userData = i;
                slotElements[i].RegisterCallback<PointerDownEvent>(OnSlotPointerDown);
                slotElements[i].RegisterCallback<PointerEnterEvent>(OnSlotPointerEnter);
                slotElements[i].RegisterCallback<PointerLeaveEvent>(OnSlotPointerLeave);
            }
        }

        CreateDragGhostIcon();

        root.RegisterCallback<PointerMoveEvent>(OnRootPointerMove);
        root.RegisterCallback<PointerUpEvent>(OnSlotPointerUp);

        RefreshSlots();
    }

    public void SetQuestVisible(bool visible)
    {
        isQuestVisible = visible;
        if (questContainer != null)
        {
            questContainer.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    public void SetQuestMessage(string newMessage)
    {
        currentQuestMessage = newMessage;
        if (questLabel != null) questLabel.text = currentQuestMessage;
        TitleCanvasManager.currentQuestMessage = newMessage;
    }

    void CreateDragGhostIcon()
    {
        dragGhostIcon = new VisualElement();
        dragGhostIcon.name = "Ghost";
        dragGhostIcon.style.position = Position.Absolute;
        dragGhostIcon.style.width = 48;
        dragGhostIcon.style.height = 48;
        dragGhostIcon.style.opacity = 0.65f;
        dragGhostIcon.pickingMode = PickingMode.Ignore;
        dragGhostIcon.style.display = DisplayStyle.None;
        root.Add(dragGhostIcon);
    }

    void RefreshSlots()
    {
        for (int i = 0; i < 2; i++)
        {
            if (slotElements[i] == null) continue;
            slotElements[i].Clear();

            slotElements[i].style.alignItems = Align.Center;
            slotElements[i].style.justifyContent = Justify.Center;

            if (!slots[i].IsEmpty())
            {
                VisualElement icon = new VisualElement();
                icon.style.width = Length.Percent(80);
                icon.style.height = Length.Percent(80);
                icon.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
                icon.pickingMode = PickingMode.Ignore;

                if (slots[i].icon != null)
                {
                    icon.style.backgroundImage = new StyleBackground(slots[i].icon);
                }
                slotElements[i].Add(icon);
            }
        }
    }

    void OnSlotPointerEnter(PointerEnterEvent e)
    {
        VisualElement slot = (VisualElement)e.currentTarget;
        if (slot != null && slot.userData != null)
        {
            dragEndIndex = (int)slot.userData;
        }
    }

    void OnSlotPointerLeave(PointerLeaveEvent e)
    {
        VisualElement slot = (VisualElement)e.currentTarget;
        if (slot != null && slot.userData != null)
        {
            int idx = (int)slot.userData;
            if (dragEndIndex == idx) dragEndIndex = -1;
        }
    }

    void OnSlotPointerDown(PointerDownEvent e)
    {
        VisualElement clickedSlot = (VisualElement)e.currentTarget;
        if (clickedSlot == null || clickedSlot.userData == null) return;

        int idx = (int)clickedSlot.userData;
        if (e.button == 0 && !slots[idx].IsEmpty())
        {
            isDragging = true;
            dragStartIndex = idx;
            dragEndIndex = idx;

            root.CapturePointer(e.pointerId);

            if (slots[idx].icon != null)
            {
                dragGhostIcon.style.backgroundImage = new StyleBackground(slots[idx].icon);
            }
            dragGhostIcon.style.display = DisplayStyle.Flex;
            dragGhostIcon.style.left = e.position.x - 24;
            dragGhostIcon.style.top = e.position.y - 24;
        }
    }

    void OnRootPointerMove(PointerMoveEvent e)
    {
        if (!isDragging || dragGhostIcon == null) return;
        dragGhostIcon.style.left = e.position.x - 24;
        dragGhostIcon.style.top = e.position.y - 24;
    }

    void OnSlotPointerUp(PointerUpEvent e)
    {
        if (!isDragging) return;
        isDragging = false;

        if (root.HasPointerCapture(e.pointerId))
        {
            root.ReleasePointer(e.pointerId);
        }

        if (dragGhostIcon != null)
        {
            dragGhostIcon.style.display = DisplayStyle.None;
        }

        if (dragEndIndex >= 0 && dragEndIndex < 2 && dragEndIndex != dragStartIndex)
        {
            MiniEquipItem temp = slots[dragStartIndex];
            slots[dragStartIndex] = slots[dragEndIndex];
            slots[dragEndIndex] = temp;
            RefreshSlots();
        }

        dragStartIndex = -1;
        dragEndIndex = -1;
    }

    public void AddItem(string itemName, Sprite icon)
    {
        InitSlotData();
        for (int i = 0; i < 2; i++)
        {
            if (slots[i].IsEmpty())
            {
                slots[i] = new MiniEquipItem(itemName, icon);
                RefreshSlots();
                return;
            }
        }
    }

    public void RemoveItem(string itemName)
    {
        InitSlotData();
        for (int i = 0; i < 2; i++)
        {
            if (slots[i].itemName == itemName)
            {
                slots[i] = new MiniEquipItem();
                RefreshSlots();
                return;
            }
        }
    }

    public void OnRatCaught(string dialogueID = "RatCaught", bool showDoorArrow = true)
    {
        SetQuestMessage("떨어진 열쇠 앞에서 [E] 키를 눌러 주우세요!");
        SubtitleManager.nextArrowStage = showDoorArrow
            ? TargetArrowIndicator.ArrowStage.Door
            : TargetArrowIndicator.ArrowStage.None;

        if (SubtitleManager.instance != null && !string.IsNullOrEmpty(dialogueID))
        {
            SubtitleManager.instance.PlayDialogueByID(dialogueID);
        }
    }

    public void OnKeyAcquired(string dialogueID = "KeyAcquired", string customQuest = "잠긴 문 앞에서 [E] 키를 눌러 탈출하세요!", bool showDoorArrow = true)
    {
        SetQuestMessage(customQuest);
        AddItem("공장 열쇠", keyIconSprite);
        SubtitleManager.nextArrowStage = showDoorArrow
            ? TargetArrowIndicator.ArrowStage.Door
            : TargetArrowIndicator.ArrowStage.None;

        if (SubtitleManager.instance != null && !string.IsNullOrEmpty(dialogueID))
        {
            SubtitleManager.instance.PlayDialogueByID(dialogueID);
        }
    }

    public void OnKeyUsed()
    {
        RemoveItem("공장 열쇠");
    }

    public void OnDoorOpened(string nextQuest = "문밖으로 나가 다음 열쇠와 탈출구를 찾으세요!")
    {
        SetQuestMessage(nextQuest);
        SubtitleManager.nextArrowStage = TargetArrowIndicator.ArrowStage.None;
        TargetArrowIndicator.currentStage = TargetArrowIndicator.ArrowStage.None;
    }
}

[Serializable]
public class MiniEquipItem
{
    public string itemName;
    public Sprite icon;

    public MiniEquipItem()
    {
        itemName = "";
        icon = null;
    }

    public MiniEquipItem(string name, Sprite sprite)
    {
        itemName = name;
        icon = sprite;
    }

    public bool IsEmpty()
    {
        return string.IsNullOrEmpty(itemName);
    }
}