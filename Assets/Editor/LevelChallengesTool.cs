using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelChallengesTool
{
    [MenuItem("MindEscape/Add Obstacles & Timers to All 3 Levels")]
    public static void ApplyObstaclesAndTimers()
    {
        SetupLevel1Joy();
        SetupLevel2Fear();
        SetupLevel3Anger();

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/MainMenu.unity") != null)
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);

        AssetDatabase.SaveAssets();
        Debug.Log("Obstacles, hints, Level 3 final trial, and timers applied to all 3 levels!");
    }

    static void SetupLevel1Joy()
    {
        string path = "Assets/Scenes/Level1_Joy.unity";
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

        EnsureLevelSettings(180f); // Level 1 (Easy): 03:00

        Material platMat = FindObjectMaterial("NormalJumpPlatform");
        Material hazardMat = FindObjectMaterial("Saw");

        GameObject group = ResetGroup("Level1_Obstacles");

        // 1. Jump Hurdle on StartPlatform
        GameObject hurdle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hurdle.name = "JoyJumpHurdle";
        hurdle.transform.SetParent(group.transform, true);
        hurdle.transform.position = new Vector3(1.8f, 0.35f, 0f);
        hurdle.transform.localScale = new Vector3(0.5f, 0.7f, 8f);
        if (platMat != null) hurdle.GetComponent<Renderer>().sharedMaterial = platMat;

        CreateHintTrigger(group.transform, "Hint_JoyHurdle", new Vector3(0.4f, 1f, 0f), new Vector3(2f, 3f, 8f),
            "JUMP OVER IT!\nPress SPACE to jump.");

        // 2. Moving Sweeper on NormalJumpPlatform
        GameObject sweeper = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        sweeper.name = "JoyMovingSweeper";
        sweeper.transform.SetParent(group.transform, true);
        sweeper.transform.position = new Vector3(11.5f, 0.55f, -2.4f);
        sweeper.transform.localScale = new Vector3(1.3f, 0.5f, 1.3f);
        Object.DestroyImmediate(sweeper.GetComponent<Collider>());
        BoxCollider sc = sweeper.AddComponent<BoxCollider>();
        sc.isTrigger = true;
        sc.size = new Vector3(1f, 2f, 1f);
        Rigidbody rb = sweeper.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        Hazard hz = sweeper.AddComponent<Hazard>();
        hz.spinSpeed = 160f;
        hz.moveOffset = new Vector3(0f, 0f, 4.8f);
        hz.moveSpeed = 0.35f;
        if (hazardMat != null) sweeper.GetComponent<Renderer>().sharedMaterial = hazardMat;

        CreateHintTrigger(group.transform, "Hint_JoySweeper", new Vector3(8.5f, 1f, 0f), new Vector3(2f, 3f, 6f),
            "WAIT FOR THE RIGHT MOMENT!\nTime your move past the sweeper.");

        // 3. Hint before HiddenPlatform (Joy ability)
        CreateHintTrigger(group.transform, "Hint_JoyAbility", new Vector3(13.2f, 1f, 0f), new Vector3(2f, 3f, 6f),
            "JOY REQUIRED!\nPress 1 to select Joy, then Left Click to reveal the platform.");

        EditorSceneManager.SaveScene(scene);
    }

    static void SetupLevel2Fear()
    {
        string path = "Assets/Scenes/Level2_Fear.unity";
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

        EnsureLevelSettings(150f); // Level 2 (Medium): 02:30

        Material platMat = FindObjectMaterial("P1");
        Material hazardMat = FindObjectMaterial("Saw");

        GameObject group = ResetGroup("Level2_Obstacles");

        // 1. Low Fear Jump Barrier on StartPlatform
        GameObject barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barrier.name = "FearJumpBarrier";
        barrier.transform.SetParent(group.transform, true);
        barrier.transform.position = new Vector3(2.4f, 0.3f, 0f);
        barrier.transform.localScale = new Vector3(0.45f, 0.6f, 8f);
        if (platMat != null) barrier.GetComponent<Renderer>().sharedMaterial = platMat;

        CreateHintTrigger(group.transform, "Hint_FearBarrier", new Vector3(0.8f, 1f, 0f), new Vector3(2f, 3f, 8f),
            "WATCH YOUR STEP!\nPress SPACE to jump over the barrier.");

        // 2. Timed Fear Sweeper on P1
        GameObject sweeper = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sweeper.name = "FearTimedSweeper";
        sweeper.transform.SetParent(group.transform, true);
        sweeper.transform.position = new Vector3(11f, 0.45f, -2.4f);
        sweeper.transform.localScale = new Vector3(0.75f, 0.65f, 0.75f);
        BoxCollider sc = sweeper.GetComponent<BoxCollider>();
        sc.isTrigger = true;
        Rigidbody rb = sweeper.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        Hazard hz = sweeper.AddComponent<Hazard>();
        hz.spinSpeed = 140f;
        hz.moveOffset = new Vector3(0f, 0f, 4.8f);
        hz.moveSpeed = 0.55f;
        if (hazardMat != null) sweeper.GetComponent<Renderer>().sharedMaterial = hazardMat;

        CreateHintTrigger(group.transform, "Hint_FearSweeper", new Vector3(8.5f, 1f, 0f), new Vector3(2f, 3f, 6f),
            "WAIT FOR THE RIGHT MOMENT!\nMove when the path is safe.");

        // 3. Hints before Joy platform & Fear bridge
        CreateHintTrigger(group.transform, "Hint_FearJoyPlatform", new Vector3(13.2f, 1f, 0f), new Vector3(2f, 3f, 6f),
            "JOY REQUIRED!\nPress 1 to select Joy, then Left Click to reveal the platform.");

        CreateHintTrigger(group.transform, "Hint_FearBridge", new Vector3(28.0f, 1f, 0f), new Vector3(2f, 3f, 6f),
            "FEAR REQUIRED!\nPress 2 to select Fear, then Left Click to reveal the bridge.");

        EditorSceneManager.SaveScene(scene);
    }

    static void SetupLevel3Anger()
    {
        string path = "Assets/Scenes/Level3_Anger.unity";
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

        EnsureLevelSettings(120f); // Level 3 (Hard): 02:00

        Material platMat = FindObjectMaterial("FinalPlatform");
        Material hazardMat = FindObjectMaterial("Crusher");
        Material barrierMat = FindChildVisualMaterial("AngerBarrier");
        Material gateMat = FindObjectMaterial("ExitGate");
        if (gateMat == null) gateMat = barrierMat != null ? barrierMat : hazardMat;

        // Grab victory clip from existing ExitGate or FinalExitBeacon before removing it
        AudioClip victoryClip = null;
        GameObject oldGate = GameObject.Find("ExitGate");
        if (oldGate != null)
        {
            LevelExit oldExit = oldGate.GetComponent<LevelExit>();
            if (oldExit != null) victoryClip = oldExit.victoryClip;
            Object.DestroyImmediate(oldGate);
        }

        GameObject group = ResetGroup("Level3_Obstacles");

        // Obstacles at the beginning of Level 3 (StartPlatform X = -4..4)
        GameObject startHurdle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        startHurdle.name = "AngerStartHurdle";
        startHurdle.transform.SetParent(group.transform, true);
        startHurdle.transform.position = new Vector3(0.5f, 0.4f, 0f);
        startHurdle.transform.localScale = new Vector3(0.5f, 0.8f, 7.5f);
        if (platMat != null) startHurdle.GetComponent<Renderer>().sharedMaterial = platMat;

        CreateHintTrigger(group.transform, "Hint_AngerStartHurdle", new Vector3(-1.2f, 1f, 0f), new Vector3(2f, 3f, 7f),
            "JUMP OVER IT!\nPress SPACE to jump over the ember barrier.");

        CreateSweepingBlade(group.transform, "AngerStartBlade", new Vector3(2.4f, 0.55f, -2.6f), new Vector3(0f, 0f, 5.2f), 0.6f, 220f, hazardMat);

        // Clear, accurate emotion hints for Level 3 obstacles
        CreateHintTrigger(group.transform, "Hint_AngerFearBridge", new Vector3(3.2f, 1f, 0f), new Vector3(1.8f, 3f, 6f),
            "FEAR REQUIRED!\nPress 2 to select Fear, then Left Click to reveal the hidden path.");

        CreateHintTrigger(group.transform, "Hint_AngerBarrier", new Vector3(21.5f, 1f, 0f), new Vector3(2f, 3f, 8f),
            "ANGER REQUIRED!\nPress 3 to select Anger, then Left Click to break the barrier and time the crusher!");

        CreateHintTrigger(group.transform, "Hint_AngerJoyPlat", new Vector3(29.0f, 1f, 0f), new Vector3(2f, 3f, 4f),
            "JOY REQUIRED!\nPress 1 to select Joy, then Left Click to activate the platform.");

        // NEW CREATIVE FINAL ANGER CHALLENGE (replaces any large red wall):
        // 1. Twin alternating Ember Blades sweeping across FinalPlatform
        CreateSweepingBlade(group.transform, "AngerEmberBlade_1", new Vector3(38.6f, 0.55f, -2.8f), new Vector3(0f, 0f, 5.6f), 0.65f, 260f, hazardMat);
        CreateSweepingBlade(group.transform, "AngerEmberBlade_2", new Vector3(40.8f, 0.55f, 2.8f), new Vector3(0f, 0f, -5.6f), 0.65f, -260f, hazardMat);

        CreateHintTrigger(group.transform, "Hint_TwinEmberBlades", new Vector3(37.6f, 1f, 0f), new Vector3(2f, 3f, 7f),
            "FINAL CHALLENGE!\nTime your dash past the twin ember blades!");

        // 2. Anger-activated Final Bridge leading from FinalPlatform (X=45) to VictoryPlatform (X=51..57)
        CreateHintTrigger(group.transform, "Hint_AngerFinalBridge", new Vector3(43.8f, 1f, 0f), new Vector3(2f, 3f, 7f),
            "ANGER REQUIRED!\nPress 3 to select Anger, then Left Click to materialize the final bridge!");

        GameObject finalBridge = new GameObject("AngerFinalBridge");
        finalBridge.transform.SetParent(group.transform, true);
        finalBridge.transform.position = new Vector3(48.0f, -0.5f, 0f);
        finalBridge.layer = 3; // Interactable

        BoxCollider bridgeSensor = finalBridge.AddComponent<BoxCollider>();
        bridgeSensor.isTrigger = true;
        bridgeSensor.size = new Vector3(6.8f, 3.5f, 3.6f);
        bridgeSensor.center = new Vector3(0f, 1.0f, 0f);

        GameObject bridgeVis = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bridgeVis.name = "Visual";
        bridgeVis.transform.SetParent(finalBridge.transform, false);
        bridgeVis.transform.localScale = new Vector3(6.0f, 0.4f, 2.4f);
        bridgeVis.layer = 3;
        Object.DestroyImmediate(bridgeVis.GetComponent<Collider>());
        if (barrierMat != null) bridgeVis.GetComponent<Renderer>().sharedMaterial = barrierMat;

        GameObject bridgeSolid = new GameObject("Solid");
        bridgeSolid.transform.SetParent(finalBridge.transform, false);
        bridgeSolid.transform.localScale = new Vector3(6.0f, 0.4f, 2.4f);
        BoxCollider bridgeSolidCol = bridgeSolid.AddComponent<BoxCollider>();

        EmotionObject bridgeEo = finalBridge.AddComponent<EmotionObject>();
        bridgeEo.requiredEmotion = Emotion.Anger;
        bridgeEo.startsVisible = false;
        bridgeEo.revertAfter = 8f;
        bridgeEo.solid = bridgeSolidCol;
        bridgeEo.visual = bridgeVis.transform;

        // 3. Victory Sanctuary Platform (X=51..57)
        GameObject victoryPlat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        victoryPlat.name = "VictoryPlatform";
        victoryPlat.transform.SetParent(group.transform, true);
        victoryPlat.transform.position = new Vector3(54.0f, -0.5f, 0f);
        victoryPlat.transform.localScale = new Vector3(6f, 1f, 6f);
        if (platMat != null) victoryPlat.GetComponent<Renderer>().sharedMaterial = platMat;

        // Place MemoryFragment (2) on VictoryPlatform before the portal
        MemoryFragment mf = Object.FindFirstObjectByType<MemoryFragment>();
        if (mf != null)
            mf.transform.position = new Vector3(52.2f, 1f, 0f);

        // 4. Impressive Final Victory Portal at the end of VictoryPlatform
        CreateFinalVictoryPortal(group.transform, new Vector3(55.4f, 0f, 0f), gateMat, barrierMat, victoryClip);

        EditorSceneManager.SaveScene(scene);
    }

    static void CreateSweepingBlade(Transform parent, string name, Vector3 pos, Vector3 moveOffset, float moveSpeed, float spinSpeed, Material mat)
    {
        GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        blade.name = name;
        blade.transform.SetParent(parent, true);
        blade.transform.position = pos;
        blade.transform.localScale = new Vector3(0.85f, 0.25f, 0.85f);
        Object.DestroyImmediate(blade.GetComponent<Collider>());

        BoxCollider col = blade.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(1f, 2.5f, 1f);

        Rigidbody rb = blade.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;

        Hazard hz = blade.AddComponent<Hazard>();
        hz.spinSpeed = spinSpeed;
        hz.moveOffset = moveOffset;
        hz.moveSpeed = moveSpeed;

        if (mat != null) blade.GetComponent<Renderer>().sharedMaterial = mat;
    }

    static void CreateFinalVictoryPortal(Transform parent, Vector3 pos, Material frameMat, Material coreMat, AudioClip victoryClip)
    {
        GameObject portal = new GameObject("FinalVictoryPortal");
        portal.transform.SetParent(parent, true);
        portal.transform.position = pos;

        BoxCollider trigger = portal.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(2.2f, 4.5f, 3.6f);
        trigger.center = new Vector3(0f, 2.25f, 0f);

        LevelExit exit = portal.AddComponent<LevelExit>();
        exit.nextScene = "EndingScene";
        exit.requiredMemory = 2;
        exit.requireAllMemories = true;
        exit.victoryClip = victoryClip;

        // Grand glowing portal arch (pillars, crown, base, and floating energy core)
        CreatePortalPart(portal.transform, "PortalBase", PrimitiveType.Cylinder, new Vector3(0f, 0.1f, 0f), new Vector3(4.2f, 0.12f, 4.2f), frameMat);
        CreatePortalPart(portal.transform, "PortalPillar_L", PrimitiveType.Cube, new Vector3(0f, 2.4f, -1.9f), new Vector3(0.6f, 4.8f, 0.6f), frameMat);
        CreatePortalPart(portal.transform, "PortalPillar_R", PrimitiveType.Cube, new Vector3(0f, 2.4f, 1.9f), new Vector3(0.6f, 4.8f, 0.6f), frameMat);
        CreatePortalPart(portal.transform, "PortalArch_Top", PrimitiveType.Cube, new Vector3(0f, 4.9f, 0f), new Vector3(0.75f, 0.65f, 4.6f), frameMat);
        CreatePortalPart(portal.transform, "PortalCrown", PrimitiveType.Sphere, new Vector3(0f, 5.7f, 0f), new Vector3(0.9f, 0.9f, 0.9f), coreMat);

        GameObject core = CreatePortalPart(portal.transform, "PortalCore", PrimitiveType.Sphere, new Vector3(0f, 2.5f, 0f), new Vector3(0.35f, 3.6f, 2.8f), coreMat);
        JoyAmbientFloat floatAnim = core.AddComponent<JoyAmbientFloat>();
        floatAnim.bobAmplitude = 0.18f;
        floatAnim.bobSpeed = 1.6f;
        floatAnim.rotateSpeed = new Vector3(0f, 24f, 0f);

        GameObject lightGo = new GameObject("PortalLight");
        lightGo.transform.SetParent(portal.transform, false);
        lightGo.transform.localPosition = new Vector3(-0.6f, 2.6f, 0f);
        Light l = lightGo.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(1.00f, 0.72f, 0.25f);
        l.range = 14f;
        l.intensity = 4.0f;
    }

    static GameObject CreatePortalPart(Transform parent, string name, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = scale;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        if (mat != null) part.GetComponent<Renderer>().sharedMaterial = mat;
        return part;
    }

    static void EnsureLevelSettings(float seconds)
    {
        LevelSettings ls = Object.FindFirstObjectByType<LevelSettings>();
        if (ls == null)
        {
            GameObject go = new GameObject("LevelSettings");
            ls = go.AddComponent<LevelSettings>();
        }
        ls.timeLimit = seconds;
    }

    static GameObject ResetGroup(string name)
    {
        GameObject old = GameObject.Find(name);
        if (old != null) Object.DestroyImmediate(old);
        return new GameObject(name);
    }

    static void CreateHintTrigger(Transform parent, string name, Vector3 pos, Vector3 size, string msg)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, true);
        go.transform.position = pos;
        BoxCollider col = go.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = size;
        ObstacleHintTrigger ht = go.AddComponent<ObstacleHintTrigger>();
        ht.hintMessage = msg;
    }

    static void CreateLavaStrip(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, true);
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.GetComponent<BoxCollider>().isTrigger = true;
        go.AddComponent<Hazard>();
        if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
    }

    static Material FindObjectMaterial(string objectName)
    {
        GameObject go = GameObject.Find(objectName);
        if (go == null) return null;
        Renderer r = go.GetComponentInChildren<Renderer>(true);
        return r != null ? r.sharedMaterial : null;
    }

    static Material FindChildVisualMaterial(string objectName)
    {
        GameObject go = GameObject.Find(objectName);
        if (go == null) return null;
        Transform v = go.transform.Find("Visual");
        if (v != null && v.TryGetComponent(out Renderer r))
            return r.sharedMaterial;
        return null;
    }
}
