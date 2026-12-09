using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class LevelVisualPolishTool
{
    const string MatFolder = "Assets/Materials/Polish";

    [MenuItem("MindEscape/Polish All 3 Levels (Visuals & Lighting)")]
    public static void PolishAllLevels()
    {
        if (!Directory.Exists(MatFolder))
            Directory.CreateDirectory(MatFolder);

        PolishLevel1Joy();
        PolishLevel2Fear();
        PolishLevel3Anger();

        // Always leave MainMenu open so pressing Play starts from the beginning
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/MainMenu.unity") != null)
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);

        AssetDatabase.SaveAssets();
        Debug.Log("All 3 levels polished! Opened MainMenu.unity.");
    }

    static void PolishLevel1Joy()
    {
        string path = "Assets/Scenes/Level1_Joy.unity";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) return;
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

        // Joy palette: bright warm yellow, golden yellow, orange, soft cream, light sky blue
        Material joyCream = CreateMat("Joy_CreamFloor", new Color(1.00f, 0.94f, 0.76f), 0.25f, 0.05f, Color.black);
        Material joyGold = CreateMat("Joy_GoldenPlat", new Color(1.00f, 0.84f, 0.24f), 0.35f, 0.10f, new Color(1.00f, 0.78f, 0.14f) * 0.25f);
        Material joyOrange = CreateMat("Joy_WarmOrange", new Color(1.00f, 0.56f, 0.20f), 0.45f, 0.20f, new Color(1.00f, 0.45f, 0.10f) * 0.35f);
        Material joySky = CreateMat("Joy_SkyAccent", new Color(0.45f, 0.80f, 0.98f), 0.40f, 0.10f, new Color(0.30f, 0.70f, 0.95f) * 0.25f);
        Material joyMemory = CreateMat("Joy_MemoryGlow", new Color(1.00f, 0.88f, 0.22f), 0.80f, 0.15f, new Color(1.00f, 0.82f, 0.15f) * 1.6f);

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.58f, 0.84f, 0.99f);
        RenderSettings.ambientEquatorColor = new Color(1.00f, 0.91f, 0.68f);
        RenderSettings.ambientGroundColor = new Color(0.95f, 0.80f, 0.48f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.72f, 0.90f, 1.00f);
        RenderSettings.fogDensity = 0.0055f;

        StyleDirectionalLight(new Color(1.00f, 0.95f, 0.82f), 1.25f);
        SetCameraBackground(new Color(0.56f, 0.84f, 0.99f));

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            string n = root.name;
            if (n == "StartPlatform" || n == "EndPlatform")
                SetRendererMat(root, joyCream);
            else if (n == "NormalJumpPlatform")
                SetRendererMat(root, joyGold);
            else if (n == "HiddenPlatform")
                SetChildVisualMat(root, joyGold);
            else if (n == "Saw")
                SetRendererMat(root, joyOrange);
            else if (n == "ExitGate")
                SetRendererMat(root, joySky);
        }

        StyleMemoryLights(new Color(1.00f, 0.85f, 0.20f), joyMemory);
        EditorSceneManager.SaveScene(scene);
    }

    static void PolishLevel2Fear()
    {
        string path = "Assets/Scenes/Level2_Fear.unity";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) return;
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

        // Fear palette: purple, dark violet, lavender, deep blue, subtle cyan
        Material fearGround = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Environment/Fear_Ground.mat");
        Material fearTop = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Environment/Fear_Top.mat");
        Material fearRock = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Environment/Fear_Rock.mat");

        Material mainPlat = fearGround != null ? fearGround : CreateMat("Fear_DarkViolet", new Color(0.18f, 0.11f, 0.32f), 0.25f, 0.10f, Color.black);
        Material secPlat = fearTop != null ? fearTop : CreateMat("Fear_Lavender", new Color(0.48f, 0.34f, 0.76f), 0.30f, 0.10f, Color.black);
        Material decorMat = fearRock != null ? fearRock : CreateMat("Fear_DeepBlue", new Color(0.15f, 0.20f, 0.44f), 0.25f, 0.10f, Color.black);
        Material bridgeGlow = CreateMat("Fear_BridgeGlow", new Color(0.62f, 0.34f, 0.94f), 0.50f, 0.10f, new Color(0.55f, 0.24f, 0.92f) * 0.75f);
        Material joyAccent = CreateMat("Fear_JoyPlatform", new Color(1.00f, 0.85f, 0.23f), 0.45f, 0.10f, new Color(1.00f, 0.78f, 0.15f) * 0.45f);
        Material hazardCyan = CreateMat("Fear_HazardCyan", new Color(0.20f, 0.90f, 0.98f), 0.60f, 0.25f, new Color(0.15f, 0.75f, 0.95f) * 0.75f);
        Material gateBlue = CreateMat("Fear_GateBlue", new Color(0.32f, 0.48f, 0.95f), 0.45f, 0.15f, new Color(0.25f, 0.40f, 0.90f) * 0.45f);
        Material fearMemory = CreateMat("Fear_MemoryGlow", new Color(0.76f, 0.42f, 1.00f), 0.80f, 0.15f, new Color(0.70f, 0.30f, 1.00f) * 1.8f);

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.34f, 0.22f, 0.56f);
        RenderSettings.ambientEquatorColor = new Color(0.24f, 0.16f, 0.40f);
        RenderSettings.ambientGroundColor = new Color(0.11f, 0.07f, 0.20f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.16f, 0.10f, 0.30f);
        RenderSettings.fogDensity = 0.011f;

        StyleDirectionalLight(new Color(0.84f, 0.74f, 1.00f), 1.08f);
        SetCameraBackground(new Color(0.11f, 0.07f, 0.22f));

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            string n = root.name;
            if (n == "StartPlatform" || n == "FinalPlatform")
                SetRendererMat(root, mainPlat);
            else if (n == "P1" || n == "Ledge")
                SetRendererMat(root, secPlat);
            else if (n == "FearBridge")
                SetChildVisualMat(root, bridgeGlow);
            else if (n == "HiddenPlatform")
                SetChildVisualMat(root, joyAccent);
            else if (n == "Saw")
                SetRendererMat(root, hazardCyan);
            else if (n == "ExitGate")
                SetRendererMat(root, gateBlue);
        }

        StyleMemoryLights(new Color(0.75f, 0.38f, 1.00f), fearMemory);
        AddDecorIfMissing(scene, "FearDecor", new[]
        {
            ("Assets/Prefabs/Environment/FloatingRock.prefab", new Vector3(10f, -3f, 14f), 2.0f, decorMat),
            ("Assets/Prefabs/Environment/FloatingRock.prefab", new Vector3(32f, -2.5f, -15f), 2.2f, decorMat),
            ("Assets/Prefabs/Environment/Crystal_5.prefab", new Vector3(-3.8f, 0.2f, 3.8f), 1.0f, bridgeGlow),
            ("Assets/Prefabs/Environment/Crystal_5.prefab", new Vector3(24f, 0.2f, 2.4f), 0.85f, hazardCyan),
            ("Assets/Prefabs/Environment/DeadTree.prefab", new Vector3(-3.5f, 0f, -3.5f), 1.0f, null),
            ("Assets/Prefabs/Environment/DeadTree.prefab", new Vector3(43f, 0f, -3.2f), 0.95f, null),
            ("Assets/Prefabs/Environment/Pillar.prefab", new Vector3(28f, 0f, -2.5f), 0.8f, secPlat)
        });

        EditorSceneManager.SaveScene(scene);
    }

    static void PolishLevel3Anger()
    {
        string path = "Assets/Scenes/Level3_Anger.unity";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) return;
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

        // Anger palette: strong red, orange, dark red, warm glowing yellow
        Material angerGround = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Environment/Anger_Ground.mat");
        Material angerTop = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Environment/Anger_Top.mat");
        Material angerRock = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Environment/Anger_Rock.mat");

        Material mainPlat = angerGround != null ? angerGround : CreateMat("Anger_DarkVolcanic", new Color(0.28f, 0.08f, 0.09f), 0.25f, 0.15f, Color.black);
        Material secPlat = angerTop != null ? angerTop : CreateMat("Anger_WarmEmber", new Color(0.75f, 0.26f, 0.12f), 0.30f, 0.15f, Color.black);
        Material decorMat = angerRock != null ? angerRock : CreateMat("Anger_DeepRock", new Color(0.22f, 0.07f, 0.07f), 0.20f, 0.10f, Color.black);
        Material barrierRed = CreateMat("Anger_BarrierGlow", new Color(0.95f, 0.18f, 0.20f), 0.50f, 0.15f, new Color(0.95f, 0.20f, 0.10f) * 0.85f);
        Material crusherOrange = CreateMat("Anger_CrusherFiery", new Color(1.00f, 0.42f, 0.12f), 0.55f, 0.30f, new Color(1.00f, 0.35f, 0.05f) * 0.55f);
        Material bridgePurple = CreateMat("Anger_FearBridge", new Color(0.62f, 0.34f, 0.94f), 0.50f, 0.10f, new Color(0.55f, 0.24f, 0.92f) * 0.65f);
        Material joyYellow = CreateMat("Anger_JoyPlatform", new Color(1.00f, 0.85f, 0.23f), 0.45f, 0.10f, new Color(1.00f, 0.78f, 0.15f) * 0.45f);
        Material gateYellow = CreateMat("Anger_GateGold", new Color(1.00f, 0.76f, 0.18f), 0.50f, 0.20f, new Color(1.00f, 0.65f, 0.12f) * 0.65f);
        Material angerMemory = CreateMat("Anger_MemoryGlow", new Color(1.00f, 0.32f, 0.12f), 0.80f, 0.15f, new Color(1.00f, 0.28f, 0.08f) * 1.8f);

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.45f, 0.14f, 0.14f);
        RenderSettings.ambientEquatorColor = new Color(0.36f, 0.12f, 0.09f);
        RenderSettings.ambientGroundColor = new Color(0.15f, 0.04f, 0.05f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.24f, 0.07f, 0.07f);
        RenderSettings.fogDensity = 0.010f;

        StyleDirectionalLight(new Color(1.00f, 0.62f, 0.42f), 1.20f);
        SetCameraBackground(new Color(0.18f, 0.05f, 0.06f));

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            string n = root.name;
            if (n == "StartPlatform" || n == "PlatformM" || n == "FinalPlatform")
                SetRendererMat(root, mainPlat);
            else if (n == "CorridorFloor" || n.Contains("CorridorWall"))
                SetRendererMat(root, secPlat);
            else if (n == "AngerBarrier")
                SetChildVisualMat(root, barrierRed);
            else if (n == "FearBridge")
                SetChildVisualMat(root, bridgePurple);
            else if (n == "HiddenPlatform")
                SetChildVisualMat(root, joyYellow);
            else if (n == "Crusher")
                SetRendererMat(root, crusherOrange);
            else if (n == "ExitGate")
                SetRendererMat(root, gateYellow);
        }

        StyleMemoryLights(new Color(1.00f, 0.34f, 0.12f), angerMemory);
        AddDecorIfMissing(scene, "AngerDecor", new[]
        {
            ("Assets/Prefabs/Environment/FloatingRock.prefab", new Vector3(8f, -3f, 15f), 2.1f, decorMat),
            ("Assets/Prefabs/Environment/FloatingRock.prefab", new Vector3(32f, -2f, -15f), 2.2f, decorMat),
            ("Assets/Prefabs/Environment/Crystal_5.prefab", new Vector3(-3f, 0.2f, 3f), 1.0f, barrierRed),
            ("Assets/Prefabs/Environment/Crystal_5.prefab", new Vector3(16f, 0.2f, -3.5f), 1.1f, crusherOrange),
            ("Assets/Prefabs/Environment/Pillar.prefab", new Vector3(23f, 0f, 3.5f), 0.9f, secPlat),
            ("Assets/Prefabs/Environment/Pillar.prefab", new Vector3(23f, 0f, -3.5f), 0.9f, secPlat),
            ("Assets/Prefabs/Environment/Pipe.prefab", new Vector3(27f, 3.8f, 2.3f), 1.0f, gateYellow)
        });

        EditorSceneManager.SaveScene(scene);
    }

    static Material CreateMat(string name, Color albedo, float smoothness, float metallic, Color emission)
    {
        string path = MatFolder + "/" + name + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_Color", albedo);
        mat.SetFloat("_Glossiness", smoothness);
        mat.SetFloat("_Metallic", metallic);
        if (emission != Color.black)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission);
        }
        else
        {
            mat.DisableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", Color.black);
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void StyleDirectionalLight(Color color, float intensity)
    {
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (l.type == LightType.Directional)
            {
                l.color = color;
                l.intensity = intensity;
            }
        }
    }

    static void SetCameraBackground(Color bgColor)
    {
        foreach (Camera cam in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bgColor;
        }
    }

    static void SetRendererMat(GameObject go, Material mat)
    {
        foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
            r.sharedMaterial = mat;
    }

    static void SetChildVisualMat(GameObject root, Material mat)
    {
        Transform vis = root.transform.Find("Visual");
        if (vis != null && vis.TryGetComponent(out Renderer r))
            r.sharedMaterial = mat;
    }

    static void StyleMemoryLights(Color lightColor, Material mat)
    {
        foreach (MemoryFragment mf in Object.FindObjectsByType<MemoryFragment>(FindObjectsSortMode.None))
        {
            if (mf.TryGetComponent(out Renderer r))
                r.sharedMaterial = mat;

            Light glow = mf.GetComponentInChildren<Light>(true);
            if (glow == null)
            {
                GameObject lg = new GameObject("MemoryGlowLight");
                lg.transform.SetParent(mf.transform, false);
                glow = lg.AddComponent<Light>();
                glow.type = LightType.Point;
            }
            glow.color = lightColor;
            glow.range = 9f;
            glow.intensity = 3.2f;
        }
    }

    static void AddDecorIfMissing(Scene scene, string groupName, (string path, Vector3 pos, float scale, Material mat)[] items)
    {
        GameObject old = GameObject.Find(groupName);
        if (old != null) Object.DestroyImmediate(old);

        GameObject group = new GameObject(groupName);
        foreach (var item in items)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(item.path);
            if (prefab == null) continue;
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.transform.SetParent(group.transform, true);
            inst.transform.position = item.pos;
            inst.transform.localScale = Vector3.one * item.scale;

            foreach (Collider c in inst.GetComponentsInChildren<Collider>(true))
                Object.DestroyImmediate(c);

            if (item.mat != null)
                SetRendererMat(inst, item.mat);
        }
    }
}
