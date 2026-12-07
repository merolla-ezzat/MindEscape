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

    public EmotionController emotionController;

    float hintTimer;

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

        if (memoryText != null)
            memoryText.text = "Memories: " + gm.MemoryCount + "/3";

        if (livesText != null)
            livesText.text = "Lives: " + gm.lives;

        if (emotionController != null)
        {
            if (emotionText != null)
                emotionText.text = "Emotion: " + emotionController.current;

            if (energyBar != null)
                energyBar.value = emotionController.energy;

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
    public void OnResume() { GameManager.Instance.SetPaused(false); }
    public void OnRestart() { GameManager.Instance.RestartLevel(); }
    public void OnPlayAgain() { GameManager.Instance.NewGame(); }
    public void OnMainMenu() { GameManager.Instance.GoToMenu(); }
}
