using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The "Then & Now" photo, step 1: takes the camera view with the academy as the user sees it, without the
/// interface (hidden for the one frame that is captured).
///
/// Then ThenPlate draws the "Then" half: the academy as an engraving.
///
/// Setup: on App; AppUI from the UI object, PlacementController, ArchModel and ThenPlate from App.
/// AppController calls Take().
/// </summary>
public class PhotoCapture : MonoBehaviour
{
    [SerializeField] AppUI ui;
    [SerializeField] PlacementController placement;
    [Tooltip("For the bust, left out of the Then plate.")]
    [SerializeField] ArchModel archModel;
    [SerializeField] ThenPlate thenPlate;

    [Header("Is the academy in the photo?")]
    [Tooltip("Share of the screen the academy must cover (when its middle is outside the view).")]
    [Range(0f, 0.5f)]
    [SerializeField] float minCoverage = 0.05f;
    [Tooltip("The academy's middle counts as in view inside this margin from the screen's edges.")]
    [Range(0f, 0.4f)]
    [SerializeField] float middleMargin = 0.1f;

    /// <summary>A photo is being taken (the interface is hidden).</summary>
    public bool Busy { get; private set; }

    /// <summary>
    /// The shot as the screen showed it ("Now"), and the academy as an engraving ("Then", null if it couldn't be
    /// drawn). The receiver owns the textures.
    /// </summary>
    public event Action<Texture2D, Texture2D> Taken;

    const float MaxWaitSeconds = 1f;
    const int GridColumns = 9, GridRows = 19; // rays across the screen, about square cells on a phone
    readonly List<Renderer> renderers = new();
    bool grabbed;
    Texture2D grabbedShot;

    /// <summary>Starts a photo. False if one is already being taken.</summary>
    public bool Take()
    {
        if (Busy || ui == null) return false;
        StartCoroutine(Capture());
        return true;
    }

    IEnumerator Capture()
    {
        Busy = true;
        grabbed = false;
        grabbedShot = null;
        ui.SetHiddenForPhoto(true);

        // The frame is grabbed by its own routine; if no frame is drawn in time (the app was paused, or in the
        // Editor the Game view is hidden), give up rather than leave the interface hidden.
        var grab = StartCoroutine(GrabNextFrame());
        float giveUpAt = Time.unscaledTime + MaxWaitSeconds;
        while (!grabbed && Time.unscaledTime < giveUpAt) yield return null;
        if (!grabbed)
        {
            StopCoroutine(grab);
            Debug.LogWarning("[PhotoCapture] No frame was drawn in time: no photo.");
        }
        ui.SetHiddenForPhoto(false);
        Busy = false;

        var shot = grabbedShot;
        grabbedShot = null;
        if (shot == null) yield break;
        Debug.Log($"[PhotoCapture] Taken: {shot.width} x {shot.height}, {shot.graphicsFormat}, " +
                  $"sRGB {shot.isDataSRGB}");
        shot = AsSrgb(shot);
        Texture2D then = null;
        if (thenPlate != null && placement != null && placement.AcademyModel != null)
        {
            float started = Time.realtimeSinceStartup;
            then = thenPlate.Render(placement.AcademyModel, archModel != null ? archModel.Sturdza : null);
            if (then != null)
            {
                Debug.Log($"[PhotoCapture] Then plate: {then.width} x {then.height}, " +
                          $"{(Time.realtimeSinceStartup - started) * 1000f:0} ms");
            }
        }

        if (Taken != null)
        {
            Taken.Invoke(shot, then);
            yield break;
        }
        Destroy(shot);
        if (then != null) Destroy(then);
    }

    IEnumerator GrabNextFrame()
    {
        // The interface is left out from the next frame on: capture at the end of that frame.
        yield return null;
        yield return new WaitForEndOfFrame();
        try
        {
            grabbedShot = ScreenCapture.CaptureScreenshotAsTexture();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[PhotoCapture] The capture failed: {e.Message}");
        }
        grabbed = true;
    }

    /// <summary>
    /// The academy is in the camera's view: its middle is on the screen, or it covers at least minCoverage of
    /// the screen (close to a full-size academy, its middle can be off the screen). Rays through a grid of screen
    /// points are tested against the bounds of the academy's parts. Coverage: the share of rays that hit.
    /// </summary>
    public bool AcademyInView(out float coverage)
    {
        coverage = 0f;
        Camera view = placement != null && placement.ArCamera != null ? placement.ArCamera : Camera.main;
        Transform academy = placement != null ? placement.AcademyModel : null;
        if (view == null || academy == null) return false;

        academy.GetComponentsInChildren(false, renderers);
        var parts = new List<Bounds>(renderers.Count);
        foreach (var r in renderers)
            if (r.enabled && !(r is ParticleSystemRenderer)) parts.Add(r.bounds);
        renderers.Clear();
        if (parts.Count == 0) return false;

        Bounds all = parts[0];
        foreach (var b in parts) all.Encapsulate(b);
        Vector3 middle = view.WorldToViewportPoint(all.center);
        bool middleInView = middle.z > 0f &&
                            middle.x >= middleMargin && middle.x <= 1f - middleMargin &&
                            middle.y >= middleMargin && middle.y <= 1f - middleMargin;

        int hits = 0;
        for (int x = 0; x < GridColumns; x++)
        {
            for (int y = 0; y < GridRows; y++)
            {
                Ray ray = view.ViewportPointToRay(new Vector3((x + 0.5f) / GridColumns, (y + 0.5f) / GridRows, 0f));
                foreach (var b in parts)
                {
                    if (!b.IntersectRay(ray)) continue;
                    hits++;
                    break;
                }
            }
        }
        coverage = hits / (float)(GridColumns * GridRows);
        return middleInView || coverage >= minCoverage;
    }

    // The shot as the print needs it (phone tests, 5 Dec 2026):
    // - The capture comes back marked as linear while it holds the screen's sRGB colours (linear colour space): the
    //   print encoded them a second time and the photo came out washed out. The copy is marked sRGB.
    // - The shadows (cast and contact) are blended over the camera image and leave the screen's alpha below 1
    //   (down to 0.68): on the print's paper they came out grey. The copy is fully opaque.
    static Texture2D AsSrgb(Texture2D shot)
    {
        var copy = new Texture2D(shot.width, shot.height, TextureFormat.RGBA32, false, false);
        if (shot.format == TextureFormat.RGBA32)
            copy.LoadRawTextureData(shot.GetRawTextureData<byte>());
        else
            copy.SetPixels32(shot.GetPixels32());
        var pixels = copy.GetRawTextureData<Color32>();
        for (int i = 0; i < pixels.Length; i++)
        {
            Color32 c = pixels[i];
            c.a = 255;
            pixels[i] = c;
        }
        copy.Apply(false);
        Destroy(shot);
        return copy;
    }

    void OnDisable()
    {
        // Stopped halfway (the routines end with the component): never leave the interface hidden.
        if (!Busy) return;
        Busy = false;
        ui?.SetHiddenForPhoto(false);
    }
}
