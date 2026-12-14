using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// The Place step: finds the ground at the centre of the screen, shows the reticle there and, on
/// Place(), creates an AR anchor at that point with the model on it (tabletop size, front facing the user).
///
/// It has no UI of its own: AppController starts and stops the search, calls Place() and Clear(),
/// and listens to GroundChanged / Placed / PlaceFailed.
///
/// Anchor and model: the anchor sits on the ground at the reticle point, its +Z pointing at the user
/// (level, at placement time). The model is its child with offset 0 and yaw +90 degrees, which turns the
/// model's front (-X) towards +Z. Adjust changes only the model's local transform (its offset from the anchor).
///
/// It places the academy (In Iasi, Anywhere) or Mihail Sturdza's bust (Ask Sturdza): SetKind chooses, before Place.
/// Scripts made for the academy (the arch, its outline, its contact shadow) follow AcademyModel, which is null
/// while the bust is placed.
/// </summary>
public class PlacementController : MonoBehaviour
{
    /// <summary>Which model Place puts down.</summary>
    public enum PlacedKind { Academy, Sturdza }

    [Header("AR (XR Origin and Main Camera)")]
    [SerializeField] ARRaycastManager raycastManager;
    [SerializeField] ARAnchorManager anchorManager;
    [SerializeField] Camera arCamera;

    [Header("Placement")]
    [Tooltip("The academy prefab (not the FBX).")]
    [SerializeField] GameObject modelPrefab;
    [SerializeField] PlacementReticle reticle;
    [Tooltip("Model scale when first placed. 1 = the model's own size (about 0.7 m): tabletop.")]
    [SerializeField] float initialScale = 1f;
    [Tooltip("Mihail Sturdza's bust on its pedestal, at life size (scale 1), front -X like the academy.")]
    [SerializeField] GameObject sturdzaPrefab;
    [Tooltip("Child of the bust that 'Hide the pedestal' hides.")]
    [SerializeField] string pedestalChild = "Pedestal";
    [Tooltip("Seconds the ground may be lost before the reticle hides (stops flicker).")]
    [SerializeField] float groundLostDelay = 0.5f;
    [Tooltip("Layer of the AR plane prefab. Planes are hidden by taking this layer out of the camera's " +
             "culling mask, so detection and raycasts keep working.")]
    [SerializeField] string planeLayer = "ARPlanes";

#pragma warning disable 0414 // read only in the Editor
    [Header("Editor")]
    [Tooltip("Play mode only (there is no AR in the Editor): pretend there is ground 1.2 m below the " +
             "camera and 1.5 m ahead, so the Place flow can be tried.")]
    [SerializeField] bool fakeGroundInEditor = true;
#pragma warning restore 0414

    /// <summary>Raised while searching, when ground appears under the reticle (true) or is lost (false).</summary>
    public event Action<bool> GroundChanged;
    /// <summary>Place() finished: the anchor and the model exist.</summary>
    public event Action Placed;
    /// <summary>Place() could not create the anchor (or there was no ground).</summary>
    public event Action PlaceFailed;

    public bool IsSearching { get; private set; }
    public bool HasGround { get; private set; }
    public bool IsPlacing { get; private set; }
    public bool HasModel => model != null;
    /// <summary>The anchor's transform (in the Editor a stand-in).</summary>
    public Transform AnchorTransform => anchorRoot;
    public Transform Model => model;
    /// <summary>The placed model when it is the academy, else null.</summary>
    public Transform AcademyModel => Kind == PlacedKind.Academy ? model : null;

    /// <summary>The AR camera (the user's view).</summary>
    public Camera ArCamera => arCamera;
    public PlacedKind Kind { get; private set; } = PlacedKind.Academy;

    /// <summary>Chooses the model the next Place puts down (ignored while a model is placed).</summary>
    public void SetKind(PlacedKind kind)
    {
        if (HasModel || IsPlacing) return;
        Kind = kind;
    }

    GameObject CurrentPrefab => Kind == PlacedKind.Sturdza ? sturdzaPrefab : modelPrefab;
    string BaseChild => Kind == PlacedKind.Sturdza ? pedestalChild : platformChild;

    [Tooltip("Child of the model that 'Hide base' hides.")]
    [SerializeField] string platformChild = "Platform";

    /// <summary>Whether the model's base (platform) is shown.</summary>
    public bool PlatformVisible
    {
        get
        {
            var platform = model != null ? model.Find(BaseChild) : null;
            var r = platform != null ? platform.GetComponentInChildren<Renderer>(true) : null;
            return r == null || r.enabled;
        }
    }

    public void SetPlatformVisible(bool visible)
    {
        var platform = model != null ? model.Find(BaseChild) : null;
        if (platform == null) return;
        foreach (var r in platform.GetComponentsInChildren<Renderer>(true)) r.enabled = visible;
    }

    /// Turns the model's front (-X) towards the anchor's +Z.
    static readonly Quaternion FrontTowardsAnchorZ = Quaternion.Euler(0f, 90f, 0f);

