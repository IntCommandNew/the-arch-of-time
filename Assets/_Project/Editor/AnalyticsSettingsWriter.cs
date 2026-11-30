using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Tools > The Arch of Time > Write analytics settings: writes Settings/Analytics.asset (git-ignored) with the
/// PostHog project key read from the local keys folder (~/.thearchoftime/posthog-key.txt), and links it to the
/// scene's UsageAnalytics. The key is never printed.
/// </summary>
public static class AnalyticsSettingsWriter
{
    const string AssetPath = "Assets/_Project/Settings/Analytics.asset";

    [MenuItem("Tools/The Arch of Time/Write analytics settings")]
    public static string Write()
    {
        string keyFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".thearchoftime", "posthog-key.txt");
        if (!File.Exists(keyFile)) return "No key file: " + keyFile;
        string key = File.ReadAllText(keyFile).Trim();
        if (!key.StartsWith("phc_")) return "The key file does not hold a project key (phc_...).";

        var settings = AssetDatabase.LoadAssetAtPath<AnalyticsSettings>(AssetPath);
        if (settings == null)
        {
            settings = ScriptableObject.CreateInstance<AnalyticsSettings>();
            AssetDatabase.CreateAsset(settings, AssetPath);
        }
        settings.apiKey = key;
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();

        var usage = UnityEngine.Object.FindFirstObjectByType<UsageAnalytics>(FindObjectsInactive.Include);
        if (usage == null) return $"Wrote {AssetPath} (key {key.Length} characters); no UsageAnalytics in the scene.";
        var serialized = new SerializedObject(usage);
        serialized.FindProperty("settings").objectReferenceValue = settings;
        if (serialized.ApplyModifiedProperties())
        {
            EditorSceneManager.MarkSceneDirty(usage.gameObject.scene);
            EditorSceneManager.SaveOpenScenes();
        }
        return $"Wrote {AssetPath} (key {key.Length} characters) and linked it to {usage.name}'s UsageAnalytics.";
    }
}
