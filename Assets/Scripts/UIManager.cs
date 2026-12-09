using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Lives & Memories")]
    public TMP_Text memoryText;
    public TMP_Text livesText;

    [Header("Energy")]
    public Slider energyBar;
    public TMP_Text energyText;

    [Header("Emotion & Timer")]
    public TMP_Text emotionText;
    public TMP_Text timerText;

    [Header("Hints")]
    public TMP_Text hintText;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip loseClip;

    public EmotionController emotionController;

    float hintTimer;
    bool loseSoundPlayed;

    // Hint backdrop
    GameObject hintBackdrop;

    // Disappearing platform separate timer UI
    GameObject platformTimerPanel;
    TMP_Text platformTimerText;
    Transform playerTransform;
    // Emotion selection bar
    Image[] emotionSlotBgs;
    TMP_Text[] emotionSlotLabels;

    // Memory collection notification UI
    GameObject memoryNotifPanel;
    Image memoryNotifAccent;
    Image memoryNotifIcon;
    TMP_Text memoryNotifTitle;
    TMP_Text memoryNotifBody;
    TMP_Text memoryNotifProgress;
    TMP_Text memoryNotifRemaining;
    float memoryNotifTimer;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (emotionController == null)
            emotionController = FindFirstObjectByType<EmotionController>();

        if (hintText != null)
            hintText.gameObject.SetActive(false);

        if (energyBar != null && emotionController != null)
            energyBar.maxValue = emotionController.maxEnergy;

        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();
        if (sfxSource == null)
            sfxSource = gameObject.AddComponent<AudioSource>();

        sfxSource.spatialBlend = 0f;
        sfxSource.playOnAwake = false;
        loseSoundPlayed = false;

        ApplyModernHudAndPanels();
        BuildEmotionSelectionBar();
        BuildPlatformTimerPanel();
        BuildMemoryNotificationPanel();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        if (Input.GetKeyDown(KeyCode.Escape))
            gm.SetPaused(gm.state == GameState.Playing);

        if (pausePanel != null) pausePanel.SetActive(gm.state == GameState.Paused);
        if (winPanel != null) winPanel.SetActive(gm.state == GameState.Won);
        if (losePanel != null) losePanel.SetActive(gm.state == GameState.Lost);

        if (gm.state == GameState.Lost)
        {
            if (!loseSoundPlayed)
            {
                loseSoundPlayed = true;
                if (loseClip != null)
                {
                    if (sfxSource != null)
                        sfxSource.PlayOneShot(loseClip);
                    else if (Camera.main != null)
                        AudioSource.PlayClipAtPoint(loseClip, Camera.main.transform.position, 1f);
                }
            }
        }
        else
        {
            loseSoundPlayed = false;
        }

        if (memoryText != null)
            memoryText.text = "Memories: " + gm.MemoryCount + " / 3";

        if (livesText != null)
            livesText.text = "Lives: " + gm.lives;

        if (emotionController != null)
        {
            if (emotionText != null)
            {
                emotionText.text = "Emotion: " + emotionController.current;
                emotionText.color = GetEmotionColor(emotionController.current);
            }

            if (energyBar != null)
            {
                energyBar.value = emotionController.energy;
                if (energyBar.fillRect != null && energyBar.fillRect.TryGetComponent(out Image fillImg))
                    fillImg.color = GetEmotionColor(emotionController.current);
            }

            if (energyText != null)
                energyText.text = Mathf.CeilToInt(emotionController.energy) + " / " + emotionController.maxEnergy;

            UpdateEmotionSelectionBar();
        }

        if (timerText != null)
        {
            timerText.gameObject.SetActive(gm.timerOn);
            int totalSeconds = Mathf.CeilToInt(Mathf.Max(0f, gm.timeLeft));
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            timerText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);
        }

        UpdatePlatformTimer();

        if (hintTimer > 0f)
        {
            hintTimer -= Time.unscaledDeltaTime;
            if (hintTimer <= 0f)
            {
                if (hintText != null) hintText.gameObject.SetActive(false);
                if (hintBackdrop != null) hintBackdrop.SetActive(false);
            }
        }

        if (memoryNotifTimer > 0f)
        {
            memoryNotifTimer -= Time.unscaledDeltaTime;
            if (memoryNotifTimer <= 0f && memoryNotifPanel != null)
                memoryNotifPanel.SetActive(false);
        }

        bool playing = gm.state == GameState.Playing;
        Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !playing;
    }

    public void ShowHint(string message)
    {
        if (hintText == null) return;
        if (hintBackdrop != null) hintBackdrop.SetActive(true);
        hintText.gameObject.SetActive(true);
        hintText.text = message;
        hintTimer = 3.2f;
    }

    /// <summary>
    /// Displays a styled emotion-colored notification when Riley restores a memory.
    /// </summary>
    public void ShowMemoryNotification(int memoryIndex)
    {
        if (memoryNotifPanel == null)
            BuildMemoryNotificationPanel();
        if (memoryNotifPanel == null) return;

        int restored = GameManager.Instance != null ? GameManager.Instance.MemoryCount : 1;
        int remaining = Mathf.Max(0, 3 - restored);

        Color accent;
        string title;
        string body;

        switch (memoryIndex)
        {
            case 0:
                accent = new Color(1.00f, 0.85f, 0.23f, 1f); // Joy Warm Yellow
                title = "JOY MEMORY RESTORED!";
                body = "Great job! You have restored Riley's happiness memory.";
                break;
            case 1:
                accent = new Color(0.68f, 0.42f, 0.96f, 1f); // Fear Purple
                title = "FEAR MEMORY RESTORED!";
                body = "You have recovered another part of Riley's emotional memories.";
                break;
            default:
                accent = new Color(0.98f, 0.32f, 0.26f, 1f); // Anger Red-Orange
                title = "ANGER MEMORY RESTORED!";
                body = "You have recovered the final emotional memory!";
                break;
        }

        if (memoryNotifAccent != null) memoryNotifAccent.color = accent;
        if (memoryNotifIcon != null) memoryNotifIcon.color = accent;
        if (memoryNotifTitle != null)
        {
            memoryNotifTitle.text = title;
            memoryNotifTitle.color = accent;
        }
        if (memoryNotifBody != null) memoryNotifBody.text = body;
        if (memoryNotifProgress != null) memoryNotifProgress.text = "Memories restored: " + restored + " / 3";
        if (memoryNotifRemaining != null)
        {
            memoryNotifRemaining.text = remaining == 0
                ? "All memories have been restored!"
                : (remaining == 1 ? "1 memory remaining." : remaining + " memories remaining.");
        }

        memoryNotifPanel.SetActive(true);
        memoryNotifTimer = 4.5f;
    }

    // Buttons call these methods instead of GameManager directly
    public void OnPauseButton() { GameManager.Instance.SetPaused(true); }
    public void OnResume() { GameManager.Instance.SetPaused(false); }
    public void OnRestart() { GameManager.Instance.RestartLevel(); }
    public void OnPlayAgain() { GameManager.Instance.NewGame(); }
    public void OnMainMenu() { GameManager.Instance.GoToMenu(); }

    Color GetEmotionColor(Emotion emotion)
    {
        return emotion switch
        {
            Emotion.Joy => new Color(1.00f, 0.85f, 0.23f, 1f),    // Warm Yellow
            Emotion.Fear => new Color(0.68f, 0.42f, 0.96f, 1f),   // Purple
            Emotion.Anger => new Color(0.96f, 0.28f, 0.28f, 1f),  // Red
            _ => Color.white
        };
    }

    Color GetLevelAccentColor()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName.Contains("Joy")) return new Color(1.00f, 0.85f, 0.23f, 1f);
        if (sceneName.Contains("Fear")) return new Color(0.68f, 0.42f, 0.96f, 1f);
        if (sceneName.Contains("Anger")) return new Color(0.96f, 0.28f, 0.28f, 1f);
        return new Color(1.00f, 0.85f, 0.23f, 1f);
    }

    void ApplyModernHudAndPanels()
    {
        Color levelAccent = GetLevelAccentColor();

        // Style top HUD bar with a thin level-colored accent underline
        Transform topBar = transform.Find("TopHUDBar");
        if (topBar != null && topBar.TryGetComponent(out Image barImg))
        {
            barImg.color = new Color(0.06f, 0.08f, 0.14f, 0.84f);
            if (topBar.Find("LevelAccentLine") == null)
            {
                GameObject line = new GameObject("LevelAccentLine", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                line.layer = 5;
                line.transform.SetParent(topBar, false);
                RectTransform lrt = line.GetComponent<RectTransform>();
                lrt.anchorMin = new Vector2(0f, 0f);
                lrt.anchorMax = new Vector2(1f, 0f);
                lrt.pivot = new Vector2(0.5f, 0f);
                lrt.anchoredPosition = Vector2.zero;
                lrt.sizeDelta = new Vector2(0f, 4f);
                Image lImg = line.GetComponent<Image>();
                lImg.color = levelAccent;
                lImg.raycastTarget = false;
            }
        }

        // Ensure readable typography on HUD texts
        TMP_Text[] hudTexts = { memoryText, livesText, emotionText, timerText, energyText };
        foreach (TMP_Text t in hudTexts)
        {
            if (t == null) continue;
            t.fontStyle = FontStyles.Bold;
            t.color = Color.white;
        }

        if (hintText != null)
        {
            hintText.fontStyle = FontStyles.Bold;
            hintText.fontSize = 24f;
            hintText.color = Color.white;
            hintText.alignment = TextAlignmentOptions.Center;
            hintText.textWrappingMode = TextWrappingModes.Normal;

            RectTransform hrt = hintText.rectTransform;
            hrt.anchorMin = new Vector2(0.5f, 0f);
            hrt.anchorMax = new Vector2(0.5f, 0f);
            hrt.anchoredPosition = new Vector2(0f, 125f);
            hrt.sizeDelta = new Vector2(720f, 82f);

            // Add dark semi-transparent backdrop behind hintText for high contrast
            if (hintBackdrop == null)
            {
                hintBackdrop = new GameObject("HintBackdrop", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                hintBackdrop.layer = 5;
                hintBackdrop.transform.SetParent(transform, false);
                hintBackdrop.transform.SetSiblingIndex(hintText.transform.GetSiblingIndex());
                RectTransform brt = hintBackdrop.GetComponent<RectTransform>();
                brt.anchorMin = new Vector2(0.5f, 0f);
                brt.anchorMax = new Vector2(0.5f, 0f);
                brt.anchoredPosition = new Vector2(0f, 125f);
                brt.sizeDelta = new Vector2(740f, 86f);
                Image bImg = hintBackdrop.GetComponent<Image>();
                bImg.color = new Color(0.05f, 0.06f, 0.12f, 0.86f);
                bImg.raycastTarget = false;
                hintBackdrop.SetActive(false);
            }
        }

        // Add clickable Pause button in top-right if not present
        if (transform.Find("PauseHUDButton") == null)
        {
            GameObject btnGo = new GameObject("PauseHUDButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnGo.layer = 5;
            btnGo.transform.SetParent(transform, false);
            RectTransform rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-18f, -14f);
            rt.sizeDelta = new Vector2(115f, 36f);
            btnGo.GetComponent<Image>().color = new Color(0.16f, 0.20f, 0.30f, 0.92f);
            btnGo.GetComponent<Button>().onClick.AddListener(OnPauseButton);

            GameObject txtGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            txtGo.layer = 5;
            txtGo.transform.SetParent(btnGo.transform, false);
            RectTransform trt = txtGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            TextMeshProUGUI tmp = txtGo.GetComponent<TextMeshProUGUI>();
            if (memoryText != null) tmp.font = memoryText.font;
            tmp.text = "Pause [Esc]";
            tmp.fontSize = 15f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
        }

        // Style Pause, Win, Lose panels consistently with Riley's naming
        StyleOverlayPanel(pausePanel, new Color(0.07f, 0.09f, 0.16f, 0.94f));
        StyleOverlayPanel(winPanel, new Color(0.08f, 0.11f, 0.18f, 0.95f));
        StyleOverlayPanel(losePanel, new Color(0.16f, 0.06f, 0.09f, 0.95f));

        if (winPanel != null)
        {
            Transform titleT = winPanel.transform.Find("TitleText");
            if (titleT != null && titleT.TryGetComponent(out TMP_Text titleTmp))
                titleTmp.text = "ALL MEMORIES RESTORED!";

            Transform subT = winPanel.transform.Find("SubtitleText");
            if (subT != null && subT.TryGetComponent(out TMP_Text subTmp))
                subTmp.text = "Riley has finally recovered her lost memories. Her emotional world is complete again!";
        }
    }

    void BuildEmotionSelectionBar()
    {
        if (transform.Find("EmotionSelectionBar") != null) return;

        GameObject bar = new GameObject("EmotionSelectionBar", typeof(RectTransform));
        bar.layer = 5;
        bar.transform.SetParent(transform, false);
        RectTransform rt = bar.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 36f);
        rt.sizeDelta = new Vector2(460f, 48f);

        emotionSlotBgs = new Image[3];
        emotionSlotLabels = new TMP_Text[3];
        TMP_FontAsset font = memoryText != null ? memoryText.font : null;

        for (int i = 0; i < 3; i++)
        {
            GameObject slot = new GameObject("EmotionSlot_" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            slot.layer = 5;
            slot.transform.SetParent(bar.transform, false);
            RectTransform srt = slot.GetComponent<RectTransform>();
            srt.anchoredPosition = new Vector2((i - 1) * 150f, 0f);
            srt.sizeDelta = new Vector2(138f, 42f);

            Image bg = slot.GetComponent<Image>();
            bg.raycastTarget = false;
            emotionSlotBgs[i] = bg;

            emotionSlotLabels[i] = CreateNotifTMP(slot.transform, "Label", "", 17f, FontStyles.Bold, Color.white,
                Vector2.zero, new Vector2(134f, 38f), font);
        }

        UpdateEmotionSelectionBar();
    }

    void UpdateEmotionSelectionBar()
    {
        if (emotionSlotBgs == null || emotionController == null) return;

        for (int i = 0; i < 3; i++)
        {
            Emotion e = (Emotion)i;
            bool unlocked = emotionController.IsEmotionUnlocked(e);
            bool selected = emotionController.current == e;

            if (!unlocked)
            {
                emotionSlotBgs[i].color = new Color(0.14f, 0.14f, 0.18f, 0.85f);
                emotionSlotBgs[i].transform.localScale = Vector3.one * 0.95f;
                emotionSlotLabels[i].color = new Color(0.55f, 0.55f, 0.62f, 1f);
                emotionSlotLabels[i].text = "[" + (i + 1) + "] LOCKED";
            }
            else
            {
                Color baseColor = GetEmotionColor(e);
                emotionSlotBgs[i].color = selected
                    ? baseColor
                    : new Color(baseColor.r * 0.35f, baseColor.g * 0.35f, baseColor.b * 0.35f, 0.88f);
                emotionSlotBgs[i].transform.localScale = selected ? Vector3.one * 1.08f : Vector3.one;
                emotionSlotLabels[i].color = (selected && e == Emotion.Joy)
                    ? new Color(0.08f, 0.08f, 0.12f, 1f)
                    : Color.white;
                emotionSlotLabels[i].text = "[" + (i + 1) + "] " + e.ToString().ToUpper();
            }
        }
    }

    void BuildPlatformTimerPanel()
    {
        if (platformTimerPanel != null) return;

        platformTimerPanel = new GameObject("PlatformTimerPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        platformTimerPanel.layer = 5;
        platformTimerPanel.transform.SetParent(transform, false);

        RectTransform rt = platformTimerPanel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -106f);
        rt.sizeDelta = new Vector2(270f, 42f);

        Image bg = platformTimerPanel.GetComponent<Image>();
        bg.color = new Color(0.88f, 0.36f, 0.08f, 0.92f);
        bg.raycastTarget = false;

        TMP_FontAsset font = timerText != null ? timerText.font : (memoryText != null ? memoryText.font : null);
        platformTimerText = CreateNotifTMP(platformTimerPanel.transform, "PlatformTimerText", "Platform: 0.0s", 21f, FontStyles.Bold,
            Color.white, Vector2.zero, new Vector2(250f, 38f), font);

        platformTimerPanel.SetActive(false);
    }

    void UpdatePlatformTimer()
    {
        if (platformTimerPanel == null) return;

        if (playerTransform == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }

        if (playerTransform == null || GameManager.Instance == null || GameManager.Instance.state != GameState.Playing)
        {
            platformTimerPanel.SetActive(false);
            return;
        }

        EmotionObject activePlatform = null;
        Ray downRay = new Ray(playerTransform.position + Vector3.up * 0.25f, Vector3.down);
        if (Physics.Raycast(downRay, out RaycastHit hit, 2.0f, ~0, QueryTriggerInteraction.Ignore))
        {
            EmotionObject eo = hit.collider.GetComponentInParent<EmotionObject>();
            if (eo != null && eo.IsDisappearingPlatform && eo.IsActiveNow && eo.RemainingTime > 0f)
                activePlatform = eo;
        }

        if (activePlatform != null)
        {
            platformTimerPanel.SetActive(true);
            if (platformTimerText != null)
                platformTimerText.text = "Platform: " + activePlatform.RemainingTime.ToString("0.0") + "s";
        }
        else
        {
            platformTimerPanel.SetActive(false);
        }
    }

    void StyleOverlayPanel(GameObject panel, Color bgColor)
    {
        if (panel == null) return;
        if (panel.TryGetComponent(out Image img))
            img.color = bgColor;
    }

    void BuildMemoryNotificationPanel()
    {
        if (memoryNotifPanel != null) return;

        memoryNotifPanel = new GameObject("MemoryNotificationPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        memoryNotifPanel.layer = 5;
        memoryNotifPanel.transform.SetParent(transform, false);

        RectTransform rt = memoryNotifPanel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, 155f);
        rt.sizeDelta = new Vector2(680f, 225f);

        Image bg = memoryNotifPanel.GetComponent<Image>();
        bg.color = new Color(0.07f, 0.09f, 0.15f, 0.93f);
        bg.raycastTarget = false;

        GameObject accentGo = new GameObject("AccentBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        accentGo.layer = 5;
        accentGo.transform.SetParent(memoryNotifPanel.transform, false);
        RectTransform art = accentGo.GetComponent<RectTransform>();
        art.anchorMin = new Vector2(0f, 1f);
        art.anchorMax = new Vector2(1f, 1f);
        art.pivot = new Vector2(0.5f, 1f);
        art.anchoredPosition = Vector2.zero;
        art.sizeDelta = new Vector2(0f, 8f);
        memoryNotifAccent = accentGo.GetComponent<Image>();
        memoryNotifAccent.raycastTarget = false;

        GameObject iconGo = new GameObject("MemoryOrbIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        iconGo.layer = 5;
        iconGo.transform.SetParent(memoryNotifPanel.transform, false);
        RectTransform irt = iconGo.GetComponent<RectTransform>();
        irt.anchoredPosition = new Vector2(0f, 68f);
        irt.sizeDelta = new Vector2(30f, 30f);
        memoryNotifIcon = iconGo.GetComponent<Image>();
        memoryNotifIcon.raycastTarget = false;

        TMP_FontAsset font = memoryText != null ? memoryText.font : null;

        memoryNotifTitle = CreateNotifTMP(memoryNotifPanel.transform, "Title", "FEAR MEMORY RESTORED!", 30f, FontStyles.Bold,
            Color.white, new Vector2(0f, 28f), new Vector2(620f, 44f), font);

        memoryNotifBody = CreateNotifTMP(memoryNotifPanel.transform, "Body", "", 21f, FontStyles.Normal,
            new Color(0.93f, 0.95f, 0.98f, 1f), new Vector2(0f, -14f), new Vector2(620f, 44f), font);

        memoryNotifProgress = CreateNotifTMP(memoryNotifPanel.transform, "Progress", "Memories restored: 2 / 3", 22f, FontStyles.Bold,
            Color.white, new Vector2(0f, -54f), new Vector2(620f, 34f), font);

        memoryNotifRemaining = CreateNotifTMP(memoryNotifPanel.transform, "Remaining", "1 memory remaining.", 19f, FontStyles.Normal,
            new Color(0.80f, 0.86f, 0.95f, 1f), new Vector2(0f, -86f), new Vector2(620f, 32f), font);

        memoryNotifPanel.SetActive(false);
    }

    TMP_Text CreateNotifTMP(Transform parent, string name, string text, float size, FontStyles style, Color color,
        Vector2 pos, Vector2 rectSize, TMP_FontAsset font)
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
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
        return tmp;
    }
}
