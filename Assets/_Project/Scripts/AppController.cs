using System;
using UnityEngine;

/// <summary>
/// The app's state machine: decides which state the app is in and keeps the UI in sync.
/// Scripts report to it (startup gate, placement, adjusting, arch pieces), and it tells AppUI
/// what to show. AppUI and the AR scripts never talk to each other directly. The quest's story (greeting,
/// riddles, knowledge, quiz, seals, finale) is QuestFlow's: it runs while the user is in a "play area"
/// (Exploring; In Iasi the camera at the quest's place, its content shown).
///
/// States: ChoosingLanguage (first launch only) -> ChoosingSite (every launch: the university's historic places; the
///         nearest open one not completed is suggested) -> the academy -> ChoosingMode; "All places" -> ChoosingSite;
///         ChoosingMode -> "In Iasi" -> Starting (location only) -> (Blocked) -> Guiding (camera off, to the
///         quest's current place: the academy, a stop's piece, the academy again for the finale) ->
///         ("Open the camera" at the place) -> Starting (camera) -> (Blocked) -> CityCamera -> (QuestFlow:
///         "Start walking") Guiding ...; "Modes" (Guiding) -> ChoosingMode. The AR session is paused while
///         the guide (camera off) is shown.
///         ChoosingMode -> "Anywhere" -> Starting -> (Blocked) -> Scanning;
///         Scanning <-> Placing -> Adjusting -> ("Done") Exploring <-> ("Edit") Adjusting;
///         "Place again" (Adjusting) -> Scanning; "Modes" (Scanning, Placing, Exploring) -> ChoosingMode;
///         ChoosingMode -> "Ask Sturdza" (open once a mode is complete) -> Starting -> (Blocked) -> Scanning <->
///         Placing (the bust) -> Adjusting -> ("Done") Asking <-> ("Edit") Adjusting; "Modes" -> ChoosingMode.
///         SessionEnded (final) if a permission is revoked.
/// Nothing about the placement is saved: the academy is placed again each time. Only the quest's progress is
/// saved, separately for each mode (GameProgress). In Iasi the academy and the pieces are at fixed places
/// (CityTargets, authored with Geospatial Creator).
/// </summary>
public class AppController : MonoBehaviour
{
    public enum State
    {
        ChoosingLanguage, // the first launch: choose the language
        ChoosingSite,     // choose a historic place of the university (only the academy is open so far)
        ChoosingMode,     // choose how to play
        Guiding,          // In Iasi: walking to the quest's current place, camera off
        CityCamera,       // In Iasi: at the place, camera on: locating, then the academy or a piece
        Starting,         // permissions / ARCore checks
        Blocked,          // AR can't run yet; the user must act
        Scanning,         // AR running, no ground under the reticle yet
        Placing,          // ground under the reticle: "Place here" is enabled
        Adjusting,        // the model is placed: move / turn / size / height
        Exploring,        // placement confirmed: the quest goes on around it; Edit
        Asking,           // Ask Sturdza: the bust is placed; questions and answers; Edit
        SessionEnded,     // a permission was revoked: AR stopped, only "Close app" is left
    }

    [SerializeField] ARStartupGate startupGate;
    [SerializeField] PlacementController placement;
    [SerializeField] AdjustController adjust;
    [SerializeField] DepthOcclusion occlusion;
    [SerializeField] FootprintOutline footprint;
    [Tooltip("The arch by the academy (its state follows the mode's progress; its outline shows while adjusting).")]
    [SerializeField] ArchModel archModel;
    [SerializeField] NearFade modelFade;
    [SerializeField] ArchPieces pieces;
    [SerializeField] AppUI ui;
    [SerializeField] QuestFlow quest;
    [Tooltip("Ask Sturdza: sends the questions to the server.")]
    [SerializeField] AskClient askClient;
    [Tooltip("Ask Sturdza: records the spoken questions (Hold to ask).")]
    [SerializeField] AskRecorder askRecorder;
    [Tooltip("Ask Sturdza: plays his spoken answers.")]
    [SerializeField] AskVoice askVoice;
    [Tooltip("The narrator: its voice switch is the app's (on / off everywhere).")]
    [SerializeField] Narrator narrator;
    [Tooltip("The \"Then & Now\" photo, offered once the mode's quest is complete.")]
    [SerializeField] PhotoCapture photo;
    [Tooltip("Lays out the Then & Now print from the photo and the engraving.")]
    [SerializeField] PhotoPrint photoPrint;
    [Tooltip("The places screen's suggestion: the nearest open place not completed (asks for location there).")]
    [SerializeField] SiteSuggester siteSuggester;

    [Header("In Iasi")]
    [SerializeField] CityTargets cityTargets;
    [SerializeField] CityGuide guide;
    [SerializeField] CityContent cityContent;
    [Tooltip("The fake ground and sky around the academy (a switch at the academy; off at every launch).")]
    [SerializeField] Backdrop backdrop;

#pragma warning disable 0414 // read only in the Editor
    [Tooltip("Editor only: Ask Sturdza is open even before a mode is complete (for Play-mode tests).")]
    [SerializeField] bool askOpenInEditor = true;
#pragma warning restore 0414

    [Tooltip("See-through while adjusting, until the user switches it off (remembered for the session, for the " +
             "academy and the bust separately).")]
    [SerializeField] bool seeThroughWhileAdjusting = true;
    bool? seeThroughAcademy, seeThroughBust; // the user's choice per model (user, 14 Dec 2026: they were linked)

    bool SeeThroughWanted => (AskMode ? seeThroughBust : seeThroughAcademy) ?? seeThroughWhileAdjusting;

    string pendingExploreHint;   // a text's key, shown once on the explore / In Iasi screen (e.g. "Changes discarded")
    float pendingHintUntil;
    bool editing;                // Adjusting came from "Edit" (not from a new placement): "Cancel" can undo it
    bool questInCamera;          // In Iasi: QuestFlow was started for this camera visit
    bool makingPrint;            // the Then & Now print is being laid out
    Texture2D printShown;        // the Then & Now print on the screen (owned here), or null
    string printSavedAt;         // where the print on the screen was saved (content:// on Android), or null
    int printCount;              // tells a finished save which print it belongs to

    const float PendingHintSeconds = 2.5f;
    const float TurnToAcademySeconds = 4f; // a full sentence to read

    // Usage data: buttons used while adjusting, when a question was sent.
    int adjustCommands;
    float askSentAt;
    string askInput;

    int cityTarget = -1;         // In Iasi: index in cityTargets.targets of the quest's current place
    bool cityCameraWanted;       // In Iasi: the startup gate was asked for the camera (not only location)
#pragma warning disable 0414 // read only on the phone (no walking away in the Editor)
    float farSince = -1f;        // In Iasi, camera on: when the user went beyond the leave radius
#pragma warning restore 0414
    const float WalkedAwaySeconds = 3f;
    int usualSleepTimeout;       // the screen's, off the guide (read in Start)
    float walkedAwayNoteUntil;   // the guide says why the camera closed, for a moment
    const float WalkedAwayNoteSeconds = 6f;

    public State Current { get; private set; } = State.ChoosingMode;

    /// <summary>The mode being played.</summary>
    public GameMode Mode { get; private set; } = GameMode.Free;

    /// <summary>Ask Sturdza is being played (the bust instead of the academy; no quest).</summary>
    public bool AskMode { get; private set; }

    // Ask Sturdza: what the slip shows (kept through Edit; cleared when the mode is chosen again).
    bool askTyping;
    string askQuestion, askAnswer;
    string askMessage;           // a text's key (the words follow the language), as askVoiceNote
    // The example questions: the pool (ask.q1 ... ask.q8), the ones already asked, and what he offers after
    // "no information" (the server's suggestion).
    const int AskPoolSize = 8;
    readonly System.Collections.Generic.HashSet<int> askedExamples = new();
    string askSuggestion;
    // His voice for the answer shown: its language, whether his voice speaks it, whether it was asked for, and the
    // note under the answer (no voice for this language / not available now).
    string askAnswerLanguage, askVoiceNote;
    bool askAnswerHasVoice, askVoiceAsked;

    /// <summary>
    /// Ask Sturdza: what his bust does while he isn't speaking: listens while the visitor asks (types or holds to
    /// ask), thinks while the answer or his voice is on its way.
    /// </summary>
    public SturdzaBust.Cue SturdzaCue =>
        Current != State.Asking ? SturdzaBust.Cue.Quiet
        : askTyping || (askRecorder != null && askRecorder.IsRecording) ? SturdzaBust.Cue.Listening
        : askClient != null && (askClient.IsAsking || askClient.IsFetchingVoice) ? SturdzaBust.Cue.Thinking
        : SturdzaBust.Cue.Quiet;

    /// <summary>Ask Sturdza opens once one of the two modes is complete.</summary>
    bool AskOpen
    {
        get
        {
#if UNITY_EDITOR
            if (askOpenInEditor) return true;
#endif
            return GameProgress.Phase(GameMode.InCity) == QuestPhase.Done ||
                   GameProgress.Phase(GameMode.Free) == QuestPhase.Done;
        }
    }

    /// <summary>Raised when the state changes (not when the same state is refreshed).</summary>
    public event Action<State> StateChanged;

