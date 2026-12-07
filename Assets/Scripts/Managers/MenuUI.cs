using UnityEngine;

public class MenuUI : MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnStart()
    {
        GameManager.Instance.NewGame();
    }

    public void OnQuit()
    {
        Application.Quit();     // does nothing in the Editor, works in a Build
    }
}
