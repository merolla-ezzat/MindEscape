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

        // Style background
        Transform bg = canvas.transform.Find("Background");
        if (bg != null && bg.TryGetComponent(out Image bgImg))
            bgImg.color = new Color(0.06f, 0.08f, 0.14f, 1f);

        // Group existing Main Menu elements under a MainPanel for clean toggling
        mainPanel = CreateContainer(canvas.transform, "MainPanel");
        MoveIfFound(canvas.transform, "TitleText", mainPanel.transform);
        MoveIfFound(canvas.transform, "ObjectiveText", mainPanel.transform);
        MoveIfFound(canvas.transform, "ControlsText", mainPanel.transform);
        MoveIfFound(canvas.transform, "StartButton", mainPanel.transform);
        MoveIfFound(canvas.transform, "QuitButton", mainPanel.transform);

        // Add subtle decorative card behind Main Menu content
        GameObject card = CreateCard(mainPanel.transform, "MenuCard", new Vector2(820f, 540f), new Color(0.10f, 0.13f, 0.22f, 0.92f));
        card.transform.SetAsFirstSibling();
        CreateAccentBar(card.transform, new Color(0.18f, 0.85f, 0.78f, 1f));

        // Style existing texts
        TMP_Text title = FindText(mainPanel.transform, "TitleText");
        if (title != null)
        {
            title.text = "MIND ESCAPE";
            title.fontSize = 64f;
            title.fontStyle = FontStyles.Bold;
            title.color = new Color(0.95f, 0.97f, 1f, 1f);
            title.rectTransform.anchoredPosition = new Vector2(0f, 170f);
        }

        TMP_Text objective = FindText(mainPanel.transform, "ObjectiveText");
        if (objective != null)
        {
            objective.text = "Navigate Joy, Fear, and Anger. Restore all 3 memories to escape.";
            objective.fontSize = 24f;
            objective.color = new Color(0.75f, 0.84f, 0.96f, 1f);
            objective.rectTransform.anchoredPosition = new Vector2(0f, 95f);
        }

        TMP_Text controls = FindText(mainPanel.transform, "ControlsText");
        if (controls != null)
        {
            controls.text = "3 Playable Levels  •  Emotion Drone Abilities  •  Memory Restoration";
            controls.fontSize = 18f;
            controls.color = new Color(0.55f, 0.65f, 0.80f, 1f);
            controls.rectTransform.anchoredPosition = new Vector2(0f, 45f);
        }

        StyleButton(mainPanel.transform, "StartButton", "Start Game", new Vector2(0f, -45f), new Color(0.15f, 0.68f, 0.62f, 1f));
        StyleButton(mainPanel.transform, "QuitButton", "Quit", new Vector2(0f, -135f), new Color(0.24f, 0.28f, 0.38f, 1f));

        // Build How To Play screen
        BuildHowToPlayPanel(canvas.transform, title != null ? title.font : null);
        ShowMainMenu();
    }

    void BuildHowToPlayPanel(Transform canvasTransform, TMP_FontAsset font)
    {
        howToPlayPanel = CreateContainer(canvasTransform, "HowToPlayPanel");
        GameObject card = CreateCard(howToPlayPanel.transform, "HowToPlayCard", new Vector2(980f, 620f), new Color(0.09f, 0.12f, 0.20f, 0.96f));
        CreateAccentBar(card.transform, new Color(1f, 0.72f, 0.18f, 1f));

        CreateTMP(card.transform, "Header", "HOW TO PLAY", 42f, FontStyles.Bold, new Color(0.96f, 0.98f, 1f, 1f),
            new Vector2(0f, 250f), new Vector2(800f, 60f), TextAlignmentOptions.Center, font);

        // Left column: Controls (matching actual Input System & scripts)
        GameObject leftCol = CreateCard(card.transform, "ControlsBox", new Vector2(430f, 360f), new Color(0.13f, 0.17f, 0.28f, 0.95f));
        leftCol.GetComponent<RectTransform>().anchoredPosition = new Vector2(-235f, 15f);

        CreateTMP(leftCol.transform, "ControlsTitle", "CONTROLS", 24f, FontStyles.Bold, new Color(0.18f, 0.90f, 0.84f, 1f),
            new Vector2(0f, 145f), new Vector2(390f, 36f), TextAlignmentOptions.Left, font);

        string controlsBody =
            "<b>WASD / Arrows</b>  —  Move\n" +
            "<b>Space</b>  —  Jump\n" +
            "<b>Mouse</b>  —  Look & Aim\n" +
            "<b>Left Click</b>  —  Fire Drone Pulse\n" +
            "<b>1 / 2 / 3</b>  —  Switch Emotion\n" +
            "<b>Esc</b>  —  Pause Game";

        CreateTMP(leftCol.transform, "ControlsBody", controlsBody, 20f, FontStyles.Normal, new Color(0.90f, 0.93f, 0.98f, 1f),
            new Vector2(0f, -15f), new Vector2(390f, 260f), TextAlignmentOptions.TopLeft, font);

        // Right column: Abilities, Memories, Lives, Timer & Goal
        GameObject rightCol = CreateCard(card.transform, "RulesBox", new Vector2(450f, 360f), new Color(0.13f, 0.17f, 0.28f, 0.95f));
        rightCol.GetComponent<RectTransform>().anchoredPosition = new Vector2(230f, 15f);

        CreateTMP(rightCol.transform, "RulesTitle", "ABILITIES & RULES", 24f, FontStyles.Bold, new Color(1f, 0.72f, 0.18f, 1f),
            new Vector2(0f, 145f), new Vector2(410f, 36f), TextAlignmentOptions.Left, font);

        string rulesBody =
            "<b>Drone Pulse:</b> Uses Energy (auto-regenerates) to activate emotion objects.\n" +
            "<b>Emotions:</b> <color=#2EE6D6>1: Joy</color>  |  <color=#FFB803>2: Fear</color>  |  <color=#FF2E94>3: Anger</color>\n" +
            "<b>Memories:</b> Collect 1 fragment per level (3 total) to unlock exit gates.\n" +
            "<b>Lives:</b> 3 Lives. Hazards & falls cost 1 life.\n" +
            "<b>Timer:</b> Beat timed levels before time expires!\n" +
            "<b>Goal:</b> Complete all 3 levels to escape.";

        CreateTMP(rightCol.transform, "RulesBody", rulesBody, 18.5f, FontStyles.Normal, new Color(0.90f, 0.93f, 0.98f, 1f),
            new Vector2(0f, -15f), new Vector2(410f, 265f), TextAlignmentOptions.TopLeft, font);

        // Bottom buttons
        CreateButton(card.transform, "PlayNowButton", "Start Game", new Vector2(150f, -230f), new Vector2(260f, 60f),
            new Color(0.15f, 0.68f, 0.62f, 1f), font, OnStartGame);
        CreateButton(card.transform, "BackButton", "Back to Menu", new Vector2(-150f, -230f), new Vector2(260f, 60f),
            new Color(0.24f, 0.28f, 0.38f, 1f), font, OnBackToMenu);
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

    void CreateAccentBar(Transform card, Color color)
    {
        GameObject bar = new GameObject("AccentBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bar.layer = 5;
        bar.transform.SetParent(card, false);
        RectTransform rt = bar.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(0f, 8f);
        Image barImg = bar.GetComponent<Image>();
        barImg.color = color;
        barImg.raycastTarget = false;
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

    void StyleButton(Transform parent, string name, string label, Vector2 pos, Color bgColor)
    {
        Transform t = parent.Find(name);
        if (t == null) return;
        RectTransform rt = t.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(300f, 64f);
        if (t.TryGetComponent(out Image img)) img.color = bgColor;
        TMP_Text txt = t.GetComponentInChildren<TMP_Text>();
        if (txt != null)
        {
            txt.text = label;
            txt.fontSize = 26f;
            txt.fontStyle = FontStyles.Bold;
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
        tmp.textWrappingMode = TextWrappingModes.Normal;
        return tmp;
    }

    void CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color color,
        TMP_FontAsset font, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        go.GetComponent<Image>().color = color;
        Button btn = go.GetComponent<Button>();
        btn.onClick.AddListener(onClick);
        CreateTMP(go.transform, "Text", label, 24f, FontStyles.Bold, Color.white, Vector2.zero, size, TextAlignmentOptions.Center, font);
    }
}
