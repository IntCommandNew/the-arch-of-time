using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Editor helper for the UX study's test kit (6 Dec 2026): screenshots of the app's screens at the phone's size, in
/// Play mode, through the Unity CLI. Shot(png) queues a capture (ReportShots: the UI over the camera's view) and keeps
/// the safe area at zero while it renders (the Game view can report a wrong safe area); Done tells when it is saved.
/// Small helpers press buttons for real and call the app's private handlers to set up a state.
/// </summary>
public static class KitShots
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public |
                             BindingFlags.NonPublic;

    static string pending;
    static bool withCamera;
    static double saveAt;
    public static string Last = "";

    /// <summary>The camera view's stand-in colour behind the models (no camera image in the Editor).</summary>
    public static Color CameraBackground = new Color(0.47f, 0.50f, 0.52f);

    public static bool Done => pending == null;

    public static string Shot(string png, bool camera = false, float wait = 1.5f)
    {
        if (pending != null) return "busy: " + pending;
        string begun = ReportShots.Begin(1080, 2340);
        if (begun != "ok") return begun;
        pending = png;
        withCamera = camera;
        saveAt = EditorApplication.timeSinceStartup + wait;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
        return "queued " + png;
    }

    static void Tick()
    {
        ZeroSafeArea();
        if (pending == null || EditorApplication.timeSinceStartup < saveAt) return;
        EditorApplication.update -= Tick;
        Last = ReportShots.Save(pending, withCamera, CameraBackground);
        pending = null;
    }

    static void ZeroSafeArea()
    {
        var doc = Object.FindFirstObjectByType<UIDocument>();
        var safe = doc != null ? doc.rootVisualElement.Q<VisualElement>("safe-area") : null;
        if (safe == null) return;
        safe.style.left = 0;
        safe.style.top = 0;
        safe.style.right = 0;
        safe.style.bottom = 0;
    }

    public static VisualElement Root => Object.FindFirstObjectByType<UIDocument>().rootVisualElement;

    /// <summary>Presses a button for real (a submit event, as a tap would).</summary>
    public static string Press(string name)
    {
        var button = Root.Q<Button>(name);
        if (button == null) return "no button " + name;
        if (!button.enabledInHierarchy) return "disabled " + name;
        using (var e = NavigationSubmitEvent.GetPooled())
        {
            e.target = button;
            button.SendEvent(e);
        }
        return "pressed " + name;
    }

    /// <summary>Calls a method (any access) on the first object of the given type in the scene.</summary>
    public static object Call(string type, string method, params object[] args)
    {
        var t = FindType(type);
        object target = t.IsAbstract && t.IsSealed ? null : Object.FindFirstObjectByType(t);
        foreach (var m in t.GetMethods(Any))
            if (m.Name == method && m.GetParameters().Length == args.Length)
                return m.Invoke(target, args);
        return "no method " + type + "." + method;
    }

    public static object Get(string type, string member)
    {
        var t = FindType(type);
        object target = t.IsAbstract && t.IsSealed ? null : Object.FindFirstObjectByType(t);
        var f = t.GetField(member, Any);
        if (f != null) return f.GetValue(target);
        var p = t.GetProperty(member, Any);
        return p != null ? p.GetValue(target) : "no member " + member;
    }

    public static void Set(string type, string member, object value)
    {
        var t = FindType(type);
        object target = t.IsAbstract && t.IsSealed ? null : Object.FindFirstObjectByType(t);
        var f = t.GetField(member, Any);
        if (f != null) f.SetValue(target, value);
        else t.GetProperty(member, Any)?.SetValue(target, value);
    }

    /// <summary>Enters an AppController state by name (to set up a screen).</summary>
    public static string Enter(string state)
    {
        var t = FindType("AppController");
        var stateType = t.GetNestedType("State");
        Call("AppController", "EnterState", System.Enum.Parse(stateType, state));
        return Get("AppController", "Current").ToString();
    }

    /// <summary>The names of the visible top-level overlays and screens (to check what a shot will show).</summary>
    public static string Visible()
    {
        var sb = new System.Text.StringBuilder();
        Root.Query<VisualElement>().ForEach(v =>
        {
            if (string.IsNullOrEmpty(v.name)) return;
            if (!(v.name.StartsWith("screen-") || v.name.StartsWith("quest-") || v.name.StartsWith("confirm-") ||
                  v.name == "settings" || v.name == "play-menu" || v.name == "photo-preview")) return;
            if (v.resolvedStyle.display == DisplayStyle.None || v.resolvedStyle.visibility == Visibility.Hidden)
                return;
            sb.Append(v.name).Append(' ');
        });
        return sb.ToString();
    }

    static System.Type FindType(string name)
    {
        foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies())
        {
            var t = a.GetType(name);
            if (t != null) return t;
        }
        throw new System.ArgumentException("no type " + name);
    }
}
