
using UnityEngine;

public class MemoryFragment : MonoBehaviour
{
    public int memoryIndex; // 0, 1 or 2
    public AudioClip collectClip;

    bool collected;

    void Start()
    {
        // Hide memory if it was already collected
        if (GameManager.Instance != null &&
            GameManager.Instance.HasMemory(memoryIndex))
        {
            gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Simple rotation animation
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        if (GameManager.Instance == null)
            return;

        collected = true;

        if (collectClip != null)
        {
            Vector3 playPos = Camera.main != null ? Camera.main.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(collectClip, playPos, 1f);
        }

        GameManager.Instance.CollectMemory(memoryIndex);

        if (UIManager.Instance != null)
            UIManager.Instance.ShowMemoryNotification(memoryIndex);

        if (GameManager.Instance.MemoryCount == 3)
        {
            foreach (LevelExit exit in FindObjectsByType<LevelExit>(FindObjectsSortMode.None))
            {
                if (exit.requireAllMemories)
                    exit.RefreshLockState();
            }
        }

        gameObject.SetActive(false);
    }
}
