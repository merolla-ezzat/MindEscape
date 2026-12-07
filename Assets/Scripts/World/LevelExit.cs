using UnityEngine;

public class LevelExit : MonoBehaviour
{
    public string nextScene;        // exact scene name, e.g. Level2_Fear
    public int requiredMemory;      // 0, 1 or 2

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (!GameManager.Instance.HasMemory(requiredMemory))
        {
            if (UIManager.Instance != null)
                UIManager.Instance.ShowHint("Collect the memory first!");
            return;
        }

        GameManager.Instance.LoadLevel(nextScene);
    }
}
