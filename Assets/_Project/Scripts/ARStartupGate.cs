using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.ARFoundation;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

/// <summary>
/// Starts AR only when it is safe to do so, and stops it for good if that stops being true.
///
/// Nothing happens until Begin() is called (AppController does it when a mode that needs AR is chosen).
/// BeginLocationOnly() asks only for precise location and doesn't start AR (the in-city mode guides the
/// user with the camera off); Begin() later asks for the camera too and starts AR.
/// SetARPaused() pauses the running AR session (camera off) and resumes it.
///
/// Rules (both permissions are MANDATORY):
///   - On Begin(): ask for the camera, then precise location, one dialog at a time.
///     If either is missing, AR does not start; a card offers "Try again" and "Open settings"
///     until both are granted. Coming back from Settings with both granted starts AR by itself.
///   - Then: check ARCore / Google Play Services for AR, and activate the "AR Session" and
///     "ARCore Extensions" objects (in that order: Extensions hooks into the session's
///     subsystem when it is enabled, so the session must exist first).
///   - While running: if a permission disappears, AR is switched off, SessionInvalidated is
///     raised (everything from this session is dropped; saved data stays), and the app shows a
///     final "Close app" card. Usually Android itself kills and restarts the app when a
///     permission is revoked; this check is the safety net for when it doesn't.
///
/// Why the gate at all: ARCore Extensions (v1.57) gives the AR session about 60 frames to start
/// after it is enabled, then calls into ARCore anyway; with a permission dialog still open the
/// app crashed after 1 to 2 seconds. And with Geospatial enabled, ARCore refuses to configure the
/// session without precise location, so the camera never started.
///
/// The gate has no UI of its own: it reports through StatusChanged, and AppController shows it.
/// Scene setup: untick (deactivate) the "AR Session" and "ARCore Extensions" objects and assign them here.
/// </summary>
public class ARStartupGate : MonoBehaviour
{
    public enum Status
    {
        Starting,         // asking permissions / checking ARCore; see Detail
        Blocked,          // AR can't start yet; the user can fix it (see the Can* flags)
        Running,          // AR objects are on, both permissions granted
        LocationReady,    // BeginLocationOnly(): precise location granted, AR not started
        PermissionsLost,  // a permission was revoked while running; final, only "Close app"
    }

    [Header("Leave these INACTIVE in the scene; the gate turns them on")]
    [SerializeField] GameObject arSessionObject;
    [SerializeField] GameObject arCoreExtensionsObject;

    [Header("While running")]
    [Tooltip("How often (seconds) to check that both permissions are still granted.")]
    [SerializeField] float permissionCheckInterval = 1f;

#pragma warning disable 0414 // read only in the Editor
    [Header("Editor")]
    [Tooltip("Play mode only: skip permissions and ARCore checks and report Running, so the in-AR UI " +
             "can be previewed. AR objects are not switched on in the Editor. Untick to preview the " +
             "'not supported' card. Right-click the component, then 'Test: simulate permission loss', " +
             "to preview that card.")]
    [SerializeField] bool previewInEditor = true;
#pragma warning restore 0414

    [Header("Events")]
    [Tooltip("Raised once, when AR has been switched on.")]
    public UnityEvent onARStarted;

    /// <summary>Raised whenever Status or its texts change.</summary>
    public event Action<ARStartupGate> StatusChanged;

    /// <summary>
    /// AR was stopped because a permission was revoked. Drop everything belonging to this
    /// session (placed model, anchors, unsaved adjustments). Saved data must be kept.
    /// </summary>
    public event Action SessionInvalidated;

    public Status CurrentStatus { get; private set; } = Status.Starting;
    /// <summary>While Starting: what the gate is waiting for.</summary>
    public string Detail => detailKey == null ? "" : Localization.Ui(detailKey);
    public string BlockedTitle => blockedTitleKey == null ? "" : Localization.Ui(blockedTitleKey);
    public string BlockedMessage => blockedMessage == null ? "" : blockedMessage();

    // Which text, not the text itself: read in the language of the moment (it can change while a card shows).
    string detailKey, blockedTitleKey;
    Func<string> blockedMessage;

