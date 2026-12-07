using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public static class Day2SetupTool
{
    [MenuItem("MindEscape/Finish Day 2 (Menus & Levels)")]
    public static void FinishDay2()
    {
        GameObject checkpointPrefab = EnsureCheckpointPrefab();
        GameObject memoryPrefab = EnsureMemoryPrefab();

        SetupLevel1ExitAndCheckpoint(checkpointPrefab);
        BuildMainMenuScene();
        BuildLevel2Scene(checkpointPrefab, memoryPrefab);
        BuildLevel3Scene(checkpointPrefab, memoryPrefab);
        UpdateBuildSettings();

        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        Debug.Log("Day 2 complete! MainMenu, Level1_Joy, Level2_Fear, and Level3_Anger are ready and added to Build Settings.");
    }

    static GameObject EnsureCheckpointPrefab()
    {
        string path = "Assets/Prefabs/Checkpoint.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;

        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Checkpoint";
        go.transform.localScale = new Vector3(1.5f, 2f, 1.5f);

        BoxCollider col = go.GetComponent<BoxCollider>();
        col.isTrigger = true;

        MeshRenderer mr = go.GetComponent<MeshRenderer>();
        mr.enabled = false;

        go.AddComponent<Checkpoint>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    static GameObject EnsureMemoryPrefab()
    {
        string path = "Assets/Prefabs/MemoryFragment.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;

        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "MemoryFragment";
        go.transform.localScale = Vector3.one * 0.8f;

        SphereCollider col = go.GetComponent<SphereCollider>();
        col.isTrigger = true;

        Material mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Mat_MemoryFragment.mat");
        if (mat != null)
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;

        go.AddComponent<MemoryFragment>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    static void SetupLevel1ExitAndCheckpoint(GameObject checkpointPrefab)
    {
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Level1_Joy.unity", OpenSceneMode.Single);

        GameObject exitGate = GameObject.Find("ExitGate");
        if (exitGate != null)
        {
            BoxCollider col = exitGate.GetComponent<BoxCollider>();
            if (col == null) col = exitGate.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(2.5f, 3f, 2.5f);

            LevelExit exit = exitGate.GetComponent<LevelExit>();
            if (exit == null) exit = exitGate.AddComponent<LevelExit>();
            exit.nextScene = "Level2_Fear";
            exit.requiredMemory = 0;
        }

        if (GameObject.Find("Checkpoint") == null && checkpointPrefab != null)
        {
            GameObject cp = (GameObject)PrefabUtility.InstantiatePrefab(checkpointPrefab);
            cp.transform.position = new Vector3(11f, 0.5f, 0f);
        }

        EditorSceneManager.SaveScene(scene);
    }

    static void BuildMainMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        InstantiatePrefab("Assets/Prefabs/GameManager.prefab", Vector3.zero);
        CreateEventSystem();

        GameObject canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.layer = 5;
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject bg = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bg.layer = 5;
        bg.transform.SetParent(canvasGo.transform, false);
        RectTransform bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        bg.GetComponent<Image>().color = new Color(0.06f, 0.09f, 0.16f, 1f);

        GameObject menuObj = new GameObject("MenuUI", typeof(MenuUI));
        MenuUI menuUI = menuObj.GetComponent<MenuUI>();

        CreateMenuText(canvasGo.transform, "TitleText", "MIND ESCAPE", 72, FontStyles.Bold, new Vector2(0f, 240f), new Vector2(900f, 100f));
        CreateMenuText(canvasGo.transform, "ObjectiveText", "Restore three memories and reach the Memory Core.", 30, FontStyles.Normal, new Vector2(0f, 145f), new Vector2(1100f, 60f));
        CreateMenuText(canvasGo.transform, "ControlsText", "WASD: Move  |  Space: Jump  |  Mouse: Look and aim\n1, 2, 3: Choose an emotion  |  Left Click: Use your emotion  |  Esc: Pause", 24, FontStyles.Normal, new Vector2(0f, -240f), new Vector2(1300f, 100f));

        CreateMenuButton(canvasGo.transform, "StartButton", "Start", new Vector2(0f, 10f), menuUI.OnStart);
        CreateMenuButton(canvasGo.transform, "QuitButton", "Quit", new Vector2(0f, -90f), menuUI.OnQuit);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
    }

    static void BuildLevel2Scene(GameObject checkpointPrefab, GameObject memoryPrefab)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        GameObject defaultCam = GameObject.Find("Main Camera");
        if (defaultCam != null) Object.DestroyImmediate(defaultCam);

        InstantiatePrefab("Assets/Prefabs/PlayerRig.prefab", Vector3.zero);
        InstantiatePrefab("Assets/Prefabs/GameManager.prefab", Vector3.zero);
        InstantiatePrefab("Assets/Prefabs/GameUI.prefab", Vector3.zero);
        CreateEventSystem();

        // StartPlatform (10x1x10 at x=0 -> ends at x=5)
        CreateBox("StartPlatform", new Vector3(0f, -0.5f, 0f), new Vector3(10f, 1f, 10f));
        // 3m gap -> P1 (6x1x6 at x=11 -> x=8..14)
        CreateBox("P1", new Vector3(11f, -0.5f, 0f), new Vector3(6f, 1f, 6f));

        // 9m gap (14..23) -> HiddenPlatform (Joy) at x=18.5
        InstantiatePrefab("Assets/Prefabs/HiddenPlatform.prefab", new Vector3(18.5f, -0.5f, 0f));

        // Ledge (6x1x6 at x=26 -> x=23..29) with Checkpoint + moving Saw
        CreateBox("Ledge", new Vector3(26f, -0.5f, 0f), new Vector3(6f, 1f, 6f));
        InstantiatePrefab(checkpointPrefab, new Vector3(24f, 0.5f, 0f));
        CreateSaw(new Vector3(26.5f, 1f, -2.5f), new Vector3(0f, 0f, 5f), 0.4f, 360f);

        // 12m gap (29..41) -> FearBridge (12m long x 2m wide)
        GameObject bridge = InstantiatePrefab("Assets/Prefabs/FearBridge.prefab", new Vector3(35f, -0.5f, 0f));
        if (bridge != null) bridge.transform.localScale = new Vector3(3f, 1f, 0.5f);

        // FinalPlatform (8x1x8 at x=45 -> x=41..49)
        CreateBox("FinalPlatform", new Vector3(45f, -0.5f, 0f), new Vector3(8f, 1f, 8f));
        GameObject mem = InstantiatePrefab(memoryPrefab, new Vector3(45f, 1f, 0f));
        if (mem != null) mem.GetComponent<MemoryFragment>().memoryIndex = 1;

        CreateExitGate(new Vector3(47.5f, 1.5f, 0f), "Level3_Anger", 1);
        CreateKillZone(new Vector3(22f, -15f, 0f), new Vector3(120f, 1f, 60f));

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level2_Fear.unity");
    }

    static void BuildLevel3Scene(GameObject checkpointPrefab, GameObject memoryPrefab)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        GameObject defaultCam = GameObject.Find("Main Camera");
        if (defaultCam != null) Object.DestroyImmediate(defaultCam);

        InstantiatePrefab("Assets/Prefabs/PlayerRig.prefab", Vector3.zero);
        InstantiatePrefab("Assets/Prefabs/GameManager.prefab", Vector3.zero);
        InstantiatePrefab("Assets/Prefabs/GameUI.prefab", Vector3.zero);
        CreateEventSystem();

        // StartPlatform (8x1x8 at x=0 -> ends at x=4)
        CreateBox("StartPlatform", new Vector3(0f, -0.5f, 0f), new Vector3(8f, 1f, 8f));

        // 10m gap (4..14) -> FearBridge (10m long x 2m wide)
        GameObject bridge = InstantiatePrefab("Assets/Prefabs/FearBridge.prefab", new Vector3(9f, -0.5f, 0f));
        if (bridge != null) bridge.transform.localScale = new Vector3(2.5f, 1f, 0.5f);

        // PlatformM (10x1x10 at x=19 -> x=14..24) with Checkpoint
        CreateBox("PlatformM", new Vector3(19f, -0.5f, 0f), new Vector3(10f, 1f, 10f));
        InstantiatePrefab(checkpointPrefab, new Vector3(15.5f, 0.5f, 0f));

        // Corridor (6m long x 4m wide: x=24..30) with walls + AngerBarrier + Crusher
        CreateBox("CorridorFloor", new Vector3(27f, -0.5f, 0f), new Vector3(6f, 1f, 4f));
        CreateBox("CorridorWall_Left", new Vector3(27f, 1.5f, 2.25f), new Vector3(6f, 3f, 0.5f));
        CreateBox("CorridorWall_Right", new Vector3(27f, 1.5f, -2.25f), new Vector3(6f, 3f, 0.5f));

        InstantiatePrefab("Assets/Prefabs/AngerBarrier.prefab", new Vector3(24.5f, 1.5f, 0f));
        InstantiatePrefab("Assets/Prefabs/Crusher.prefab", new Vector3(27.5f, 3.0f, 0f));

        // 7m gap (30..37) -> HiddenPlatform (Joy) at x=33.5
        InstantiatePrefab("Assets/Prefabs/HiddenPlatform.prefab", new Vector3(33.5f, -0.5f, 0f));

        // FinalPlatform (8x1x8 at x=41 -> x=37..45)
        CreateBox("FinalPlatform", new Vector3(41f, -0.5f, 0f), new Vector3(8f, 1f, 8f));
        GameObject mem = InstantiatePrefab(memoryPrefab, new Vector3(41f, 1f, 0f));
        if (mem != null) mem.GetComponent<MemoryFragment>().memoryIndex = 2;

        CreateExitGate(new Vector3(43.5f, 1.5f, 0f), "Final_Core", 2);
        CreateKillZone(new Vector3(22f, -15f, 0f), new Vector3(120f, 1f, 60f));

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level3_Anger.unity");
    }

    static void UpdateBuildSettings()
    {
        var scenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level1_Joy.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level2_Fear.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level3_Anger.unity", true)
        };
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    static GameObject InstantiatePrefab(string path, Vector3 pos)
    {
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (asset == null)
        {
            Debug.LogWarning("Missing prefab at " + path);
            return null;
        }
        return InstantiatePrefab(asset, pos);
    }

    static GameObject InstantiatePrefab(GameObject asset, Vector3 pos)
    {
        if (asset == null) return null;
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        go.transform.position = pos;
        return go;
    }

    static void CreateBox(string name, Vector3 pos, Vector3 scale)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = scale;
    }

    static void CreateSaw(Vector3 pos, Vector3 moveOffset, float moveSpeed, float spinSpeed)
    {
        GameObject saw = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        saw.name = "Saw";
        saw.transform.position = pos;
        saw.transform.localScale = new Vector3(1.5f, 0.15f, 1.5f);

        Object.DestroyImmediate(saw.GetComponent<Collider>());
        BoxCollider col = saw.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(1f, 2f, 1f);

        Rigidbody rb = saw.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;

        Hazard hazard = saw.AddComponent<Hazard>();
        hazard.spinSpeed = spinSpeed;
        hazard.moveOffset = moveOffset;
        hazard.moveSpeed = moveSpeed;

        GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
        blade.name = "SawBlade";
        blade.transform.SetParent(saw.transform, false);
        blade.transform.localScale = new Vector3(1.3f, 0.8f, 0.15f);
        Object.DestroyImmediate(blade.GetComponent<Collider>());
    }

    static void CreateExitGate(Vector3 pos, string nextScene, int requiredMemory)
    {
        GameObject gate = new GameObject("ExitGate");
        gate.transform.position = pos;

        BoxCollider col = gate.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(2.5f, 3f, 2.5f);

        LevelExit exit = gate.AddComponent<LevelExit>();
        exit.nextScene = nextScene;
        exit.requiredMemory = requiredMemory;

        GameObject left = GameObject.CreatePrimitive(PrimitiveType.Cube);
        left.name = "Gate_Left";
        left.transform.SetParent(gate.transform, false);
        left.transform.localPosition = new Vector3(0f, 0f, -1.5f);
        left.transform.localScale = new Vector3(0.4f, 3f, 0.4f);

        GameObject right = GameObject.CreatePrimitive(PrimitiveType.Cube);
        right.name = "Gate_Right";
        right.transform.SetParent(gate.transform, false);
        right.transform.localPosition = new Vector3(0f, 0f, 1.5f);
        right.transform.localScale = new Vector3(0.4f, 3f, 0.4f);

        GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cube);
        top.name = "Gate_Top";
        top.transform.SetParent(gate.transform, false);
        top.transform.localPosition = new Vector3(0f, 1.5f, 0f);
        top.transform.localScale = new Vector3(0.4f, 0.4f, 3.4f);
    }

    static void CreateKillZone(Vector3 pos, Vector3 scale)
    {
        GameObject kz = GameObject.CreatePrimitive(PrimitiveType.Cube);
        kz.name = "KillZone";
        kz.transform.position = pos;
        kz.transform.localScale = scale;
        kz.GetComponent<BoxCollider>().isTrigger = true;
        kz.GetComponent<MeshRenderer>().enabled = false;
        kz.AddComponent<Hazard>();
    }

    static void CreateEventSystem()
    {
        GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    static void CreateMenuText(Transform parent, string name, string text, float fontSize, FontStyles style, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
    }

    static void CreateMenuButton(Transform parent, string name, string label, Vector2 pos, UnityAction action)
    {
        GameObject btnGo = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        btnGo.layer = 5;
        btnGo.transform.SetParent(parent, false);

        RectTransform rt = btnGo.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(300f, 70f);
        btnGo.GetComponent<Image>().color = new Color(0.18f, 0.25f, 0.36f, 1f);

        Button btn = btnGo.GetComponent<Button>();
        UnityEventTools.AddPersistentListener(btn.onClick, action);

        CreateMenuText(btnGo.transform, "Text", label, 32, FontStyles.Bold, Vector2.zero, new Vector2(280f, 60f));
    }
}
