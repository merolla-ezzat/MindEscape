using UnityEngine;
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
            memoryText.text = "Memories: " + gm.MemoryCount + "/3";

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
        }

        if (timerText != null)
        {
            timerText.gameObject.SetActive(gm.timerOn);
            timerText.text = "Time: " + Mathf.CeilToInt(gm.timeLeft);
        }

        if (hintTimer > 0f)
        {
            hintTimer -= Time.unscaledDeltaTime;
            if (hintTimer <= 0f && hintText != null)
                hintText.gameObject.SetActive(false);
        }

        bool playing = gm.state == GameState.Playing;
        Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !playing;
    }

    public void ShowHint(string message)
    {
        if (hintText == null) return;
        hintText.gameObject.SetActive(true);
        hintText.text = message;
        hintTimer = 2.5f;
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
            Emotion.Joy => new Color(0.18f, 0.90f, 0.84f, 1f),
            Emotion.Fear => new Color(1.00f, 0.72f, 0.01f, 1f),
            Emotion.Anger => new Color(1.00f, 0.25f, 0.48f, 1f),
            _ => Color.white
        };
    }

    void ApplyModernHudAndPanels()
    {
        // Style top HUD bar
        Transform topBar = transform.Find("TopHUDBar");
        if (topBar != null && topBar.TryGetComponent(out Image barImg))
            barImg.color = new Color(0.05f, 0.08f, 0.14f, 0.78f);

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
            rt.sizeDelta = new Vector2(110f, 36f);
            btnGo.GetComponent<Image>().color = new Color(0.18f, 0.24f, 0.36f, 0.92f);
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

        // Style Pause, Win, Lose panels consistently
        StyleOverlayPanel(pausePanel, new Color(0.08f, 0.11f, 0.19f, 0.94f));
        StyleOverlayPanel(winPanel, new Color(0.07f, 0.15f, 0.14f, 0.95f));
        StyleOverlayPanel(losePanel, new Color(0.16f, 0.07f, 0.10f, 0.95f));
    }

    void StyleOverlayPanel(GameObject panel, Color bgColor)
    {
        if (panel == null) return;
        if (panel.TryGetComponent(out Image img))
            img.color = bgColor;
    }
}
