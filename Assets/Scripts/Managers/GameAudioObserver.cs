using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Centralized, non-intrusive audio observer that plays gameplay, emotion, memory, and UI sounds
/// without modifying existing gameplay scripts or logic.
/// </summary>
public class GameAudioObserver : MonoBehaviour
{
    static GameAudioObserver instance;

    AudioSource sfxSource;
    AudioSource uiSource;

    AudioClip jumpClip, landClip, footstepClip, uiClickClip;
    AudioClip emotionSelectClip, pulseClip, activateSuccessClip, wrongEmotionClip, lowEnergyClip, lockedEmotionClip;
    AudioClip checkpointClip, hazardHitClip, memoryCollectClip, levelStartClip, victoryClip, loseClip;

    CharacterController playerController;
    EmotionController emotionController;
    PlayerRespawn playerRespawn;
    EmotionObject[] emotionObjects;

    bool wasGrounded = true;
    float footstepTimer;
    Emotion lastEmotion;
    float lastEnergy;
    Vector3 lastCheckpoint;
    int lastLives = -1;
    int lastMemoryCount = -1;
    GameState lastGameState = GameState.Playing;
    string lastHintText = "";
    bool[] lastObjectShown;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap()
    {
        if (instance != null) return;
        GameObject go = new GameObject("GameAudioObserver");
        instance = go.AddComponent<GameAudioObserver>();
        DontDestroyOnLoad(go);
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.spatialBlend = 0f;
        sfxSource.playOnAwake = false;

        uiSource = gameObject.AddComponent<AudioSource>();
        uiSource.spatialBlend = 0f;
        uiSource.playOnAwake = false;

        LoadClips();
        SceneManager.sceneLoaded += OnSceneLoaded;
        BindSceneObjects();
    }

