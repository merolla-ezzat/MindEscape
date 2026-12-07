using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public static class UISetupTool
{
    [MenuItem("MindEscape/Build UI Panels & Save GameUI Prefab")]
    public static void BuildPanelsAndPrefab()
    {
        UIManager ui = Object.FindFirstObjectByType<UIManager>();
        if (ui == null)
        {
            Debug.LogError("UIManager not found in active scene. Open Level1_Joy first.");
            return;
        }

        Transform canvasTransform = ui.transform;

        if (ui.pausePanel == null)
            ui.pausePanel = CreatePanel(canvasTransform, "PausePanel", "PAUSED", "", new[]
            {
                ("Resume", (UnityAction)ui.OnResume),
                ("Restart", (UnityAction)ui.OnRestart),
                ("Main Menu", (UnityAction)ui.OnMainMenu)
            });

        if (ui.winPanel == null)
            ui.winPanel = CreatePanel(canvasTransform, "WinPanel", "MEMORY RESTORED!", "You restored all three memories.", new[]
            {
                ("Play Again", (UnityAction)ui.OnPlayAgain),
                ("Main Menu", (UnityAction)ui.OnMainMenu)
            });

        if (ui.losePanel == null)
            ui.losePanel = CreatePanel(canvasTransform, "LosePanel", "TRY AGAIN", "You ran out of lives or time.", new[]
            {
                ("Restart", (UnityAction)ui.OnRestart),
                ("Main Menu", (UnityAction)ui.OnMainMenu)
            });

        EditorUtility.SetDirty(ui);

        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        string prefabPath = "Assets/Prefabs/GameUI.prefab";
        PrefabUtility.SaveAsPrefabAssetAndConnect(ui.gameObject, prefabPath, InteractionMode.UserAction);
        AssetDatabase.SaveAssets();

        Debug.Log("Done! PausePanel, WinPanel, LosePanel created and saved to " + prefabPath);
    }

    [MenuItem("MindEscape/Fix HUD Contrast & Colors")]
    public static void FixHudContrast()
    {
        string prefabPath = "Assets/Prefabs/GameUI.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
        if (root == null)
        {
            Debug.LogError("GameUI.prefab not found at " + prefabPath);
            return;
        }

        // Add a dark semi-transparent top bar behind the HUD texts
        Transform existingBar = root.transform.Find("TopHUDBar");
        if (existingBar == null)
        {
            GameObject bar = new GameObject("TopHUDBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bar.layer = 5;
            bar.transform.SetParent(root.transform, false);
            bar.transform.SetAsFirstSibling();

            RectTransform rt = bar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0f, 95f);

            Image img = bar.GetComponent<Image>();
            img.color = new Color(0.05f, 0.08f, 0.14f, 0.6f);
            img.raycastTarget = false;
        }

        // Make HUD texts Bold and high-contrast
        UIManager ui = root.GetComponent<UIManager>();
        if (ui != null)
        {
            TMP_Text[] hudTexts = { ui.memoryText, ui.livesText, ui.emotionText, ui.timerText, ui.energyText };
            foreach (TMP_Text t in hudTexts)
            {
                if (t == null) continue;
                t.fontStyle = FontStyles.Bold;
                t.color = Color.white;
            }

            if (ui.hintText != null)
            {
                ui.hintText.fontStyle = FontStyles.Bold;
                ui.hintText.color = new Color(1f, 0.88f, 0.25f, 1f);
            }
        }

        // Give Crosshair a black outline so it's visible on bright skies
        Transform crosshair = root.transform.Find("Crosshair");
        if (crosshair != null)
        {
            Outline outline = crosshair.GetComponent<Outline>();
            if (outline == null) outline = crosshair.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
        }

        // Fix HUD anchors & positions for 1920x1080
        if (ui != null)
        {
            SetRect(ui.memoryText, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(170f, -28f), new Vector2(280f, 44f));
            SetRect(ui.livesText, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(170f, -68f), new Vector2(280f, 44f));
            SetRect(ui.energyBar, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(180f, 45f), new Vector2(260f, 24f));
            SetRect(ui.energyText, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(180f, 78f), new Vector2(260f, 36f));

            if (ui.energyBar != null)
            {
                Transform handleArea = ui.energyBar.transform.Find("Handle Slide Area");
                if (handleArea != null) handleArea.gameObject.SetActive(false);
            }
        }

        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        PrefabUtility.UnloadPrefabContents(root);

        // Also remove any extra default root Main Camera in Level2_Fear and Level3_Anger
        RemoveExtraRootCamera("Assets/Scenes/Level2_Fear.unity");
        RemoveExtraRootCamera("Assets/Scenes/Level3_Anger.unity");

        Debug.Log("HUD contrast, anchors, and Level 2/3 cameras fixed!");
    }

    static void SetRect(Component c, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        if (c == null) return;
        RectTransform rt = c.GetComponent<RectTransform>();
        if (rt == null) return;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void RemoveExtraRootCamera(string scenePath)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null) return;
        string currentPath = SceneManager.GetActiveScene().path;
        Scene s = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        foreach (GameObject rootObj in s.GetRootGameObjects())
        {
            if (rootObj.name == "Main Camera")
            {
                Object.DestroyImmediate(rootObj);
                EditorSceneManager.SaveScene(s);
                break;
            }
        }
        if (!string.IsNullOrEmpty(currentPath) && currentPath != scenePath)
            EditorSceneManager.OpenScene(currentPath, OpenSceneMode.Single);
    }

    static GameObject CreatePanel(Transform parent, string name, string title, string subtitle, (string label, UnityAction action)[] buttons)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.layer = 5;
        panel.transform.SetParent(parent, false);

        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image bg = panel.GetComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.72f);

        CreateText(panel.transform, "TitleText", title, 54, new Vector2(0, 140), new Vector2(900, 80));

        if (!string.IsNullOrEmpty(subtitle))
            CreateText(panel.transform, "SubtitleText", subtitle, 30, new Vector2(0, 65), new Vector2(900, 60));

        float startY = string.IsNullOrEmpty(subtitle) ? 30f : -20f;
        for (int i = 0; i < buttons.Length; i++)
        {
            CreateButton(panel.transform, buttons[i].label, new Vector2(0, startY - i * 85f), buttons[i].action);
        }

        panel.SetActive(false);
        return panel;
    }

    static void CreateText(Transform parent, string name, string text, float fontSize, Vector2 pos, Vector2 size)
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
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
    }

    static void CreateButton(Transform parent, string label, Vector2 pos, UnityAction action)
    {
        GameObject btnGo = new GameObject(label + "Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        btnGo.layer = 5;
        btnGo.transform.SetParent(parent, false);

        RectTransform rt = btnGo.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(280, 64);

        Image img = btnGo.GetComponent<Image>();
        img.color = new Color(0.18f, 0.22f, 0.28f, 0.95f);

        Button btn = btnGo.GetComponent<Button>();
        UnityEventTools.AddPersistentListener(btn.onClick, action);

        CreateText(btnGo.transform, "Text", label, 28, Vector2.zero, new Vector2(260, 56));
    }
}
