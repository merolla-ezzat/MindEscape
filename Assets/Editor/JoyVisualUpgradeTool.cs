using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class JoyVisualUpgradeTool
{
    const string MatFolder = "Assets/Materials/JoyUpgrade";
    const string EnvRootName = "JoyEnvironmentUpgrade";

    [MenuItem("MindEscape/Upgrade Level1_Joy Visuals")]
    public static void UpgradeLevel1Joy()
    {
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Level1_Joy.unity", OpenSceneMode.Single);
        if (!scene.IsValid())
        {
            Debug.LogError("Could not open Assets/Scenes/Level1_Joy.unity");
            return;
        }

        EnsureFolder(MatFolder);

        // 1. Create Skybox & Lighting
        Material skyMat = CreateOrUpdateProceduralSkybox(
            Path.Combine(MatFolder, "Joy_Sky.mat"),
            new Color(0.38f, 0.76f, 0.96f, 1f),
            new Color(0.58f, 0.56f, 0.84f, 1f),
            1.22f, 0.85f);

        RenderSettings.skybox = skyMat;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.80f, 0.96f, 1f);
        RenderSettings.ambientEquatorColor = new Color(0.95f, 0.84f, 0.68f, 1f);
        RenderSettings.ambientGroundColor = new Color(0.52f, 0.46f, 0.72f, 1f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.62f, 0.84f, 0.95f, 1f);
        RenderSettings.fogDensity = 0.0045f;

        Light dirLight = Object.FindFirstObjectByType<Light>();
        if (dirLight != null && dirLight.type == LightType.Directional)
        {
            dirLight.color = new Color(1f, 0.95f, 0.82f, 1f);
            dirLight.intensity = 1.15f;
            dirLight.transform.rotation = Quaternion.Euler(46f, -32f, 0f);
            RenderSettings.sun = dirLight;
        }

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.backgroundColor = new Color(0.42f, 0.78f, 0.94f, 1f);
        }

        // 2. Create Joy Palette Materials
        Material platSideTeal = CreateStandardMat("Joy_Plat_Side_Teal", new Color(0.22f, 0.58f, 0.64f, 1f), 0.1f, 0.55f, Color.black);
        Material platTopMint = CreateStandardMat("Joy_Plat_Top_Mint", new Color(0.42f, 0.86f, 0.56f, 1f), 0.05f, 0.35f, Color.black);
        Material platTopGold = CreateStandardMat("Joy_Plat_Top_Gold", new Color(0.98f, 0.84f, 0.38f, 1f), 0.08f, 0.42f, Color.black);

        Material trimTurquoise = CreateStandardMat("Joy_Plat_Trim_Turquoise", new Color(0.18f, 0.90f, 0.84f, 1f), 0.2f, 0.7f, new Color(0.14f, 0.76f, 0.72f) * 1.1f);
        Material trimGold = CreateStandardMat("Joy_Plat_Trim_Gold", new Color(1.00f, 0.82f, 0.25f, 1f), 0.2f, 0.7f, new Color(0.92f, 0.68f, 0.14f) * 1.1f);
        Material trimPink = CreateStandardMat("Joy_Plat_Trim_Pink", new Color(1.00f, 0.52f, 0.72f, 1f), 0.2f, 0.7f, new Color(0.86f, 0.36f, 0.58f) * 1.0f);

        Material islandBase = CreateStandardMat("Joy_Island_Base", new Color(0.54f, 0.48f, 0.74f, 1f), 0.05f, 0.25f, Color.black);
        Material islandTopGreen = CreateStandardMat("Joy_Island_Top_Green", new Color(0.38f, 0.84f, 0.52f, 1f), 0.0f, 0.30f, Color.black);
        Material islandTopOrange = CreateStandardMat("Joy_Island_Top_Orange", new Color(0.98f, 0.60f, 0.32f, 1f), 0.0f, 0.30f, Color.black);
        Material islandTopBlue = CreateStandardMat("Joy_Island_Top_Blue", new Color(0.36f, 0.74f, 0.94f, 1f), 0.0f, 0.30f, Color.black);

        Material cloudMat = CreateStandardMat("Joy_Cloud", new Color(0.98f, 0.95f, 0.98f, 1f), 0.0f, 0.15f, new Color(0.22f, 0.20f, 0.26f));
        Material orbGold = CreateStandardMat("Joy_Orb_Gold", new Color(1.00f, 0.84f, 0.30f, 1f), 0.1f, 0.8f, new Color(1.00f, 0.78f, 0.22f) * 1.25f);
        Material orbPink = CreateStandardMat("Joy_Orb_Pink", new Color(1.00f, 0.54f, 0.74f, 1f), 0.1f, 0.8f, new Color(0.96f, 0.44f, 0.68f) * 1.15f);
        Material orbTurquoise = CreateStandardMat("Joy_Orb_Turquoise", new Color(0.20f, 0.92f, 0.86f, 1f), 0.1f, 0.8f, new Color(0.18f, 0.84f, 0.78f) * 1.2f);
        Material orbPurple = CreateStandardMat("Joy_Orb_Purple", new Color(0.68f, 0.50f, 1.00f, 1f), 0.1f, 0.8f, new Color(0.56f, 0.38f, 0.92f) * 1.15f);
        Material distantMat = CreateStandardMat("Joy_Distant_Silhouette", new Color(0.52f, 0.64f, 0.88f, 1f), 0.0f, 0.2f, new Color(0.12f, 0.16f, 0.28f));

        // 3. Upgrade Playable Platforms (preserving positions, scales, and colliders)
        UpgradePlatform("StartPlatform", platSideTeal, platTopMint, trimTurquoise, orbTurquoise);
        UpgradePlatform("NormalJumpPlatform", platSideTeal, platTopMint, trimGold, orbGold);
        UpgradePlatform("EndPlatform", platSideTeal, platTopGold, trimPink, orbPink);
        UpgradeExitGate(platSideTeal, trimGold);

        // 4. Rebuild Decorative Background World
        GameObject oldRoot = GameObject.Find(EnvRootName);
        if (oldRoot != null) Object.DestroyImmediate(oldRoot);

        GameObject envRoot = new GameObject(EnvRootName);

        BuildFloatingIslands(envRoot.transform, islandBase, new[] { islandTopGreen, islandTopOrange, islandTopBlue },
            new[] { orbGold, orbPink, orbTurquoise, orbPurple });

        BuildDreamyClouds(envRoot.transform, cloudMat);

        BuildFloatingMemoryOrbs(envRoot.transform, new[] { orbGold, orbPink, orbTurquoise, orbPurple });

        BuildDistantSilhouettes(envRoot.transform, distantMat, new[] { trimGold, trimTurquoise, trimPink });

        BuildSparkleParticles(envRoot.transform);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("Level1_Joy visual upgrade complete and saved!");
    }

    static void UpgradePlatform(string platformName, Material sideMat, Material topMat, Material trimMat, Material underGlowMat)
    {
        GameObject plat = GameObject.Find(platformName);
        if (plat == null) return;

        if (plat.TryGetComponent(out MeshRenderer mr))
            mr.sharedMaterial = sideMat;

        Transform topLayer = plat.transform.Find("TopLayer");
        if (topLayer != null && topLayer.TryGetComponent(out MeshRenderer topMr))
            topMr.sharedMaterial = topMat;

        Transform oldTrim = plat.transform.Find("JoyPlatformTrim");
        if (oldTrim != null) Object.DestroyImmediate(oldTrim.gameObject);

        GameObject trimRoot = new GameObject("JoyPlatformTrim");
        trimRoot.transform.SetParent(plat.transform, false);

        // Platform is a unit cube scaled by (sx, sy, sz). In local space, edges are at +/-0.5.
        // Compensate thickness for parent scale so trim looks crisp and uniform.
        Vector3 s = plat.transform.localScale;
        float barH = 0.08f / Mathf.Max(0.1f, s.y);
        float barX = 0.08f / Mathf.Max(0.1f, s.x);
        float barZ = 0.08f / Mathf.Max(0.1f, s.z);
        float yPos = 0.5f - barH * 0.5f;

        CreateTrimBar(trimRoot.transform, "Trim_Front", new Vector3(0f, yPos, 0.5f + barZ * 0.25f), new Vector3(1.01f, barH, barZ), trimMat);
        CreateTrimBar(trimRoot.transform, "Trim_Back", new Vector3(0f, yPos, -0.5f - barZ * 0.25f), new Vector3(1.01f, barH, barZ), trimMat);
        CreateTrimBar(trimRoot.transform, "Trim_Right", new Vector3(0.5f + barX * 0.25f, yPos, 0f), new Vector3(barX, barH, 1.01f), trimMat);
        CreateTrimBar(trimRoot.transform, "Trim_Left", new Vector3(-0.5f - barX * 0.25f, yPos, 0f), new Vector3(barX, barH, 1.01f), trimMat);

        // Subtle floating energy core beneath the platform
        CreateTrimBar(trimRoot.transform, "UnderCore", new Vector3(0f, -0.62f, 0f), new Vector3(0.55f, 0.22f, 0.55f), underGlowMat);
    }

    static void UpgradeExitGate(Material pillarMat, Material accentMat)
    {
        GameObject gate = GameObject.Find("ExitGate");
        if (gate == null) return;

        foreach (string part in new[] { "Gate_Left", "Gate_Right", "Gate_Top" })
        {
            Transform t = gate.transform.Find(part);
            if (t != null && t.TryGetComponent(out MeshRenderer mr))
                mr.sharedMaterial = part == "Gate_Top" ? accentMat : pillarMat;
        }
    }

    static void CreateTrimBar(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
    {
        GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar.name = name;
        Object.DestroyImmediate(bar.GetComponent<Collider>());
        bar.transform.SetParent(parent, false);
        bar.transform.localPosition = localPos;
        bar.transform.localScale = localScale;
        bar.GetComponent<MeshRenderer>().sharedMaterial = mat;
    }

    static void BuildFloatingIslands(Transform parent, Material baseMat, Material[] topMats, Material[] accentMats)
    {
        GameObject group = new GameObject("FloatingIslands");
        group.transform.SetParent(parent, false);

        // Positioned well outside playable path (x: -5..34, z: -5..5)
        (Vector3 pos, float scale, int topIdx, int accentIdx)[] islands =
        {
            (new Vector3(-14f, -3f,  24f), 5.5f, 0, 0),
            (new Vector3( 10f,  4f, -26f), 6.5f, 1, 1),
            (new Vector3( 24f, -4f,  28f), 7.0f, 2, 2),
            (new Vector3( 46f,  2f, -22f), 6.0f, 0, 3),
            (new Vector3( 56f,  5f,  18f), 7.5f, 1, 0),
            (new Vector3( 66f, -2f,  -4f), 8.5f, 2, 2),
            (new Vector3( -4f,  8f, -36f), 5.0f, 2, 3),
            (new Vector3( 36f, 10f,  42f), 6.0f, 0, 1),
        };

        for (int i = 0; i < islands.Length; i++)
        {
            var cfg = islands[i];
            GameObject island = new GameObject("FloatingIsland_" + i);
            island.transform.SetParent(group.transform, false);
            island.transform.localPosition = cfg.pos;

            JoyAmbientFloat fl = island.AddComponent<JoyAmbientFloat>();
            fl.bobAmplitude = 0.45f;
            fl.bobSpeed = 0.45f + (i % 3) * 0.12f;
            fl.phaseOffset = i * 1.1f;
            fl.rotateSpeed = Vector3.zero;

            // Main rocky base
            CreatePrimitiveNoCollider(PrimitiveType.Cylinder, "Base", island.transform,
                Vector3.zero, new Vector3(cfg.scale, cfg.scale * 0.28f, cfg.scale), Quaternion.identity, baseMat);

            // Tapered lower spire
            CreatePrimitiveNoCollider(PrimitiveType.Cylinder, "LowerSpire", island.transform,
                new Vector3(0f, -cfg.scale * 0.45f, 0f), new Vector3(cfg.scale * 0.58f, cfg.scale * 0.35f, cfg.scale * 0.58f), Quaternion.identity, baseMat);

            // Colorful turf cap
            CreatePrimitiveNoCollider(PrimitiveType.Cylinder, "TopCap", island.transform,
                new Vector3(0f, cfg.scale * 0.25f, 0f), new Vector3(cfg.scale * 1.04f, cfg.scale * 0.08f, cfg.scale * 1.04f), Quaternion.identity, topMats[cfg.topIdx % topMats.Length]);

            // Stylized glowing crystal & orb cluster on top
            Material accent = accentMats[cfg.accentIdx % accentMats.Length];
            CreatePrimitiveNoCollider(PrimitiveType.Cube, "Crystal_Main", island.transform,
                new Vector3(cfg.scale * 0.15f, cfg.scale * 0.55f, 0f),
                new Vector3(cfg.scale * 0.18f, cfg.scale * 0.52f, cfg.scale * 0.18f),
                Quaternion.Euler(8f, 25f, -10f), accent);

            CreatePrimitiveNoCollider(PrimitiveType.Sphere, "MemoryOrb", island.transform,
                new Vector3(-cfg.scale * 0.22f, cfg.scale * 0.62f, cfg.scale * 0.15f),
                Vector3.one * (cfg.scale * 0.26f), Quaternion.identity, accent);
        }
    }

    static void BuildDreamyClouds(Transform parent, Material cloudMat)
    {
        GameObject group = new GameObject("DreamyClouds");
        group.transform.SetParent(parent, false);

        (Vector3 pos, float scale)[] clouds =
        {
            (new Vector3(-18f,  9f,  30f), 3.6f),
            (new Vector3(  4f, 12f, -34f), 4.2f),
            (new Vector3( 22f, 14f,  38f), 4.8f),
            (new Vector3( 44f, 11f, -38f), 4.4f),
            (new Vector3( 62f, 15f,  26f), 5.2f),
            (new Vector3( 75f,  8f, -14f), 5.0f),
            (new Vector3(-10f, -8f, -26f), 3.8f),
            (new Vector3( 30f, -9f,  32f), 4.5f),
            (new Vector3( 50f, -7f, -28f), 4.0f),
            (new Vector3( 14f, 17f, -52f), 6.0f),
        };

        for (int i = 0; i < clouds.Length; i++)
        {
            var c = clouds[i];
            GameObject cloud = new GameObject("DreamCloud_" + i);
            cloud.transform.SetParent(group.transform, false);
            cloud.transform.localPosition = c.pos;

            JoyAmbientFloat fl = cloud.AddComponent<JoyAmbientFloat>();
            fl.bobAmplitude = 0.25f;
            fl.bobSpeed = 0.35f;
            fl.phaseOffset = i * 0.8f;
            fl.rotateSpeed = Vector3.zero;

            float s = c.scale;
            CreatePrimitiveNoCollider(PrimitiveType.Sphere, "Puff_Center", cloud.transform,
                Vector3.zero, new Vector3(s * 1.8f, s * 0.9f, s * 1.2f), Quaternion.identity, cloudMat);
            CreatePrimitiveNoCollider(PrimitiveType.Sphere, "Puff_Left", cloud.transform,
                new Vector3(-s * 0.85f, -s * 0.1f, s * 0.1f), new Vector3(s * 1.2f, s * 0.7f, s * 0.95f), Quaternion.identity, cloudMat);
            CreatePrimitiveNoCollider(PrimitiveType.Sphere, "Puff_Right", cloud.transform,
                new Vector3(s * 0.9f, -s * 0.08f, -s * 0.1f), new Vector3(s * 1.3f, s * 0.75f, s * 1.0f), Quaternion.identity, cloudMat);
            CreatePrimitiveNoCollider(PrimitiveType.Sphere, "Puff_Top", cloud.transform,
                new Vector3(s * 0.15f, s * 0.35f, 0f), new Vector3(s * 1.1f, s * 0.8f, s * 0.9f), Quaternion.identity, cloudMat);
        }
    }

    static void BuildFloatingMemoryOrbs(Transform parent, Material[] orbMats)
    {
        GameObject group = new GameObject("FloatingMemoryShapes");
        group.transform.SetParent(parent, false);

        Vector3[] positions =
        {
            new Vector3(-8f,  3.5f,  15f),
            new Vector3( 2f,  5.0f, -16f),
            new Vector3(12f,  2.5f,  17f),
            new Vector3(18f,  6.5f, -15f),
            new Vector3(26f,  3.0f,  16f),
            new Vector3(34f,  7.0f, -18f),
            new Vector3(42f,  4.0f,  14f),
            new Vector3(48f,  8.5f,  -8f),
            new Vector3( 6f, -2.5f,  18f),
            new Vector3(22f, -3.0f, -19f),
            new Vector3(38f, -2.0f,  21f),
            new Vector3(54f,  3.5f, -24f),
        };

        for (int i = 0; i < positions.Length; i++)
        {
            bool isDiamond = i % 2 == 1;
            PrimitiveType shape = isDiamond ? PrimitiveType.Cube : PrimitiveType.Sphere;
            float size = isDiamond ? 1.1f : 1.35f;

            GameObject go = CreatePrimitiveNoCollider(shape, "MemoryShape_" + i, group.transform,
                positions[i], Vector3.one * size,
                isDiamond ? Quaternion.Euler(45f, 30f * i, 45f) : Quaternion.identity,
                orbMats[i % orbMats.Length]);

            JoyAmbientFloat fl = go.AddComponent<JoyAmbientFloat>();
            fl.bobAmplitude = 0.65f;
            fl.bobSpeed = 0.9f + (i % 4) * 0.15f;
            fl.phaseOffset = i * 0.7f;
            fl.rotateSpeed = isDiamond ? new Vector3(10f, 22f, 8f) : new Vector3(0f, 15f, 0f);
        }
    }

    static void BuildDistantSilhouettes(Transform parent, Material silhouetteMat, Material[] accentMats)
    {
        GameObject group = new GameObject("DistantSilhouettes");
        group.transform.SetParent(parent, false);

        (Vector3 pos, Vector3 scale, float rotY)[] spires =
        {
            (new Vector3(-25f, -10f,  68f), new Vector3( 8f, 36f,  8f), 15f),
            (new Vector3(  5f,  -6f,  74f), new Vector3(12f, 44f, 10f), 32f),
            (new Vector3( 35f,  -8f,  70f), new Vector3(10f, 38f,  9f), -20f),
            (new Vector3( 65f,  -5f,  58f), new Vector3(14f, 48f, 12f), 40f),
            (new Vector3( 85f,  -4f,   8f), new Vector3(16f, 52f, 14f), 10f),
            (new Vector3( 78f,  -8f, -45f), new Vector3(12f, 42f, 12f), -35f),
            (new Vector3( 38f, -10f, -68f), new Vector3(11f, 40f, 10f), 25f),
            (new Vector3( -2f,  -9f, -64f), new Vector3( 9f, 34f,  9f), -12f),
        };

        for (int i = 0; i < spires.Length; i++)
        {
            var s = spires[i];
            GameObject spire = CreatePrimitiveNoCollider(PrimitiveType.Cube, "HorizonSpire_" + i, group.transform,
                s.pos, s.scale, Quaternion.Euler(0f, s.rotY, 0f), silhouetteMat);

            // Crown accent band near top
            CreatePrimitiveNoCollider(PrimitiveType.Cube, "Crown", spire.transform,
                new Vector3(0f, 0.42f, 0f), new Vector3(1.08f, 0.08f, 1.08f), Quaternion.identity,
                accentMats[i % accentMats.Length]);
        }
    }

    static void BuildSparkleParticles(Transform parent)
    {
        GameObject psGo = new GameObject("JoySparkleMotes");
        psGo.transform.SetParent(parent, false);
        psGo.transform.localPosition = new Vector3(15f, 2f, 0f);

        ParticleSystem ps = psGo.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.startLifetime = 6f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.25f, 0.7f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.32f);
        main.maxParticles = 90;
        main.gravityModifier = -0.03f;

        Gradient grad = new Gradient();
        grad.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(1.00f, 0.86f, 0.32f), 0f),
                new GradientColorKey(new Color(0.22f, 0.92f, 0.86f), 0.5f),
                new GradientColorKey(new Color(1.00f, 0.56f, 0.78f), 1f)
            },
            new[] { new GradientAlphaKey(0.85f, 0f), new GradientAlphaKey(0.85f, 1f) }
        );
        main.startColor = new ParticleSystem.MinMaxGradient(grad);

        var emission = ps.emission;
        emission.rateOverTime = 12f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(55f, 16f, 40f);

        var renderer = psGo.GetComponent<ParticleSystemRenderer>();
        Material particleMat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Particle.mat");
        if (particleMat != null)
            renderer.sharedMaterial = particleMat;
    }

    static GameObject CreatePrimitiveNoCollider(PrimitiveType type, string name, Transform parent,
        Vector3 localPos, Vector3 localScale, Quaternion localRot, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = localRot;
        go.transform.localScale = localScale;
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        return go;
    }

    static Material CreateStandardMat(string fileName, Color albedo, float metallic, float smoothness, Color emission)
    {
        string path = Path.Combine(MatFolder, fileName + ".mat").Replace("\\", "/");
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(mat, path);
        }

        mat.SetColor("_Color", albedo);
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Glossiness", smoothness);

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

    static Material CreateOrUpdateProceduralSkybox(string path, Color skyTint, Color groundColor, float exposure, float atmosphereThickness)
    {
        string normalized = path.Replace("\\", "/");
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(normalized);
        if (mat == null)
        {
            Shader skyShader = Shader.Find("Skybox/Procedural");
            mat = new Material(skyShader);
            AssetDatabase.CreateAsset(mat, normalized);
        }

        mat.SetColor("_SkyTint", skyTint);
        mat.SetColor("_GroundColor", groundColor);
        mat.SetFloat("_Exposure", exposure);
        mat.SetFloat("_AtmosphereThickness", atmosphereThickness);
        mat.SetFloat("_SunSize", 0.06f);
        mat.SetFloat("_SunSizeConvergence", 5f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void EnsureFolder(string assetFolder)
    {
        string[] parts = assetFolder.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}
