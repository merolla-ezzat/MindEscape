using System.Collections;
using UnityEngine;

public class LevelExit : MonoBehaviour
{
    public string nextScene;        // exact scene name, e.g. Level2_Fear or EndingScene
    public int requiredMemory;      // 0, 1 or 2
    public bool requireAllMemories; // true for the final gate in Level3_Anger
    public GameObject lockBarrier;  // optional solid barrier disabled when unlocked

    [Header("Victory Transition")]
    public AudioClip victoryClip;
    public float victoryDelay = 1.1f;

    bool isUnlocked;
    bool isTransitioning;

    void Start()
    {
        RefreshLockState();
    }

    void Update()
    {
        if (requireAllMemories && !isUnlocked)
            RefreshLockState();
    }

    /// <summary>
    /// Updates whether the gate is unlocked based on collected memories.
    /// </summary>
    public void RefreshLockState()
    {
        if (GameManager.Instance == null) return;

        isUnlocked = requireAllMemories
            ? GameManager.Instance.MemoryCount >= 3
            : GameManager.Instance.HasMemory(requiredMemory);

        if (lockBarrier != null)
            lockBarrier.SetActive(!isUnlocked);
    }

    void OnTriggerEnter(Collider other)
    {
        if (isTransitioning || !other.CompareTag("Player")) return;
        if (GameManager.Instance == null) return;

        RefreshLockState();

        if (!isUnlocked)
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowHint(requireAllMemories
                    ? "Collect all 3 memories to unlock the gate!"
                    : "Collect the memory first!");
            }
            return;
        }

        if (requireAllMemories)
        {
            if (GameManager.Instance.MemoryCount < 3) return;

            isTransitioning = true;
            StartCoroutine(TransitionToEndingRoutine(other));
            return;
        }

        isTransitioning = true;
        Time.timeScale = 1f;
        GameManager.Instance.LoadLevel(nextScene);
    }

    IEnumerator TransitionToEndingRoutine(Collider playerCollider)
    {
        // Stop Level 3 timer and disable further gameplay input during transition
        GameManager.Instance.timerOn = false;

        PlayerMovement movement = playerCollider.GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;

        EmotionController emotion = FindFirstObjectByType<EmotionController>();
        if (emotion != null) emotion.enabled = false;

        if (victoryClip != null)
            GameManager.Instance.PlayPersistentSFX(victoryClip, 1f);

        if (victoryDelay > 0f)
            yield return new WaitForSecondsRealtime(victoryDelay);

        Time.timeScale = 1f;
        GameManager.Instance.LoadLevel(nextScene);
    }
}
