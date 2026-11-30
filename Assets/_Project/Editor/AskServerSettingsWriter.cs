using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Tools > The Arch of Time > Write Ask server settings: writes Settings/AskServer.asset (git-ignored) with the
/// server's address and the app token read from the local keys folder (~/.thearchoftime/app-token.txt), and links
/// it to the scene's AskClient. The token is never printed.
/// </summary>
public static class AskServerSettingsWriter
{
    const string AssetPath = "Assets/_Project/Settings/AskServer.asset";
    const string ServerUrl = "https://ask-sturdza-490806158715.europe-west1.run.app";

    [MenuItem("Tools/The Arch of Time/Write Ask server settings")]
    public static string Write()
    {
        string tokenFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".thearchoftime", "app-token.txt");
        if (!File.Exists(tokenFile)) return "No token file: " + tokenFile;
        string token = File.ReadAllText(tokenFile).Trim();
        if (token.Length == 0) return "The token file is empty.";

        var settings = AssetDatabase.LoadAssetAtPath<AskServerSettings>(AssetPath);
        if (settings == null)
        {
            settings = ScriptableObject.CreateInstance<AskServerSettings>();
            AssetDatabase.CreateAsset(settings, AssetPath);
        }
        settings.url = ServerUrl;
        settings.token = token;
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();

        var client = UnityEngine.Object.FindFirstObjectByType<AskClient>(FindObjectsInactive.Include);
        if (client == null) return $"Wrote {AssetPath} (token {token.Length} characters); no AskClient in the scene.";
        var serialized = new SerializedObject(client);
        serialized.FindProperty("settings").objectReferenceValue = settings;
        if (serialized.ApplyModifiedProperties())
        {
            EditorSceneManager.MarkSceneDirty(client.gameObject.scene);
            EditorSceneManager.SaveOpenScenes();
        }
        return $"Wrote {AssetPath} (token {token.Length} characters) and linked it to {client.name}'s AskClient.";
    }
}
