#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Imports the animation clips and builds the Animator Controller once, when the project is opened.
[InitializeOnLoad]
public static class CharacterSetup
{
    private const string Folder = "Assets/Resources/Character/";
    private const string ControllerPath = Folder + "PlayerAnimator.controller";

    static CharacterSetup()
    {
        EditorApplication.delayCall += () => Build(false);
    }

    [MenuItem("Tools/Rebuild Player Animator")]
    private static void Rebuild() => Build(true);

    private static void Build(bool force)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!force && AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null) return;

        AnimationClip run = ImportClip("run", true);
        AnimationClip jump = ImportClip("jump", false);
        AnimationClip slide = ImportClip("crouch", true);
        if (run == null || jump == null || slide == null)
        {
            Debug.LogError("CharacterSetup: animation clips not found in " + Folder);
            return;
        }

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Sliding", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState runState = machine.AddState("Run");
        AnimatorState jumpState = machine.AddState("Jump");
        AnimatorState slideState = machine.AddState("Slide");
        runState.motion = run;
        jumpState.motion = jump;
        slideState.motion = slide;
        machine.defaultState = runState;

        Link(runState, jumpState, AnimatorConditionMode.If, "Jump");
        Link(slideState, jumpState, AnimatorConditionMode.If, "Jump");
        Link(runState, slideState, AnimatorConditionMode.If, "Sliding");
        Link(jumpState, runState, AnimatorConditionMode.If, "Grounded");
        Link(slideState, runState, AnimatorConditionMode.IfNot, "Sliding");
        AssetDatabase.SaveAssets();
    }

    private static void Link(AnimatorState from, AnimatorState to, AnimatorConditionMode mode, string parameter)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.duration = 0.08f;
        transition.AddCondition(mode, 0f, parameter);
    }

    private static AnimationClip ImportClip(string name, bool loop)
    {
        string path = Folder + name + ".fbx";
        ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer == null) return null;

        // preserveHierarchy keeps the "Root/..." bone paths identical to the character model.
        importer.animationType = ModelImporterAnimationType.Generic;
        importer.preserveHierarchy = true;
        // The FBX also contains a static "Targeting Pose" take, which must be skipped.
        ModelImporterClipAnimation[] clips = importer.defaultClipAnimations
            .Where(c => !c.takeName.Contains("Targeting")).ToArray();
        foreach (ModelImporterClipAnimation clip in clips) clip.loopTime = loop;
        importer.clipAnimations = clips;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
            .FirstOrDefault(c => !c.name.StartsWith("__preview__") && !c.name.Contains("Targeting"));
    }
}
#endif
