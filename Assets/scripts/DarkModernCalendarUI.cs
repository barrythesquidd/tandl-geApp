using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

/// <summary>
/// Self-contained dark calendar UI. Add the DarkModernCalendar prefab to a scene.
/// The visual hierarchy is generated at runtime, so no extra scene setup is required.
/// </summary>
public class DarkModernCalendarUI : MonoBehaviour
{
    [Header("Calendar")]
    [SerializeField] private bool startOpen = true;
    [SerializeField] private Color backgroundColor = new Color(0.055f, 0.063f, 0.09f, 0.98f);
    [SerializeField] private Color panelColor = new Color(0.09f, 0.10f, 0.14f, 1f);
    [SerializeField] private Color accentColor = new Color(0.48f, 0.36f, 0.95f, 1f);

    public DateTime SelectedDate { get; private set; } = DateTime.Today;
    public event Action<DateTime> DateSelected;

    private DateTime displayedMonth;
    private GameObject overlay;
    private Text monthTitle;
    private Transform daysGrid;
    private Text selectedDateLabel;
    private Font font;
<<<<<<< Updated upstream
=======
    private InputAction pointAction;
    private InputAction clickAction;
    private InputAction submitAction;
    private InputAction cancelAction;
    private InputActionAsset uiActionsAsset;
>>>>>>> Stashed changes

    private static readonly string[] Weekdays = { "MON", "TUE", "WED", "THU", "FRI", "SAT", "SUN" };

    private void Awake()
    {
        displayedMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        EnsureEventSystem();
        BuildUI();
        RefreshCalendar();
        overlay.SetActive(startOpen);
    }

    private void EnsureEventSystem()
    {
<<<<<<< Updated upstream
        if (FindObjectOfType<EventSystem>() != null) return;

        var eventObject = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        eventObject.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
=======
        var eventSystem = FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
            eventSystem = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();

        var legacyModule = eventSystem.GetComponent<StandaloneInputModule>();
        if (legacyModule != null) Destroy(legacyModule);

        var module = eventSystem.GetComponent<InputSystemUIInputModule>();
        if (module == null) module = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();

        // Explicit bindings avoid depending on the editor's optional default UI actions asset.
        if (pointAction == null)
        {
            uiActionsAsset = ScriptableObject.CreateInstance<InputActionAsset>();
            var uiActionMap = new InputActionMap("UI");
            uiActionsAsset.AddActionMap(uiActionMap);

            pointAction = uiActionMap.AddAction("Point", InputActionType.PassThrough);
            pointAction.AddBinding("<Mouse>/position");
            pointAction.AddBinding("<Touchscreen>/primaryTouch/position");

            clickAction = uiActionMap.AddAction("Click", InputActionType.PassThrough);
            clickAction.AddBinding("<Mouse>/leftButton");
            clickAction.AddBinding("<Touchscreen>/primaryTouch/press");

            submitAction = uiActionMap.AddAction("Submit", InputActionType.Button);
            submitAction.AddBinding("<Keyboard>/enter");
            submitAction.AddBinding("<Keyboard>/numpadEnter");
            submitAction.AddBinding("<Gamepad>/buttonSouth");

            cancelAction = uiActionMap.AddAction("Cancel", InputActionType.Button);
            cancelAction.AddBinding("<Keyboard>/escape");
            cancelAction.AddBinding("<Gamepad>/buttonEast");

            uiActionsAsset.Enable();
        }

        module.point = InputActionReference.Create(pointAction);
        module.leftClick = InputActionReference.Create(clickAction);
        module.submit = InputActionReference.Create(submitAction);
        module.cancel = InputActionReference.Create(cancelAction);
        module.enabled = false;
        module.enabled = true;
        eventSystem.enabled = true;
    }

    private void DisposeInputActions()
    {
        uiActionsAsset?.Disable();
        if (uiActionsAsset != null)
            Destroy(uiActionsAsset);
        uiActionsAsset = null;
        pointAction = clickAction = submitAction = cancelAction = null;
>>>>>>> Stashed changes
    }

