using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// A language's flag in the language lists (the first page and Settings; docs/Design.md, Language list): drawn in
/// code like the icons (IconGlyph), filled in the flag's own colours, never taken from an image or a font. It fills
/// its content box (give it a 3 : 2 size in USS; the ink frame is the element's border). English shows the United
/// Kingdom's flag, Romanian Romania's. A new language adds its flag here.
/// </summary>
[UxmlElement]
public partial class FlagGlyph : VisualElement
{
    public enum Flag { UnitedKingdom, Romania }

    static readonly Color UkBlue = new Color32(1, 33, 105, 255);
    static readonly Color UkRed = new Color32(200, 16, 46, 255);
    static readonly Color RoBlue = new Color32(0, 43, 127, 255);
    static readonly Color RoYellow = new Color32(252, 209, 22, 255);
    static readonly Color RoRed = new Color32(206, 17, 38, 255);

    Flag shown;
    Vector2 origin; // the content box's corner, inside the border

    [UxmlAttribute]
    public Flag flag
    {
        get => shown;
        set
        {
            if (shown == value) return;
            shown = value;
            MarkDirtyRepaint();
        }
    }

    public FlagGlyph()
    {
        pickingMode = PickingMode.Ignore;
        generateVisualContent += Draw;
    }

    void Draw(MeshGenerationContext context)
    {
        // Drawn in the element's own space, whose origin is the outer corner: the flag starts inside the frame.
        var box = contentRect;
        float w = box.width, h = box.height;
        if (w <= 0f || h <= 0f) return;
        origin = box.position;
        var p = context.painter2D;
        switch (shown)
        {
            case Flag.Romania:
                // Three vertical bands: blue, yellow, red.
                Box(p, 0f, 0f, w / 3f, h, RoBlue);
                Box(p, w / 3f, 0f, w / 3f, h, RoYellow);
                Box(p, w * 2f / 3f, 0f, w - w * 2f / 3f, h, RoRed);
                break;
            case Flag.UnitedKingdom:
                // The Union Flag, simplified for an icon (the red saltire centred): blue field, white saltire, red
                // saltire, white cross, red cross. Widths after the flag's own (1 : 2 flag, height 30 units).
                Box(p, 0f, 0f, w, h, UkBlue);
                Saltire(p, w, h, h * 0.1f, Color.white);
                Saltire(p, w, h, h / 30f, UkRed);
                Box(p, 0f, h / 2f - h / 6f, w, h / 3f, Color.white);
                Box(p, w / 2f - h / 6f, 0f, h / 3f, h, Color.white);
                Box(p, 0f, h / 2f - h / 10f, w, h / 5f, UkRed);
                Box(p, w / 2f - h / 10f, 0f, h / 5f, h, UkRed);
                break;
        }
    }

    void Box(Painter2D p, float x, float y, float width, float height, Color color)
    {
        Fill(p, color, new Vector2(x, y), new Vector2(x + width, y), new Vector2(x + width, y + height),
            new Vector2(x, y + height));
    }

    // Both diagonals as bands of half-width t, cut at the flag's edges (no stroke ends beyond the box).
    void Saltire(Painter2D p, float w, float h, float t, Color color)
    {
        float length = Mathf.Sqrt(w * w + h * h);
        float a = t * length / w; // the band's half-height where it meets a side
        float b = t * length / h; // its half-width where it meets the top or bottom
        Fill(p, color, new Vector2(0f, 0f), new Vector2(b, 0f), new Vector2(w, h - a), new Vector2(w, h),
            new Vector2(w - b, h), new Vector2(0f, a));
        Fill(p, color, new Vector2(0f, h), new Vector2(b, h), new Vector2(w, a), new Vector2(w, 0f),
            new Vector2(w - b, 0f), new Vector2(0f, h - a));
    }

    void Fill(Painter2D p, Color color, params Vector2[] points)
    {
        p.fillColor = color;
        p.BeginPath();
        p.MoveTo(origin + points[0]);
        for (int i = 1; i < points.Length; i++) p.LineTo(origin + points[i]);
        p.ClosePath();
        p.Fill();
    }
}
