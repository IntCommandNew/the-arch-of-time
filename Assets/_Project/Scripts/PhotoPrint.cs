using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// The Then & Now print: lays out PhotoPrint.uxml (the engraving over the visitor's photo, each with its years,
/// docs/Design.md) in a panel of its own that draws into a texture, never on the screen, and reads it back as an
/// image to keep or share.
///
/// Setup: on its own object ("Photo print") with a UIDocument (PrintPanelSettings, PhotoPrint.uxml) that is
/// DISABLED in the scene: it is only switched on while a print is made, once its panel draws into the texture.
/// AppController calls Compose().
/// </summary>
[RequireComponent(typeof(UIDocument))]
public class PhotoPrint : MonoBehaviour
{
    [Tooltip("The print's size in pixels (the layout in PhotoPrint.uss is made for 1200 px wide).")]
    [SerializeField] Vector2Int size = new Vector2Int(1200, 2900);

    [Tooltip("Frames to wait for the panel to lay out and draw the page.")]
    [SerializeField] int waitFrames = 3;

    UIDocument document;
    PanelSettings panel;

    /// <summary>A print is being made.</summary>
    public bool Busy { get; private set; }

    void Awake()
    {
        document = GetComponent<UIDocument>();
        document.enabled = false;
        // A copy of the panel settings for this object alone, so the asset itself never gets a texture.
        if (document.panelSettings != null)
        {
            panel = Instantiate(document.panelSettings);
            panel.name = "Photo print (runtime)";
        }
    }

    void OnDestroy()
    {
        if (panel != null) Destroy(panel);
    }

    /// <summary>
    /// Makes the print from the photo (now) and the engraving (then, may be null); inIasi: taken where the academy
    /// stood. Calls done with the print (the receiver owns it), or null if it could not be made. False if a print is
    /// already being made.
    /// </summary>
    public bool Compose(Texture2D now, Texture2D then, bool inIasi, Action<Texture2D> done)
    {
        if (Busy || panel == null || now == null) return false;
        StartCoroutine(Make(now, then, inIasi, done));
        return true;
    }

    IEnumerator Make(Texture2D now, Texture2D then, bool inIasi, Action<Texture2D> done)
    {
        Busy = true;
        var target = new RenderTexture(size.x, size.y, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        panel.targetTexture = target;
        panel.scaleMode = PanelScaleMode.ConstantPixelSize;
        panel.scale = 1f;
        panel.clearColor = true;
        panel.colorClearValue = Palette.Paper;
        document.panelSettings = panel;
        document.enabled = true; // builds the page from the UXML

        Texture2D print = null;
        bool laidOut = Fill(document.rootVisualElement, now, then, inIasi);
        if (laidOut)
        {
            for (int i = 0; i < waitFrames; i++) yield return null;
            var previous = RenderTexture.active;
            RenderTexture.active = target;
            print = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
            print.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0);
            print.Apply();
            RenderTexture.active = previous;
            Debug.Log($"[PhotoPrint] Made: {size.x} x {size.y}");
        }
        else
        {
            Debug.LogWarning("[PhotoPrint] The page's elements were not found: no print.");
        }

        document.enabled = false;
        panel.targetTexture = null;
        target.Release();
        Destroy(target);
        Busy = false;
        done?.Invoke(print);
    }

    static bool Fill(VisualElement root, Texture2D now, Texture2D then, bool inIasi)
    {
        if (root == null) return false;
        var thenImage = root.Q<VisualElement>("print-then");
        var nowImage = root.Q<VisualElement>("print-now");
        if (thenImage == null || nowImage == null) return false;

        DateTime today = DateTime.Now;
        SetText(root, "print-title", Localization.Ui("photo.title"));
        SetText(root, "print-place", Localization.Ui("photo.place"));
        SetText(root, "print-then-years", Localization.Ui("photo.thenYears"));
        SetText(root, "print-then-caption", Localization.Ui("photo.thenCaption"));
        SetText(root, "print-now-years", today.Year.ToString());
        SetText(root, "print-now-caption", Localization.Ui(inIasi ? "photo.nowCity" : "photo.nowFree", Date(today)));
        SetText(root, "print-footer", Localization.Ui("app.title"));

        nowImage.style.backgroundImage = new StyleBackground(now);
        if (then != null) thenImage.style.backgroundImage = new StyleBackground(then);
        // Without the engraving, its plate and years go: the photo takes the page.
        bool showThen = then != null;
        thenImage.parent.style.display = showThen ? DisplayStyle.Flex : DisplayStyle.None;
        SetShown(root, "print-then-years", showThen);
        SetShown(root, "print-then-caption", showThen);
        return true;
    }

    /// "5 December 2026" / "5 decembrie 2026": the month names come from the UI texts (no culture data needed).
    static string Date(DateTime day)
    {
        string[] months = Localization.Ui("photo.months").Split(',');
        string month = months.Length == 12 ? months[day.Month - 1].Trim() : day.Month.ToString();
        return $"{day.Day} {month} {day.Year}";
    }

    static void SetText(VisualElement root, string name, string text)
    {
        var label = root.Q<Label>(name);
        if (label != null) label.text = text ?? "";
    }

    static void SetShown(VisualElement root, string name, bool shown)
    {
        var element = root.Q<VisualElement>(name);
        if (element != null) element.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
