using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class EndingManager : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text messageText;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        GameManager gm = GameManager.Instance;
        if (gm != null)
        {
            gm.timerOn = false;
        }

        int memoryCount = gm != null ? gm.MemoryCount : 0;
        bool allMemoriesCollected = memoryCount >= 3;

        if (allMemoriesCollected)
        {
            if (gm != null)
                gm.state = GameState.Won;

            if (titleText != null)
                titleText.text = "MIND ESCAPED!";

            if (messageText != null)
                messageText.text = "You collected all 3 memories (3/3) and completed Mind Escape.";
        }
        else
        {
            if (titleText != null)
                titleText.text = "MEMORIES INCOMPLETE";

            if (messageText != null)
                messageText.text = "Memories collected: " + memoryCount + "/3. Collect all three memories to complete the game.";
        }

        ApplyModernEndingTheme(allMemoriesCollected);
    }

    void ApplyModernEndingTheme(bool completed)
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        Transform bg = canvas.transform.Find("Background");
        if (bg != null && bg.TryGetComponent(out Image bgImg))
            bgImg.color = new Color(0.06f, 0.08f, 0.14f, 1f);

        Color accent = completed
            ? new Color(0.18f, 0.85f, 0.65f, 1f)
            : new Color(1f, 0.55f, 0.20f, 1f);

        if (titleText != null)
        {
            titleText.fontSize = 58f;
            titleText.fontStyle = FontStyles.Bold;
            titleText.color = accent;
        }

        if (messageText != null)
        {
            messageText.fontSize = 24f;
            messageText.color = new Color(0.88f, 0.92f, 0.98f, 1f);
        }

        StyleEndingButton(canvas.transform, "PlayAgainButton", new Color(0.15f, 0.68f, 0.62f, 1f));
        StyleEndingButton(canvas.transform, "MainMenuButton", new Color(0.22f, 0.30f, 0.45f, 1f));
        StyleEndingButton(canvas.transform, "QuitButton", new Color(0.32f, 0.20f, 0.24f, 1f));
    }

    void StyleEndingButton(Transform parent, string name, Color color)
    {
        Transform t = parent.Find(name);
        if (t != null && t.TryGetComponent(out Image img))
            img.color = color;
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
