#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class CharacterSetup
{
    static CharacterSetup()
    {
        EditorApplication.delayCall += AssignCharacterReferences;
        EditorSceneManager.sceneOpened += (scene, mode) => AssignCharacterReferences();
    }

    private static void AssignCharacterReferences()
    {
        if (Application.isPlaying) return;
        CharacterVisual visual = Object.FindFirstObjectByType<CharacterVisual>(FindObjectsInactive.Include);
        if (visual == null) return;

        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Characters/KenneyProtagonists/character-medium.fbx");
        RuntimeAnimatorController controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
            "Assets/Characters/KenneyProtagonists/PlayerAnimator.controller");
        Material material = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/Characters/KenneyProtagonists/CharacterMaterial.mat");
        if (model == null || controller == null || material == null) return;
        AssignAnimationClips(controller as AnimatorController);

        SerializedObject serialized = new SerializedObject(visual);
        serialized.FindProperty("characterPrefab").objectReferenceValue = model;
        serialized.FindProperty("animatorController").objectReferenceValue = controller;
        serialized.FindProperty("characterMaterial").objectReferenceValue = material;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        visual.EnsureBuilt();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    private static AnimationClip LoadClip(string path, bool loop)
    {
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            AnimationClip clip = asset as AnimationClip;
            if (clip == null || clip.name.StartsWith("__preview__")) continue;
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            return clip;
        }
        return null;
    }

    private static void AssignAnimationClips(AnimatorController controller)
    {
        if (controller == null || controller.layers.Length == 0) return;
        AnimationClip run = LoadClip("Assets/Characters/KenneyProtagonists/run.fbx", true);
        AnimationClip jump = LoadClip("Assets/Characters/KenneyProtagonists/jump.fbx", false);
        AnimationClip slide = LoadClip("Assets/Characters/KenneyProtagonists/crouch.fbx", true);
        foreach (ChildAnimatorState child in controller.layers[0].stateMachine.states)
        {
            if (child.state.name == "Run") child.state.motion = run;
            else if (child.state.name == "Jump") child.state.motion = jump;
            else if (child.state.name == "Slide") child.state.motion = slide;
        }
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
    }
}
#endif
