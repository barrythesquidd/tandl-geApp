using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

[ExecuteAlways]
public class DarkModernRemindersUI : MonoBehaviour
{
    [Serializable]
    private class Reminder
    {
        public string title;
        public string due;
        public string category;
        public bool completed;
        public Reminder(string title, string due, string category)
        { this.title = title; this.due = due; this.category = category; }
    }

    [SerializeField] private Color panelColor = new Color(0.075f, 0.085f, 0.12f, 0.98f);
    [SerializeField] private Color accentColor = new Color(0.48f, 0.36f, 0.95f, 1f);
    private readonly List<Reminder> reminders = new List<Reminder>();
    private GameObject canvasObject;
    private Transform listRoot;
    private Text countText;
    private Font font;
    private InputAction pointAction, clickAction, submitAction, cancelAction;

    private void Awake()
    {
        if (canvasObject != null) return;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        SeedReminders();
        BuildUI();
        RefreshList();
    }

    private void Start()
    {
        if (Application.isPlaying) EnsureEventSystem();
    }

    private void OnDestroy()
    {
        pointAction?.Dispose(); clickAction?.Dispose(); submitAction?.Dispose(); cancelAction?.Dispose();
    }

    private void SeedReminders()
    {
        if (reminders.Count > 0) return;
        reminders.Add(new Reminder("Finish science portfolio", "Today  ·  16:00", "SCHOOL"));
        reminders.Add(new Reminder("Gym session", "Today  ·  18:30", "PERSONAL"));
        reminders.Add(new Reminder("Work on Unity project", "Tomorrow  ·  15:00", "PROJECT"));
    }

    private void EnsureEventSystem()
    {
        var eventSystem = FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
            eventSystem = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();
        var legacyModule = eventSystem.GetComponent<StandaloneInputModule>();
        if (legacyModule != null) Destroy(legacyModule);
        var module = eventSystem.GetComponent<InputSystemUIInputModule>();
        if (module == null) module = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();

        // Reuse an already-configured module when the calendar prefab is also present.
        if (module.point == null || module.leftClick == null)
        {
            pointAction = new InputAction("UI Point", InputActionType.PassThrough);
            pointAction.AddBinding("<Mouse>/position");
            pointAction.AddBinding("<Touchscreen>/primaryTouch/position");
            clickAction = new InputAction("UI Click", InputActionType.Button);
            clickAction.AddBinding("<Mouse>/leftButton");
            clickAction.AddBinding("<Touchscreen>/primaryTouch/press");
            submitAction = new InputAction("UI Submit", InputActionType.Button);
            submitAction.AddBinding("<Keyboard>/enter");
            cancelAction = new InputAction("UI Cancel", InputActionType.Button);
            cancelAction.AddBinding("<Keyboard>/escape");
            pointAction.Enable(); clickAction.Enable(); submitAction.Enable(); cancelAction.Enable();
            module.point = InputActionReference.Create(pointAction);
            module.leftClick = InputActionReference.Create(clickAction);
            module.submit = InputActionReference.Create(submitAction);
            module.cancel = InputActionReference.Create(cancelAction);
        }
        module.enabled = false;
        module.enabled = true;
        eventSystem.enabled = true;
    }

