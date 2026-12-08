using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class BuildAndVerifyTool
{
    [MenuItem("MindEscape/Verify Scenes & Build Windows64")]
    public static void VerifyAndBuild()
    {
        // 1. Verify MainMenu QuitButton
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        MenuUI menuUI = Object.FindFirstObjectByType<MenuUI>();
        Button mainQuit = GameObject.Find("QuitButton")?.GetComponent<Button>();
        bool mainQuitOk = menuUI != null && mainQuit != null && mainQuit.onClick.GetPersistentEventCount() > 0
            && mainQuit.onClick.GetPersistentMethodName(0) == "OnQuit";
        Debug.Log($"[VERIFY] MainMenu QuitButton wired: {mainQuitOk}");

        // 2. Verify EndingScene QuitButton
        EditorSceneManager.OpenScene("Assets/Scenes/EndingScene.unity", OpenSceneMode.Single);
        EndingManager endMgr = Object.FindFirstObjectByType<EndingManager>();
        Button endQuit = GameObject.Find("QuitButton")?.GetComponent<Button>();
        bool endQuitOk = endMgr != null && endQuit != null && endQuit.onClick.GetPersistentEventCount() > 0
            && endQuit.onClick.GetPersistentMethodName(0) == "OnQuit";
        Debug.Log($"[VERIFY] EndingScene QuitButton wired: {endQuitOk}");

        // 3. Verify Level3_Anger LevelExit victoryClip
        EditorSceneManager.OpenScene("Assets/Scenes/Level3_Anger.unity", OpenSceneMode.Single);
        LevelExit exit = Object.FindFirstObjectByType<LevelExit>();
        bool exitOk = exit != null && exit.requireAllMemories && exit.nextScene == "EndingScene" && exit.victoryClip != null;
        Debug.Log($"[VERIFY] Level3_Anger LevelExit victoryClip={exit?.victoryClip?.name}, requireAllMemories={exit?.requireAllMemories}, nextScene={exit?.nextScene}, ok={exitOk}");

        // 4. Verify Level1_Joy geometry & visual upgrade
        EditorSceneManager.OpenScene("Assets/Scenes/Level1_Joy.unity", OpenSceneMode.Single);
        GameObject startPlat = GameObject.Find("StartPlatform");
        GameObject jumpPlat = GameObject.Find("NormalJumpPlatform");
        GameObject endPlat = GameObject.Find("EndPlatform");
        GameObject envRoot = GameObject.Find("JoyEnvironmentUpgrade");
        EmotionObject hiddenPlat = Object.FindFirstObjectByType<EmotionObject>();

        bool joyOk = startPlat != null && startPlat.transform.position == new Vector3(0f, -0.5f, 0f) && startPlat.transform.localScale == new Vector3(10f, 1f, 10f)
            && jumpPlat != null && jumpPlat.transform.position == new Vector3(11f, -0.5f, 0f) && jumpPlat.transform.localScale == new Vector3(6f, 1f, 6f)
            && endPlat != null && endPlat.transform.position == new Vector3(30f, -0.5f, 0f) && endPlat.transform.localScale == new Vector3(8f, 1f, 8f)
            && envRoot != null && RenderSettings.skybox != null && hiddenPlat != null;
        Debug.Log($"[VERIFY] Level1_Joy platforms & visual upgrade ok={joyOk}, skybox={RenderSettings.skybox?.name}, envChildren={envRoot?.transform.childCount}");

        if (!mainQuitOk || !endQuitOk || !exitOk || !joyOk)
        {
            Debug.LogError("[VERIFY] One or more scene verifications failed!");
            EditorApplication.Exit(1);
            return;
        }

        // 5. Build Standalone Windows64
        string buildDir = "Builds/Windows";
        Directory.CreateDirectory(buildDir);
        string exePath = Path.Combine(buildDir, "MindEscape.exe");
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();

        BuildPlayerOptions opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = exePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(opts);
        Debug.Log($"[BUILD] Result={report.summary.result}, TotalErrors={report.summary.totalErrors}, Output={exePath}");
        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }
}
