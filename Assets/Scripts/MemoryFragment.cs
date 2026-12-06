
using UnityEngine;

public class MemoryFragment : MonoBehaviour
{
    public int memoryIndex; // 0, 1 or 2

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

        collected = true;

        GameManager.Instance.CollectMemory(memoryIndex);

        gameObject.SetActive(false);
    }
}
