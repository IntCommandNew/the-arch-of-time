using UnityEngine;

/// <summary>
/// Where the Ask Sturdza server is and the token the app sends to it. The asset holding them
/// (Settings/AskServer.asset) is git-ignored, like every key: Tools > The Arch of Time > Write Ask server settings
/// fills it from the local keys folder. A build without it says that questions are not set up.
/// </summary>
public class AskServerSettings : ScriptableObject
{
    [Tooltip("The server's address, without /ask.")]
    public string url = "";

    [Tooltip("The app token (the app-token secret). Never log it.")]
    public string token = "";

    public bool IsSetUp => !string.IsNullOrWhiteSpace(url) && !string.IsNullOrWhiteSpace(token);
}
