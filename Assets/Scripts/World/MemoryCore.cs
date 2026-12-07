using UnityEngine;

public class MemoryCore : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance.MemoryCount < 3)
        {
            if (UIManager.Instance != null)
                UIManager.Instance.ShowHint("You need all three memories.");
            return;
        }

        GameManager.Instance.Win();
    }
}
