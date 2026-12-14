using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// The drawing on the "how to place" card (docs/Design.md, Motion): engraved in ink like the quest map, its three
/// steps in turn: a phone sweeps slowly from side to side over a ruled floor, the ring appears on the floor, then a
/// fingertip comes in and taps it, and the model (the academy's front, or the bust on his pedestal) stands where the
/// ring was. What the camera sees is a faint wedge from its lens to the floor. One cycle every few seconds, from the
/// start each time the card is shown (Restart). Drawn in a 200 x 100 box scaled to the element's width;
/// give the element a 2 : 1 size in USS.
/// </summary>
[UxmlElement]
public partial class ScanCoachDrawing : VisualElement
{
    const float SweepSeconds = 3.2f; // one slow sweep left, right and back to the middle
    const float RingSeconds = 0.8f;  // then the ring shows
    const float ReachSeconds = 0.8f; // a fingertip comes to the ring
    const float TapSeconds = 0.5f;   // and presses it
    const float PlacedSeconds = 1.6f; // the model stands where the ring was
    const float CycleSeconds = SweepSeconds + RingSeconds + ReachSeconds + TapSeconds + PlacedSeconds;
    static readonly Vector2 RingCentre = new Vector2(100f, 80f);
    static readonly Vector2 FingerFrom = new Vector2(176f, 104f);
    const float SweepWidth = 50f;    // how far the phone goes from the middle (drawing units)
    const int RepaintMs = 33;

    float start;

    /// <summary>Draws the bust on his pedestal instead of the academy (Ask Sturdza).</summary>
    public bool Bust { get; set; }

    /// <summary>Plays the cycle from its start (the card was just shown).</summary>
    public void Restart()
    {
        start = Time.unscaledTime;
        MarkDirtyRepaint();
    }

    public ScanCoachDrawing()
    {
        pickingMode = PickingMode.Ignore;
        generateVisualContent += Draw;
        // Redraw while shown (a hidden card has no size, so nothing is drawn then).
        schedule.Execute(() =>
        {
            if (contentRect.width > 0f) MarkDirtyRepaint();
        }).Every(RepaintMs);
    }

    void Draw(MeshGenerationContext context)
    {
        float s = contentRect.width / 200f;
        if (s <= 0f) return;
        var p = context.painter2D;
        float t = (Time.unscaledTime - start) % CycleSeconds;
        float sweep = t < SweepSeconds ? Mathf.Sin(t / SweepSeconds * 2f * Mathf.PI) : 0f;
        float x = 100f + sweep * SweepWidth;
        DrawFloor(p, s);

        float afterSweep = t - SweepSeconds;
        float reachStart = RingSeconds, tapStart = reachStart + ReachSeconds, placedStart = tapStart + TapSeconds;
        if (afterSweep >= 0f && afterSweep < placedStart)
            DrawRing(p, s, Mathf.Clamp01(afterSweep / 0.3f));
        if (afterSweep >= tapStart && afterSweep < placedStart)
            DrawRipple(p, s, (afterSweep - tapStart) / TapSeconds);
        if (afterSweep >= placedStart)
        {
            float alpha = Mathf.Clamp01((afterSweep - placedStart) / 0.3f);
            if (Bust) DrawBust(p, s, alpha);
            else DrawAcademy(p, s, alpha);
        }
        // Once the model stands, the phone steps aside so it is seen whole.
        float phone = afterSweep >= placedStart ? 1f - Mathf.Clamp01((afterSweep - placedStart) / 0.3f) : 1f;
        if (phone > 0f)
        {
            DrawPhone(p, s, x, phone);
            DrawView(p, s, x, phone);
        }

        // The fingertip: in from the side, a press on the ring, then away.
        if (afterSweep >= reachStart && afterSweep < placedStart + 0.4f)
        {
            Vector2 at;
            if (afterSweep < tapStart)
            {
                float k = Mathf.SmoothStep(0f, 1f, (afterSweep - reachStart) / ReachSeconds);
                at = Vector2.Lerp(FingerFrom, RingCentre, k);
            }
            else if (afterSweep < placedStart) at = RingCentre;
            else at = Vector2.Lerp(RingCentre, FingerFrom, (afterSweep - placedStart) / 0.4f);
            bool pressing = afterSweep >= tapStart && afterSweep < placedStart;
            Fingertip(p, s, at, pressing);
        }
    }

