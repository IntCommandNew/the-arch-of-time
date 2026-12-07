using System;
using System.Collections;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

/// <summary>
/// The university's historic places, one experience each (the larger app's places; README "Part of a larger
/// project"). Only the academy is open so far. The order is the places screen's order.
/// </summary>
public enum Site
{
    Academy,   // Academia Mihaileana: The Arch of Time (In Iasi, Anywhere, Ask Sturdza)
    LaBalena,  // "La Balena", on the student campus: in the works
    FirstHome, // the university's first home (Universitatea Veche, today UMF's): in the works
}

/// <summary>
/// The places screen's suggestion: the open place nearest to the visitor that they haven't completed yet.
///
/// Begin() (AppController, when the places screen opens): asks for location if it isn't granted yet (once per
/// launch; precise + approximate together, as Android 12+ ignores a request for precise alone), then starts
/// Android's location service and waits for a position (at most locateSeconds). Changed is raised when it starts
/// and when it ends, with or without a position. End() stops the location service again if Begin() started it.
/// Nothing here touches AR: the startup gate starts AR only once a mode is chosen.
/// Without a position (refused, location off, no fix in time) the suggestion is the first open place not completed.
/// The position stays on the phone: it is never sent anywhere (not with the usage data either).
/// </summary>
public class SiteSuggester : MonoBehaviour
{
    [Tooltip("The academy's place is the In Iasi academy target (the spot set in the app).")]
    [SerializeField] CityTargets cityTargets;
    [Tooltip("La Balena (Google Maps, user, 6 Dec 2026).")]
    [SerializeField] double laBalenaLatitude = 47.17556234841722;
    [SerializeField] double laBalenaLongitude = 27.570641825982083;
    [Tooltip("The university's first home, Universitatea Veche (Google Maps, user, 6 Dec 2026).")]
    [SerializeField] double firstHomeLatitude = 47.16819205281919;
    [SerializeField] double firstHomeLongitude = 27.584476677126126;
#pragma warning disable 0414 // read only on the phone
    [Tooltip("How long to wait for a position before suggesting without one (seconds).")]
    [SerializeField] float locateSeconds = 15f;
#pragma warning restore 0414

#pragma warning disable 0414 // read only in the Editor
    [Header("Editor")]
    [Tooltip("Editor only: the visitor is here (both 0: no position, the suggestion without a distance).")]
    [SerializeField] double editorLatitude;
    [SerializeField] double editorLongitude;
#pragma warning restore 0414

    /// <summary>Locating started or ended (with or without a position).</summary>
    public event Action Changed;

    /// <summary>Asking for location or waiting for a position.</summary>
    public bool Locating { get; private set; }

    /// <summary>A position was found this launch (the last one is kept).</summary>
    public bool HasPosition { get; private set; }

    double latitude, longitude;
    bool askedThisLaunch;    // the permission dialog is shown at most once per launch
    bool startedService;     // Input.location was started here (and is stopped here)
    bool focusLost;
    float focusBackAt;
    Coroutine running;

    /// <summary>Find the visitor's position (asking for location first if needed). Changed reports the result.</summary>
    public void Begin()
    {
        if (running != null) return;
        running = StartCoroutine(Locate());
    }

    /// <summary>Stop looking (leaving the places screen); a position already found is kept.</summary>
    public void End()
    {
        if (running != null) StopCoroutine(running);
        running = null;
        StopService();
        if (!Locating) return;
        Locating = false;
        Changed?.Invoke();
    }

    /// <summary>Metres from the visitor to a place, or NaN without a position.</summary>
    public double DistanceTo(Site site)
    {
        if (!HasPosition || !TryGetLocation(site, out double siteLatitude, out double siteLongitude))
            return double.NaN;
        return GeoMath.Distance(latitude, longitude, siteLatitude, siteLongitude);
    }

    /// <summary>
    /// The place to suggest: of the open places not completed, the nearest one (with a position), else the first
    /// in the screen's order. False if there is none (all open places completed).
    /// </summary>
    public bool TrySuggest(Func<Site, bool> isOpen, Func<Site, bool> isCompleted, out Site suggested)
    {
        suggested = Site.Academy;
        bool found = false;
        double best = double.PositiveInfinity;
        foreach (Site site in Enum.GetValues(typeof(Site)))
        {
            if (!isOpen(site) || isCompleted(site)) continue;
            double distance = DistanceTo(site);
            if (found && !(distance < best)) continue; // NaN (no position) keeps the first one
            suggested = site;
            best = distance;
            found = true;
        }
        return found;
    }

