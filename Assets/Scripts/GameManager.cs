
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Paused,
    Won,
    Lost
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameState state = GameState.Playing;

    public int maxLives = 3;
    public int lives;

    public bool[] memories = new bool[3];

    public bool timerOn;
    public float timeLeft;

    void Awake()
    {
        // Only one GameManager may exist
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        lives = maxLives;
    }

    void Update()
    {
        if (state != GameState.Playing || !timerOn)
            return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            Lose();
        }
    }

    public int MemoryCount
    {
        get
        {
            int count = 0;

            foreach (bool m in memories)
            {
                if (m)
                    count++;
            }

            return count;
        }
    }

    public bool HasMemory(int index)
    {
        return memories[index];
    }

    public void CollectMemory(int index)
    {
        memories[index] = true;
    }

    public bool LoseLife()
    {
        lives--;

        if (lives <= 0)
        {
            Lose();
            return false;
        }

        return true;
    }

    public void Win()
    {
        state = GameState.Won;
        Time.timeScale = 0f;
    }

    public void Lose()
    {
        state = GameState.Lost;
        Time.timeScale = 0f;
    }

    public void SetPaused(bool pause)
    {
        if (state != GameState.Playing &&
            state != GameState.Paused)
            return;

        state = pause ? GameState.Paused : GameState.Playing;

        Time.timeScale = pause ? 0f : 1f;
    }

    public void StartTimer(float seconds)
    {
        timeLeft = seconds;
        timerOn = true;
    }

    public void LoadLevel(string sceneName)
    {
        Time.timeScale = 1f;
        state = GameState.Playing;
        timerOn = false;
        timeLeft = 0f;

        SceneManager.LoadScene(sceneName);
    }

    public void NewGame()
    {
        for (int i = 0; i < memories.Length; i++)
        {
            memories[i] = false;
        }

        lives = maxLives;

        LoadLevel("Level1_Joy");
    }

    public void RestartLevel()
    {
        int index = SceneManager.GetActiveScene().buildIndex - 1;

        if (index >= 0 && index < memories.Length)
        {
            memories[index] = false;
        }

        lives = maxLives;

        LoadLevel(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        LoadLevel("MainMenu");
    }

    /// <summary>
    /// Plays a 2D sound effect on the persistent GameManager so it survives scene transitions.
    /// </summary>
    public void PlayPersistentSFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        AudioSource src = GetComponent<AudioSource>();
        if (src == null)
            src = gameObject.AddComponent<AudioSource>();

        src.spatialBlend = 0f;
        src.playOnAwake = false;
        src.PlayOneShot(clip, volume);
    }
}