    void OnEnable()
    {
        UnityEngine.InputSystem.InputSystem.onEvent += OnInputEvent;
        // Subscribe in OnEnable: the gate may report its first status in its own Start.
        if (startupGate != null)
        {
            startupGate.StatusChanged += OnGateStatusChanged;
            startupGate.SessionInvalidated += ClearSession;
        }
        if (placement != null)
        {
            placement.GroundChanged += OnGroundChanged;
            placement.Placed += OnPlaced;
            placement.PlaceFailed += OnPlaceFailed;
        }
        if (adjust != null) adjust.Changed += RefreshAdjustPanel;
        if (askRecorder != null) askRecorder.PermissionChanged += OnMicPermissionChanged;
        if (photo != null) photo.Taken += OnPhotoTaken;
        if (occlusion != null) occlusion.Changed += RefreshOcclusionButton;
        if (pieces != null) pieces.Changed += RefreshPlayPanels;
        if (guide != null) guide.Changed += RefreshGuide;
        if (guide != null) guide.HeadingChanged += TurnGuideNeedle;
        if (guide != null) guide.Reached += OnGuideReached;
        if (cityContent != null) cityContent.Changed += OnCityContentChanged;
        if (siteSuggester != null) siteSuggester.Changed += OnSuggestionChanged;
        if (quest != null)
        {
            quest.Changed += RefreshPlayPanels;
            quest.WalkRequested += OnWalkRequested;
            quest.StartedOver += OnQuestStartedOver;
            quest.PhotoRequested += OnPhotoRequested;
        }
        if (ui != null)
        {
            ui.LanguageChosen += OnLanguageChosen;
            ui.LanguageContinueClicked += OnLanguageContinue;
            ui.DeveloperCompleteClicked += OnDeveloperComplete;
            ui.LanguageChanged += OnLanguageChanged;
            ui.SiteChosen += OnSiteChosen;
            ui.AllSitesClicked += OnAllSitesClicked;
            ui.SettingsOpened += OnSettingsOpened;
            ui.PermissionContinueClicked += OnPermissionContinue;
            ui.PermissionBackClicked += OnPermissionBack;
            ui.VoiceSwitchChosen += OnVoiceSwitchChosen;
            ui.ModeChosen += OnModeChosen;
            ui.AskChosen += OnAskChosen;
            ui.AskEditClicked += OnEditClicked;
            ui.AskTypeClicked += OnAskTypeClicked;
            ui.AskHoldStarted += OnAskHoldStarted;
            ui.AskVoiceClicked += OnAskVoiceClicked;
            ui.AskHoldEnded += OnAskHoldEnded;
            ui.AskSendClicked += OnAskSendClicked;
            ui.AskChipClicked += OnAskChipClicked;
            ui.AskCancelInputClicked += OnAskCancelInputClicked;
            ui.OpenCameraClicked += OnOpenCameraClicked;
            ui.ShowAnswerClicked += OnShowAnswerClicked;
            ui.OpenMapAppClicked += OnOpenMapAppClicked;
            ui.CityARRetryClicked += OnCityARRetryClicked;
            ui.CityARActionClicked += OnQuestActionClicked;
            ui.CityCollectClicked += OnCollectClicked;
            ui.RetryClicked += OnRetryClicked;
            ui.OpenSettingsClicked += OnOpenSettingsClicked;
            ui.CloseClicked += OnCloseClicked;
            ui.PlaceClicked += OnPlaceClicked;
            ui.ScanViewTapped += OnScanViewTapped;
            ui.CoachClosed += OnCoachClosed;
            ui.HowToClicked += OnHowToClicked;
            ui.GesturesCoachClosed += OnGesturesCoachClosed;
            ui.AdjustHelpClicked += OnAdjustHelpClicked;
            ui.PlaceAgainClicked += OnPlaceAgainClicked;
            ui.AdjustCommandIssued += OnAdjustCommand;
            ui.DoneClicked += OnDoneClicked;
            ui.SeeThroughChosen += OnSeeThroughChosen;
            ui.AdjustFineSwitched += OnAdjustFineSwitched;
            ui.AdjustHidden += OnAdjustHidden;
            ui.CancelEditClicked += OnCancelEditClicked;
            ui.EditClicked += OnEditClicked;
            ui.ExploreActionClicked += OnQuestActionClicked;
            ui.CollectPieceClicked += OnCollectClicked;
            ui.MenuClicked += OnMenuClicked;
            ui.MenuProgressClicked += OnProgressClicked;
            ui.OcclusionChosen += OnOcclusionChosen;
            ui.BackdropChosen += OnBackdropChosen;
            ui.LeaveModeClicked += OnLeaveModeClicked;
            ui.LeaveModeAnswered += OnLeaveModeAnswered;
            ui.AnalyticsConsentChosen += OnAnalyticsConsentChosen;
            ui.PhotoCloseClicked += ClosePhotoPreview;
            ui.PhotoShareClicked += OnPhotoShareClicked;
        }
    }

    void OnDisable()
    {
        UnityEngine.InputSystem.InputSystem.onEvent -= OnInputEvent;
        if (startupGate != null)
        {
            startupGate.StatusChanged -= OnGateStatusChanged;
            startupGate.SessionInvalidated -= ClearSession;
        }
        if (placement != null)
        {
            placement.GroundChanged -= OnGroundChanged;
            placement.Placed -= OnPlaced;
            placement.PlaceFailed -= OnPlaceFailed;
        }
        if (adjust != null) adjust.Changed -= RefreshAdjustPanel;
        if (askRecorder != null) askRecorder.PermissionChanged -= OnMicPermissionChanged;
        if (photo != null) photo.Taken -= OnPhotoTaken;
        if (occlusion != null) occlusion.Changed -= RefreshOcclusionButton;
        if (pieces != null) pieces.Changed -= RefreshPlayPanels;
        if (guide != null) guide.Changed -= RefreshGuide;
        if (guide != null) guide.HeadingChanged -= TurnGuideNeedle;
        if (guide != null) guide.Reached -= OnGuideReached;
        if (cityContent != null) cityContent.Changed -= OnCityContentChanged;
        if (siteSuggester != null) siteSuggester.Changed -= OnSuggestionChanged;
        if (quest != null)
        {
            quest.Changed -= RefreshPlayPanels;
            quest.WalkRequested -= OnWalkRequested;
            quest.StartedOver -= OnQuestStartedOver;
            quest.PhotoRequested -= OnPhotoRequested;
        }
        if (ui != null)
        {
            ui.LanguageChosen -= OnLanguageChosen;
            ui.LanguageContinueClicked -= OnLanguageContinue;
            ui.DeveloperCompleteClicked -= OnDeveloperComplete;
            ui.LanguageChanged -= OnLanguageChanged;
            ui.SiteChosen -= OnSiteChosen;
            ui.AllSitesClicked -= OnAllSitesClicked;
            ui.SettingsOpened -= OnSettingsOpened;
            ui.PermissionContinueClicked -= OnPermissionContinue;
            ui.PermissionBackClicked -= OnPermissionBack;
            ui.VoiceSwitchChosen -= OnVoiceSwitchChosen;
            ui.ModeChosen -= OnModeChosen;
            ui.AskChosen -= OnAskChosen;
            ui.AskEditClicked -= OnEditClicked;
            ui.AskTypeClicked -= OnAskTypeClicked;
            ui.AskHoldStarted -= OnAskHoldStarted;
            ui.AskVoiceClicked -= OnAskVoiceClicked;
            ui.AskHoldEnded -= OnAskHoldEnded;
            ui.AskSendClicked -= OnAskSendClicked;
            ui.AskChipClicked -= OnAskChipClicked;
            ui.AskCancelInputClicked -= OnAskCancelInputClicked;
            ui.OpenCameraClicked -= OnOpenCameraClicked;
            ui.ShowAnswerClicked -= OnShowAnswerClicked;
            ui.OpenMapAppClicked -= OnOpenMapAppClicked;
            ui.CityARRetryClicked -= OnCityARRetryClicked;
            ui.CityARActionClicked -= OnQuestActionClicked;
            ui.CityCollectClicked -= OnCollectClicked;
            ui.RetryClicked -= OnRetryClicked;
            ui.OpenSettingsClicked -= OnOpenSettingsClicked;
            ui.CloseClicked -= OnCloseClicked;
            ui.PlaceClicked -= OnPlaceClicked;
            ui.ScanViewTapped -= OnScanViewTapped;
            ui.CoachClosed -= OnCoachClosed;
            ui.HowToClicked -= OnHowToClicked;
            ui.GesturesCoachClosed -= OnGesturesCoachClosed;
            ui.AdjustHelpClicked -= OnAdjustHelpClicked;
            ui.PlaceAgainClicked -= OnPlaceAgainClicked;
            ui.AdjustCommandIssued -= OnAdjustCommand;
            ui.DoneClicked -= OnDoneClicked;
            ui.SeeThroughChosen -= OnSeeThroughChosen;
            ui.AdjustFineSwitched -= OnAdjustFineSwitched;
            ui.AdjustHidden -= OnAdjustHidden;
            ui.CancelEditClicked -= OnCancelEditClicked;
            ui.EditClicked -= OnEditClicked;
            ui.ExploreActionClicked -= OnQuestActionClicked;
            ui.CollectPieceClicked -= OnCollectClicked;
            ui.MenuClicked -= OnMenuClicked;
            ui.MenuProgressClicked -= OnProgressClicked;
            ui.OcclusionChosen -= OnOcclusionChosen;
            ui.BackdropChosen -= OnBackdropChosen;
            ui.LeaveModeClicked -= OnLeaveModeClicked;
            ui.LeaveModeAnswered -= OnLeaveModeAnswered;
            ui.AnalyticsConsentChosen -= OnAnalyticsConsentChosen;
            ui.PhotoCloseClicked -= ClosePhotoPreview;
            ui.PhotoShareClicked -= OnPhotoShareClicked;
        }
    }

    void Start()
    {
        usualSleepTimeout = Screen.sleepTimeout;
        if (startupGate == null || placement == null || adjust == null || occlusion == null || pieces == null ||
            ui == null || quest == null || cityTargets == null || guide == null || cityContent == null)
        {
            Debug.LogError("[AppController] Assign the ARStartupGate, PlacementController, AdjustController, " +
                           "DepthOcclusion, ArchPieces, AppUI, QuestFlow, CityTargets, CityGuide and CityContent.",
                           this);
            enabled = false;
            return;
        }
        ui.SetScaleRange(adjust.MinScale, adjust.MaxScale);
        EnterState(Localization.HasChosen ? State.ChoosingSite : State.ChoosingLanguage);
    }

    void Update()
    {
        // "Tap the ring" after a tap beside it goes back to the usual line.
        if (scanHintResetAt > 0f && Time.unscaledTime >= scanHintResetAt)
        {
            scanHintResetAt = -1f;
            if (Current == State.Placing) ui.SetScanHint(Localization.Ui("scan.aim"));
        }

        UpdateScanTips();

        // The phone's back button, caught in OnInputEvent.
        if (backQueued)
        {
            backQueued = false;
            OnBackPressed();
        }

        // A spoken question stops by itself at its longest length, as if released.
        if (askRecorder != null && askRecorder.ReachedMax) OnAskHoldEnded();

        // A one-off explore hint ("Changes discarded") gives way to the quest's hint after a moment.
        if (pendingExploreHint != null && Time.unscaledTime >= pendingHintUntil)
        {
            pendingExploreHint = null;
            RefreshPlayPanels();
        }
    }

