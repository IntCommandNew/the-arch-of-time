using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// The icons of the icon buttons (docs/Design.md, Icons): drawn like the gear (GearGlyph), as if printed in ink,
/// with strokes of one weight and round ends. Only icons everyone knows without a word: the menu's three lines, a
/// pencil (edit), a keyboard (type), a speaker on / off (the voice), a back arrow, a close cross, and in front of
/// a few labelled main buttons a microphone, the share mark and a camera. On the Adjust slip, the three gestures
/// (a fingertip as a dot): one finger drags, two twist, two spread or pinch; and the fine controls' arrows, minus,
/// plus and turning arrows; a question mark (the tutorials) and the flat chevron of the slip's fold strip.
/// Drawn in a 100 x 100 box scaled to the element's width; give the element a square size in USS. Printed in the
/// element's colour (USS `color`); set `icon` in UXML or from code.
/// </summary>
[UxmlElement]
public partial class IconGlyph : VisualElement
{
    public enum Kind
    {
        Menu, Edit, Keyboard, VoiceOn, VoiceOff, Back, Close, Microphone, Share, Camera,
        Drag, Twist, Pinch, Up, Down, Minus, Plus, TurnLeft, TurnRight,
        Left, Right, Help, FoldDown, FoldUp,
    }

    const float Stroke = 8f;

    Kind kind;

    [UxmlAttribute]
    public Kind icon
    {
        get => kind;
        set
        {
            if (kind == value) return;
            kind = value;
            MarkDirtyRepaint();
        }
    }

    public IconGlyph()
    {
        pickingMode = PickingMode.Ignore;
        generateVisualContent += Draw;
    }

    void Draw(MeshGenerationContext context)
    {
        float s = contentRect.width / 100f;
        if (s <= 0f) return;
        var p = context.painter2D;
        p.strokeColor = resolvedStyle.color;
        p.fillColor = resolvedStyle.color;
        p.lineWidth = Stroke * s;
        p.lineCap = LineCap.Round;
        p.lineJoin = LineJoin.Round;
        switch (kind)
        {
            case Kind.Menu:
                Line(p, s, 18, 28, 82, 28);
                Line(p, s, 18, 50, 82, 50);
                Line(p, s, 18, 72, 82, 72);
                break;
            case Kind.Edit:
                // A pencil lying from the lower left (its point) to the upper right (its end).
                Shape(p, s, true, 22, 78, 28, 58, 66, 20, 80, 34, 42, 72);
                Line(p, s, 28, 58, 42, 72);
                Line(p, s, 58, 28, 72, 42);
                break;
            case Kind.Keyboard:
                Shape(p, s, true, 8, 26, 92, 26, 92, 74, 8, 74);
                for (int i = 0; i < 5; i++)
                {
                    Dot(p, s, 22 + i * 14, 40);
                    Dot(p, s, 22 + i * 14, 52);
                }
                Line(p, s, 34, 63, 66, 63);
                break;
            case Kind.VoiceOn:
            case Kind.VoiceOff:
                Speaker(p, s);
                if (kind == Kind.VoiceOn)
                {
                    Arc(p, s, 52, 50, 16, -45f, 45f);
                    Arc(p, s, 52, 50, 32, -45f, 45f);
                }
                else
                {
                    Line(p, s, 64, 38, 88, 62);
                    Line(p, s, 88, 38, 64, 62);
                }
                break;
            case Kind.Back:
                Line(p, s, 20, 50, 82, 50);
                Shape(p, s, false, 44, 26, 20, 50, 44, 74);
                break;
            case Kind.Close:
                Line(p, s, 24, 24, 76, 76);
                Line(p, s, 76, 24, 24, 76);
                break;
            case Kind.Microphone:
                // The capsule, the stand's curve under it, the stem and the foot.
                p.BeginPath();
                p.MoveTo(new Vector2(36, 30) * s);
                p.Arc(new Vector2(50, 30) * s, 14 * s, Angle.Degrees(180f), Angle.Degrees(360f));
                p.LineTo(new Vector2(64, 50) * s);
                p.Arc(new Vector2(50, 50) * s, 14 * s, Angle.Degrees(0f), Angle.Degrees(180f));
                p.ClosePath();
                p.Fill();
                Arc(p, s, 50, 50, 26, 0f, 180f);
                Line(p, s, 50, 76, 50, 88);
                Line(p, s, 36, 88, 64, 88);
                break;
            case Kind.Share:
                Line(p, s, 70, 24, 30, 50);
                Line(p, s, 30, 50, 70, 76);
                Disc(p, s, 70, 24, 11);
                Disc(p, s, 30, 50, 11);
                Disc(p, s, 70, 76, 11);
                break;
            case Kind.Camera:
                Shape(p, s, true, 8, 32, 32, 32, 40, 20, 60, 20, 68, 32, 92, 32, 92, 80, 8, 80);
                Arc(p, s, 50, 56, 15, 0f, 360f);
                break;
            case Kind.Drag:
                Disc(p, s, 26, 50, 11);
                Arrow(p, s, 44, 50, 88, 50);
                break;
            case Kind.Twist:
                // Two fingertips on a ring, turning it.
                Disc(p, s, 26, 50, 10);
                Disc(p, s, 74, 50, 10);
                ArcArrow(p, s, 50, 50, 34, 200f, 320f);
                ArcArrow(p, s, 50, 50, 34, 20f, 140f);
                break;
            case Kind.Pinch:
                // Two fingertips spreading apart.
                Disc(p, s, 40, 60, 10);
                Disc(p, s, 60, 40, 10);
                Arrow(p, s, 30, 70, 12, 88);
                Arrow(p, s, 70, 30, 88, 12);
                break;
            case Kind.Up:
                Arrow(p, s, 50, 86, 50, 14);
                break;
            case Kind.Down:
                Arrow(p, s, 50, 14, 50, 86);
                break;
            case Kind.Left:
                Arrow(p, s, 86, 50, 14, 50);
                break;
            case Kind.Right:
                Arrow(p, s, 14, 50, 86, 50);
                break;
            case Kind.Help:
                // A question mark: its hook, the stem, the dot.
                p.BeginPath();
                p.Arc(new Vector2(50, 34) * s, 18 * s, Angle.Degrees(180f), Angle.Degrees(400f));
                p.LineTo(new Vector2(50, 58) * s);
                p.LineTo(new Vector2(50, 64) * s);
                p.Stroke();
                Disc(p, s, 50, 82, 6);
                break;
            case Kind.FoldDown:
                // A wide, flat chevron: the slip folds down.
                Shape(p, s, false, 14, 38, 50, 62, 86, 38);
                break;
            case Kind.FoldUp:
                Shape(p, s, false, 14, 62, 50, 38, 86, 62);
                break;
            case Kind.Minus:
                Line(p, s, 18, 50, 82, 50);
                break;
            case Kind.Plus:
                Line(p, s, 18, 50, 82, 50);
                Line(p, s, 50, 18, 50, 82);
                break;
            case Kind.TurnRight:
                ArcArrow(p, s, 50, 56, 32, 180f, 340f);
                break;
            case Kind.TurnLeft:
                ArcArrowBack(p, s, 50, 56, 32, 200f, 360f);
                break;
        }
    }

