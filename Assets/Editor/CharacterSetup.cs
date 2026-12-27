#if UNITY_EDITOR
using UnityEditor;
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

        SerializedObject serialized = new SerializedObject(visual);
        serialized.FindProperty("characterPrefab").objectReferenceValue = model;
        serialized.FindProperty("animatorController").objectReferenceValue = controller;
        serialized.FindProperty("characterMaterial").objectReferenceValue = material;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        visual.EnsureBuilt();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }
}
#endif