    bool TryGetLocation(Site site, out double siteLatitude, out double siteLongitude)
    {
        siteLatitude = siteLongitude = 0;
        switch (site)
        {
            case Site.LaBalena:
                siteLatitude = laBalenaLatitude;
                siteLongitude = laBalenaLongitude;
                return true;
            case Site.FirstHome:
                siteLatitude = firstHomeLatitude;
                siteLongitude = firstHomeLongitude;
                return true;
            default:
                if (cityTargets == null) return false;
                foreach (var target in cityTargets.targets)
                {
                    if (target.kind != CityTargetKind.Academy) continue;
                    siteLatitude = target.latitude;
                    siteLongitude = target.longitude;
                    return true;
                }
                return false;
        }
    }

    IEnumerator Locate()
    {
        Locating = true;
        Changed?.Invoke();
#if UNITY_EDITOR
        yield return null;
        if (editorLatitude != 0 || editorLongitude != 0) SetPosition(editorLatitude, editorLongitude);
#elif UNITY_ANDROID
        if (!HasLocationPermission() && !askedThisLaunch)
        {
            askedThisLaunch = true;
            yield return AskForLocation();
        }
        if (HasLocationPermission() && Input.location.isEnabledByUser)
        {
            if (Input.location.status == LocationServiceStatus.Stopped ||
                Input.location.status == LocationServiceStatus.Failed)
            {
                Input.location.Start(50f, 10f);
                startedService = true;
            }
            float waited = 0f;
            while (waited < locateSeconds && (Input.location.status == LocationServiceStatus.Initializing ||
                   (Input.location.status == LocationServiceStatus.Running && Input.location.lastData.timestamp <= 0)))
            {
                yield return null;
                waited += Time.unscaledDeltaTime;
            }
            if (Input.location.status == LocationServiceStatus.Running && Input.location.lastData.timestamp > 0)
                SetPosition(Input.location.lastData.latitude, Input.location.lastData.longitude);
            Debug.Log(HasPosition
                ? $"[SiteSuggester] Position found in {waited:0.0} s."
                : $"[SiteSuggester] No position after {waited:0.0} s ({Input.location.status}).");
            StopService();
        }
        else
        {
            Debug.Log("[SiteSuggester] No location (not allowed or switched off): suggesting without a distance.");
        }
#else
        yield return null;
#endif
        Locating = false;
        running = null;
        Changed?.Invoke();
    }

    void SetPosition(double newLatitude, double newLongitude)
    {
        latitude = newLatitude;
        longitude = newLongitude;
        HasPosition = true;
    }

    void StopService()
    {
        if (!startedService) return;
        startedService = false;
        if (Input.location.status != LocationServiceStatus.Stopped) Input.location.Stop();
    }

    void OnDisable() => End();

#if UNITY_ANDROID
    static bool HasLocationPermission() =>
        Permission.HasUserAuthorizedPermission(Permission.FineLocation) ||
        Permission.HasUserAuthorizedPermission(Permission.CoarseLocation);

    /// Asks for location (one dialog) and waits until it is answered.
    IEnumerator AskForLocation()
    {
        int answers = 0;
        var callbacks = new PermissionCallbacks();
        callbacks.PermissionGranted += _ => answers++;
        callbacks.PermissionDenied += _ => answers++;
        focusLost = false;
        Permission.RequestUserPermissions(new[] { Permission.FineLocation, Permission.CoarseLocation }, callbacks);

        float waited = 0f;
        while (answers < 2)
        {
            yield return null;
            waited += Time.unscaledDeltaTime;
            // Safety nets, as in ARStartupGate (devices differ): no dialog at all (Android answered by itself),
            // or the dialog closed without both answers arriving.
            if (!focusLost && waited > 2f) break;
            if (focusLost && Application.isFocused && Time.realtimeSinceStartup - focusBackAt > 1f) break;
        }
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused) focusLost = true;
        else focusBackAt = Time.realtimeSinceStartup;
    }
#endif
}