    void OnDestroy()
    {
        if (instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void LoadClips()
    {
        jumpClip = Resources.Load<AudioClip>("SFX/Jump_SFX");
        landClip = Resources.Load<AudioClip>("SFX/Land_SFX");
        footstepClip = Resources.Load<AudioClip>("SFX/Footstep_SFX");
        uiClickClip = Resources.Load<AudioClip>("SFX/UIClick_SFX");
        emotionSelectClip = Resources.Load<AudioClip>("SFX/EmotionSelect_SFX");
        pulseClip = Resources.Load<AudioClip>("SFX/Pulse_SFX");
        activateSuccessClip = Resources.Load<AudioClip>("SFX/ActivateSuccess_SFX");
        wrongEmotionClip = Resources.Load<AudioClip>("SFX/WrongEmotion_SFX");
        lowEnergyClip = Resources.Load<AudioClip>("SFX/LowEnergy_SFX");
        lockedEmotionClip = Resources.Load<AudioClip>("SFX/LockedEmotion_SFX");
        checkpointClip = Resources.Load<AudioClip>("SFX/Checkpoint_SFX");
        hazardHitClip = Resources.Load<AudioClip>("SFX/HazardHit_SFX");
        memoryCollectClip = Resources.Load<AudioClip>("SFX/Memory_Collect_SFX");
        levelStartClip = Resources.Load<AudioClip>("SFX/LevelStart_SFX");
        victoryClip = Resources.Load<AudioClip>("SFX/Victory_SFX");
        loseClip = Resources.Load<AudioClip>("SFX/Game_Lose_SFX");
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BindSceneObjects();

        if (scene.name == "EndingScene")
            PlaySfx(victoryClip, 0.7f, 1f);
        else if (scene.name.StartsWith("Level"))
            PlaySfx(levelStartClip, 0.45f, GetLevelPitch());
    }

    void BindSceneObjects()
    {
        playerController = FindFirstObjectByType<CharacterController>();
        emotionController = FindFirstObjectByType<EmotionController>();
        playerRespawn = FindFirstObjectByType<PlayerRespawn>();
        emotionObjects = FindObjectsByType<EmotionObject>(FindObjectsSortMode.None);

        wasGrounded = playerController == null || playerController.isGrounded;
        footstepTimer = 0f;

        if (emotionController != null)
        {
            lastEmotion = emotionController.current;
            lastEnergy = emotionController.energy;
        }

        if (playerRespawn != null)
            lastCheckpoint = playerRespawn.checkpoint;

        if (GameManager.Instance != null)
        {
            lastLives = GameManager.Instance.lives;
            lastMemoryCount = GameManager.Instance.MemoryCount;
            lastGameState = GameManager.Instance.state;
        }

        if (emotionObjects != null)
        {
            lastObjectShown = new bool[emotionObjects.Length];
            for (int i = 0; i < emotionObjects.Length; i++)
                lastObjectShown[i] = emotionObjects[i].solid != null && emotionObjects[i].solid.enabled;
        }

        lastHintText = "";

        // Wire UI click sound to all buttons without overwriting existing listeners
        foreach (Button btn in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            btn.onClick.RemoveListener(PlayUIClick);
            btn.onClick.AddListener(PlayUIClick);
        }
    }

    void Update()
    {
        ObservePlayer();
        ObserveEmotion();
        ObserveObjects();
        ObserveGameManagerAndHints();
    }

    void ObservePlayer()
    {
        if (playerController == null || Time.timeScale == 0f) return;

        bool grounded = playerController.isGrounded;
        Vector3 vel = playerController.velocity;

        if (wasGrounded && !grounded && vel.y > 1.5f)
            PlaySfx(jumpClip, 0.55f, GetLevelPitch());
        else if (!wasGrounded && grounded && vel.y < -1.5f)
            PlaySfx(landClip, 0.45f, 1f);

        wasGrounded = grounded;

        float horizSpeed = new Vector2(vel.x, vel.z).magnitude;
        if (grounded && horizSpeed > 0.5f)
        {
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0f)
            {
                footstepTimer = 0.36f;
                PlaySfx(footstepClip, 0.32f, Random.Range(0.94f, 1.06f));
            }
        }
        else
        {
            footstepTimer = 0.08f;
        }
    }

    void ObserveEmotion()
    {
        if (emotionController == null || Time.timeScale == 0f) return;

        if (emotionController.current != lastEmotion)
        {
            lastEmotion = emotionController.current;
            PlaySfx(emotionSelectClip, 0.5f, GetEmotionPitch(lastEmotion));
        }

        if (Input.GetKeyDown(KeyCode.Alpha3) && !emotionController.IsEmotionUnlocked(Emotion.Anger))
            PlaySfx(lockedEmotionClip, 0.55f, 1f);

        if (lastEnergy - emotionController.energy >= 20f)
            PlaySfx(pulseClip, 0.65f, GetEmotionPitch(emotionController.current));

        lastEnergy = emotionController.energy;
    }

    void ObserveObjects()
    {
        if (playerRespawn != null && playerRespawn.checkpoint != lastCheckpoint)
        {
            lastCheckpoint = playerRespawn.checkpoint;
            PlaySfx(checkpointClip, 0.6f, 1f);
        }

        if (emotionObjects == null || lastObjectShown == null) return;
        for (int i = 0; i < emotionObjects.Length; i++)
        {
            EmotionObject eo = emotionObjects[i];
            if (eo == null || eo.solid == null) continue;
            bool nowShown = eo.solid.enabled;
            if (nowShown != lastObjectShown[i])
            {
                lastObjectShown[i] = nowShown;
                // Play activation sound when transitioning from initial state
                if (nowShown != eo.startsVisible)
                    PlaySfx(activateSuccessClip, 0.55f, GetEmotionPitch(eo.requiredEmotion));
            }
        }
    }

    void ObserveGameManagerAndHints()
    {
        if (GameManager.Instance != null)
        {
            int curLives = GameManager.Instance.lives;
            if (lastLives > 0 && curLives < lastLives)
                PlaySfx(hazardHitClip, 0.65f, 1f);
            lastLives = curLives;

            int curMem = GameManager.Instance.MemoryCount;
            if (lastMemoryCount >= 0 && curMem > lastMemoryCount)
                PlaySfx(memoryCollectClip, 0.75f, GetLevelPitch());
            lastMemoryCount = curMem;

            GameState curState = GameManager.Instance.state;
            if (curState != lastGameState)
            {
                if (curState == GameState.Lost)
                    PlaySfx(loseClip, 0.7f, 1f);
                else if (curState == GameState.Won)
                    PlaySfx(victoryClip, 0.75f, 1f);
                lastGameState = curState;
            }
        }

        if (UIManager.Instance != null && UIManager.Instance.hintText != null && UIManager.Instance.hintText.gameObject.activeInHierarchy)
        {
            string curHint = UIManager.Instance.hintText.text;
            if (curHint != lastHintText)
            {
                lastHintText = curHint;
                if (curHint.Contains("WRONG EMOTION"))
                    PlaySfx(wrongEmotionClip, 0.55f, 1f);
                else if (curHint.Contains("NOT ENOUGH ENERGY"))
                    PlaySfx(lowEnergyClip, 0.5f, 1f);
            }
        }
        else
        {
            lastHintText = "";
        }
    }

    void PlayUIClick()
    {
        if (uiClickClip != null && uiSource != null)
        {
            uiSource.pitch = 1f;
            uiSource.PlayOneShot(uiClickClip, 0.55f);
        }
    }

    void PlaySfx(AudioClip clip, float volume, float pitch)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip, volume);
    }

    float GetEmotionPitch(Emotion e)
    {
        return e switch
        {
            Emotion.Joy => 1.12f,
            Emotion.Fear => 0.96f,
            Emotion.Anger => 0.84f,
            _ => 1f
        };
    }

    float GetLevelPitch()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName.Contains("Joy")) return 1.10f;
        if (sceneName.Contains("Fear")) return 0.96f;
        if (sceneName.Contains("Anger")) return 0.86f;
        return 1f;
    }
}