    // Back button
    bool backQueued, escapeDown;

    /// <summary>
    /// Android sends the back button as Escape. Read from the input events themselves: on Android the press and
    /// the release can come in the same frame, so the key's state (wasPressedThisFrame) can miss it.
    /// </summary>
    void OnInputEvent(UnityEngine.InputSystem.LowLevel.InputEventPtr e, UnityEngine.InputSystem.InputDevice device)
    {
        if (!(device is UnityEngine.InputSystem.Keyboard keyboard)) return;
        if (!e.IsA<UnityEngine.InputSystem.LowLevel.StateEvent>() &&
            !e.IsA<UnityEngine.InputSystem.LowLevel.DeltaStateEvent>()) return;
        if (!UnityEngine.InputSystem.InputControlExtensions.ReadValueFromEvent(keyboard.escapeKey, e, out float value))
            return; // this event doesn't carry the Escape key
        bool down = value > 0.5f;
        if (down && !escapeDown) backQueued = true; // a new press (not the key held down)
        escapeDown = down;
    }

    /// <summary>
    /// The phone's back button: the top-most open layer closes first (AppUI presses its own back button), else
    /// the screen goes back one logical step. A mode with something placed or a walk going asks before leaving.
    /// </summary>
    void OnBackPressed()
    {
        if (ui.PressBack())
        {
            Debug.Log($"[AppController] Back: a layer over {Current}.");
            return;
        }
        Debug.Log($"[AppController] Back: {Current}.");
        // SessionEnded is left out: "Close app" is the only way out.
        switch (Current)
        {
            case State.ChoosingLanguage:
            case State.ChoosingSite:
                MoveAppToBack(); // a first page: like Android's own home screens, the app goes to the background
                break;

            case State.ChoosingMode:
                OnAllSitesClicked();
                break;

            case State.Starting:
            case State.Blocked:
            case State.Scanning:
            case State.Placing:
                // Nothing is placed yet: back to the modes page without a question.
                if (Mode == GameMode.InCity && !AskMode) guide.StopLocation();
                placement.Clear();
                EnterState(State.ChoosingMode);
                break;

            case State.Adjusting:
                if (editing) OnCancelEditClicked();
                else OnPlaceAgainClicked();
                break;

            case State.Guiding:
            case State.CityCamera:
            case State.Exploring:
            case State.Asking:
                OnLeaveModeClicked();
                break;
        }
    }

