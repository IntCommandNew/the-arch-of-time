using System.Reflection;
using CesiumForUnity;
using Google.XR.ARCoreExtensions.GeospatialCreator;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Keeps the city anchors where they are when the city authoring scene opens (Editor only).
///
/// Right after a scene opens (or the scripts reload), Geospatial Creator's origin holds Google's default point
/// (Mountain View, California) until its Editor updater copies the Cesium georeference into it. Meanwhile
/// each anchor's first Update always sees a "changed" transform (its last position isn't saved) and
/// recomputes its latitude / longitude FROM its position, around that wrong origin. On 30 Nov 2026 this
/// saved three Iasi pieces at 37.4, -122.1 (their positions on the map were still right).
///
/// So, as soon as a scene with an origin opens: set the origin from the scene's Cesium georeference, then
/// tell each anchor its current place is already up to date, so the saved latitude / longitude stay as they
/// are. An anchor still far from the origin (a scene saved before this fix) gets a warning.
/// </summary>
[InitializeOnLoad]
public static class CityAuthoringOriginGuard
{
    // The same limit as Export (metres): farther than this from the origin, an anchor's place went wrong.
    const double MaxDistanceFromOrigin = 200000;

    static readonly MethodInfo FinishUpdate = typeof(ARGeospatialCreatorAnchor).GetMethod(
        "FinishUpdate", BindingFlags.Instance | BindingFlags.NonPublic);

    static CityAuthoringOriginGuard()
    {
        EditorSceneManager.sceneOpened += (scene, mode) => Guard();
        // After a script reload the open scene's anchors also start without their last position.
        Guard();
    }

    static void Guard()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var origins = Object.FindObjectsByType<ARGeospatialCreatorOrigin>(FindObjectsSortMode.None);
        if (origins.Length == 0) return;

        var origin = origins[0];
        var georeference = origin.GetComponent<CesiumGeoreference>();
        if (georeference == null)
        {
            Debug.LogWarning("[CityAuthoringOriginGuard] The origin has no Cesium georeference: anchors not guarded.");
            return;
        }
        if (origin.Latitude != georeference.latitude || origin.Longitude != georeference.longitude
            || origin.Altitude != georeference.height)
            origin.SetOriginPoint(georeference.latitude, georeference.longitude, georeference.height);

        if (FinishUpdate == null)
        {
            Debug.LogWarning("[CityAuthoringOriginGuard] ARGeospatialCreatorAnchor.FinishUpdate not found (package " +
                             "changed?): check every anchor's latitude / longitude before saving or exporting.");
            return;
        }
        foreach (var anchor in Object.FindObjectsByType<ARGeospatialCreatorAnchor>(FindObjectsSortMode.None))
        {
            FinishUpdate.Invoke(anchor, null);
            if (GeoMath.Distance(georeference.latitude, georeference.longitude, anchor.Latitude, anchor.Longitude)
                > MaxDistanceFromOrigin)
                Debug.LogWarning($"[CityAuthoringOriginGuard] {anchor.name} is at {anchor.Latitude:0.0000}, " +
                                 $"{anchor.Longitude:0.0000}, far from the map origin: set its latitude / longitude " +
                                 "again (CityTargets.asset has the last exported place).");
        }
    }
}