    public bool CanRetry { get; private set; }
    public bool CanOpenSettings { get; private set; }
    public bool CanClose { get; private set; }

    public bool ARStarted => CurrentStatus == Status.Running;
    /// <summary>Begin() has been called: until then the gate does nothing.</summary>
    public bool Requested { get; private set; }
    /// <summary>Begin() (not only BeginLocationOnly()) was called: AR is wanted.</summary>
    public bool WantsAR { get; private set; }
    /// <summary>AR is running but paused by SetARPaused(true).</summary>
    public bool ARPaused { get; private set; }

    enum Answer { Pending, Granted, Denied }
    Answer lastAnswer;
    Coroutine running;
    bool asking;                 // a permission dialog of ours is (about to be) on screen
    bool focusLostWhileAsking;   // the dialog actually appeared (it takes focus from the app)
    float focusRegainedAt;
#pragma warning disable 0414 // read only on the phone
    float nextPermissionCheck;
#pragma warning restore 0414

    // Startup
    void Start()
    {
        if (arSessionObject != null && arSessionObject.activeSelf)
            Debug.LogWarning("[ARStartupGate] 'AR Session' is active in the scene. " +
                             "Untick it so the gate can start it safely.");
        if (arCoreExtensionsObject != null && arCoreExtensionsObject.activeSelf)
            Debug.LogWarning("[ARStartupGate] 'ARCore Extensions' is active in the scene. " +
                             "Untick it so the gate can start it safely.");
    }

    /// <summary>Editor tests only: pretend a permission is missing, so the app's "why" card shows.</summary>
    public static bool EditorPretendMissing;

    /// <summary>True when Android would ask for a permission this start needs (the app explains first).</summary>
    public bool NeedsPermissionAsk(bool wantsAR)
    {
#if UNITY_EDITOR
        return EditorPretendMissing;
#elif UNITY_ANDROID
        return !((!wantsAR || HasCamera()) && HasPreciseLocation());
#else
        return false;
#endif
    }

    /// <summary>Starts the startup sequence (permissions, ARCore checks, then AR).</summary>
    public void Begin()
    {
        Requested = true;
        WantsAR = true;
        Retry();
    }

    /// <summary>Asks only for precise location (reports LocationReady); AR is not started.</summary>
    public void BeginLocationOnly()
    {
        Requested = true;
        if (CurrentStatus == Status.Running || CurrentStatus == Status.LocationReady)
        {
            StatusChanged?.Invoke(this); // already there: report it again
            return;
        }
        Retry();
    }

    /// <summary>
    /// Pauses (true) or resumes (false) the running AR session: the camera stops while paused.
    /// Tracking starts again on resume.
    /// </summary>
    public void SetARPaused(bool paused)
    {
        if (CurrentStatus != Status.Running || arSessionObject == null || ARPaused == paused) return;
        var session = arSessionObject.GetComponent<ARSession>();
        if (session == null) return;
        session.enabled = !paused;
        ARPaused = paused;
        Debug.Log(paused ? "[ARStartupGate] AR paused (camera off)." : "[ARStartupGate] AR resumed.");
    }

    /// <summary>
    /// Start the startup sequence again (the "Try again" button). Asks again for missing permissions.
    /// </summary>
    public void Retry()
    {
        if (!Requested) return;
        if (CurrentStatus == Status.Running || CurrentStatus == Status.PermissionsLost || running != null) return;
        running = StartCoroutine(StartupRoutine());
    }