    // The speaker: a box and its cone, filled.
    static void Speaker(Painter2D p, float s)
    {
        p.BeginPath();
        p.MoveTo(new Vector2(12, 38) * s);
        p.LineTo(new Vector2(28, 38) * s);
        p.LineTo(new Vector2(48, 20) * s);
        p.LineTo(new Vector2(48, 80) * s);
        p.LineTo(new Vector2(28, 62) * s);
        p.LineTo(new Vector2(12, 62) * s);
        p.ClosePath();
        p.Fill();
        p.Stroke();
    }

    // A straight arrow from (x1, y1) to its head at (x2, y2).
    static void Arrow(Painter2D p, float s, float x1, float y1, float x2, float y2)
    {
        Line(p, s, x1, y1, x2, y2);
        Head(p, s, new Vector2(x2, y2), new Vector2(x2 - x1, y2 - y1));
    }

    // An arc (degrees, clockwise on screen) with an arrow head at its end.
    static void ArcArrow(Painter2D p, float s, float cx, float cy, float r, float from, float to)
    {
        Arc(p, s, cx, cy, r, from, to);
        float a = to * Mathf.Deg2Rad;
        var tip = new Vector2(cx + r * Mathf.Cos(a), cy + r * Mathf.Sin(a));
        Head(p, s, tip, new Vector2(-Mathf.Sin(a), Mathf.Cos(a)));
    }

    // An arc with an arrow head at its start (turning the other way).
    static void ArcArrowBack(Painter2D p, float s, float cx, float cy, float r, float from, float to)
    {
        Arc(p, s, cx, cy, r, from, to);
        float a = from * Mathf.Deg2Rad;
        var tip = new Vector2(cx + r * Mathf.Cos(a), cy + r * Mathf.Sin(a));
        Head(p, s, tip, new Vector2(Mathf.Sin(a), -Mathf.Cos(a)));
    }

    // Two short strokes back from the tip, either side of the direction of travel.
    static void Head(Painter2D p, float s, Vector2 tip, Vector2 direction)
    {
        var back = -direction.normalized * 14f;
        var left = (Vector2)(Quaternion.Euler(0f, 0f, 35f) * back);
        var right = (Vector2)(Quaternion.Euler(0f, 0f, -35f) * back);
        p.BeginPath();
        p.MoveTo((tip + left) * s);
        p.LineTo(tip * s);
        p.LineTo((tip + right) * s);
        p.Stroke();
    }

    static void Line(Painter2D p, float s, float x1, float y1, float x2, float y2)
    {
        p.BeginPath();
        p.MoveTo(new Vector2(x1, y1) * s);
        p.LineTo(new Vector2(x2, y2) * s);
        p.Stroke();
    }

    // A polyline through the points (x, y pairs), closed or open.
    static void Shape(Painter2D p, float s, bool closed, params float[] xy)
    {
        p.BeginPath();
        p.MoveTo(new Vector2(xy[0], xy[1]) * s);
        for (int i = 2; i + 1 < xy.Length; i += 2)
            p.LineTo(new Vector2(xy[i], xy[i + 1]) * s);
        if (closed) p.ClosePath();
        p.Stroke();
    }

    static void Arc(Painter2D p, float s, float cx, float cy, float r, float from, float to)
    {
        p.BeginPath();
        p.Arc(new Vector2(cx, cy) * s, r * s, Angle.Degrees(from), Angle.Degrees(to));
        p.Stroke();
    }

    static void Disc(Painter2D p, float s, float cx, float cy, float r)
    {
        p.BeginPath();
        p.Arc(new Vector2(cx, cy) * s, r * s, Angle.Degrees(0f), Angle.Degrees(360f));
        p.ClosePath();
        p.Fill();
    }

    // A key of the keyboard: a small square.
    static void Dot(Painter2D p, float s, float cx, float cy)
    {
        p.BeginPath();
        p.MoveTo(new Vector2(cx - 4, cy - 4) * s);
        p.LineTo(new Vector2(cx + 4, cy - 4) * s);
        p.LineTo(new Vector2(cx + 4, cy + 4) * s);
        p.LineTo(new Vector2(cx - 4, cy + 4) * s);
        p.ClosePath();
        p.Fill();
    }
}