    // The tap's ripple: a second ring in the action colour, widening and fading.
    static void DrawRipple(Painter2D p, float s, float k)
    {
        p.strokeColor = Palette.WithAlpha(Palette.Ultramarine, 1f - k);
        p.lineWidth = 2.5f * s;
        Ellipse(p, s, RingCentre, 34f + 14f * k, 8f + 3.5f * k);
        p.Stroke();
    }

    // The academy, placed: its front as seen from the street (the -X side of the model), engraved on the ring's spot,
    // fading in: two storeys of wings under a low hipped roof, two windows a floor on each side, and in the middle the
    // octagonal bay standing forward and taller, three of its faces seen, under its dome.
    static void DrawAcademy(Painter2D p, float s, float alpha)
    {
        Ink(p, s, alpha, 1.8f);
        // The wings, their roof, the line between the floors.
        Shape(p, s, true, 68f, 86f, 68f, 62f, 132f, 62f, 132f, 86f);
        p.Fill();
        p.Stroke();
        Shape(p, s, true, 66f, 62f, 72f, 55f, 128f, 55f, 134f, 62f);
        p.Fill();
        p.Stroke();
        p.lineWidth = 1f * s;
        Line(p, s, new Vector2(68f, 74f), new Vector2(132f, 74f));
        // The bay: taller, forward of the wings, its three faces and a cornice under the dome.
        Ink(p, s, alpha, 1.8f);
        Shape(p, s, true, 88f, 87f, 88f, 52f, 112f, 52f, 112f, 87f);
        p.Fill();
        p.Stroke();
        p.BeginPath();
        p.MoveTo(new Vector2(88f, 52f) * s);
        p.BezierCurveTo(new Vector2(89f, 40f) * s, new Vector2(111f, 40f) * s, new Vector2(112f, 52f) * s);
        p.ClosePath();
        p.Fill();
        p.Stroke();
        p.lineWidth = 1.2f * s;
        Line(p, s, new Vector2(93f, 52f), new Vector2(93f, 87f));
        Line(p, s, new Vector2(107f, 52f), new Vector2(107f, 87f));
        Line(p, s, new Vector2(88f, 56f), new Vector2(112f, 56f));
        // The windows: two a floor on each wing; in the bay a round window under the cornice, an arched one above
        // a plain one, and narrow ones on its side faces.
        p.fillColor = Palette.WithAlpha(Palette.Ink, alpha);
        foreach (float wx in new[] { 74f, 81f, 119f, 126f })
            foreach (float wy in new[] { 68f, 80f })
                Box(p, s, wx - 1.6f, wy - 3f, wx + 1.6f, wy + 3f);
        p.BeginPath();
        p.Arc(new Vector2(100f, 59.5f) * s, 1.6f * s, Angle.Degrees(0f), Angle.Degrees(360f));
        p.Fill();
        Box(p, s, 98.2f, 65f, 101.8f, 72f);
        p.BeginPath();
        p.Arc(new Vector2(100f, 65f) * s, 1.8f * s, Angle.Degrees(180f), Angle.Degrees(360f));
        p.Fill();
        Box(p, s, 98.2f, 78f, 101.8f, 85f);
        foreach (float wx in new[] { 90.5f, 109.5f })
            foreach (float wy in new[] { 68f, 80f })
                Box(p, s, wx - 0.8f, wy - 3f, wx + 0.8f, wy + 3f);
    }