    IEnumerator StartupRoutine()
    {
#if UNITY_EDITOR
        // The Editor has no runtime permissions and no ARCore.
        if (previewInEditor)
        {
            if (!WantsAR)
            {
                SetLocationReady();
                running = null;
                yield break;
            }
            SetRunning();
            running = null;
            yield break;
        }
#elif UNITY_ANDROID
        // 1. Camera, then precise location. Both are asked before deciding, so a single card
        //    can list everything that's missing.
        if (WantsAR && !HasCamera())
        {
            SetStarting("gate.waitCamera");
            yield return Ask(new[] { Permission.Camera }, Permission.Camera);
        }

        if (!HasPreciseLocation())
        {
            SetStarting("gate.waitLocation");
            // Android 12+ ignores a request for precise location on its own: ask for both.
            yield return Ask(new[] { Permission.FineLocation, Permission.CoarseLocation }, Permission.FineLocation);
        }

        if (!HasNeededPermissions())
        {
            SetBlocked(WantsAR ? "permissions" : "location",
                WantsAR ? "gate.permissionsNeeded" : "gate.locationNeeded", MissingPermissionsMessage,
                canRetry: true, canOpenSettings: true, canClose: false);
            running = null;
            yield break;
        }
#endif
        if (!WantsAR)
        {
            SetLocationReady();
            running = null;
            yield break;
        }

        // 2. ARCore support and installation (Google Play Services for AR).
        SetStarting("gate.checkingARCore");
        if (ARSession.state == ARSessionState.None || ARSession.state == ARSessionState.CheckingAvailability)
            yield return ARSession.CheckAvailability();

        if (ARSession.state == ARSessionState.Unsupported)
        {
            SetBlocked("ar_not_supported", "gate.notSupported.title",
                () => Localization.Ui("gate.notSupported.text"),
                canRetry: false, canOpenSettings: false, canClose: false);
            running = null;
            yield break;
        }

        if (ARSession.state == ARSessionState.NeedsInstall)
        {
            SetStarting("gate.installing");
            yield return ARSession.Install();
            if (ARSession.state == ARSessionState.NeedsInstall || ARSession.state == ARSessionState.Unsupported)
            {
                SetBlocked("play_services_for_ar", "gate.playServices.title",
                    () => Localization.Ui("gate.playServices.text"),
                    canRetry: true, canOpenSettings: false, canClose: false);
                running = null;
                yield break;
            }
        }

        // 3. Start. ORDER MATTERS: the AR Session first, then ARCore Extensions.
        if (arSessionObject != null) arSessionObject.SetActive(true);
        if (arCoreExtensionsObject != null) arCoreExtensionsObject.SetActive(true);

        SetRunning();
        running = null;
    }

#if UNITY_ANDROID
    static bool HasCamera() => Permission.HasUserAuthorizedPermission(Permission.Camera);
    static bool HasPreciseLocation() => Permission.HasUserAuthorizedPermission(Permission.FineLocation);
    bool HasNeededPermissions() => (!WantsAR || HasCamera()) && HasPreciseLocation();

    string MissingPermissionsMessage()
    {
        if (!WantsAR) return Localization.Ui("gate.locationOnly");
        string text = Localization.Ui("gate.bothIntro") + "\n";
        if (!HasCamera()) text += "\n" + Localization.Ui("gate.cameraWhy");
        if (!HasPreciseLocation()) text += "\n" + Localization.Ui("gate.locationWhy");
        text += "\n\n" + Localization.Ui("gate.bothOutro");
        return text;
    }

    /// Requests permissions and waits until the answer for <paramref name="key"/> is known.
    IEnumerator Ask(string[] permissions, string key)
    {
        lastAnswer = Answer.Pending;
        asking = true;
        focusLostWhileAsking = false;

        var callbacks = new PermissionCallbacks();
        callbacks.PermissionGranted += name => { if (name == key) lastAnswer = Answer.Granted; };
        callbacks.PermissionDenied += name => { if (name == key) lastAnswer = Answer.Denied; };
        Permission.RequestUserPermissions(permissions, callbacks);

        float waited = 0f;
        while (lastAnswer == Answer.Pending)
        {
            yield return null;
            waited += Time.unscaledDeltaTime;

            if (Permission.HasUserAuthorizedPermission(key)) { lastAnswer = Answer.Granted; break; }

            // Safety nets, in case no callback arrives (devices differ on "don't ask again"):
            // no dialog appeared at all -> Android refused without asking;
            if (!focusLostWhileAsking && waited > 2f) lastAnswer = Answer.Denied;
            // the dialog closed and the permission still isn't granted.
            if (focusLostWhileAsking && Application.isFocused &&
                Time.realtimeSinceStartup - focusRegainedAt > 1f) lastAnswer = Answer.Denied;
        }
        asking = false;
    }
#endif

