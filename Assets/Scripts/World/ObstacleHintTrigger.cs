using UnityEngine;

/// <summary>
/// Displays a one-shot (cooldown-gated) instructional hint when Riley approaches an obstacle.
/// </summary>
public class ObstacleHintTrigger : MonoBehaviour
{
    [TextArea(2, 4)]
    public string hintMessage;
    public float cooldown = 6f;

    float lastShownTime = -99f;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (Time.time - lastShownTime < cooldown) return;

        lastShownTime = Time.time;
        if (UIManager.Instance != null && !string.IsNullOrEmpty(hintMessage))
            UIManager.Instance.ShowHint(hintMessage);
    }
}