    // The bust, placed: Mihail Sturdza's head and shoulders on his pedestal, fading in.
    static void DrawBust(Painter2D p, float s, float alpha)
    {
        Ink(p, s, alpha, 1.8f);
        // The pedestal: its block, a moulding at its top and foot.
        Shape(p, s, true, 92f, 86f, 92f, 66f, 108f, 66f, 108f, 86f);
        p.Fill();
        p.Stroke();
        Shape(p, s, true, 89f, 66f, 89f, 63f, 111f, 63f, 111f, 66f);
        p.Fill();
        p.Stroke();
        Shape(p, s, true, 90f, 86f, 90f, 83f, 110f, 83f, 110f, 86f);
        p.Fill();
        p.Stroke();
        // The shoulders and chest, the neck, the head.
        p.BeginPath();
        p.MoveTo(new Vector2(87f, 63f) * s);
        p.BezierCurveTo(new Vector2(87f, 55f) * s, new Vector2(93f, 52f) * s, new Vector2(97f, 51f) * s);
        p.LineTo(new Vector2(103f, 51f) * s);
        p.BezierCurveTo(new Vector2(107f, 52f) * s, new Vector2(113f, 55f) * s, new Vector2(113f, 63f) * s);
        p.ClosePath();
        p.Fill();
        p.Stroke();
        p.BeginPath();
        p.MoveTo(new Vector2(94f, 45f) * s);
        p.BezierCurveTo(new Vector2(93f, 37f) * s, new Vector2(107f, 37f) * s, new Vector2(106f, 45f) * s);
        p.BezierCurveTo(new Vector2(106f, 50f) * s, new Vector2(103f, 53f) * s, new Vector2(100f, 53f) * s);
        p.BezierCurveTo(new Vector2(97f, 53f) * s, new Vector2(94f, 50f) * s, new Vector2(94f, 45f) * s);
        p.ClosePath();
        p.Fill();
        p.Stroke();
    }

    // Paper filled, ink outlined, at the given opacity.
    static void Ink(Painter2D p, float s, float alpha, float width)
    {
        p.fillColor = Palette.WithAlpha(Palette.Paper, alpha);
        p.strokeColor = Palette.WithAlpha(Palette.Ink, alpha);
        p.lineWidth = width * s;
        p.lineJoin = LineJoin.Round;
    }

    static void Shape(Painter2D p, float s, bool closed, params float[] xy)
    {
        p.BeginPath();
        p.MoveTo(new Vector2(xy[0], xy[1]) * s);
        for (int i = 2; i + 1 < xy.Length; i += 2) p.LineTo(new Vector2(xy[i], xy[i + 1]) * s);
        if (closed) p.ClosePath();
    }

    static void Box(Painter2D p, float s, float x0, float y0, float x1, float y1)
    {
        Shape(p, s, true, x0, y0, x1, y0, x1, y1, x0, y1);
        p.Fill();
    }

    // A fingertip: an ink dot in a faint ring; pressing, the ring is darker.
    static void Fingertip(Painter2D p, float s, Vector2 at, bool pressing)
    {
        p.fillColor = Palette.WithAlpha(Palette.Ink, pressing ? 0.3f : 0.18f);
        p.BeginPath();
        p.Arc(at * s, 8f * s, Angle.Degrees(0f), Angle.Degrees(360f));
        p.Fill();
        p.fillColor = Palette.Ink;
        p.BeginPath();
        p.Arc(at * s, 4.5f * s, Angle.Degrees(0f), Angle.Degrees(360f));
        p.Fill();
    }

    static void Ellipse(Painter2D p, float s, Vector2 centre, float rx, float ry)
    {
        p.BeginPath();
        const int Steps = 48;
        for (int i = 0; i <= Steps; i++)
        {
            float a = i / (float)Steps * 2f * Mathf.PI;
            var point = (centre + new Vector2(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry)) * s;
            if (i == 0) p.MoveTo(point);
            else p.LineTo(point);
        }
        p.ClosePath();
    }

    // The floor: ruled lines in perspective, like the ground of an engraved plan (all inside the box).
    static readonly Vector2 Vanish = new Vector2(100f, 30f);
    const float FloorTop = 62f, FloorBottom = 98f, FloorHalf = 88f; // FloorHalf: half the width at the bottom

    static float HalfWidthAt(float y) => FloorHalf * (y - Vanish.y) / (FloorBottom - Vanish.y);