    private void BuildUI()
    {
        canvasObject = new GameObject("Reminders Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 110;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var panel = NewObject("Reminders Panel", canvasObject.transform, typeof(Image));
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = new Vector2(1f, 0.5f);
        rect.anchoredPosition = new Vector2(-72f, 0f);
        rect.sizeDelta = new Vector2(440f, 560f);
        panel.GetComponent<Image>().color = panelColor;

        var layout = panel.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(26, 26, 24, 24);
        layout.spacing = 15;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        var top = NewObject("Header", panel.transform, typeof(RectTransform));
        Height(top, 42);
        var topLayout = top.AddComponent<HorizontalLayoutGroup>();
        topLayout.childControlWidth = true; topLayout.childControlHeight = true;
        topLayout.childForceExpandWidth = true;
        var heading = MakeText("Reminders", top.transform, 27, Color.white, TextAnchor.MiddleLeft);
        heading.fontStyle = FontStyle.Bold;
        heading.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
        var plus = MakeButton("+", top.transform, 44, 40, accentColor, 25);
        plus.onClick.AddListener(AddReminder);

        var subtitle = MakeText("Keep track of what’s coming up.", panel.transform, 14, new Color(0.62f, 0.65f, 0.73f), TextAnchor.MiddleLeft);
        Height(subtitle.gameObject, 24);

        var summary = NewObject("Summary", panel.transform, typeof(Image));
        summary.GetComponent<Image>().color = new Color(0.14f, 0.13f, 0.22f, 1f);
        Height(summary, 70);
        var summaryLayout = summary.AddComponent<VerticalLayoutGroup>();
        summaryLayout.padding = new RectOffset(16, 16, 9, 8);
        summaryLayout.spacing = 2;
        summaryLayout.childControlWidth = true;
        summaryLayout.childControlHeight = false;
        summaryLayout.childForceExpandWidth = true;
        countText = MakeText("3 reminders left", summary.transform, 18, Color.white, TextAnchor.MiddleLeft);
        countText.fontStyle = FontStyle.Bold;
        Height(countText.gameObject, 25);
        var summaryHint = MakeText("A little progress adds up.", summary.transform, 12, new Color(0.68f, 0.67f, 0.78f), TextAnchor.MiddleLeft);
        Height(summaryHint.gameObject, 18);

        var section = MakeText("UPCOMING", panel.transform, 11, new Color(0.57f, 0.59f, 0.68f), TextAnchor.MiddleLeft);
        section.fontStyle = FontStyle.Bold;
        Height(section.gameObject, 18);

        var scroll = NewObject("Reminder List", panel.transform, typeof(RectTransform), typeof(ScrollRect), typeof(Image));
        Height(scroll, 270);
        scroll.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
        var viewport = NewObject("Viewport", scroll.transform, typeof(RectTransform), typeof(RectMask2D), typeof(Image));
        Stretch(viewport.GetComponent<RectTransform>());
        viewport.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
        var content = NewObject("Content", viewport.transform, typeof(RectTransform));
        var contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0, 1);
        contentRect.anchorMax = new Vector2(1, 1);
        contentRect.pivot = new Vector2(0.5f, 1);
        contentRect.sizeDelta = new Vector2(0, 0);
        var contentLayout = content.AddComponent<VerticalLayoutGroup>();
        contentLayout.spacing = 10;
        contentLayout.childControlWidth = true;
        contentLayout.childControlHeight = false;
        contentLayout.childForceExpandWidth = true;
        contentLayout.childForceExpandHeight = false;
        var fitter = content.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var scrollRect = scroll.GetComponent<ScrollRect>();
        scrollRect.viewport = viewport.GetComponent<RectTransform>();
        scrollRect.content = contentRect;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        listRoot = content.transform;

        var footer = MakeText("Tap a reminder to mark it complete.", panel.transform, 12, new Color(0.55f, 0.58f, 0.66f), TextAnchor.MiddleCenter);
        Height(footer.gameObject, 24);
    }

    private void RefreshList()
    {
        if (listRoot == null) return;
        for (int i = listRoot.childCount - 1; i >= 0; i--)
        {
            var child = listRoot.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child); else DestroyImmediate(child);
        }

        int remaining = 0;
        foreach (var reminder in reminders) if (!reminder.completed) remaining++;
        countText.text = remaining + (remaining == 1 ? " reminder left" : " reminders left");

