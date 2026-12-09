using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuUI : MonoBehaviour
{
    GameObject mainPanel;
    GameObject howToPlayPanel;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SetupModernMenuAndHowToPlay();
    }

    public void OnStart()
    {
        ShowHowToPlay();
    }

    public void OnStartGame()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.NewGame();
    }

    public void OnBackToMenu()
    {
        ShowMainMenu();
    }

    public void OnQuit()
    {
        QuitGame();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void ShowHowToPlay()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(true);
    }

    void ShowMainMenu()
    {
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
    }

    void SetupModernMenuAndHowToPlay()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        Transform bg = canvas.transform.Find("Background");
        if (bg != null && bg.TryGetComponent(out Image bgImg))
            bgImg.color = new Color(0.05f, 0.04f, 0.12f, 1f);

        mainPanel = CreateContainer(canvas.transform, "MainPanel");
        MoveIfFound(canvas.transform, "TitleText", mainPanel.transform);
        MoveIfFound(canvas.transform, "ObjectiveText", mainPanel.transform);
        MoveIfFound(canvas.transform, "ControlsText", mainPanel.transform);
        MoveIfFound(canvas.transform, "StartButton", mainPanel.transform);
        MoveIfFound(canvas.transform, "QuitButton", mainPanel.transform);

        // Deep navy / dark purple semi-transparent card for maximum text contrast
        GameObject card = CreateCard(mainPanel.transform, "MenuCard", new Vector2(1180f, 760f), new Color(0.07f, 0.06f, 0.16f, 0.94f));
        card.transform.SetAsFirstSibling();
        CreateTriEmotionBar(card.transform);

        TMP_FontAsset cleanFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/Roboto-Bold SDF");

        TMP_Text title = FindText(mainPanel.transform, "TitleText");
        TMP_FontAsset font = cleanFont != null ? cleanFont : (title != null ? title.font : null);
        if (title != null)
        {
            if (font != null) title.font = font;
            title.text = "Welcome to Mind Escape";
            title.fontSize = 66f;
            title.fontStyle = FontStyles.Bold;
            title.color = new Color(1.00f, 0.89f, 0.30f, 1f);
            title.extraPadding = true;
            title.rectTransform.anchoredPosition = new Vector2(0f, 285f);
            title.rectTransform.sizeDelta = new Vector2(1060f, 90f);
        }

        string story =
            "Meet <b>Riley Andersen</b>. One day, Riley discovered that some of her most important memories had disappeared. " +
            "Her emotional world became incomplete, and the memories that once made her who she is were scattered across different emotional worlds.\n\n" +
            "Now, Riley must travel through these worlds, overcome their challenges, and recover her lost memories. " +
            "Every memory she collects brings her one step closer to remembering her experiences and restoring her emotional world.\n\n" +
            "<b>Can you help Riley find her memories again?</b>";

        TMP_Text objective = FindText(mainPanel.transform, "ObjectiveText");
        if (objective != null)
        {
            if (font != null) objective.font = font;
            objective.text = story;
            objective.fontSize = 26f;
            objective.fontStyle = FontStyles.Bold;
            objective.lineSpacing = 14f;
            objective.color = Color.white;
            objective.extraPadding = true;
            objective.alignment = TextAlignmentOptions.Center;
            objective.textWrappingMode = TextWrappingModes.Normal;
            objective.rectTransform.anchoredPosition = new Vector2(0f, 45f);
            objective.rectTransform.sizeDelta = new Vector2(1020f, 350f);
        }

        TMP_Text controls = FindText(mainPanel.transform, "ControlsText");
        if (controls != null)
        {
            if (font != null) controls.font = font;
            controls.text =
                "<color=#FFD83B>Joy</color>   •   <color=#C38EFF>Fear</color>   •   <color=#FF5C5C>Anger</color>";
            controls.fontSize = 26f;
            controls.fontStyle = FontStyles.Bold;
            controls.color = Color.white;
            controls.extraPadding = true;
            controls.rectTransform.anchoredPosition = new Vector2(0f, -165f);
            controls.rectTransform.sizeDelta = new Vector2(900f, 48f);
        }

        StyleButton(mainPanel.transform, "StartButton", "Start Game", new Vector2(-170f, -262f), new Color(1.00f, 0.82f, 0.20f, 1f), new Color(0.06f, 0.06f, 0.10f, 1f), font);
        StyleButton(mainPanel.transform, "QuitButton", "Quit", new Vector2(170f, -262f), new Color(0.24f, 0.25f, 0.38f, 1f), Color.white, font);

        BuildHowToPlayPanel(canvas.transform, font);
        ShowMainMenu();
    }

    void BuildHowToPlayPanel(Transform canvasTransform, TMP_FontAsset font)
    {
        howToPlayPanel = CreateContainer(canvasTransform, "HowToPlayPanel");
        GameObject card = CreateCard(howToPlayPanel.transform, "HowToPlayCard", new Vector2(1140f, 720f), new Color(0.07f, 0.06f, 0.16f, 0.96f));
        CreateTriEmotionBar(card.transform);

        CreateTMP(card.transform, "Header", "HOW TO PLAY", 48f, FontStyles.Bold, new Color(1.00f, 0.89f, 0.30f, 1f),
            new Vector2(0f, 285f), new Vector2(900f, 70f), TextAlignmentOptions.Center, font);

        // Left column: Controls
        GameObject leftCol = CreateCard(card.transform, "ControlsBox", new Vector2(490f, 410f), new Color(0.11f, 0.12f, 0.24f, 0.96f));
        leftCol.GetComponent<RectTransform>().anchoredPosition = new Vector2(-270f, 15f);

        CreateTMP(leftCol.transform, "ControlsTitle", "CONTROLS", 28f, FontStyles.Bold, new Color(1.00f, 0.85f, 0.23f, 1f),
            new Vector2(0f, 165f), new Vector2(440f, 40f), TextAlignmentOptions.Left, font);

        string controlsBody =
            "<b>WASD / Arrows</b>  —  Move\n" +
            "<b>Space</b>  —  Jump\n" +
            "<b>Mouse</b>  —  Look & Aim\n" +
            "<b>Left Click</b>  —  Fire Drone Pulse\n" +
            "<b>1 / 2 / 3</b>  —  Switch Emotion\n" +
            "<b>Esc</b>  —  Pause Game";

        CreateTMP(leftCol.transform, "ControlsBody", controlsBody, 23f, FontStyles.Bold, Color.white,
            new Vector2(0f, -20f), new Vector2(440f, 300f), TextAlignmentOptions.TopLeft, font);

        // Right column: Abilities, Memories, Lives, Timer & Goal
        GameObject rightCol = CreateCard(card.transform, "RulesBox", new Vector2(520f, 410f), new Color(0.11f, 0.12f, 0.24f, 0.96f));
        rightCol.GetComponent<RectTransform>().anchoredPosition = new Vector2(265f, 15f);

        CreateTMP(rightCol.transform, "RulesTitle", "ABILITIES & RULES", 28f, FontStyles.Bold, new Color(0.76f, 0.52f, 1.00f, 1f),
            new Vector2(0f, 165f), new Vector2(470f, 40f), TextAlignmentOptions.Left, font);

        string rulesBody =
            "<b>Drone Pulse:</b> Uses Energy (auto-regenerates) to activate emotion objects.\n" +
            "<b>Emotions:</b> <color=#FFD83B>1: Joy</color>  |  <color=#C38EFF>2: Fear</color>  |  <color=#FF5C5C>3: Anger</color>\n" +
            "<b>Memories:</b> Collect 1 fragment per level (3 total) to unlock exit gates.\n" +
            "<b>Lives:</b> 3 Lives. Hazards & falls cost 1 life.\n" +
            "<b>Timer:</b> Beat timed levels before time expires!\n" +
            "<b>Goal:</b> Help Riley restore all 3 memories to escape.";

        CreateTMP(rightCol.transform, "RulesBody", rulesBody, 21f, FontStyles.Bold, Color.white,
            new Vector2(0f, -20f), new Vector2(470f, 310f), TextAlignmentOptions.TopLeft, font);

        CreateButton(card.transform, "PlayNowButton", "Start Game", new Vector2(170f, -268f), new Vector2(290f, 68f),
            new Color(1.00f, 0.82f, 0.20f, 1f), new Color(0.06f, 0.06f, 0.10f, 1f), font, OnStartGame);
        CreateButton(card.transform, "BackButton", "Back to Menu", new Vector2(-170f, -268f), new Vector2(290f, 68f),
            new Color(0.24f, 0.25f, 0.38f, 1f), Color.white, font, OnBackToMenu);
    }

    void CreateTriEmotionBar(Transform card)
    {
        Color[] colors =
        {
            new Color(1.00f, 0.85f, 0.23f, 1f), // Joy
            new Color(0.61f, 0.32f, 0.88f, 1f), // Fear
            new Color(0.94f, 0.20f, 0.25f, 1f)  // Anger
        };

        for (int i = 0; i < 3; i++)
        {
            GameObject seg = new GameObject("Accent_" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            seg.layer = 5;
            seg.transform.SetParent(card, false);
            RectTransform rt = seg.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(i / 3f, 1f);
            rt.anchorMax = new Vector2((i + 1) / 3f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0f, 8f);
            Image img = seg.GetComponent<Image>();
            img.color = colors[i];
            img.raycastTarget = false;
        }
    }

    GameObject CreateContainer(Transform parent, string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return go;
    }

    GameObject CreateCard(Transform parent, string name, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = Vector2.zero;
        Image img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return go;
    }

    void MoveIfFound(Transform parent, string childName, Transform newParent)
    {
        Transform t = parent.Find(childName);
        if (t != null) t.SetParent(newParent, false);
    }

    TMP_Text FindText(Transform parent, string childName)
    {
        Transform t = parent.Find(childName);
        return t != null ? t.GetComponent<TMP_Text>() : null;
    }

    void StyleButton(Transform parent, string name, string label, Vector2 pos, Color bgColor, Color textColor, TMP_FontAsset font)
    {
        Transform t = parent.Find(name);
        if (t == null) return;
        RectTransform rt = t.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(300f, 70f);
        if (t.TryGetComponent(out Image img)) img.color = bgColor;
        TMP_Text txt = t.GetComponentInChildren<TMP_Text>();
        if (txt != null)
        {
            if (font != null) txt.font = font;
            txt.text = label;
            txt.fontSize = 30f;
            txt.fontStyle = FontStyles.Bold;
            txt.color = textColor;
        }
    }

    TMP_Text CreateTMP(Transform parent, string name, string text, float size, FontStyles style, Color color,
        Vector2 pos, Vector2 rectSize, TextAlignmentOptions align, TMP_FontAsset font)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = rectSize;
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        tmp.extraPadding = true;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        return tmp;
    }

    void CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color bgColor, Color textColor,
        TMP_FontAsset font, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        go.GetComponent<Image>().color = bgColor;
        Button btn = go.GetComponent<Button>();
        btn.onClick.AddListener(onClick);
        CreateTMP(go.transform, "Text", label, 28f, FontStyles.Bold, textColor, Vector2.zero, size, TextAlignmentOptions.Center, font);
    }
}