    /// Puts the app in the background as it is (it is not closed).
    static void MoveAppToBack()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            activity.Call<bool>("moveTaskToBack", true);
#endif
    }

    // Language
    /// The language screen (first launch) or the language line on the mode screen.
    void OnLanguageChosen(Language language)
    {
        // The first page (its words follow at once; Continue goes on), or the settings page (over any screen:
        // every screen redraws its texts).
        if (Current == State.ChoosingLanguage || ui.IsSettingsOpen) Localization.Set(language);
    }

    /// The About page's developer entry (for testing): both modes completed perfectly, so Ask Sturdza opens; only
    /// from the places or the modes page. The page under the settings shows it at once.
    void OnDeveloperComplete()
    {
        if (!ui.DeveloperProgressAllowed) return; // never under a running quest
        GameProgress.CompletePerfectly(GameMode.InCity);
        GameProgress.CompletePerfectly(GameMode.Free);
        Debug.Log("[AppController] Developer: both modes completed perfectly.");
        if (Current == State.ChoosingMode) RefreshModeScreen();
        else if (Current == State.ChoosingSite) RefreshSitesScreen();
        ui.ShowDeveloperNote("about.devDone");
    }

    /// Continue on the first page: the language shown there (the phone's, if none was tapped) is kept.
    void OnLanguageContinue()
    {
        if (Current != State.ChoosingLanguage) return;
        Localization.Set(Localization.Current);
        EnterState(State.ChoosingSite);
    }

    /// The static texts changed by themselves; the ones made here are made again.
    void OnLanguageChanged()
    {
        switch (Current)
        {
            case State.ChoosingSite: RefreshSitesScreen(); break;
            case State.ChoosingMode: RefreshModeScreen(); break;
            case State.Guiding: RefreshGuide(); break;
            case State.Starting: ui.SetStartingDetail(startupGate.Detail); break;
            case State.Blocked:
            case State.SessionEnded: ShowBlocked(startupGate); break;
            case State.Scanning: ui.SetScanHint(Localization.Ui("scan.hint")); break;
            case State.Placing: ui.SetScanHint(Localization.Ui("scan.aim")); break;
            case State.Adjusting:
                RefreshAdjustPanel();
                break;
            case State.Exploring:
            case State.CityCamera:
                RefreshOcclusionButton();
                RefreshPlayPanels();
                break;
            case State.Asking:
                RefreshAskPanel();
                break;
        }
        if (ui.IsMenuOpen) ShowMenu(); // its title and main button are made here
    }

    // Places
    void OnSiteChosen(Site site)
    {
        if (Current != State.ChoosingSite || !IsSiteOpen(site)) return;
        bool suggested = siteSuggester != null &&
                         siteSuggester.TrySuggest(IsSiteOpen, IsSiteCompleted, out Site suggestion) &&
                         suggestion == site;
        // Never the position or a distance: only which place, and whether it was the suggested one.
        Analytics.Capture("site_chosen", Analytics.Props("site", SiteName(site), "suggested", suggested,
            "located", siteSuggester != null && siteSuggester.HasPosition));
        EnterState(State.ChoosingMode); // the academy's modes (the only place open so far)
    }

    /// The settings page's voice switch: the same switch as the one under an Ask Sturdza answer.
    void OnVoiceSwitchChosen(bool on)
    {
        if (narrator == null || narrator.On == on) return;
        narrator.On = on;
        if (!on) askVoice?.Pause();
        else if (Current == State.Asking && (askVoice == null || !askVoice.Resume()) &&
                 askAnswerHasVoice && !askVoiceAsked) FetchAskVoice();
        ui.MarkVoice(on);
        if (Current == State.Asking) RefreshAskPanel();
    }

    void OnSettingsOpened()
    {
        ui.MarkVoice(VoiceOn);
        ui.MarkAnalyticsConsent(Analytics.ConsentAsked, Analytics.ConsentGiven);
        Analytics.Capture("settings_opened");
    }

    void OnAllSitesClicked()
    {
        if (Current == State.ChoosingMode) EnterState(State.ChoosingSite);
    }

    void OnSuggestionChanged()
    {
        if (Current == State.ChoosingSite) RefreshSitesScreen();
    }

    static bool IsSiteOpen(Site site) => site == Site.Academy;

    /// A place is completed when all its quests are: for the academy, both In Iasi and Anywhere.
    static bool IsSiteCompleted(Site site) =>
        site == Site.Academy &&
        GameProgress.Phase(GameMode.InCity) == QuestPhase.Done &&
        GameProgress.Phase(GameMode.Free) == QuestPhase.Done;

    static string SiteName(Site site) => site switch
    {
        Site.LaBalena => "la_balena",
        Site.FirstHome => "first_home",
        _ => "academy",
    };

    /// The places page says how far the suggested place is only within this many metres (50 km).
    const double MaxSuggestionDistance = 50000;

    void RefreshSitesScreen()
    {
        Site suggestion = Site.Academy;
        bool hasSuggestion = siteSuggester != null &&
                             siteSuggester.TrySuggest(IsSiteOpen, IsSiteCompleted, out suggestion);
        bool locating = siteSuggester != null && siteSuggester.Locating;
        foreach (Site site in Enum.GetValues(typeof(Site)))
        {
            bool open = IsSiteOpen(site);
            bool suggested = open && hasSuggestion && !locating && suggestion == site;
            string status;
            if (!open) status = Localization.Ui("site.inTheWorks");
            else if (suggested)
            {
                // The distance only while it helps (within the city's reach): far away, just the suggestion (F27).
                double metres = siteSuggester.DistanceTo(site);
                status = double.IsNaN(metres) || metres > MaxSuggestionDistance
                    ? Localization.Ui("site.suggested")
                    : Localization.Ui("site.suggestedAway", GeoMath.FormatDistance(metres));
            }
            else if (IsSiteCompleted(site)) status = Localization.Ui("site.complete");
            else status = "";
            ui.SetSiteEntry(site, open, status, suggested);
        }
        ui.SetSitesNote(locating ? Localization.Ui("site.locating") : "");
    }

    // Modes
    void OnModeChosen(GameMode mode)
    {
        if (Current != State.ChoosingMode) return;
        AskMode = false;
        placement.SetKind(PlacementController.PlacedKind.Academy);
        Mode = mode;
        quest.NewVisit();
        if (archModel != null) archModel.SetMode(mode);
        occlusion.SetCityMode(mode == GameMode.InCity); // In Iasi: hidden by buildings (Streetscape)
        if (backdrop != null) backdrop.SetAllowed(mode == GameMode.InCity);
        if (mode == GameMode.InCity)
        {
            cityCameraWanted = false;
            if (startupGate.ARStarted || startupGate.CurrentStatus == ARStartupGate.Status.LocationReady)
            {
                EnterState(State.Guiding);
                return;
            }
            EnterState(State.Starting);
            BeginGate(true, State.ChoosingMode); // location only; reports through OnGateStatusChanged
            return;
        }

        if (startupGate.ARStarted)
        {
            EnterState(State.Scanning);
            return;
        }
        EnterState(State.Starting);
        // Begin(), not Retry(): after "In Iasi" the gate was started for location only, and a retry would
        // stop there again (no camera, stuck on "Starting the camera"). Begin() asks for AR.
        BeginGate(false, State.ChoosingMode); // reports through OnGateStatusChanged
    }

    /// Ask Sturdza: the bust is placed like the academy in "Anywhere" (scan, place, adjust), then the questions.
    void OnAskChosen()
    {
        if (Current != State.ChoosingMode || !AskOpen) return;
        AskMode = true;
        askTyping = false;
        askQuestion = askAnswer = askMessage = null;
        askAnswerLanguage = askVoiceNote = null;
        askAnswerHasVoice = askVoiceAsked = false;
        askSuggestion = null;
        askedExamples.Clear();
        placement.SetKind(PlacementController.PlacedKind.Sturdza);
        occlusion.SetCityMode(false);
        if (backdrop != null) backdrop.SetAllowed(false);
        // The server sleeps when unused: wake it now (it also warms Claude's cache), ready when the bust is placed.
        if (askClient != null) askClient.Wake();
        if (startupGate.ARStarted)
        {
            EnterState(State.Scanning);
            return;
        }
        EnterState(State.Starting);
        BeginGate(false, State.ChoosingMode); // camera + location, like "Anywhere"
    }

    // Ask Sturdza: questions and answers
    void OnAskTypeClicked()
    {
        if (Current != State.Asking || askClient == null || askClient.IsAsking) return;
        askTyping = true;
        askMessage = null;
        RefreshAskPanel();
    }

    /// "Hold to ask" pressed: record (the first time, ask for the microphone instead).
    void OnAskHoldStarted()
    {
        if (Current != State.Asking || askRecorder == null || askClient == null || askClient.IsAsking ||
            askRecorder.IsRecording)
            return;
        askMessage = null;
        StopAskVoice(); // he stops talking while the visitor speaks
        if (!askRecorder.EnsurePermission())
        {
            askMessage = askRecorder.Permission == AskRecorder.PermissionState.Denied
                ? "ask.micDenied" : "ask.allowMic";
            Analytics.Capture("ask_mic_needed", Analytics.Props("denied",
                askRecorder.Permission == AskRecorder.PermissionState.Denied));
            RefreshAskPanel();
            return;
        }
        if (!askRecorder.Begin()) askMessage = "ask.failed";
        RefreshAskPanel();
    }

    /// "Hold to ask" released: send what was said (too short = a tap: say how it works).
    void OnAskHoldEnded()
    {
        if (askRecorder == null || !askRecorder.IsRecording) return;
        byte[] wav = askRecorder.End(out float spokenSeconds);
        if (Current != State.Asking) return;
        if (wav == null)
        {
            Analytics.Capture("ask_too_short");
            askMessage = "ask.tooShort";
            RefreshAskPanel();
            return;
        }
        StopAskVoice();
        string appLanguage = Localization.Current == Language.Romanian ? "ro" : "en";
        TrackQuestion("spoken", Analytics.Props("seconds_spoken", Mathf.Round(spokenSeconds * 10f) / 10f));
        askClient.AskSpoken(wav, appLanguage, (outcome, reply) => OnAskAnswered(null, outcome, reply));
        RefreshAskPanel();
    }

    /// His voice stops (a new question, leaving the screen); the answer can be heard again only by asking again.
    void StopAskVoice()
    {
        if (askClient != null) askClient.CancelSpeak();
        if (askVoice != null) askVoice.Stop();
        askVoiceAsked = true; // not fetched again for this answer
    }

    void OnMicPermissionChanged()
    {
        if (Current != State.Asking) return;
        askMessage = askRecorder.Permission == AskRecorder.PermissionState.Granted
            ? "ask.allowMicDone" : "ask.micDenied";
        RefreshAskPanel();
    }

    void OnAskCancelInputClicked()
    {
        if (Current != State.Asking) return;
        askTyping = false;
        RefreshAskPanel();
    }

    void OnAskSendClicked(string text)
    {
        if (Current != State.Asking || askClient == null || askClient.IsAsking) return;
        string question = (text ?? "").Trim();
        if (question.Length == 0)
        {
            // Nothing typed, or only spaces: say so; the field stays open.
            askMessage = "ask.empty";
            RefreshAskPanel();
            return;
        }
        askTyping = false;
        askMessage = null;
        StopAskVoice(); // a new question: his voice for the last answer stops
        string appLanguage = Localization.Current == Language.Romanian ? "ro" : "en";
        TrackQuestion("typed", Analytics.Props("characters", question.Length)); // its length, never its text
        askClient.Ask(question, appLanguage, (outcome, reply) => OnAskAnswered(question, outcome, reply));
        RefreshAskPanel();
    }

    /// An example question (or his suggestion) was tapped: it is asked like a typed one.
    void OnAskChipClicked(string question)
    {
        if (Current != State.Asking || askClient == null || askClient.IsAsking || string.IsNullOrWhiteSpace(question))
            return;
        for (int i = 1; i <= AskPoolSize; i++)
            if (Localization.Ui("ask.q" + i) == question) askedExamples.Add(i);
        askMessage = null;
        StopAskVoice();
        string appLanguage = Localization.Current == Language.Romanian ? "ro" : "en";
        TrackQuestion("suggested", Analytics.Props("characters", question.Length));
        askClient.Ask(question, appLanguage, (outcome, reply) => OnAskAnswered(question, outcome, reply));
        RefreshAskPanel();
    }

    /// Up to three example questions (two with an answer shown): his suggestion first (after "no information"),
    /// then the ones not yet asked.
    string[] AskChipQuestions()
    {
        var list = new System.Collections.Generic.List<string>();
        if (!string.IsNullOrEmpty(askSuggestion)) list.Add(askSuggestion);
        int most = askQuestion != null ? 2 : AppUI.AskChipSlots; // two once an answer stands (the slip is tall)
        for (int i = 1; i <= AskPoolSize && list.Count < most; i++)
        {
            string q = Localization.Ui("ask.q" + i);
            if (!askedExamples.Contains(i) && q != askSuggestion) list.Add(q);
        }
        return list.ToArray();
    }

    /// Usage data: a question was sent (how, never what).
    void TrackQuestion(string input, System.Collections.Generic.Dictionary<string, object> properties)
    {
        askInput = input;
        askSentAt = Time.unscaledTime;
        properties["input"] = input;
        Analytics.Capture("ask_sent", properties);
    }

    void OnAskAnswered(string question, AskClient.Outcome outcome, AskClient.Answer reply)
    {
        if (Current != State.Asking) return;
        Analytics.Capture("ask_answered", Analytics.Props("input", askInput, "outcome", outcome.ToString(),
            "status", reply?.status ?? "", "voice", reply != null && reply.voice,
            "seconds", Analytics.SecondsSince(askSentAt)));
        if (outcome == AskClient.Outcome.Answer)
        {
            // The question as the server understood it (a spoken one: what was heard).
            string understood = string.IsNullOrWhiteSpace(reply.question) ? question : reply.question.Trim();
            if (string.IsNullOrEmpty(understood))
            {
                // Nothing was heard: no question to show, just say so.
                askMessage = "ask.notHeard";
            }
            else
            {
                askQuestion = understood;
                askAnswer = reply.answer;
                askAnswerLanguage = reply.language;
                askAnswerHasVoice = reply.voice;
                askSuggestion = reply.status == "no_information" ? reply.suggestion : null;
                askVoiceAsked = false;
                askVoiceNote = reply.voice ? null : "ask.voiceNoLanguage";
                if (askVoice != null) askVoice.Stop();
                // His voice is fetched only while it is on (it costs ElevenLabs credits); off, it waits for on.
                if (askAnswerHasVoice && VoiceOn) FetchAskVoice();
            }
        }
        else
        {
            askMessage = outcome switch
            {
                AskClient.Outcome.NoConnection => "ask.noConnection",
                AskClient.Outcome.Busy => "ask.busy",
                AskClient.Outcome.NotSetUp => "ask.notSetUp",
                _ => "ask.failed",
            };
        }
        RefreshAskPanel();
    }

    bool VoiceOn => narrator == null || narrator.On;

    /// Asks the server for his voice reading the answer shown, and plays it when it comes.
    void FetchAskVoice()
    {
        if (askClient == null || askVoice == null || string.IsNullOrEmpty(askAnswer)) return;
        askVoiceAsked = true;
        string answer = askAnswer;
        askClient.Speak(askAnswer, askAnswerLanguage, clip =>
        {
            if (Current != State.Asking || answer != askAnswer) return; // another answer meanwhile
            if (clip == null) askVoiceNote = "ask.voiceUnavailable";
            else if (VoiceOn) askVoice.Play(clip);
            RefreshAskPanel();
        });
    }

    /// The voice switch under the answer: off pauses him where he is; on carries on, or fetches his voice for an
    /// answer that came while it was off.
    void OnAskVoiceClicked()
    {
        if (Current != State.Asking || narrator == null) return;
        narrator.On = !narrator.On;
        if (!narrator.On)
        {
            if (askVoice != null) askVoice.Pause();
        }
        else if (askVoice == null || !askVoice.Resume())
        {
            if (askAnswerHasVoice && !askVoiceAsked) FetchAskVoice();
        }
        RefreshAskPanel();
    }

    /// The ask screen: the last answer, the hint (what to do, "thinking", or what went wrong), the buttons.
    void RefreshAskPanel()
    {
        if (Current != State.Asking) return;
        bool setUp = askClient != null && askClient.IsSetUp;
        bool waiting = askClient != null && askClient.IsAsking;
        bool recording = askRecorder != null && askRecorder.IsRecording;
        bool canSpeak = setUp && askRecorder != null && askRecorder.CanOffer;
        string hint = !setUp ? Localization.Ui("ask.notSetUp")
            : recording ? Localization.Ui("ask.listening")
            : waiting ? Localization.Ui("ask.thinking")
            : Localization.Ui(askMessage ??
                (askTyping ? "ask.typing" : askQuestion != null ? "ask.again" : "ask.hint"));
        ui.SetAskAnswer(askQuestion, askAnswer);
        ui.SetAskChips(AskChipQuestions());
        ui.SetAskVoice(askQuestion != null, askVoiceNote == null ? null : Localization.Ui(askVoiceNote), VoiceOn);
        ui.SetAskHint(hint);
        ui.SetAskInputVisible(askTyping && !waiting);
        ui.SetAskInputEnabled(hold: canSpeak && !waiting, type: setUp && !waiting && !recording);
        ui.SetAskRecording(recording);
    }

    void RefreshModeScreen()
    {
        bool askOpen = AskOpen;
        ui.SetAskModeEntry(askOpen, askOpen ? "" : Localization.Ui("mode.ask.locked"));
        ui.SetFreeModeProgress(i => GameProgress.IsCollected(GameMode.Free, i), ModeStatus(GameMode.Free));
        ui.SetCityModeProgress(i => GameProgress.IsCollected(GameMode.InCity, i), ModeStatus(GameMode.InCity));
        ui.MarkAnalyticsConsent(Analytics.ConsentAsked, Analytics.ConsentGiven);
    }

    /// The mode entry's line: the count at the start, "Continue: stop 3 of 4" once the quest was begun.
    static string ModeStatus(GameMode mode)
    {
        if (GameProgress.Phase(mode) == QuestPhase.Done) return Localization.Ui("mode.complete");
        int stop = GameProgress.CurrentStop(mode);
        return stop > 0 || GameProgress.CollectedCount(mode) > 0
            ? Localization.Ui("mode.continue", Mathf.Max(stop, 0) + 1, GameProgress.PieceCount)
            : Localization.Ui("mode.pieces", GameProgress.CollectedCount(mode), GameProgress.PieceCount);
    }

    // Quest
    void OnProgressClicked()
    {
        if (Current == State.Guiding || Current == State.CityCamera || Current == State.Exploring)
            quest.OpenProgress(Mode);
    }

    void OnQuestActionClicked()
    {
        if (Current == State.Exploring || Current == State.CityCamera) quest.DoAction();
    }

    /// The quest is complete: "Take a Then & Now photo" (Exploring, or In Iasi at the academy).
    void OnPhotoRequested()
    {
        if (photo == null || photo.Busy || makingPrint || printShown != null) return;
        if (Current != State.Exploring && !CityAcademyShown) return;
        if (!photo.AcademyInView(out float coverage))
        {
            // Nothing is taken: the slip's first line says why, for a moment.
            Debug.Log($"[PhotoCapture] The academy is not in view (covers {coverage:P0} of the screen): no photo.");
            Analytics.Capture("photo_not_in_view", Analytics.Props("coverage", Mathf.RoundToInt(coverage * 100f)));
            pendingExploreHint = "photo.turnToAcademy";
            pendingHintUntil = Time.unscaledTime + TurnToAcademySeconds;
            RefreshPlayPanels();
            return;
        }
        photo.Take();
    }

    /// The photo and the engraving are taken: lay out the print, then show it.
    void OnPhotoTaken(Texture2D now, Texture2D then)
    {
        bool inIasi = Current == State.CityCamera;
        if (photoPrint == null || !photoPrint.Compose(now, then, inIasi, print => OnPrintMade(print, now, then)))
        {
            Destroy(now);
            if (then != null) Destroy(then);
            return;
        }
        makingPrint = true;
    }

    void OnPrintMade(Texture2D print, Texture2D now, Texture2D then)
    {
        makingPrint = false;
        Destroy(now);
        if (then != null) Destroy(then);
        if (print == null) return;
        // Never the image, its file name or its address: only that a photo was made.
        Analytics.Capture("photo_taken", Analytics.Props("engraving", then != null));
        // Saved at once, wherever the user is now; Save copies the pixels, so the print can go after this call.
        int count = ++printCount;
        float saveStartedAt = Time.unscaledTime;
        StartCoroutine(PhotoSaver.Save(print, where => OnPrintSaved(count, where, saveStartedAt)));
        // Shown only over the screen it was taken on (the user may have left it meanwhile).
        if (Current != State.Exploring && Current != State.CityCamera)
        {
            Destroy(print);
            return;
        }
        ClosePhotoPreview();
        printShown = print;
        ui.SetPhotoPreview(print);
        ui.SetPhotoSaved(null);
    }

    void OnPrintSaved(int count, string where, float startedAt)
    {
        Analytics.Capture("photo_saved", Analytics.Props("ok", where != null,
            "seconds", Analytics.SecondsSince(startedAt)));
        if (count != printCount || printShown == null) return; // that print's preview is gone
        printSavedAt = where;
        ui.SetPhotoSaved(where != null);
    }

    void OnPhotoShareClicked()
    {
        if (printShown == null || printSavedAt == null) return;
        bool opened = PhotoSaver.Share(printSavedAt, Localization.Ui("photo.shareTitle"));
        // Only whether the share menu opened: Android doesn't say which app was picked or if it was sent.
        Analytics.Capture("photo_shared", Analytics.Props("opened", opened));
    }

    void ClosePhotoPreview()
    {
        if (printShown == null) return;
        ui.SetPhotoPreview(null);
        Destroy(printShown);
        printShown = null;
        printSavedAt = null;
        RefreshPlayPanels();
    }

    void OnCollectClicked()
    {
        if (Current == State.Exploring || Current == State.CityCamera) pieces.Collect();
    }

    /// In Iasi: the quest asks to walk to its next place.
    void OnWalkRequested()
    {
        if (Current == State.CityCamera) EnterState(State.Guiding);
    }

    void OnQuestStartedOver()
    {
        // A fresh start: back to the camera. The menu (Progress, then Start over) would stay open under the greeting
        // and the seal cards and show again when they close.
        ui.CloseMenu();
        // In Iasi the quest starts again at the academy: back to the guide, which now leads there.
        if (Mode == GameMode.InCity && (Current == State.CityCamera || Current == State.Guiding))
            EnterState(State.Guiding);
        else
            RefreshPlayPanels();
    }

    // In Iasi
    // Play menu
    bool MenuAvailable => Current == State.Guiding || Current == State.CityCamera || Current == State.Scanning ||
                          Current == State.Placing || Current == State.Exploring || Current == State.Asking;

    void OnMenuClicked()
    {
        if (!MenuAvailable) return;
        ShowMenu();
        Analytics.Capture("menu_opened");
    }

    /// Opens the menu, or updates it if open: the rows and switches of the current state.
    void ShowMenu()
    {
        RefreshOcclusionButton();
        RefreshBackdropButton();
        string title = AskMode ? "mode.ask.name" : Mode == GameMode.InCity ? "mode.city.name" : "mode.free.name";
        bool progress = Current == State.Guiding || Current == State.CityCamera || Current == State.Exploring;
        bool occlusionRow = Current == State.Exploring || Current == State.CityCamera;
        ui.OpenMenu(Localization.Ui(title), progress, occlusionRow);
    }

    void OnShowAnswerClicked()
    {
        quest.ShowRiddleAnswer();
        RefreshGuide();
    }

    /// The guide gives no streets: the phone's own map app does, opened at the place.
    void OnOpenMapAppClicked()
    {
        if (Current != State.Guiding || CurrentCityTarget == null) return;
        quest.GetGuideTexts(out _, out _, out _, out _, out string label);
        if (label == null) return;
        bool opened = MapApp.Open(CurrentCityTarget.latitude, CurrentCityTarget.longitude, label);
        if (opened)
            Analytics.Capture("map_app_opened", Analytics.Props("stop", GameProgress.CurrentStop(GameMode.InCity)));
    }

    /// A short buzz near the place and one at it, so people can walk looking up (not with the camera open).
    void OnGuideReached(CityGuide.Stage stage)
    {
        if (Current == State.Guiding) Handheld.Vibrate();
    }

    void OnOpenCameraClicked()
    {
        if (Current != State.Guiding || !CanOpenCamera()) return;
        cityCameraWanted = true;
        if (startupGate.ARStarted)
        {
            EnterState(State.CityCamera);
            return;
        }
        EnterState(State.Starting);
        BeginGate(false, State.Guiding); // asks for the camera, then starts AR: OnGateStatusChanged
    }

    /// At the place. In the Editor always, so the flow can be tried without walking.
    bool CanOpenCamera()
    {
#if UNITY_EDITOR
        return true;
#else
        return guide.CurrentStage == CityGuide.Stage.Arrived;
#endif
    }

    void OnCityARRetryClicked()
    {
        if (Current == State.CityCamera) cityContent.Retry();
    }

    CityTarget CurrentCityTarget =>
        cityTarget >= 0 && cityTarget < cityTargets.targets.Length ? cityTargets.targets[cityTarget] : null;

    /// The guide screen, from far to near: the distance and the needle (the compass direction without a
    /// heading), then warmer / colder, then "Open the camera". The title and the riddle come from the quest.
    void RefreshGuide()
    {
        if (Current == State.CityCamera)
        {
            CloseCameraIfWalkedAway();
            return;
        }
        if (Current != State.Guiding || CurrentCityTarget == null) return;
        var target = CurrentCityTarget;
        quest.GetGuideTexts(out string title, out string riddle, out string answer, out bool canShowAnswer,
            out string mapLabel);
        bool arrived = guide.CurrentStage == CityGuide.Stage.Arrived;
        ui.SetGuideAnswer(answer, canShowAnswer, mapLabel != null && !arrived);
        string stage, big, small, accuracy = "";
        int trend = 0;
        var look = GuideDial.Look.Far;
        bool pointer = false;
        float north = float.NaN;

        switch (guide.CurrentStage)
        {
            case CityGuide.Stage.Far:
                stage = Localization.Ui("guide.far");
                big = GeoMath.FormatDistance(guide.DistanceMetres);
                // The needle, the cardinal points and "ahead on the left" need the phone's heading (PhoneCompass)
                // and the phone flat, screen up; held otherwise, how to hold it; with no heading, the compass point.
                pointer = guide.HasHeading && guide.IsFlat;
                if (pointer) north = -guide.Heading;
                small = pointer ? GeoMath.RelativeDirection(guide.RelativeAngle)
                    : guide.HasHeading ? Localization.Ui("guide.holdFlat")
                    : Localization.Ui("guide.toThe", GeoMath.CompassName(guide.Bearing));
                break;
            case CityGuide.Stage.Near:
                stage = Localization.Ui("guide.near");
                look = GuideDial.Look.Near;
                trend = guide.CurrentTrend == CityGuide.Trend.Warmer ? 1
                    : guide.CurrentTrend == CityGuide.Trend.Colder ? -1 : 0;
                big = Localization.Ui(trend > 0 ? "guide.warmer" : trend < 0 ? "guide.colder" : "guide.close");
                small = Localization.Ui("guide.toThe", GeoMath.CompassName(guide.Bearing));
                break;
            case CityGuide.Stage.Arrived:
                stage = Localization.Ui("guide.arrived");
                look = GuideDial.Look.Arrived;
                big = Localization.Ui("guide.here");
                small = Localization.Ui(target.kind == CityTargetKind.Academy
                    ? "guide.openForAcademy" : "guide.openForPiece");
                break;
            default:
                stage = Localization.Ui("guide.searching");
                big = "...";
                small = Localization.Ui(guide.LocationUnavailable ? "guide.locationOff" : "guide.finding");
                break;
        }
        if (guide.CurrentStage != CityGuide.Stage.NoFix)
            accuracy = Localization.Ui("guide.accuracy", guide.Source, guide.Accuracy.ToString("0"));
        if (Time.unscaledTime < walkedAwayNoteUntil && guide.CurrentStage != CityGuide.Stage.Arrived)
            stage = Localization.Ui("guide.walkedAway");
        ui.SetGuide(title, riddle, stage, big, small, trend, accuracy, look, pointer, guide.RelativeAngle, north,
            CanOpenCamera(), guide.CurrentStage == CityGuide.Stage.Far);
    }

    /// Every frame between the guide's refreshes: the needle and the cardinal points follow the phone (RefreshGuide
    /// decides whether they show at all).
    void TurnGuideNeedle()
    {
        if (Current != State.Guiding || guide.CurrentStage != CityGuide.Stage.Far || !guide.IsFlat) return;
        ui.TurnGuideNeedle(guide.RelativeAngle, -guide.Heading);
    }

    /// With the camera on, walking away (beyond the leave radius for a few seconds) closes it and goes
    /// back to the guide. Not in the Editor, where the position is fixed.
    void CloseCameraIfWalkedAway()
    {
#if !UNITY_EDITOR
        bool far = guide.CurrentStage != CityGuide.Stage.NoFix && guide.DistanceMetres > guide.LeaveRadius;
        if (!far)
        {
            farSince = -1f;
            return;
        }
        if (farSince < 0f) farSince = Time.unscaledTime;
        if (Time.unscaledTime - farSince < WalkedAwaySeconds) return;
        Debug.Log($"[AppController] Walked away from {CurrentCityTarget?.name} ({guide.DistanceMetres:0} m): " +
                  "camera closed.");
        walkedAwayNoteUntil = Time.unscaledTime + WalkedAwayNoteSeconds;
        Analytics.Capture("city_walked_away");
        EnterState(State.Guiding);
#endif
    }

    /// In Iasi, the camera: once the place's content is shown, the quest goes on there.
    void OnCityContentChanged()
    {
        if (Current != State.CityCamera) return;
        if (!questInCamera && cityContent.CurrentStatus == CityContent.Status.Shown)
        {
            questInCamera = true;
            quest.Begin(GameMode.InCity);
        }
        RefreshPlayPanels();
    }

    void OnLeaveModeClicked()
    {
        if (!MenuAvailable) return;
        string text = AskMode ? "leave.textAsk" : Mode == GameMode.InCity ? "leave.textCity" : "leave.text";
        ui.SetLeaveText(Localization.Ui(text));
        ui.SetLeaveConfirmVisible(true);
    }

    void OnLeaveModeAnswered(bool confirmed)
    {
        ui.SetLeaveConfirmVisible(false);
        Analytics.Capture("leave_mode_answered", Analytics.Props("confirmed", confirmed));
        if (!confirmed || !MenuAvailable) return;
        // AR keeps running behind the mode screen; the progress is already saved.
        if (Current == State.Guiding || Current == State.CityCamera) guide.StopLocation();
        else placement.Clear();
        EnterState(State.ChoosingMode);
    }

    // Startup gate
    bool permissionLocationOnly, permissionGoogleNotice;
    State permissionBackTo;

    /// Google's Geospatial notice (sensor data) was shown once, before the first camera view (ARCore privacy rules).
    const string GoogleNoticeSeenKey = "notice.arcore.seen";

    /// Starts the gate. When Android will ask for something, a card first says why (and "Back" leaves); the first
    /// time the camera view starts, the same card also carries Google's notice, even when Android asks nothing.
    void BeginGate(bool locationOnly, State backTo)
    {
        bool asks = startupGate.NeedsPermissionAsk(!locationOnly);
        bool googleNotice = !locationOnly && PlayerPrefs.GetInt(GoogleNoticeSeenKey, 0) == 0;
        if (!asks && !googleNotice)
        {
            StartGate(locationOnly);
            return;
        }
        permissionLocationOnly = locationOnly;
        permissionGoogleNotice = googleNotice;
        permissionBackTo = backTo;
        string why = asks ? Localization.Ui(locationOnly ? "permission.textLocation" : "permission.textBoth") : null;
        ui.ShowPermissionCard(why, googleNotice);
    }

    void StartGate(bool locationOnly)
    {
        if (locationOnly) startupGate.BeginLocationOnly();
        else startupGate.Begin();
    }

    void OnPermissionContinue()
    {
        ui.HidePermissionCard();
        if (permissionGoogleNotice)
        {
            PlayerPrefs.SetInt(GoogleNoticeSeenKey, 1);
            PlayerPrefs.Save();
            permissionGoogleNotice = false;
        }
        if (Current == State.Starting) StartGate(permissionLocationOnly);
    }

    void OnPermissionBack()
    {
        ui.HidePermissionCard();
        if (Current != State.Starting) return;
        if (permissionBackTo == State.ChoosingMode) placement.Clear();
        EnterState(permissionBackTo);
    }

    /// Why AR can't run (or stopped), with the buttons that apply.
    void ShowBlocked(ARStartupGate gate) => ui.SetBlocked(gate.BlockedTitle, gate.BlockedMessage,
        gate.CanRetry, gate.CanOpenSettings, gate.CanClose);

    void OnGateStatusChanged(ARStartupGate gate)
    {
        switch (gate.CurrentStatus)
        {
            case ARStartupGate.Status.Starting:
                ui.SetStartingDetail(gate.Detail);
                if (Current == State.Blocked) EnterState(State.Starting);
                break;

            case ARStartupGate.Status.Blocked:
                ShowBlocked(gate);
                if (Current == State.Starting || Current == State.Blocked) EnterState(State.Blocked);
                break;

            case ARStartupGate.Status.Running:
                if (Current != State.Starting && Current != State.Blocked) break;
                if (Mode == GameMode.Free || AskMode) EnterState(State.Scanning);
                else EnterState(cityCameraWanted ? State.CityCamera : State.Guiding);
                break;

            case ARStartupGate.Status.LocationReady:
                if ((Current == State.Starting || Current == State.Blocked) && Mode == GameMode.InCity &&
                    !AskMode)
                    EnterState(State.Guiding);
                break;

            case ARStartupGate.Status.PermissionsLost:
                ShowBlocked(gate);
                EnterState(State.SessionEnded);
                break;
        }
    }

    /// <summary>
    /// Drops everything that belongs to the current AR session (the progress stays saved).
    /// Called when a permission is revoked mid-session.
    /// </summary>
    void ClearSession()
    {
        quest.End();
        adjust.End();
        cityContent.Clear();
        pieces.End();
        placement.EndSearch();
        placement.Clear();
        Debug.Log("[AppController] Session cleared (progress kept).");
    }

    void OnRetryClicked() => startupGate.Retry();
    void OnOpenSettingsClicked() => startupGate.OpenAppSettings();
    void OnCloseClicked() => startupGate.QuitApp();

    // Placement
    void OnGroundChanged(bool found)
    {
        if (found && Current == State.Scanning) EnterState(State.Placing);
        else if (!found && Current == State.Placing) EnterState(State.Scanning);
    }

    void OnPlaceClicked()
    {
        if (Current != State.Placing || placement.IsPlacing) return;
        ui.SetPlaceEnabled(false); // until Placed / PlaceFailed
        placement.Place();
    }

    /// A tap on the camera view while scanning: on the ring it places the model there (as "Place here"); elsewhere
    /// the slip says to tap the ring, for a moment (nothing is placed somewhere unexpected).
    void OnScanViewTapped(Vector2 screenPoint)
    {
        if (Current != State.Placing || placement.IsPlacing) return;
        if (placement.IsOnReticle(screenPoint))
        {
            Analytics.Capture("ring_tapped");
            OnPlaceClicked();
            return;
        }
        ui.SetScanHint(Localization.Ui("scan.tapRing"));
        scanHintResetAt = Time.unscaledTime + ScanHintSeconds;
    }

    float scanHintResetAt = -1f;
    const float ScanHintSeconds = 3f;

    // How to place (the coach card) and the tips while no ground is found
    const string CoachSeenKey = "coach.scan.seen";
    const float TipAfterSeconds = 10f; // no ground for this long: the slip's line gives a tip
    const float TipSeconds = 6f;       // each tip, in turn
    static readonly string[] ScanTips = { "scan.tip1", "scan.tip2", "scan.tip3" };
    float scanningSince = -1f;
    int scanTip = -1;

    /// The card, titled for what is placed; shown by itself only the first time.
    void ShowCoach(string from)
    {
        ui.ShowCoach(Localization.Ui(AskMode ? "coach.titleBust" : "coach.titleAcademy"), AskMode);
        Analytics.Capture("coach_shown", Analytics.Props("from", from));
    }

    void OnCoachClosed()
    {
        PlayerPrefs.SetInt(CoachSeenKey, 1);
        PlayerPrefs.Save();
        scanningSince = Time.unscaledTime; // the tips count from here
        Analytics.Capture("coach_closed");
    }

    void OnHowToClicked()
    {
        if (Current != State.Scanning && Current != State.Placing) return;
        ShowCoach("help");
    }

    // How to move it (the gestures card): by itself the first time anything is adjusted, then from the ?.
    const string GesturesCoachSeenKey = "coach.gestures.seen";

    void ShowGesturesCoach(string from)
    {
        ui.ShowGesturesCoach(AskMode);
        Analytics.Capture("gestures_coach_shown", Analytics.Props("from", from));
    }

    void OnGesturesCoachClosed()
    {
        PlayerPrefs.SetInt(GesturesCoachSeenKey, 1);
        PlayerPrefs.Save();
        Analytics.Capture("gestures_coach_closed");
    }

    void OnAdjustHelpClicked()
    {
        if (Current != State.Adjusting) return;
        ShowGesturesCoach("help");
    }

    /// While scanning without ground, after a while: one tip at a time on the slip's line.
    void UpdateScanTips()
    {
        if (Current != State.Scanning || ui.IsCoachOpen || scanningSince < 0f) return;
        float waited = Time.unscaledTime - scanningSince - TipAfterSeconds;
        if (waited < 0f) return;
        int tip = (int)(waited / TipSeconds) % ScanTips.Length;
        if (tip == scanTip) return;
        scanTip = tip;
        ui.SetScanHint(Localization.Ui(ScanTips[tip]));
    }

    void OnPlaced()
    {
        if (Current == State.Placing || Current == State.Scanning) EnterState(State.Adjusting);
    }

    void OnPlaceFailed()
    {
        if (Current != State.Placing && Current != State.Scanning) return;
        Analytics.Capture("place_failed");
        ui.SetScanHint(Localization.Ui("scan.failed"));
        ui.SetPlaceEnabled(placement.HasGround);
    }

    void OnPlaceAgainClicked()
    {
        if (Current != State.Adjusting) return;
        Analytics.Capture("place_again", AdjustUsage());
        placement.Clear();
        EnterState(State.Scanning);
    }

    // Adjusting
    void OnAdjustCommand(AdjustCommand command, float value)
    {
        if (Current != State.Adjusting) return;
        adjustCommands++;
        switch (command)
        {
            case AdjustCommand.NudgeLeft: adjust.Nudge(Vector2.left); break;
            case AdjustCommand.NudgeRight: adjust.Nudge(Vector2.right); break;
            case AdjustCommand.NudgeAway: adjust.Nudge(Vector2.up); break;
            case AdjustCommand.NudgeCloser: adjust.Nudge(Vector2.down); break;
            case AdjustCommand.Rotate: adjust.Rotate(value); break;
            case AdjustCommand.FaceSouth: adjust.FaceSouth(); break;
            case AdjustCommand.Scale: adjust.SetScale(value); break;
            case AdjustCommand.ScaleStep: adjust.SetScale(adjust.Scale * Mathf.Pow(ScaleStepFactor, value)); break;
            case AdjustCommand.DefaultSize: adjust.ApplyDefaultSize(); break;
            case AdjustCommand.MaxSize: adjust.ApplyMaxSize(); break;
            case AdjustCommand.ShowPlatform: adjust.SetPlatformVisible(true); break;
            case AdjustCommand.HidePlatform: adjust.SetPlatformVisible(false); break;
            case AdjustCommand.Lower: adjust.ChangeHeight(-1f); break;
            case AdjustCommand.Raise: adjust.ChangeHeight(1f); break;
            case AdjustCommand.OnGround: adjust.PutOnGround(); break;
        }
    }

    void OnSeeThroughChosen(bool on)
    {
        if (Current != State.Adjusting || on == SeeThroughWanted) return;
        if (AskMode) seeThroughBust = on;
        else seeThroughAcademy = on;
        Analytics.Capture("see_through_switched", Analytics.Props("on", on));
        ApplySeeThrough();
    }

    /// See-through only while adjusting, and only if the user wants it for this model.
    void ApplySeeThrough()
    {
        bool wanted = SeeThroughWanted;
        if (modelFade != null) modelFade.SetSeeThrough(Current == State.Adjusting && wanted);
        ui.SetSeeThroughOn(wanted);
    }

    void OnDoneClicked()
    {
        if (Current != State.Adjusting) return;
        var usage = AdjustUsage();
        usage["editing"] = editing;
        usage["scale"] = Mathf.Round(adjust.Scale * 100f) / 100f;
        Analytics.Capture("adjust_done", usage);
        EnterState(AskMode ? State.Asking : State.Exploring);
    }

    /// Usage data: how the model was adjusted (buttons, one-finger drags, two-finger twists / pinches).
    System.Collections.Generic.Dictionary<string, object> AdjustUsage() => Analytics.Props(
        "adjust_buttons", adjustCommands, "drags", adjust.Drags, "two_finger_gestures", adjust.TwoFingerGestures);

    /// "Cancel" while editing: the model goes back to how it was before Edit.
    void OnCancelEditClicked()
    {
        if (Current != State.Adjusting || !editing) return;
        Analytics.Capture("adjust_cancelled", AdjustUsage());
        adjust.RevertToStart();
        if (AskMode)
        {
            EnterState(State.Asking);
            return;
        }
        pendingExploreHint = "adjust.discarded";
        pendingHintUntil = Time.unscaledTime + PendingHintSeconds;
        EnterState(State.Exploring);
    }

    /// The size's plus / minus: 2 % per step, so a held press grows it smoothly (about x1.4 a second).
    const float ScaleStepFactor = 1.02f;

    void OnAdjustFineSwitched(bool on) => Analytics.Capture("adjust_fine_switched", Analytics.Props("on", on));

    void OnAdjustHidden() => Analytics.Capture("adjust_hidden");

    /// Updates the adjust slip (caption, options, slider) from the model's current state.
    void RefreshAdjustPanel()
    {
        if (Current != State.Adjusting) return;
        bool hasBearing = adjust.TryGetFrontBearing(out float bearing, out float accuracy);
        ui.SetAdjustState(new AppUI.AdjustReading
        {
            Caption = AdjustCaption(),
            BaseVisible = adjust.PlatformVisible,
            HasBearing = hasBearing,
            Bearing = bearing,
            BearingAccuracy = accuracy,
            FrontInView = adjust.FrontInView,
            Scale = adjust.Scale,
            Height = adjust.Height,
            BlockHeight = adjust.BlockHeight,
        });
    }

    /// <summary>
    /// The fine controls' caption, one sentence of what is known: "Twice its usual size, front towards the south,
    /// street level on the ground." The front is left out while the heading is unknown.
    /// </summary>
    string AdjustCaption()
    {
        var parts = new System.Collections.Generic.List<string>();
        float scale = adjust.Scale;
        if (Mathf.Abs(scale - adjust.DefaultScale) < 0.005f)
            parts.Add(Localization.Ui(AskMode ? "adjust.cap.lifeSize" : "adjust.cap.usualSize"));
        else
            parts.Add(Localization.Ui(AskMode ? "adjust.cap.sizeOfLife" : "adjust.cap.size",
                LocalNumber(scale / adjust.DefaultScale, scale / adjust.DefaultScale >= 10f ? "0" : "0.##")));
        if (adjust.TryGetFrontBearing(out float bearing, out _))
            parts.Add(Localization.Ui(AskMode ? "adjust.cap.faces" : "adjust.cap.front",
                GeoMath.CompassName(bearing)));
        parts.Add(HeightPhrase());
        string text = string.Join(", ", parts) + ".";
        return char.ToUpper(text[0]) + text.Substring(1);
    }

    /// Where the model stands: "street level on the ground", "base 20 cm above the ground", ...
    string HeightPhrase()
    {
        if (AskMode)
        {
            // Measured from what is lowest in sight: the pedestal, or the bust himself when it is hidden.
            if (adjust.FootOnGround) return Localization.Ui("adjust.cap.onGround");
            return Localization.Ui(adjust.FootHeight > 0f ? "adjust.cap.above" : "adjust.cap.below",
                Length(adjust.FootHeight));
        }
        if (adjust.StreetOnGround) return Localization.Ui("adjust.cap.streetOnGround");
        if (adjust.BaseOnGround) return Localization.Ui("adjust.cap.baseOnGround");
        // Measured from what is lowest in sight: the base, or the street when the base is hidden.
        bool street = !adjust.PlatformVisible;
        float height = street ? adjust.StreetHeight : adjust.Height;
        string key = (street ? "adjust.cap.street" : "adjust.cap.base") + (height > 0f ? "Above" : "Below");
        return Localization.Ui(key, Length(height));
    }

    /// "20 cm", "1.25 m" (with a decimal comma in Romanian).
    static string Length(float metres)
    {
        float m = Mathf.Abs(metres);
        return m < 1f ? $"{Mathf.Max(1, Mathf.RoundToInt(m * 100f))} cm" : LocalNumber(m, "0.##") + " m";
    }

    static string LocalNumber(float value, string format)
    {
        string text = value.ToString(format, System.Globalization.CultureInfo.InvariantCulture);
        return Localization.Current == Language.Romanian ? text.Replace('.', ',') : text;
    }

    // Exploring and the in-city camera: the quest's panel
    void OnEditClicked()
    {
        if (Current != State.Exploring && Current != State.Asking) return;
        editing = true;
        EnterState(State.Adjusting); // AdjustController.Begin remembers the model as it is now
    }

    void RefreshPlayPanels()
    {
        if (Current == State.Exploring) RefreshExplorePanel();
        else if (Current == State.CityCamera) RefreshCityCamera();
    }

    /// The hint for the piece or seal that is out ("The seal is behind you (2.4 m)"), or null when none is.
    string ItemHint(out bool inSight)
    {
        inSight = false;
        bool seal = pieces.OutKind == ItemKind.Seal;
        if (pieces.IsSpawning) return Localization.Ui(seal ? "item.placingSeal" : "item.placingPiece");
        if (!pieces.TryGetPieceDirection(out float angle, out float distance, out bool onScreen)) return null;
        if (pieces.IsAimed)
        {
            inSight = true;
            return Localization.Ui("item.inSight");
        }
        string metres = distance.ToString(Mode == GameMode.InCity ? "0" : "0.0");
        return onScreen
            ? Localization.Ui(seal ? "item.aimSeal" : "item.aimPiece", metres)
            : Localization.Ui(seal ? "item.whereSeal" : "item.wherePiece", GeoMath.RelativeDirection(angle), metres);
    }

    /// The explore panel: the arch, the count, the hint (the item's, or the quest's) and the buttons.
    void RefreshExplorePanel()
    {
        string hint = ItemHint(out bool inSight);
        quest.GetObjective(out string questHint, out string action);
        if (hint == null) hint = questHint;
        if (pendingExploreHint != null) hint = Localization.Ui(pendingExploreHint);
        ui.SetPieces(i => GameProgress.IsCollected(Mode, i),
            Localization.Ui("explore.count", pieces.Collected, pieces.Total), hint, inSight,
            showCollect: pieces.HasPiece || pieces.IsSpawning, canCollect: pieces.IsAimed, action: action);
    }

    /// While the camera locates the visitor: plain stages, no numbers (those go to the log only), and a tip after
    /// 20 s. "Near" = within twice the accuracy the placing needs.
    string LocatingHint()
    {
        if (float.IsInfinity(cityContent.HorizontalAccuracy)) return Localization.Ui("cityar.pointCamera");
        bool near = cityContent.HorizontalAccuracy <= cityContent.MaxHorizontalAccuracy * 2f &&
                    cityContent.HeadingAccuracy <= cityContent.MaxHeadingAccuracy * 2f;
        string stage = Localization.Ui(near ? "cityar.findingNear" : "cityar.findingFar");
        return cityContent.LocatingSeconds > 20f ? stage + ". " + Localization.Ui("cityar.findingTip") : stage;
    }

    /// The in-city camera screen: locating, placing, then the quest (the academy, a piece, a seal).
    void RefreshCityCamera()
    {
        if (Current != State.CityCamera || CurrentCityTarget == null) return;
        bool piece = CurrentCityTarget.kind == CityTargetKind.ArchPiece;
        string hint = null, action = null;
        bool inSight = false, showCollect = false, showRetry = false;

        switch (cityContent.CurrentStatus)
        {
            case CityContent.Status.Locating:
                hint = LocatingHint();
                break;
            case CityContent.Status.Resolving:
                hint = Localization.Ui(piece ? "cityar.placingPiece" : "cityar.placingAcademy");
                break;
            case CityContent.Status.Failed:
                hint = Localization.Ui("cityar.failed", cityContent.FailedReason);
                showRetry = true;
                break;
            default:
                hint = ItemHint(out inSight);
                showCollect = pieces.HasPiece || pieces.IsSpawning;
                quest.GetObjective(out string questHint, out action);
                if (hint == null) hint = questHint ?? (piece ? null : Localization.Ui("cityar.academyHere"));
                if (pendingExploreHint != null) hint = Localization.Ui(pendingExploreHint);
                break;
        }
        ui.SetCityAR(hint, inSight, showCollect, pieces.IsAimed, showRetry, action);
        RefreshBackdropButton();
    }

    /// The academy is shown in the camera (In Iasi, at the start and at the end).
    bool CityAcademyShown =>
        Current == State.CityCamera && CurrentCityTarget != null &&
        CurrentCityTarget.kind == CityTargetKind.Academy &&
        cityContent.CurrentStatus == CityContent.Status.Shown && placement.AcademyModel != null;

    /// "Show / Hide the backdrop" while the academy shows; it can't be changed while the finale plays.
    void RefreshBackdropButton()
    {
        if (backdrop == null) return;
        ui.SetBackdropSwitch(visible: CityAcademyShown, on: backdrop.IsOn, enabled: !quest.InFinale);
    }

    void OnBackdropChosen(bool on)
    {
        if (backdrop == null || !CityAcademyShown || quest.InFinale || backdrop.IsOn == on) return;
        backdrop.SetOn(on);
        Analytics.Capture("backdrop_switched", Analytics.Props("on", backdrop.IsOn));
        RefreshBackdropButton();
    }

    void RefreshOcclusionButton()
    {
        bool unsupported = occlusion.Support == UnityEngine.XR.ARSubsystems.Supported.Unsupported;
        string name = occlusion.CityMode ? "menu.occlusionCity" : "menu.occlusion";
        string note = unsupported ? "menu.unavailable" : name + "Text";
        ui.SetOcclusionSwitch(Localization.Ui(name), Localization.Ui(note), occlusion.IsOn, available: !unsupported);
    }

    void OnOcclusionChosen(bool on)
    {
        if ((Current != State.Exploring && Current != State.CityCamera) ||
            occlusion.Support == UnityEngine.XR.ARSubsystems.Supported.Unsupported || occlusion.IsOn == on)
            return;
        occlusion.SetOn(on); // raises Changed -> RefreshOcclusionButton
        Analytics.Capture("occlusion_switched", Analytics.Props("on", occlusion.IsOn));
    }

    // Usage data
    /// Asked once, over the places page (after the language on the first launch); the modes page's line changes it.
    void OnAnalyticsConsentChosen(bool given)
    {
        // The card (places / modes page) or the settings page.
        if (Current != State.ChoosingSite && Current != State.ChoosingMode && !ui.IsSettingsOpen) return;
        bool firstAnswer = !Analytics.ConsentAsked;
        Analytics.SetConsent(given);
        ui.SetAnalyticsConfirmVisible(false);
        ui.MarkAnalyticsConsent(true, given);
        // One question at a time: the location question for the suggestion comes after this one.
        if (firstAnswer && Current == State.ChoosingSite && siteSuggester != null) siteSuggester.Begin();
    }

    // States
    void EnterState(State next)
    {
        if (Current == State.SessionEnded) return; // final: nothing leaves this state

        bool changed = next != Current;
        var previous = Current;
        Current = next;
        if (changed) ClosePhotoPreview(); // the print belongs to the screen it was taken on

        // Leaving a play area: the quest's cards close (the progress is already saved).
        bool wasPlaying = previous == State.Exploring || previous == State.CityCamera;
        bool playing = next == State.Exploring || next == State.CityCamera;
        if (wasPlaying && (!playing || changed)) quest.End();
        if (next != State.CityCamera) questInCamera = false;

        if (next != State.Adjusting)
        {
            adjust.End();
            editing = false;
        }
        // Leaving the ask screen drops a recording and a question still on its way (Edit keeps the last answer).
        if (previous == State.Asking && next != State.Asking)
        {
            if (askRecorder != null) askRecorder.Cancel();
            if (askClient != null) askClient.Cancel();
            StopAskVoice();
        }
        if (next != State.CityCamera && cityContent.CurrentStatus != CityContent.Status.Idle)
            cityContent.Clear(); // the in-city academy or piece goes away
        if (!playing)
        {
            pieces.End(); // the item that is out goes away; the progress stays saved
            pendingExploreHint = null;
        }
        // The guide also runs with the camera on, to notice the user walking away.
        if (next != State.Guiding && next != State.CityCamera) guide.End();
        farSince = -1f;
        // On the guide the screen stays on: people walk without touching it, and a sleeping phone can't buzz.
        Screen.sleepTimeout = next == State.Guiding ? SleepTimeout.NeverSleep : usualSleepTimeout;

        // The camera is off on the guide (the session is paused, if it runs).
        if (next == State.Guiding) startupGate.SetARPaused(true);
        else if (next == State.Scanning || next == State.CityCamera) startupGate.SetARPaused(false);
        if (footprint != null) footprint.SetVisible(next == State.Adjusting); // only while adjusting
        if (archModel != null) archModel.SetOutlineVisible(next == State.Adjusting);
        ApplySeeThrough();
        ui.SetLeaveConfirmVisible(false);
        if (next != State.Scanning && next != State.Placing) ui.HideCoach();
        if (next != State.Adjusting) ui.HideGesturesCoach();
        ui.SetAnalyticsConfirmVisible(next == State.ChoosingSite && !Analytics.ConsentAsked);
        if (previous == State.ChoosingSite && next != State.ChoosingSite && siteSuggester != null) siteSuggester.End();
        ui.HideProgress();

        switch (next)
        {
            case State.ChoosingLanguage:
                ui.ShowScreen(AppScreen.Language);
                break;

            case State.ChoosingSite:
                placement.EndSearch();
                placement.SetPlanesVisible(false);
                RefreshSitesScreen();
                ui.ShowScreen(AppScreen.Sites);
                // Where the visitor is, for the suggestion (asks for location if needed; after the usage question).
                if (changed && Analytics.ConsentAsked && siteSuggester != null) siteSuggester.Begin();
                break;

            case State.ChoosingMode:
                placement.EndSearch();
                placement.SetPlanesVisible(false);
                RefreshModeScreen();
                ui.ShowScreen(AppScreen.Mode);
                break;

            case State.Guiding:
                placement.EndSearch();
                placement.SetPlanesVisible(false);
                cityTarget = quest.CityTargetIndex(cityTargets);
                if (CurrentCityTarget == null)
                    Debug.LogError("[AppController] No city target for the quest's current place.", this);
                ui.ShowScreen(AppScreen.Guide);
                guide.Begin(CurrentCityTarget); // raises Changed -> RefreshGuide
                RefreshGuide();
                break;

            case State.CityCamera:
                placement.EndSearch();
                placement.SetPlanesVisible(false);
                ui.ShowScreen(AppScreen.CityAR);
                RefreshOcclusionButton();
                guide.Begin(CurrentCityTarget);
                cityContent.Show(CurrentCityTarget); // raises Changed -> OnCityContentChanged
                // After Show (it clears the old content, which can end ArchPieces): seals can appear here too.
                pieces.Begin(GameMode.InCity);
                break;

            case State.Starting:
                ui.SetStartingDetail("");
                ui.ShowScreen(AppScreen.Starting);
                break;

            case State.Blocked:
            case State.SessionEnded:
                placement.EndSearch();
                ui.ShowScreen(AppScreen.Blocked);
                break;

            case State.Scanning:
                if (!placement.IsSearching) placement.BeginSearch();
                placement.SetPlanesVisible(true);
                ui.SetScanHint(Localization.Ui("scan.hint"));
                ui.SetPlaceEnabled(false);
                ui.ShowScreen(AppScreen.Scan);
                scanningSince = Time.unscaledTime;
                scanTip = -1;
                if (previous != State.Placing && PlayerPrefs.GetInt(CoachSeenKey, 0) == 0) ShowCoach("first");
                break;

            case State.Placing:
                ui.SetScanHint(Localization.Ui("scan.aim"));
                ui.SetPlaceEnabled(!placement.IsPlacing);
                ui.ShowScreen(AppScreen.Scan);
                break;

            case State.Adjusting:
                adjustCommands = 0;
                placement.EndSearch();
                placement.SetPlanesVisible(false); // the model is easier to see without them
                ui.PrepareAdjust(AskMode, editing);
                ui.SetScaleRange(adjust.MinScale, adjust.MaxScale); // the bust has its own sizes
                ui.ShowScreen(AppScreen.Adjust);
                adjust.Begin(); // raises Changed -> RefreshAdjustPanel
                if (PlayerPrefs.GetInt(GesturesCoachSeenKey, 0) == 0) ShowGesturesCoach("first");
                break;

            case State.Exploring:
                RefreshOcclusionButton();
                ui.ShowScreen(AppScreen.Explore);
                pieces.Begin(Mode); // raises Changed -> RefreshPlayPanels
                quest.Begin(Mode);
                RefreshExplorePanel();
                break;

            case State.Asking:
                askTyping = false;
                ui.ShowScreen(AppScreen.Ask);
                RefreshAskPanel();
                break;
        }

        // The menu stays open across a state change (e.g. walking away from the In Iasi camera to the guide), with
        // the rows of the new state; it closes only where there is no menu (leaving the mode, Edit).
        if (changed && ui.IsMenuOpen)
        {
            if (MenuAvailable) ShowMenu();
            else ui.CloseMenu();
        }

        if (changed) StateChanged?.Invoke(next);
    }
}
