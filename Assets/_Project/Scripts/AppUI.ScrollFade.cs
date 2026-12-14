using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Scroll fades (part of AppUI; docs/Design.md, Rules): a page that scrolls shows a band of paper fading out at its
/// top and / or bottom edge while there is more to see that way, with a small chevron pointing that way, so the text
/// is not simply cut by the edge and the page reads as one that scrolls. Each band (and its chevron) shows only while
/// there is content beyond it (none at the very top or bottom). The bands sit over the scroll view's viewport, so
/// they stay put while the text moves under them.
/// </summary>
public partial class AppUI
{
    const int FadeSteps = 48;

    static Texture2D paperFadeDown, paperFadeUp;

    /// Adds the two fades to a scroll view (the page under it must be paper).
    void AddScrollFades(ScrollView view)
    {
        if (view == null) return;
        var top = MakeFade(view, "scroll-fade--top", PaperFade(true));
        var bottom = MakeFade(view, "scroll-fade--bottom", PaperFade(false));
        void Refresh()
        {
            float max = view.contentContainer.layout.height - view.contentViewport.layout.height;
            float y = view.scrollOffset.y;
            top.EnableInClassList("scroll-fade--hidden", y <= 1f);
            bottom.EnableInClassList("scroll-fade--hidden", float.IsNaN(max) || y >= max - 1f);
        }
        view.verticalScroller.valueChanged += _ => Refresh();
        view.contentViewport.RegisterCallback<GeometryChangedEvent>(_ => Refresh());
        view.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => Refresh());
        Refresh();
    }

    static VisualElement MakeFade(ScrollView view, string side, Texture2D texture)
    {
        var fade = new VisualElement { pickingMode = PickingMode.Ignore };
        fade.AddToClassList("scroll-fade");
        fade.AddToClassList(side);
        fade.style.backgroundImage = new StyleBackground(texture);
        // The chevron at the edge: up at the top, down at the bottom (the fold strip's flat chevron).
        bool top = side == "scroll-fade--top";
        var arrow = new IconGlyph { icon = top ? IconGlyph.Kind.FoldUp : IconGlyph.Kind.FoldDown };
        arrow.AddToClassList("scroll-fade__arrow");
        fade.Add(arrow);
        view.contentViewport.Add(fade);
        return fade;
    }

    /// Paper, opaque at the page's edge and clear towards the text (smoothstep), one column tall.
    static Texture2D PaperFade(bool opaqueAtTop)
    {
        ref Texture2D cached = ref opaqueAtTop ? ref paperFadeDown : ref paperFadeUp;
        if (cached != null) return cached;
        var texture = new Texture2D(1, FadeSteps, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.DontSave,
        };
        for (int i = 0; i < FadeSteps; i++)
        {
            // Row 0 is the texture's bottom.
            float t = i / (FadeSteps - 1f);
            float a = opaqueAtTop ? t : 1f - t;
            var color = Palette.Paper;
            color.a = a * a * (3f - 2f * a);
            texture.SetPixel(0, i, color);
        }
        texture.Apply();
        cached = texture;
        return texture;
    }
}
