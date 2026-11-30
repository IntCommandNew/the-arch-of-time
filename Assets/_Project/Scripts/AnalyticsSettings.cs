using UnityEngine;

/// <summary>
/// The PostHog project the usage data goes to. The asset holding it (Settings/Analytics.asset) is git-ignored, like
/// every key: Tools > The Arch of Time > Write analytics settings fills it from the local keys folder. A build
/// without it sends nothing (the consent question is still asked, so the flow is the same).
/// </summary>
public class AnalyticsSettings : ScriptableObject
{
    [Tooltip("The PostHog project API key (phc_...). Never log it.")]
    public string apiKey = "";

    [Tooltip("PostHog's EU cloud: the data stays in the EU.")]
    public string host = "https://eu.i.posthog.com";

    [Tooltip("Editor only: send the events from Play mode too (off: they are only written to the Console).")]
    public bool sendFromEditor;

    public bool IsSetUp => !string.IsNullOrWhiteSpace(apiKey) && !string.IsNullOrWhiteSpace(host);
}
