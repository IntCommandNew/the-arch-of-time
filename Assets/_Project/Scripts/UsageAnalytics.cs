using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// On App: starts Analytics at launch (if the user said yes) and sends the app's steps as screen views: each one
/// says which step came before and how long the user spent in it, so a step where people stay long, or after
/// which they leave, shows where the app is confusing. The mode, the language and the current step go with every
/// event (also with PostHog's own "Application Backgrounded", which tells where a visit ended).
/// In Iasi it also sends the guide's stages (no position yet, far, near, arrived) and, with the camera on, how the
/// academy or the piece appears (locating, resolving, shown, failed), each with the time spent in the one before.
/// Sends nothing without consent (Analytics checks it).
/// </summary>
public class UsageAnalytics : MonoBehaviour
{
    [Tooltip("The PostHog project (git-ignored asset; Tools > The Arch of Time > Write analytics settings).")]
    [SerializeField] AnalyticsSettings settings;
    [SerializeField] AppController app;
    [SerializeField] CityGuide guide;
    [SerializeField] CityContent cityContent;

    AppController.State step;
    float stepSince;
    bool hasStep;
    // In Iasi: the guide's stage and the camera's content status (null = not tracked now), and since when.
    CityGuide.Stage? guideStage;
    float guideStageSince;
    CityContent.Status? cityStatus;
    float cityStatusSince;

    void Awake()
    {
        if (settings == null)
            Debug.LogWarning("[Analytics] No settings asset: no usage data is sent from this build.", this);
        Analytics.Initialize(settings);
    }

    void OnEnable()
    {
        if (app != null) app.StateChanged += OnStateChanged;
        Localization.Changed += OnLanguageChanged;
        Analytics.ConsentChanged += OnConsentChanged;
        if (guide != null) guide.Changed += OnGuideChanged;
        if (cityContent != null) cityContent.Changed += OnCityContentChanged;
    }

    void OnDisable()
    {
        if (app != null) app.StateChanged -= OnStateChanged;
        Localization.Changed -= OnLanguageChanged;
        Analytics.ConsentChanged -= OnConsentChanged;
        if (guide != null) guide.Changed -= OnGuideChanged;
        if (cityContent != null) cityContent.Changed -= OnCityContentChanged;
    }

    void Start()
    {
        // The first step was entered before this subscribed (AppController.Start).
        if (app != null && !hasStep) OnStateChanged(app.Current);
    }

    void OnStateChanged(AppController.State next)
    {
        var properties = new Dictionary<string, object>();
        if (hasStep)
        {
            properties["previous_step"] = StepName(step);
            properties["seconds_in_previous"] = Mathf.Round((Time.unscaledTime - stepSince) * 10f) / 10f;
        }
        step = next;
        stepSince = Time.unscaledTime;
        hasStep = true;
        // A new visit to the guide / the camera starts its own count. Not reset on entering them: the guide and
        // the camera report their first stage while the app is still switching (before StateChanged).
        if (next != AppController.State.Guiding) guideStage = null;
        if (next != AppController.State.CityCamera) cityStatus = null;

        RegisterContext();
        Analytics.Screen(StepName(next), properties);
    }

    void OnLanguageChanged()
    {
        RegisterContext();
        Analytics.Capture("language_changed");
    }

    /// In Iasi, camera off: a new guide stage (where people wait for a position, or circle near the place).
    void OnGuideChanged()
    {
        if (app == null || app.Current != AppController.State.Guiding) return;
        var stage = guide.CurrentStage;
        if (guideStage == stage) return;
        var properties = Analytics.Props("stage", stage.ToString().ToLowerInvariant(),
            "stop", GameProgress.CurrentStop(GameMode.InCity));
        if (guideStage.HasValue)
        {
            properties["previous_stage"] = guideStage.Value.ToString().ToLowerInvariant();
            properties["seconds_in_previous"] = Analytics.SecondsSince(guideStageSince);
        }
        Analytics.Capture("guide_stage", properties);
        guideStage = stage;
        guideStageSince = Time.unscaledTime;
    }

    /// In Iasi, camera on: how long finding the place in the camera view takes, and whether it fails.
    void OnCityContentChanged()
    {
        if (app == null || app.Current != AppController.State.CityCamera) return;
        var status = cityContent.CurrentStatus;
        if (cityStatus == status || status == CityContent.Status.Idle) return;
        var properties = Analytics.Props("status", status.ToString().ToLowerInvariant(),
            "stop", GameProgress.CurrentStop(GameMode.InCity));
        if (cityStatus.HasValue)
        {
            properties["previous_status"] = cityStatus.Value.ToString().ToLowerInvariant();
            properties["seconds_in_previous"] = Analytics.SecondsSince(cityStatusSince);
        }
        Analytics.Capture("city_camera_status", properties);
        cityStatus = status;
        cityStatusSince = Time.unscaledTime;
    }

    /// A yes on the mode page: the page itself was opened before it, so it is sent now (its time counts from here).
    void OnConsentChanged(bool given)
    {
        if (!given || !hasStep) return;
        stepSince = Time.unscaledTime;
        RegisterContext();
        Analytics.Screen(StepName(step));
    }

    /// The context sent with every event from now on.
    void RegisterContext()
    {
        Analytics.Register("step", hasStep ? StepName(step) : "");
        Analytics.Register("language", Localization.Current == Language.Romanian ? "ro" : "en");
        if (app != null) Analytics.Register("mode", ModeName(app));
    }

    /// Going to the background may be the end of the visit: send what is queued while the app still runs.
    void OnApplicationPause(bool paused)
    {
        if (paused) Analytics.Flush();
    }

    // Names as they appear in PostHog: plain words, stable (don't rename them: older data keeps the old ones).
    static string StepName(AppController.State state) => state switch
    {
        AppController.State.ChoosingLanguage => "language",
        AppController.State.ChoosingSite => "places",
        AppController.State.ChoosingMode => "modes",
        AppController.State.Guiding => "in_iasi_guide",
        AppController.State.CityCamera => "in_iasi_camera",
        AppController.State.Starting => "starting",
        AppController.State.Blocked => "blocked",
        AppController.State.Scanning => "scanning",
        AppController.State.Placing => "placing",
        AppController.State.Adjusting => "adjusting",
        AppController.State.Exploring => "exploring",
        AppController.State.Asking => "asking",
        AppController.State.SessionEnded => "session_ended",
        _ => state.ToString(),
    };

    static string ModeName(AppController app)
    {
        if (app.Current == AppController.State.ChoosingLanguage || app.Current == AppController.State.ChoosingSite ||
            app.Current == AppController.State.ChoosingMode)
            return "none";
        if (app.AskMode) return "ask_sturdza";
        return app.Mode == GameMode.InCity ? "in_iasi" : "anywhere";
    }
}
