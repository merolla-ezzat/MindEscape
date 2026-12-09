using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class EndingManager : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text messageText;

    RectTransform[] orbs;
    float animTime;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        GameManager gm = GameManager.Instance;
        if (gm != null)
            gm.timerOn = false;

        int memoryCount = gm != null ? gm.MemoryCount : 0;
        bool allMemoriesCollected = memoryCount >= 3;

        if (allMemoriesCollected)
        {
            if (gm != null)
                gm.state = GameState.Won;

            if (titleText != null)
                titleText.text = "CONGRATULATIONS!";

            if (messageText != null)
                messageText.text =
                    "<b>YOU DID IT! YOU RESTORED ALL THE MEMORIES!</b>\n" +
                    "<color=#FFD83B>3 / 3 Memories Restored</color>\n\n" +
                    "\"Happiness, fear, anger, and sadness... every feeling is a part of us.\"";
        }
        else
        {
            if (titleText != null)
                titleText.text = "MEMORIES INCOMPLETE";

            if (messageText != null)
                messageText.text =
                    "Memories restored: " + memoryCount + " / 3.\n" +
                    "Help Riley collect all three memories to restore her emotional world.";
        }

        ApplyModernEndingTheme(allMemoriesCollected);
    }

    void Update()
    {
        if (orbs == null) return;
        animTime += Time.unscaledDeltaTime;

        // Gently bring the 3 glowing emotion orbs together in a slow orbit
        float blend = Mathf.Clamp01(animTime * 0.45f);
        float radius = Mathf.Lerp(110f, 34f, blend);
        for (int i = 0; i < orbs.Length; i++)
        {
            if (orbs[i] == null) continue;
            float angle = animTime * 1.3f + (i * Mathf.PI * 2f / 3f);
            orbs[i].anchoredPosition = new Vector2(Mathf.Cos(angle) * radius, 260f + Mathf.Sin(angle) * (radius * 0.45f));
            float pulse = 1f + 0.14f * Mathf.Sin(animTime * 3f + i);
            orbs[i].localScale = Vector3.one * pulse;
        }
    }

    void ApplyModernEndingTheme(bool completed)
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        Transform bg = canvas.transform.Find("Background");
        if (bg != null && bg.TryGetComponent(out Image bgImg))
            bgImg.color = new Color(0.05f, 0.07f, 0.13f, 1f);

        // Add tri-emotion accent bar at the top of the screen/card
        Color joyColor = new Color(1.00f, 0.85f, 0.23f, 1f);
        Color fearColor = new Color(0.61f, 0.32f, 0.88f, 1f);
        Color angerColor = new Color(0.94f, 0.20f, 0.25f, 1f);
        Color[] palette = { joyColor, fearColor, angerColor };

        for (int i = 0; i < 3; i++)
        {
            GameObject seg = new GameObject("TopAccent_" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            seg.layer = 5;
            seg.transform.SetParent(canvas.transform, false);
            RectTransform rt = seg.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(i / 3f, 1f);
            rt.anchorMax = new Vector2((i + 1) / 3f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0f, 10f);
            Image img = seg.GetComponent<Image>();
            img.color = palette[i];
            img.raycastTarget = false;
        }

        // Create 3 glowing memory orbs that come together when all 3 memories are restored
        if (completed)
        {
            orbs = new RectTransform[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject orb = new GameObject("MemoryOrb_" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                orb.layer = 5;
                orb.transform.SetParent(canvas.transform, false);
                RectTransform rt = orb.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(38f, 38f);
                Image img = orb.GetComponent<Image>();
                img.color = palette[i];
                img.raycastTarget = false;
                orbs[i] = rt;
            }
        }

        if (titleText != null)
        {
            titleText.fontSize = 54f;
            titleText.fontStyle = FontStyles.Bold;
            titleText.color = completed ? joyColor : new Color(1f, 0.60f, 0.25f, 1f);
            CenterRect(titleText.rectTransform, new Vector2(0f, 175f), new Vector2(1000f, 75f));
        }

        if (messageText != null)
        {
            messageText.fontSize = 24f;
            messageText.lineSpacing = 8f;
            messageText.color = new Color(0.94f, 0.96f, 0.99f, 1f);
            CenterRect(messageText.rectTransform, new Vector2(0f, 55f), new Vector2(980f, 150f));
        }

        StyleEndingButton(canvas.transform, "PlayAgainButton", new Color(0.92f, 0.70f, 0.14f, 1f), new Color(0.08f, 0.08f, 0.12f, 1f), "PLAY AGAIN", new Vector2(0f, -65f));
        StyleEndingButton(canvas.transform, "MainMenuButton", new Color(0.61f, 0.32f, 0.88f, 1f), Color.white, "MAIN MENU", new Vector2(0f, -130f));
        StyleEndingButton(canvas.transform, "QuitButton", new Color(0.82f, 0.24f, 0.28f, 1f), Color.white, "QUIT", new Vector2(0f, -195f));

        Transform controls = canvas.transform.Find("ControlsText");
        if (controls != null && controls.TryGetComponent(out RectTransform ctrlRt))
            CenterRect(ctrlRt, new Vector2(0f, -260f), new Vector2(800f, 40f));
    }

    void CenterRect(RectTransform rt, Vector2 pos, Vector2 size)
    {
        if (rt == null) return;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    void StyleEndingButton(Transform parent, string name, Color bgColor, Color textColor, string label, Vector2 pos)
    {
        Transform t = parent.Find(name);
        if (t == null) return;
        if (t.TryGetComponent(out RectTransform rt))
            CenterRect(rt, pos, new Vector2(280f, 52f));
        if (t.TryGetComponent(out Image img))
            img.color = bgColor;
        TMP_Text txt = t.GetComponentInChildren<TMP_Text>();
        if (txt != null)
        {
            txt.text = label;
            txt.fontStyle = FontStyles.Bold;
            txt.color = textColor;
        }
    }

    public void OnPlayAgain()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.NewGame();
        else
            SceneManager.LoadScene("Level1_Joy");
    }

    public void OnMainMenu()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.GoToMenu();
        else
            SceneManager.LoadScene("MainMenu");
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
}
