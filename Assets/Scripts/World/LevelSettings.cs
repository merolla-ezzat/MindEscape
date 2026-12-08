using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSettings : MonoBehaviour
{
    public float timeLimit = 0f;    // seconds. 0 = no timer

    void Start()
    {
        if (timeLimit > 0f && GameManager.Instance != null)
            GameManager.Instance.StartTimer(timeLimit);

        ApplyLevelColorIdentity();
    }

    void ApplyLevelColorIdentity()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        Camera cam = Camera.main;
        Light dirLight = FindFirstObjectByType<Light>();

        if (sceneName.Contains("Joy"))
        {
            // Joy: dreamy, cheerful skybox, warm sunlight, tri-light ambiance, and soft atmospheric depth
            if (cam != null)
            {
                cam.clearFlags = RenderSettings.skybox != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.42f, 0.78f, 0.94f, 1f);
            }
            if (dirLight != null && dirLight.type == LightType.Directional)
            {
                dirLight.color = new Color(1f, 0.95f, 0.82f, 1f);
                dirLight.intensity = 1.15f;
            }
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.80f, 0.96f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.95f, 0.84f, 0.68f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.52f, 0.46f, 0.72f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.62f, 0.84f, 0.95f, 1f);
            RenderSettings.fogDensity = 0.0045f;
        }
        else if (sceneName.Contains("Fear"))
        {
            // Fear: dark blue, purple, cool atmospheric accents
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.08f, 0.10f, 0.22f, 1f);
            }
            if (dirLight != null && dirLight.type == LightType.Directional)
            {
                dirLight.color = new Color(0.62f, 0.72f, 1f, 1f);
                dirLight.intensity = 0.95f;
            }
            RenderSettings.ambientLight = new Color(0.20f, 0.22f, 0.38f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.10f, 0.12f, 0.26f, 1f);
            RenderSettings.fogDensity = 0.012f;
            TintPlatforms(new Color(0.20f, 0.22f, 0.44f, 1f), new Color(0.45f, 0.30f, 0.65f, 1f));
        }
        else if (sceneName.Contains("Anger"))
        {
            // Anger: deep red, orange, industrial accents
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.16f, 0.06f, 0.08f, 1f);
            }
            if (dirLight != null && dirLight.type == LightType.Directional)
            {
                dirLight.color = new Color(1f, 0.65f, 0.45f, 1f);
                dirLight.intensity = 1.1f;
            }
            RenderSettings.ambientLight = new Color(0.35f, 0.16f, 0.14f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.18f, 0.07f, 0.08f, 1f);
            RenderSettings.fogDensity = 0.01f;
            TintPlatforms(new Color(0.34f, 0.14f, 0.14f, 1f), new Color(0.85f, 0.28f, 0.12f, 1f));
        }
    }

    void TintPlatforms(Color platformColor, Color hazardAccent)
    {
        foreach (MeshRenderer mr in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
        {
            if (mr.gameObject.layer == 3) continue; // preserve Interactable emotion object colors
            string n = mr.gameObject.name;

            if (n.Contains("Crusher") || n.Contains("Saw") || n.Contains("Gate_LockBarrier"))
            {
                mr.material.color = hazardAccent;
            }
            else if (n.Contains("Platform") || n.Contains("Floor") || n.Contains("Ledge") || n == "P1" || n.Contains("CorridorWall"))
            {
                mr.material.color = platformColor;
            }
        }
    }
}
