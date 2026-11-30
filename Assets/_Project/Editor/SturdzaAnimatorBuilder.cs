using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Builds Sturdza's head animations into the app (Tools > The Arch of Time > Build Sturdza animator):
/// Models/Sturdza/Sturdza.controller with one state per clip of sturdza.fbx (Idle, the default, Talk, Listen, Think,
/// Nod; no transitions: SturdzaBust cross-fades between them), the Animator on the prefab's "Model" using it, and
/// SturdzaBust on the prefab's root. Run it again after a new sturdza.fbx.
/// </summary>
public static class SturdzaAnimatorBuilder
{
    const string ModelPath = "Assets/_Project/Models/Sturdza/sturdza.fbx";
    const string ControllerPath = "Assets/_Project/Models/Sturdza/Sturdza.controller";
    const string PrefabPath = "Assets/_Project/Models/Sturdza/Sturdza.prefab";
    static readonly string[] States = { "Idle", "Talk", "Listen", "Think", "Nod" };

    [MenuItem("Tools/The Arch of Time/Build Sturdza animator")]
    public static string Build()
    {
        var clips = new System.Collections.Generic.Dictionary<string, AnimationClip>();
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(ModelPath))
            if (asset is AnimationClip clip && !clip.name.StartsWith("__preview")) clips[clip.name] = clip;
        foreach (var name in States)
            if (!clips.ContainsKey(name)) return "Missing clip in sturdza.fbx: " + name;

        AssetDatabase.DeleteAsset(ControllerPath);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        var machine = controller.layers[0].stateMachine;
        foreach (var name in States)
        {
            var state = machine.AddState(name);
            state.motion = clips[name];
            state.writeDefaultValues = false;
            if (name == "Idle") machine.defaultState = state;
        }
        AssetDatabase.SaveAssets();

        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            var model = root.transform.Find("Model");
            if (model == null) return "Sturdza.prefab has no Model child";
            var animator = model.GetComponent<Animator>();
            if (animator == null) animator = model.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            if (root.GetComponent<SturdzaBust>() == null) root.AddComponent<SturdzaBust>();
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
        string report = "Sturdza animator: " + States.Length + " states, Animator on Model, SturdzaBust on the root.";
        Debug.Log(report);
        return report;
    }
}
