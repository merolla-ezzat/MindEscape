using UnityEngine;

public class LevelSettings : MonoBehaviour
{
    public float timeLimit = 0f;    // seconds. 0 = no timer

    void Start()
    {
        if (timeLimit > 0f)
            GameManager.Instance.StartTimer(timeLimit);
    }
}
