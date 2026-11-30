using System.Collections.Generic;
using PostHogUnity;
using UnityEngine;

/// <summary>
/// Anonymous usage data (PostHog, EU cloud), only after the user said yes. The answer is saved here
/// (PlayerPrefs "Analytics.Consent"): PostHog's own opt-out is not remembered across launches, so PostHog is only
/// started when the answer is yes, and shut down when it changes to no.
/// What is sent: which screens are opened and for how long, the steps of the quest, and the app's own errors, with
/// the phone's model, the app's version, the mode and the language. Never the location, the questions asked to
/// Sturdza, or anything the camera sees. No session replay. The user is a random id, never a name.
/// Other scripts only call Capture / Register; when nothing may be sent, those calls do nothing.
/// </summary>
public static class Analytics
{
    const string ConsentKey = "Analytics.Consent"; // 1 yes, 0 no; missing = not asked yet

    /// <summary>Raised after the user answers (true = send).</summary>
    public static event System.Action<bool> ConsentChanged;

    static AnalyticsSettings settings;
    static bool started;

    /// <summary>The user was asked (and answered) whether usage data may be sent.</summary>
    public static bool ConsentAsked => PlayerPrefs.HasKey(ConsentKey);

    /// <summary>The user said yes.</summary>
    public static bool ConsentGiven => PlayerPrefs.GetInt(ConsentKey, 0) == 1;

    /// <summary>Events are sent (consent given, a key set up; in the Editor only if sendFromEditor).</summary>
    public static bool Sending => started;

    /// <summary>Called once at launch (UsageAnalytics). Starts PostHog if the user already said yes.</summary>
    public static void Initialize(AnalyticsSettings appSettings)
    {
        settings = appSettings;
        if (ConsentGiven) Start();
    }

    /// <summary>The user's answer (the first-launch card or the line on the mode page).</summary>
    public static void SetConsent(bool given)
    {
        PlayerPrefs.SetInt(ConsentKey, given ? 1 : 0);
        PlayerPrefs.Save();
        if (given)
        {
            Start();
            Capture("analytics_consent_given");
        }
        else
        {
            Stop();
        }
        ConsentChanged?.Invoke(given);
    }

    /// <summary>An event with optional properties (numbers, strings, booleans). Does nothing without consent.</summary>
    public static void Capture(string eventName, Dictionary<string, object> properties = null)
    {
        if (!ConsentGiven) return;
        LogInEditor(eventName, properties);
        if (started) PostHog.Capture(eventName, properties);
    }

    /// <summary>Properties from name / value pairs: Props("stop", 2, "correct", true).</summary>
    public static Dictionary<string, object> Props(params object[] pairs)
    {
        var properties = new Dictionary<string, object>();
        for (int i = 0; i + 1 < pairs.Length; i += 2) properties[(string)pairs[i]] = pairs[i + 1];
        return properties;
    }

    /// <summary>Seconds since a moment (Time.unscaledTime), to one decimal.</summary>
    public static float SecondsSince(float since) => Mathf.Round((Time.unscaledTime - since) * 10f) / 10f;

    /// <summary>A screen view (PostHog's paths follow these).</summary>
    public static void Screen(string screenName, Dictionary<string, object> properties = null)
    {
        if (!ConsentGiven) return;
        LogInEditor("$screen " + screenName, properties);
        if (started) PostHog.Screen(screenName, properties);
    }

    /// <summary>A property sent with every following event (mode, language, the current screen).</summary>
    public static void Register(string key, object value)
    {
        if (started) PostHog.Register(key, value);
    }

    /// <summary>Sends what is queued now (the app goes to the background; it may not come back).</summary>
    public static void Flush()
    {
        if (started) PostHog.Flush();
    }

    static void Start()
    {
        if (started || settings == null || !settings.IsSetUp) return;
#if UNITY_EDITOR
        if (!settings.sendFromEditor) return;
#endif
        PostHog.Setup(new PostHogConfig
        {
            ApiKey = settings.apiKey,
            Host = settings.host,
            CaptureApplicationLifecycleEvents = true, // opened / backgrounded: where a visit ends
            CaptureExceptions = true,                 // the app's own errors
            CaptureExceptionsInEditor = false,
            SessionReplay = false,                    // its screenshots would show the camera image
            PersonProfiles = PersonProfiles.Never,    // anonymous: events only, no person profiles
            PreloadFeatureFlags = false,              // no feature flags: no extra request at launch
            SendFeatureFlagEvent = false,
            LogLevel = PostHogLogLevel.Warning,
        });
        started = PostHog.IsInitialized;
        if (started)
            PostHog.Register("build", Debug.isDebugBuild ? "development" : "release");
        Debug.Log(started ? "[Analytics] Sending usage data." : "[Analytics] PostHog did not start.");
    }

    static void Stop()
    {
        if (!started) return;
        PostHog.OptOut(); // drops what is still queued
        PostHog.Shutdown();
        started = false;
        Debug.Log("[Analytics] Stopped: no usage data is sent.");
    }

    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    static void LogInEditor(string eventName, Dictionary<string, object> properties)
    {
        var text = new System.Text.StringBuilder("[Analytics] ").Append(eventName);
        if (properties != null)
            foreach (var pair in properties) text.Append(' ').Append(pair.Key).Append('=').Append(pair.Value);
        Debug.Log(text.ToString());
    }
}
