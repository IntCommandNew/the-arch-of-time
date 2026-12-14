using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// A drawing on the "how to move" card (docs/Design.md, Motion): engraved in ink like the scan coach, a phone's
/// screen with the model on it as a block marked by the front's arrow (the same arrow as on the fine controls),
/// and fingertips doing one gesture slowly, over and over: one drags the block, two twist it round, two spread it
/// larger and pinch it back. Drawn in a 100 x 130 box scaled to the element's width; give the element that aspect
/// in USS. Redrawn only while it has a size (its card is open), from the start each time the card is shown.
/// </summary>
[UxmlElement]
public partial class GestureCoachDrawing : VisualElement
{
    public enum Kind { Drag, Twist, Pinch }

    const float CycleSeconds = 3.4f; // there, a rest, back, a rest
    const int RepaintMs = 33;

    Kind kind;

    [UxmlAttribute]
    public Kind gesture
    {
        get => kind;
        set
        {
            kind = value;
            MarkDirtyRepaint();
        }
    }

    float start;

    /// <summary>Plays the gesture from its start (the card was just shown).</summary>
    public void Restart()
    {
        start = Time.unscaledTime;
        MarkDirtyRepaint();
    }

    public GestureCoachDrawing()
    {
        pickingMode = PickingMode.Ignore;
        generateVisualContent += Draw;
        schedule.Execute(() =>
        {
            if (contentRect.width > 0f) MarkDirtyRepaint();
        }).Every(RepaintMs);
    }

    // 0 -> 1 -> 0 over a cycle, resting at each end.
    float Swing()
    {
        float t = (Time.unscaledTime - start) % CycleSeconds / CycleSeconds;
        float k = t < 0.1f ? 0f : t < 0.4f ? (t - 0.1f) / 0.3f : t < 0.5f ? 1f : t < 0.8f ? 1f - (t - 0.5f) / 0.3f : 0f;
        return Mathf.SmoothStep(0f, 1f, k);
    }

    void Draw(MeshGenerationContext context)
    {
        float s = contentRect.width / 100f;
        if (s <= 0f) return;
        var p = context.painter2D;
        p.lineCap = LineCap.Round;
        p.lineJoin = LineJoin.Round;
        DrawPhone(p, s);

        float swing = Swing();
        var centre = new Vector2(50f, 68f);
        float angle = 0f, size = 1f;
        switch (kind)
        {
            case Kind.Drag:
                centre.x += Mathf.Lerp(-14f, 14f, swing);
                break;
            case Kind.Twist:
                angle = Mathf.Lerp(-35f, 35f, swing);
                break;
            case Kind.Pinch:
                size = Mathf.Lerp(0.7f, 1.3f, swing);
                break;
        }
        DrawBlock(p, s, centre, angle, size);

        switch (kind)
        {
            case Kind.Drag:
                Fingertip(p, s, centre + new Vector2(0f, 4f));
                break;
            case Kind.Twist:
                Fingertip(p, s, centre + Rotate(new Vector2(-26f, 0f), angle));
                Fingertip(p, s, centre + Rotate(new Vector2(26f, 0f), angle));
                break;
            case Kind.Pinch:
                var apart = new Vector2(19f, -19f) * size;
                Fingertip(p, s, centre - apart);
                Fingertip(p, s, centre + apart);
                break;
        }
    }

    // The phone seen from the front: paper body, ink outline, its screen ruled off.
    static void DrawPhone(Painter2D p, float s)
    {
        p.fillColor = Palette.Paper;
        p.strokeColor = Palette.Ink;
        p.lineWidth = 2.5f * s;
        RoundBox(p, s, 14f, 4f, 86f, 126f, 8f);
        p.Fill();
        p.Stroke();
        p.strokeColor = Palette.WithAlpha(Palette.Ink, 0.45f);
        p.lineWidth = 1.5f * s;
        RoundBox(p, s, 19f, 14f, 81f, 116f, 3f);
        p.Stroke();
    }

    // The model: a block outlined in ink, the front's arrow in it (ultramarine head, ink tail).
    static void DrawBlock(Painter2D p, float s, Vector2 centre, float angle, float size)
    {
        float half = 17f * size;
        Vector2 At(float x, float y) => (centre + Rotate(new Vector2(x, y), angle)) * s;
        p.fillColor = Palette.Paper;
        p.strokeColor = Palette.Ink;
        p.lineWidth = 2f * s;
        p.BeginPath();
        p.MoveTo(At(-half, -half));
        p.LineTo(At(half, -half));
        p.LineTo(At(half, half));
        p.LineTo(At(-half, half));
        p.ClosePath();
        p.Fill();
        p.Stroke();

        p.fillColor = Palette.Paper;
        p.lineWidth = 1.5f * s;
        p.BeginPath();
        p.MoveTo(At(-half * 0.3f, 0f));
        p.LineTo(At(half * 0.3f, 0f));
        p.LineTo(At(0f, half * 0.62f));
        p.ClosePath();
        p.Fill();
        p.Stroke();
        p.fillColor = Palette.Ultramarine;
        p.BeginPath();
        p.MoveTo(At(-half * 0.3f, 0f));
        p.LineTo(At(0f, -half * 0.8f));
        p.LineTo(At(half * 0.3f, 0f));
        p.ClosePath();
        p.Fill();
    }

    // A fingertip: an ink dot in a faint ring, as if pressing on the glass.
    static void Fingertip(Painter2D p, float s, Vector2 at)
    {
        p.fillColor = Palette.WithAlpha(Palette.Ink, 0.18f);
        p.BeginPath();
        p.Arc(at * s, 9f * s, Angle.Degrees(0f), Angle.Degrees(360f));
        p.Fill();
        p.fillColor = Palette.Ink;
        p.BeginPath();
        p.Arc(at * s, 5f * s, Angle.Degrees(0f), Angle.Degrees(360f));
        p.Fill();
    }

    static Vector2 Rotate(Vector2 v, float degrees)
    {
        float a = degrees * Mathf.Deg2Rad;
        return new Vector2(v.x * Mathf.Cos(a) - v.y * Mathf.Sin(a), v.x * Mathf.Sin(a) + v.y * Mathf.Cos(a));
    }

    static void RoundBox(Painter2D p, float s, float x0, float y0, float x1, float y1, float corner)
    {
        p.BeginPath();
        p.MoveTo(new Vector2(x0 + corner, y0) * s);
        p.ArcTo(new Vector2(x1, y0) * s, new Vector2(x1, y1) * s, corner * s);
        p.ArcTo(new Vector2(x1, y1) * s, new Vector2(x0, y1) * s, corner * s);
        p.ArcTo(new Vector2(x0, y1) * s, new Vector2(x0, y0) * s, corner * s);
        p.ArcTo(new Vector2(x0, y0) * s, new Vector2(x1, y0) * s, corner * s);
        p.ClosePath();
    }
}
