using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class PlayerCharacterTool
{
    const string PlayerRigPath = "Assets/Prefabs/PlayerRig.prefab";
    const string IdleFbxPath = "Assets/Models/Player/Ch46_nonPBR@Idle.fbx";
    const string RunFbxPath = "Assets/Models/Player/Ch46_nonPBR@Running.fbx";
    const string TexturesFolder = "Assets/Models/Player/Textures";
    const string ControllerPath = "Assets/Models/Player/PlayerAnimator.controller";
    const string VisualChildName = "CharacterModel";

    [MenuItem("MindEscape/Apply Female Character to PlayerRig")]
    public static void ApplyFemaleCharacter()
    {
        GameObject idleAsset = AssetDatabase.LoadAssetAtPath<GameObject>(IdleFbxPath);
        GameObject runAsset = AssetDatabase.LoadAssetAtPath<GameObject>(RunFbxPath);
        if (idleAsset == null || runAsset == null)
        {
            Debug.LogError("Missing Mixamo FBX files in Assets/Models/Player/. Expected Ch46_nonPBR@Idle.fbx and Ch46_nonPBR@Running.fbx");
            return;
        }

        // 1. Configure FBX importers (Humanoid + Textures + Loop)
        ConfigureFbx(IdleFbxPath, null, true);
        Avatar idleAvatar = LoadAvatar(IdleFbxPath);
        ConfigureFbx(RunFbxPath, idleAvatar, false);

        // 2. Build AnimatorController with Idle & Running
        AnimatorController controller = BuildAnimatorController();

        // 3. Wire CharacterModel into PlayerRig.prefab
        GameObject rigRoot = PrefabUtility.LoadPrefabContents(PlayerRigPath);
        if (rigRoot == null)
        {
            Debug.LogError("Could not load " + PlayerRigPath);
            return;
        }

        Transform playerTransform = rigRoot.transform.Find("Player");
        if (playerTransform == null)
        {
            Debug.LogError("Could not find 'Player' child inside PlayerRig.");
            PrefabUtility.UnloadPrefabContents(rigRoot);
            return;
        }

        // Hide ONLY the Capsule MeshRenderer
        MeshRenderer capsuleRenderer = playerTransform.GetComponent<MeshRenderer>();
        if (capsuleRenderer != null)
            capsuleRenderer.enabled = false;

        Transform existingModel = playerTransform.Find(VisualChildName);
        if (existingModel != null)
            Object.DestroyImmediate(existingModel.gameObject);

        GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(idleAsset, playerTransform);
        model.name = VisualChildName;
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;
        model.transform.localScale = Vector3.one;

        foreach (Collider col in model.GetComponentsInChildren<Collider>(true))
            Object.DestroyImmediate(col);

        Animator anim = model.GetComponent<Animator>();
        if (anim == null) anim = model.AddComponent<Animator>();
        anim.runtimeAnimatorController = controller;
        anim.applyRootMotion = false;

        if (model.GetComponent<PlayerVisualAnimator>() == null)
            model.AddComponent<PlayerVisualAnimator>();

        // Fit inside CharacterController and align feet to bottom of CharacterController
        CharacterController cc = playerTransform.GetComponent<CharacterController>();
        Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
        if (cc != null && renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            if (bounds.size.y > 0.001f)
            {
                float targetHeight = cc.height * 0.92f;
                float scaleFactor = targetHeight / bounds.size.y;
                model.transform.localScale = Vector3.one * scaleFactor;

                bounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++)
                    bounds.Encapsulate(renderers[i].bounds);

                float ccBottomWorldY = playerTransform.position.y + cc.center.y - (cc.height * 0.5f);
                float offsetY = ccBottomWorldY - bounds.min.y;
                model.transform.position += new Vector3(0f, offsetY, 0f);
            }
        }

        PrefabUtility.SaveAsPrefabAsset(rigRoot, PlayerRigPath);
        PrefabUtility.UnloadPrefabContents(rigRoot);
        AssetDatabase.SaveAssets();

        Debug.Log("Success! Mixamo character applied to PlayerRig.prefab with Idle & Running animations.");
    }

    static void ConfigureFbx(string fbxPath, Avatar sourceAvatar, bool extractTextures)
    {
        ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
        if (importer == null) return;

        bool dirty = false;

        if (importer.animationType != ModelImporterAnimationType.Human)
        {
            importer.animationType = ModelImporterAnimationType.Human;
            dirty = true;
        }

        if (sourceAvatar != null && importer.sourceAvatar != sourceAvatar)
        {
            importer.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
            importer.sourceAvatar = sourceAvatar;
            dirty = true;
        }

        if (extractTextures)
        {
            if (!Directory.Exists(TexturesFolder))
                Directory.CreateDirectory(TexturesFolder);
            importer.ExtractTextures(TexturesFolder);
        }

        ModelImporterClipAnimation[] clips = importer.clipAnimations;
        if (clips == null || clips.Length == 0)
            clips = importer.defaultClipAnimations;

        if (clips != null && clips.Length > 0)
        {
            for (int i = 0; i < clips.Length; i++)
            {
                if (!clips[i].loopTime)
                {
                    clips[i].loopTime = true;
                    dirty = true;
                }
            }
            importer.clipAnimations = clips;
        }

        if (dirty)
            importer.SaveAndReimport();
    }

    static Avatar LoadAvatar(string fbxPath)
    {
        foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
        {
            if (obj is Avatar av) return av;
        }
        return null;
    }

    static AnimatorController BuildAnimatorController()
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
            controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

        // Clear existing parameters & states cleanly
        while (controller.parameters.Length > 0)
            controller.RemoveParameter(0);

        controller.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        foreach (ChildAnimatorState s in sm.states)
            sm.RemoveState(s.state);

        AnimationClip idleClip = LoadClip(IdleFbxPath);
        AnimationClip runClip = LoadClip(RunFbxPath);

        AnimatorState idleState = sm.AddState("Idle");
        idleState.motion = idleClip;
        sm.defaultState = idleState;

        AnimatorState runState = sm.AddState("Running");
        runState.motion = runClip;

        AnimatorStateTransition toRun = idleState.AddTransition(runState);
        toRun.AddCondition(AnimatorConditionMode.If, 0f, "IsMoving");
        toRun.hasExitTime = false;
        toRun.duration = 0.12f;

        AnimatorStateTransition toIdle = runState.AddTransition(idleState);
        toIdle.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsMoving");
        toIdle.hasExitTime = false;
        toIdle.duration = 0.12f;

        EditorUtility.SetDirty(controller);
        return controller;
    }

    static AnimationClip LoadClip(string fbxPath)
    {
        foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
        {
            if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                return clip;
        }
        return null;
    }
}