        for (int i = 0; i < reminders.Count; i++)
        {
            int index = i;
            var reminder = reminders[i];
            var row = NewObject("Reminder - " + reminder.title, listRoot, typeof(Image));
            row.GetComponent<Image>().color = new Color(0.12f, 0.13f, 0.18f, 1f);
            Height(row, 72);
            var rowLayout = row.AddComponent<HorizontalLayoutGroup>();
            rowLayout.padding = new RectOffset(12, 12, 9, 9);
            rowLayout.spacing = 11;
            rowLayout.childAlignment = TextAnchor.MiddleCenter;
            rowLayout.childControlWidth = true;
            rowLayout.childControlHeight = true;
            rowLayout.childForceExpandWidth = false;

            var check = MakeButton(reminder.completed ? "✓" : "", row.transform, 34, 34,
                reminder.completed ? accentColor : new Color(0.20f, 0.21f, 0.28f, 1f), 16);
            check.onClick.AddListener(() => ToggleReminder(index));
            var details = NewObject("Details", row.transform, typeof(RectTransform));
            details.AddComponent<LayoutElement>().flexibleWidth = 1;
            var detailsLayout = details.AddComponent<VerticalLayoutGroup>();
            detailsLayout.spacing = 3;
            detailsLayout.childControlWidth = true;
            detailsLayout.childControlHeight = false;
            detailsLayout.childForceExpandWidth = true;
            var title = MakeText(reminder.title, details.transform, 15,
                reminder.completed ? new Color(0.55f, 0.57f, 0.64f) : Color.white, TextAnchor.MiddleLeft);
            title.fontStyle = FontStyle.Bold;
            if (reminder.completed) title.fontStyle |= FontStyle.Italic;
            Height(title.gameObject, 22);
            var meta = MakeText(reminder.due + "   ·   " + reminder.category, details.transform, 10,
                new Color(0.59f, 0.61f, 0.70f), TextAnchor.MiddleLeft);
            Height(meta.gameObject, 17);
        }
    }

    private void ToggleReminder(int index)
    {
        if (index < 0 || index >= reminders.Count) return;
        reminders[index].completed = !reminders[index].completed;
        RefreshList();
    }

    private void AddReminder()
    {
        reminders.Add(new Reminder("New reminder", "No time set", "PERSONAL"));
        RefreshList();
    }

    public void Open() { if (canvasObject != null) canvasObject.SetActive(true); }
    public void Close() { if (canvasObject != null) canvasObject.SetActive(false); }

    private GameObject NewObject(string name, Transform parent, params Type[] components)
    {
        var go = new GameObject(name, components);
        go.transform.SetParent(parent, false);
        return go;
    }

    private Text MakeText(string value, Transform parent, int size, Color color, TextAnchor alignment)
    {
        var go = NewObject(value, parent, typeof(RectTransform), typeof(Text));
        var text = go.GetComponent<Text>();
        text.text = value;
        text.font = font;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        text.raycastTarget = false;
        return text;
    }

    private Button MakeButton(string label, Transform parent, float width, float height, Color color, int fontSize)
    {
        var go = NewObject("Button " + label, parent, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        var image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        var button = go.GetComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = new Color(Mathf.Min(color.r + 0.13f, 1f), Mathf.Min(color.g + 0.13f, 1f), Mathf.Min(color.b + 0.13f, 1f), 1f);
        colors.pressedColor = new Color(color.r * 0.8f, color.g * 0.8f, color.b * 0.8f, 1f);
        button.colors = colors;
        var le = go.GetComponent<LayoutElement>();
        le.minWidth = width; le.minHeight = height; le.preferredWidth = width; le.preferredHeight = height;
        var text = MakeText(label, go.transform, fontSize, Color.white, TextAnchor.MiddleCenter);
        Stretch(text.rectTransform);
        text.fontStyle = FontStyle.Bold;
        return button;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
    }

    private static void Height(GameObject go, float value)
    {
        var element = go.AddComponent<LayoutElement>();
        element.minHeight = value; element.preferredHeight = value;
    }
}