    static void DrawFloor(Painter2D p, float s)
    {
        p.strokeColor = Palette.WithAlpha(Palette.Ink, 0.45f);
        p.lineWidth = 1.5f * s;
        p.lineCap = LineCap.Round;
        float[] rows = { FloorTop, 70f, 81f, 96f };
        foreach (float y in rows)
        {
            float half = HalfWidthAt(y);
            Line(p, s, new Vector2(100f - half, y), new Vector2(100f + half, y));
        }
        for (int i = -4; i <= 4; i++)
        {
            float x = 100f + i * FloorHalf / 4f;
            var top = new Vector2(100f + (x - 100f) * HalfWidthAt(FloorTop) / FloorHalf, FloorTop);
            Line(p, s, top, new Vector2(x, FloorBottom));
        }
    }

    // What the camera sees: a faint wedge from the lens down to the floor, with fine edges.
    static void DrawView(Painter2D p, float s, float x, float alpha)
    {
        var lens = new Vector2(x - 7f, 12f);
        var left = new Vector2(x - 30f, 88f);
        var right = new Vector2(x + 30f, 88f);
        p.fillColor = Palette.WithAlpha(Palette.Ink, 0.08f * alpha);
        p.BeginPath();
        p.MoveTo((lens + new Vector2(-1.5f, 0f)) * s);
        p.LineTo((lens + new Vector2(1.5f, 0f)) * s);
        p.LineTo(right * s);
        p.LineTo(left * s);
        p.ClosePath();
        p.Fill();
        p.strokeColor = Palette.WithAlpha(Palette.Ink, 0.3f * alpha);
        p.lineWidth = 1f * s;
        Line(p, s, lens, left);
        Line(p, s, lens, right);
    }

    // The ring on the floor (the action colour), fading in.
    static void DrawRing(Painter2D p, float s, float alpha)
    {
        p.strokeColor = Palette.WithAlpha(Palette.Ultramarine, alpha);
        p.lineWidth = 3.5f * s;
        Ellipse(p, s, RingCentre, 34f, 8f);
        p.Stroke();
        p.fillColor = Palette.WithAlpha(Palette.Ultramarine, alpha);
        p.BeginPath();
        p.Arc(RingCentre * s, 2.5f * s, Angle.Degrees(0f), Angle.Degrees(360f));
        p.Fill();
    }

    // The phone, seen from behind, held over the floor: paper body, ink outline, the camera lens.
    static void DrawPhone(Painter2D p, float s, float x, float alpha)
    {
        const float Width = 30f, Height = 50f, Top = 4f, Corner = 5f;
        float left = x - Width / 2f;
        p.fillColor = Palette.WithAlpha(Palette.Paper, alpha);
        p.strokeColor = Palette.WithAlpha(Palette.Ink, alpha);
        p.lineWidth = 2.5f * s;
        p.lineJoin = LineJoin.Round;
        p.BeginPath();
        p.MoveTo(new Vector2(left + Corner, Top) * s);
        p.ArcTo(new Vector2(left + Width, Top) * s, new Vector2(left + Width, Top + Height) * s, Corner * s);
        p.ArcTo(new Vector2(left + Width, Top + Height) * s, new Vector2(left, Top + Height) * s, Corner * s);
        p.ArcTo(new Vector2(left, Top + Height) * s, new Vector2(left, Top) * s, Corner * s);
        p.ArcTo(new Vector2(left, Top) * s, new Vector2(left + Width, Top) * s, Corner * s);
        p.ClosePath();
        p.Fill();
        p.Stroke();

        p.fillColor = Palette.WithAlpha(Palette.Ink, alpha);
        p.BeginPath();
        p.Arc(new Vector2(left + 8f, Top + 8f) * s, 3f * s, Angle.Degrees(0f), Angle.Degrees(360f));
        p.Fill();
    }

    static void Line(Painter2D p, float s, Vector2 from, Vector2 to)
    {
        p.BeginPath();
        p.MoveTo(from * s);
        p.LineTo(to * s);
        p.Stroke();
    }
}