    // While running
    void Update()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (CurrentStatus != Status.Running || Time.unscaledTime < nextPermissionCheck) return;
        nextPermissionCheck = Time.unscaledTime + permissionCheckInterval;
        if (!HasCamera() || !HasPreciseLocation()) EnterPermissionsLost();
#endif
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            if (asking) focusLostWhileAsking = true;
            return;
        }
        focusRegainedAt = Time.realtimeSinceStartup;

#if UNITY_ANDROID && !UNITY_EDITOR
        if (asking) return; // our own dialog closing; Ask() handles the answer

        if (CurrentStatus == Status.Running)
        {
            if (!HasCamera() || !HasPreciseLocation()) EnterPermissionsLost();
        }
        else if (CurrentStatus == Status.Blocked && CanRetry && HasNeededPermissions())
        {
            // Allowed in Settings while we were away: go on without another tap.
            Retry();
        }
#endif
    }

    void EnterPermissionsLost()
    {
        if (CurrentStatus == Status.PermissionsLost) return;
        Debug.Log("[ARStartupGate] A permission was revoked while running: stopping AR.");

        // Stop AR in the reverse order of starting.
        if (arCoreExtensionsObject != null) arCoreExtensionsObject.SetActive(false);
        if (arSessionObject != null) arSessionObject.SetActive(false);

        CurrentStatus = Status.PermissionsLost;
        detailKey = null;
        blockedTitleKey = "gate.removed.title";
        Analytics.Capture("ar_blocked", Analytics.Props("reason", "permission_revoked"));
        blockedMessage = () => Localization.Ui("gate.removed.text");
        CanRetry = false;
        CanOpenSettings = false;
        CanClose = true;

        SessionInvalidated?.Invoke();
        StatusChanged?.Invoke(this);
    }

    [ContextMenu("Test: simulate permission loss")]
    void SimulatePermissionLoss()
    {
        if (Application.isPlaying && CurrentStatus == Status.Running) EnterPermissionsLost();
    }

    // Actions for buttons
    /// <summary>Opens this app's Android settings page.</summary>
    public void OpenAppSettings()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
        using (var uriClass = new AndroidJavaClass("android.net.Uri"))
        using (var uri = uriClass.CallStatic<AndroidJavaObject>("parse", "package:" + Application.identifier))
        using (var intent = new AndroidJavaObject("android.content.Intent",
                   "android.settings.APPLICATION_DETAILS_SETTINGS", uri))
        {
            intent.Call<AndroidJavaObject>("addFlags", 0x10000000); // FLAG_ACTIVITY_NEW_TASK
            activity.Call("startActivity", intent);
        }
#endif
    }

    /// <summary>Closes the app (the "Close app" button after a permission was revoked).</summary>
    public void QuitApp()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Status reporting
    void SetStarting(string key)
    {
        CurrentStatus = Status.Starting;
        detailKey = key;
        StatusChanged?.Invoke(this);
    }

    void SetBlocked(string reason, string titleKey, Func<string> message, bool canRetry, bool canOpenSettings,
                    bool canClose)
    {
        Analytics.Capture("ar_blocked", Analytics.Props("reason", reason));
        CurrentStatus = Status.Blocked;
        blockedTitleKey = titleKey;
        blockedMessage = message;
        CanRetry = canRetry;
        CanOpenSettings = canOpenSettings;
        CanClose = canClose;
        Debug.Log($"[ARStartupGate] Blocked: {BlockedTitle}");
        StatusChanged?.Invoke(this);
    }

    void SetLocationReady()
    {
        CurrentStatus = Status.LocationReady;
        detailKey = null;
        StatusChanged?.Invoke(this);
    }

    void SetRunning()
    {
        CurrentStatus = Status.Running;
        detailKey = null;
        nextPermissionCheck = Time.unscaledTime + permissionCheckInterval;
        StatusChanged?.Invoke(this);
        onARStarted?.Invoke();
    }
}
