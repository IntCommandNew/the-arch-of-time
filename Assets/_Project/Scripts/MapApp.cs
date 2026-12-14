using System;
using System.Globalization;
using UnityEngine;

/// <summary>
/// Opens a place in the phone's own map app (the In Iasi guide: streets and directions, which the guide's straight
/// line doesn't give). A standard "geo:" address, so any map app answers and Android lets the user pick one; with
/// none installed, Google Maps in the browser. Only the place is handed over, never the user's position.
/// Editor: only logs.
/// </summary>
public static class MapApp
{
    /// <summary>Opens the place with a pin named label; false if nothing could open it.</summary>
    public static bool Open(double latitude, double longitude, string label)
    {
        string point = string.Format(CultureInfo.InvariantCulture, "{0:0.000000},{1:0.000000}", latitude, longitude);
        // Parentheses would end the label early.
        string name = Uri.EscapeDataString((label ?? "").Replace("(", "").Replace(")", ""));
        string geo = $"geo:{point}?q={point}({name})";
#if UNITY_ANDROID && !UNITY_EDITOR
        return View(geo) || View("https://www.google.com/maps/search/?api=1&query=" + Uri.EscapeDataString(point));
#else
        Debug.Log($"[MapApp] Open (Editor: no map app): {geo}");
        return true;
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    static bool View(string address)
    {
        try
        {
            using var uriClass = new AndroidJavaClass("android.net.Uri");
            using var uri = uriClass.CallStatic<AndroidJavaObject>("parse", address);
            using var intent = new AndroidJavaObject("android.content.Intent", "android.intent.action.VIEW", uri);
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            activity.Call("startActivity", intent);
            return true;
        }
        catch (Exception e) // ActivityNotFoundException: no app for this address
        {
            Debug.LogWarning($"[MapApp] Nothing opened the address: {e.Message}");
            return false;
        }
    }
#endif
}