    static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    Pose groundPose;
    float lastGroundTime;
    ARAnchor arAnchor;
    Transform anchorRoot;
    Transform model;
    int placeVersion; // bumped by Clear(), so a Place() still in progress is thrown away

    // Diagnostics: ARCore can move an anchor when it corrects its tracking (user, 21 Nov 2026: the academy
    // jumped ~2 m after many pose_manager warnings). Jumps and tracking changes are logged, nothing is changed.
    const float AnchorJumpMetres = 0.15f;
    Vector3 lastAnchorPosition;
    bool anchorWatched;
    TrackingState lastAnchorState;
    ARSessionState lastSessionState;
    NotTrackingReason lastNotTrackingReason;

    // Search
    /// <summary>Starts looking for ground and showing the reticle.</summary>
    public void BeginSearch()
    {
        IsSearching = true;
        HasGround = false;
    }

    /// <summary>Stops looking for ground and hides the reticle.</summary>
    public void EndSearch()
    {
        IsSearching = false;
        HasGround = false;
        if (reticle != null) reticle.Hide();
    }

    void Update()
    {
        if (!IsSearching) return;

        if (TryGetGround(out var pose))
        {
            groundPose = pose;
            lastGroundTime = Time.unscaledTime;
            if (reticle != null) reticle.Show(pose);
            SetHasGround(true);
        }
        else if (HasGround && Time.unscaledTime - lastGroundTime > groundLostDelay)
        {
            if (reticle != null) reticle.Hide();
            SetHasGround(false);
        }
    }

    void LateUpdate() => WatchTracking();

    /// Logs an anchor jump (more than AnchorJumpMetres in one frame) and changes of the anchor's and the AR
    /// session's tracking, so a moved model can be traced in the phone's log.
    void WatchTracking()
    {
        if (ARSession.state != lastSessionState || ARSession.notTrackingReason != lastNotTrackingReason)
        {
            if (model != null)
                Debug.Log($"[PlacementController] AR session {ARSession.state}, tracking " +
                          $"{ARSession.notTrackingReason}.");
            lastSessionState = ARSession.state;
            lastNotTrackingReason = ARSession.notTrackingReason;
        }
        if (anchorRoot == null || model == null)
        {
            anchorWatched = false;
            return;
        }
        Vector3 position = anchorRoot.position;
        var state = arAnchor != null ? arAnchor.trackingState : TrackingState.Tracking;
        if (anchorWatched)
        {
            float moved = Vector3.Distance(position, lastAnchorPosition);
            if (moved > AnchorJumpMetres)
                Debug.LogWarning($"[PlacementController] The anchor jumped {moved:0.00} m in one frame (ARCore " +
                                 $"corrected its tracking): anchor {state}, session {ARSession.notTrackingReason}.");
            if (state != lastAnchorState) Debug.Log($"[PlacementController] Anchor tracking: {state}.");
        }
        lastAnchorPosition = position;
        lastAnchorState = state;
        anchorWatched = true;
    }

    /// <summary>
    /// True if a tap at <paramref name="screenPoint"/> (pixels, origin bottom left) lands on the ring: its ray meets
    /// the ring's plane within the ring (with a margin), or, for a ring small on screen, near its centre.
    /// </summary>
    public bool IsOnReticle(Vector2 screenPoint)
    {
        if (!IsSearching || !HasGround || reticle == null || !reticle.IsVisible || arCamera == null) return false;
        Transform ring = reticle.transform;
        Vector3 centre = ring.position;
        Ray ray = arCamera.ScreenPointToRay(screenPoint);
        if (new Plane(ring.up, centre).Raycast(ray, out float distance) &&
            Vector3.Distance(ray.GetPoint(distance), centre) <= reticle.OuterRadius * RingTapMargin)
            return true;
        Vector3 onScreen = arCamera.WorldToScreenPoint(centre);
        float minPixels = RingTapMinScreen * Mathf.Min(Screen.width, Screen.height);
        return onScreen.z > 0f && Vector2.Distance(screenPoint, onScreen) <= minPixels;
    }

    const float RingTapMargin = 1.3f;     // the ring's radius x this counts as on the ring
    const float RingTapMinScreen = 0.12f; // a ring far away: within this share of the screen's width of its centre

    /// <summary>Shows or hides the detected planes (they stay detected).</summary>
    public void SetPlanesVisible(bool visible)
    {
        int layer = LayerMask.NameToLayer(planeLayer);
        if (arCamera == null || layer < 0) return;
        if (visible) arCamera.cullingMask |= 1 << layer;
        else arCamera.cullingMask &= ~(1 << layer);
    }

    void SetHasGround(bool value)
    {
        if (HasGround == value) return;
        HasGround = value;
        GroundChanged?.Invoke(value);
    }