    private void BuildUI()
    {
        overlay = new GameObject("Calendar Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        overlay.transform.SetParent(transform, false);

        var canvas = overlay.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = overlay.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var dim = CreateUIObject("Backdrop", overlay.transform, typeof(Image));
        Stretch(dim.GetComponent<RectTransform>());
        var dimImage = dim.GetComponent<Image>();
        dimImage.color = new Color(0f, 0f, 0f, 0.62f);
        var dimButton = dim.AddComponent<Button>();
        dimButton.transition = Selectable.Transition.None;
        dimButton.onClick.AddListener(Close);

        var panel = CreateUIObject("Calendar Panel", overlay.transform, typeof(Image));
        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(620, 690);
        panel.GetComponent<Image>().color = panelColor;

        var layout = panel.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(34, 34, 28, 28);
        layout.spacing = 18;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        var heading = CreateUIObject("Heading", panel.transform, typeof(RectTransform));
        SetHeight(heading, 42);
        var headingLayout = heading.AddComponent<HorizontalLayoutGroup>();
        headingLayout.spacing = 12;
        headingLayout.childAlignment = TextAnchor.MiddleCenter;
        headingLayout.childControlWidth = false;
        headingLayout.childControlHeight = true;
        headingLayout.childForceExpandWidth = true;

        var prev = MakeButton("‹", heading.transform, 46, 40, new Color(0.15f, 0.16f, 0.22f, 1f), 28);
        prev.onClick.AddListener(() => ChangeMonth(-1));
        monthTitle = MakeText("Month Title", heading.transform, 26, Color.white, TextAnchor.MiddleCenter);
        monthTitle.fontStyle = FontStyle.Bold;
        monthTitle.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
        var next = MakeButton("›", heading.transform, 46, 40, new Color(0.15f, 0.16f, 0.22f, 1f), 28);
        next.onClick.AddListener(() => ChangeMonth(1));

        var subtitle = MakeText("Choose a date", panel.transform, 14, new Color(0.64f, 0.66f, 0.74f), TextAnchor.MiddleLeft);
        SetHeight(subtitle.gameObject, 22);

        var weekdays = CreateUIObject("Weekday Labels", panel.transform, typeof(RectTransform));
        SetHeight(weekdays, 30);
        var weekdayGrid = weekdays.AddComponent<GridLayoutGroup>();
        weekdayGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        weekdayGrid.constraintCount = 7;
        weekdayGrid.cellSize = new Vector2(72, 26);
        weekdayGrid.spacing = new Vector2(8, 0);
        foreach (var day in Weekdays)
        {
            var label = MakeText(day, weekdays.transform, 12, new Color(0.55f, 0.57f, 0.66f), TextAnchor.MiddleCenter);
            label.fontStyle = FontStyle.Bold;
        }

        var gridObject = CreateUIObject("Dates Grid", panel.transform, typeof(RectTransform));
        SetHeight(gridObject, 390);
        daysGrid = gridObject.transform;
        var grid = gridObject.AddComponent<GridLayoutGroup>();
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 7;
        grid.cellSize = new Vector2(72, 52);
        grid.spacing = new Vector2(8, 8);
        grid.childAlignment = TextAnchor.UpperCenter;

        var footer = CreateUIObject("Footer", panel.transform, typeof(RectTransform));
        SetHeight(footer, 44);
        var footerLayout = footer.AddComponent<HorizontalLayoutGroup>();
        footerLayout.spacing = 12;
        footerLayout.childControlHeight = true;
        footerLayout.childControlWidth = true;
        footerLayout.childForceExpandWidth = true;

        selectedDateLabel = MakeText("Selected date", footer.transform, 14, new Color(0.76f, 0.77f, 0.84f), TextAnchor.MiddleLeft);
        selectedDateLabel.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
        var todayButton = MakeButton("Today", footer.transform, 110, 40, accentColor, 14);
        todayButton.onClick.AddListener(() => SelectDate(DateTime.Today));
        var closeButton = MakeButton("Close", footer.transform, 110, 40, new Color(0.18f, 0.19f, 0.25f, 1f), 14);
        closeButton.onClick.AddListener(Close);
    }

    private void RefreshCalendar()
    {
        monthTitle.text = displayedMonth.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
        selectedDateLabel.text = "Selected: " + SelectedDate.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);

        foreach (Transform child in daysGrid) Destroy(child.gameObject);

        int offset = ((int)displayedMonth.DayOfWeek + 6) % 7;
        int daysInMonth = DateTime.DaysInMonth(displayedMonth.Year, displayedMonth.Month);

        for (int i = 0; i < 42; i++)
        {
            int dayNumber = i - offset + 1;
            if (dayNumber < 1 || dayNumber > daysInMonth)
            {
                var empty = CreateUIObject("Empty Day", daysGrid, typeof(Image));
                empty.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.025f);
                continue;
            }

            var date = new DateTime(displayedMonth.Year, displayedMonth.Month, dayNumber);
            bool isToday = date.Date == DateTime.Today;
            bool isSelected = date.Date == SelectedDate.Date;
            Color normal = new Color(0.14f, 0.15f, 0.21f, 1f);
            Color buttonColor = isSelected ? accentColor : (isToday ? new Color(0.24f, 0.20f, 0.39f, 1f) : normal);
            var button = MakeButton(dayNumber.ToString(), daysGrid, 72, 52, buttonColor, 16);
            button.onClick.AddListener(() => SelectDate(date));
        }
    }

    private void ChangeMonth(int amount)
    {
        displayedMonth = displayedMonth.AddMonths(amount);
        RefreshCalendar();
    }

    private void SelectDate(DateTime date)
    {
        SelectedDate = date.Date;
        displayedMonth = new DateTime(date.Year, date.Month, 1);
        RefreshCalendar();
        DateSelected?.Invoke(SelectedDate);
    }

    public void Open()
    {
        if (overlay != null) overlay.SetActive(true);
    }

    public void Close()
    {
        if (overlay != null) overlay.SetActive(false);
    }

    private GameObject CreateUIObject(string objectName, Transform parent, params Type[] components)
    {
        var go = new GameObject(objectName, components);
        go.transform.SetParent(parent, false);
        return go;
    }

    private Text MakeText(string value, Transform parent, int size, Color color, TextAnchor alignment)
    {
        var go = CreateUIObject(value, parent, typeof(RectTransform), typeof(Text));
        var text = go.GetComponent<Text>();
        text.text = value;
        text.font = font;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private Button MakeButton(string label, Transform parent, float width, float height, Color color, int fontSize)
    {
        var go = CreateUIObject(label + " Button", parent, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(width, height);
        var image = go.GetComponent<Image>();
        image.color = color;
        var button = go.GetComponent<Button>();
        var colors = button.colors;
        colors.highlightedColor = new Color(Mathf.Min(color.r + 0.12f, 1f), Mathf.Min(color.g + 0.12f, 1f), Mathf.Min(color.b + 0.12f, 1f), 1f);
        colors.pressedColor = new Color(color.r * 0.82f, color.g * 0.82f, color.b * 0.82f, 1f);
        button.colors = colors;
        var element = go.GetComponent<LayoutElement>();
        element.minWidth = width;
        element.minHeight = height;
        element.preferredWidth = width;
        element.preferredHeight = height;
        var text = MakeText(label, go.transform, fontSize, Color.white, TextAnchor.MiddleCenter);
        Stretch(text.rectTransform);
        text.fontStyle = FontStyle.Bold;
        return button;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetHeight(GameObject go, float height)
    {
        var element = go.AddComponent<LayoutElement>();
        element.minHeight = height;
        element.preferredHeight = height;
    }
}