    /// Ground under the centre of the screen: the nearest upward-facing horizontal plane.
    bool TryGetGround(out Pose pose)
    {
        pose = default;
        if (arCamera == null) return false;

#if UNITY_EDITOR
        if (fakeGroundInEditor && ARSession.state < ARSessionState.SessionInitializing)
        {
            var cameraTransform = arCamera.transform;
            Vector3 point = cameraTransform.position + Flat(cameraTransform.forward) * 1.5f + Vector3.down * 1.2f;
            pose = new Pose(point, FacingCamera(point));
            return true;
        }
#endif

        if (raycastManager == null || raycastManager.subsystem == null) return false;

        var screenCentre = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        if (!raycastManager.Raycast(screenCentre, hits, TrackableType.PlaneWithinPolygon)) return false;

        foreach (var hit in hits) // nearest first
        {
            // Skip ceilings and walls (the plane manager detects horizontal planes facing down too).
            if (hit.trackable is ARPlane plane && plane.alignment == PlaneAlignment.HorizontalUp)
            {
                pose = new Pose(hit.pose.position, FacingCamera(hit.pose.position));
                return true;
            }
        }
        return false;
    }

    /// Level rotation whose +Z points from <paramref name="point"/> towards the camera.
    Quaternion FacingCamera(Vector3 point)
    {
        Vector3 toCamera = Flat(arCamera.transform.position - point);
        if (toCamera == Vector3.zero) toCamera = -Flat(arCamera.transform.forward);
        return toCamera == Vector3.zero ? Quaternion.identity : Quaternion.LookRotation(toCamera, Vector3.up);
    }

    static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v.sqrMagnitude < 1e-6f ? Vector3.zero : v.normalized;
    }

    // Place / clear
    /// <summary>
    /// Anchors the model where the reticle is. Raises Placed or PlaceFailed when done
    /// (creating an anchor can take a few frames).
    /// </summary>
    public async void Place()
    {
        if (IsPlacing || HasModel) return;
        if (CurrentPrefab == null)
        {
            Debug.LogError($"[PlacementController] Assign the {Kind} prefab.", this);
            PlaceFailed?.Invoke();
            return;
        }
        if (!HasGround)
        {
            PlaceFailed?.Invoke();
            return;
        }

        IsPlacing = true;
        int version = ++placeVersion;
        Pose pose = groundPose;

        ARAnchor newAnchor = null;
        Transform newRoot = null;
        try
        {
            if (anchorManager != null && anchorManager.enabled && anchorManager.subsystem != null)
            {
                var result = await anchorManager.TryAddAnchorAsync(pose);
                if (result.status.IsSuccess() && result.value != null)
                {
                    newAnchor = result.value;
                    newRoot = newAnchor.transform;
                }
                else
                {
                    Debug.LogWarning($"[PlacementController] The anchor could not be created ({result.status}).");
                }
            }
#if UNITY_EDITOR
            else
            {
                // No AR in the Editor: a plain object stands in for the anchor.
                newRoot = new GameObject("Anchor (Editor stand-in)").transform;
                newRoot.SetPositionAndRotation(pose.position, pose.rotation);
            }
#endif
        }
        catch (Exception e)
        {
            Debug.LogException(e, this);
        }

        if (version != placeVersion)
        {
            // Clear() was called while the anchor was being made: throw it away.
            RemoveAnchor(newAnchor, newRoot);
            return;
        }
        IsPlacing = false;

        if (newRoot == null)
        {
            PlaceFailed?.Invoke();
            return;
        }

        arAnchor = newAnchor;
        anchorRoot = newRoot;
        model = Instantiate(CurrentPrefab, anchorRoot).transform;
        model.localPosition = Vector3.zero;
        model.localRotation = FrontTowardsAnchorZ;
        model.localScale = Vector3.one * initialScale;

        string anchorName = arAnchor != null ? arAnchor.trackableId.ToString() : "Editor stand-in";
        Debug.Log($"[PlacementController] {Kind} placed at {pose.position} (anchor: {anchorName}).");
        Placed?.Invoke();
    }

    /// <summary>
    /// Puts the model on an anchor made elsewhere (the in-city mode's geospatial anchor), with the given
    /// local transform. This controller then owns the anchor: Clear() removes both.
    /// </summary>
    public void ShowOn(Transform root, Vector3 localPosition, Quaternion localRotation, float scale)
    {
        Clear();
        if (modelPrefab == null || root == null) return;
        anchorRoot = root;
        model = Instantiate(modelPrefab, anchorRoot).transform;
        model.localPosition = localPosition;
        model.localRotation = localRotation;
        model.localScale = Vector3.one * scale;
        Debug.Log($"[PlacementController] Model shown on {root.name}.");
    }

    /// <summary>Removes the model and its anchor (also cancels a Place() in progress).</summary>
    public void Clear()
    {
        placeVersion++;
        IsPlacing = false;

        if (model != null) Destroy(model.gameObject);
        model = null;

        RemoveAnchor(arAnchor, anchorRoot);
        arAnchor = null;
        anchorRoot = null;
    }

    void RemoveAnchor(ARAnchor anchor, Transform root)
    {
        // The anchor manager destroys the anchor's GameObject once ARCore has removed it.
        if (anchor != null && anchorManager != null && anchorManager.enabled && anchorManager.subsystem != null &&
            anchorManager.TryRemoveAnchor(anchor))
            return;
        if (root != null) Destroy(root.gameObject);
    }
}
