using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// The Adjust slip's fine controls drawn as the instruments of an engraved plan (docs/Design.md, The Adjust slip),
/// in ink on paper like the quest map's north arrow and scale bar, the current value in ultramarine:
/// - Rose: a small dial between the four arrow buttons that move the model (AppUI), a point towards each; in its
///   middle an arrow, like a plan's north arrow, towards where the model's front faces in the camera's view.
/// - Ring: a compass ring, north up, with the front's arrow turned to its heading and an ultramarine arc for the
///   heading's uncertainty; without a heading the arrow follows the view, as on the rose.
/// - Bar: a scale bar of the model's sizes (logarithmic), alternate segments in ink and paper, the current size
///   marked by an ultramarine pointer; a press or drag along it sets the size (ValueDragged).
/// - Ruler: an upright ruler beside the model drawn in elevation, always the same size: the ground as a hatched
///   line; the academy's base hatched with the street level on it as a line and the academy's front above, or the
///   bust standing on his pedestal, which meets the ground. A hidden base (pedestal) is drawn dashed, as hidden
///   lines are in a plan. The model stands at its lowest part in sight (the ruler's pointer, what "On the ground"
///   sets on the ground); it moves less the higher or lower it goes, and the ruler, true to the drawing's size,
///   scrolls behind it to make up the rest, so the mark under the pointer is always the model's height and the
///   ground line slides away as it rises (user, 13 Dec 2026). Its long ticks carry their heights in cm or m
///   (Labels, class instrument__tick).
/// Drawn with Painter2D in the element's own size; nothing here can be tapped except the bar.
/// </summary>
[UxmlElement]
public partial class AdjustInstrument : VisualElement
{
    public enum Kind { Rose, Ring, Bar, Ruler }

    /// <summary>The bar was pressed or dragged: the size under the finger.</summary>
    public event Action<float> ValueDragged;

    const float Line = 3f;
    const float Fine = 2f;

    Kind kind;
    bool bust;
    float frontInView;                 // degrees clockwise from the view's "away"
    bool hasBearing;
    float bearing, accuracy;           // degrees
    float scale = 1f, minScale = 0.25f, maxScale = 5f;
    float[] ticks = { 0.25f, 0.5f, 1f, 2f, 5f };
    float height, block;               // metres: the base's underside above the ground; the street (the bust) on it
    bool baseVisible = true;
    bool dragging;
    readonly List<Label> tickLabels = new List<Label>();

    [UxmlAttribute]
    public Kind instrument
    {
        get => kind;
        set
        {
            kind = value;
            pickingMode = kind == Kind.Bar ? PickingMode.Position : PickingMode.Ignore;
            style.overflow = kind == Kind.Ruler ? Overflow.Hidden : Overflow.Visible; // a hidden pedestal runs out
            MarkDirtyRepaint();
        }
    }

    public AdjustInstrument()
    {
        pickingMode = PickingMode.Ignore;
        generateVisualContent += Draw;
        RegisterCallback<GeometryChangedEvent>(_ => PlaceTickLabels());
        RegisterCallback<PointerDownEvent>(OnPointerDown);
        RegisterCallback<PointerMoveEvent>(OnPointerMove);
        RegisterCallback<PointerUpEvent>(OnPointerUp);
        RegisterCallback<PointerCaptureOutEvent>(_ => dragging = false);
    }

    /// <summary>The model's state, as the instruments show it.</summary>
    public void Set(bool isBust, float front, bool knowsBearing, float heading, float headingAccuracy,
                    float size, float smallest, float largest, float[] sizeTicks, float baseHeight,
                    float blockHeight, bool baseShown)
    {
        bust = isBust;
        frontInView = front;
        hasBearing = knowsBearing;
        bearing = heading;
        accuracy = headingAccuracy;
        scale = size;
        minScale = smallest;
        maxScale = Mathf.Max(smallest * 1.01f, largest);
        if (sizeTicks != null && sizeTicks.Length > 0) ticks = sizeTicks;
        height = baseHeight;
        block = blockHeight;
        baseVisible = baseShown;
        MarkDirtyRepaint();
        PlaceTickLabels();
    }

    /// <summary>Where a size sits along the bar, 0 (smallest) to 1 (largest).</summary>
    public float BarPosition(float size) =>
        Mathf.InverseLerp(Mathf.Log10(minScale), Mathf.Log10(maxScale), Mathf.Log10(Mathf.Max(0.001f, size)));

    /// <summary>The ruler's y (element pixels) of a height above the ground, in metres.</summary>
    public float RulerY(float metres) => FootY(contentRect) - (metres - Foot) * PixelsPerMetre;

    /// <summary>The y (element pixels) of the academy's street level line in the ruler's drawing.</summary>
    public float StreetY => RulerY(Foot) - (baseVisible ? BlockPixels : 0f);

    void Draw(MeshGenerationContext context)
    {
        var r = contentRect;
        if (r.width <= 0f || r.height <= 0f) return;
        var p = context.painter2D;
        p.lineCap = LineCap.Round;
        p.lineJoin = LineJoin.Round;
        switch (kind)
        {
            case Kind.Rose: DrawRose(p, r); break;
            case Kind.Ring: DrawRing(p, r); break;
            case Kind.Bar: DrawBar(p, r); break;
            case Kind.Ruler: DrawRuler(p, r); break;
        }
    }

    // Rose: the dial between the four arrow buttons (AppUI): a ring with a short point towards each button, and
    // the arrow of the model's front in its middle.
    void DrawRose(Painter2D p, Rect r)
    {
        var c = r.center;
        float radius = Mathf.Min(r.width, r.height) * 0.5f - 4f;
        p.strokeColor = Palette.Ink;
        p.lineWidth = Fine;
        Circle(p, c, radius * 0.78f);
        p.Stroke();
        p.lineWidth = Fine * 0.75f;
        Circle(p, c, radius * 0.7f);
        p.Stroke();
        for (int i = 0; i < 4; i++) Point(p, c, i * 90f, radius, radius * 0.11f, radius * 0.7f);
        FacingArrow(p, c, frontInView, radius * 0.6f);
    }

    // A point of the rose, from the inner ring outwards; its clockwise half filled in ink.
    void Point(Painter2D p, Vector2 c, float angle, float length, float halfWidth, float from)
    {
        var tip = c + Dir(angle) * length;
        var foot = c + Dir(angle) * from;
        var left = foot + Dir(angle - 90f) * halfWidth;
        var right = foot + Dir(angle + 90f) * halfWidth;
        p.fillColor = Palette.Paper;
        Polygon(p, left, tip, right);
        p.Fill();
        p.fillColor = Palette.Ink;
        Polygon(p, foot, tip, right);
        p.Fill();
        p.strokeColor = Palette.Ink;
        p.lineWidth = Fine;
        Polygon(p, left, tip, right);
        p.Stroke();
    }

    // Ring
    void DrawRing(Painter2D p, Rect r)
    {
        var c = r.center;
        float radius = Mathf.Min(r.width, r.height) * 0.5f - 64f;
        // A double ring, thick outside and thin inside, with a tick every 10 degrees and longer ones at the
        // cardinal points (whose letters are labels around it, AppUI).
        p.strokeColor = Palette.Ink;
        p.lineWidth = 5f;
        Circle(p, c, radius);
        p.Stroke();
        p.lineWidth = Fine * 0.75f;
        Circle(p, c, radius - 9f);
        p.Stroke();
        for (int i = 0; i < 36; i++)
        {
            float a = i * 10f;
            float inner = radius - (i % 9 == 0 ? 26f : 16f);
            p.lineWidth = i % 9 == 0 ? Line : Fine * 0.75f;
            Segment(p, c + Dir(a) * inner, c + Dir(a) * (radius - 9f));
        }
        if (hasBearing)
        {
            // The heading's uncertainty, as an arc on the ring.
            p.strokeColor = Palette.Ultramarine;
            p.lineWidth = 9f;
            float spread = Mathf.Clamp(accuracy, 2f, 60f);
            p.BeginPath();
            p.Arc(c, radius + 12f, Angle.Degrees(bearing - spread - 90f), Angle.Degrees(bearing + spread - 90f));
            p.Stroke();
        }
        FacingArrow(p, c, hasBearing ? bearing : frontInView, radius * 0.7f);
    }

    // Where the model's front faces, as the north arrow of a plan: a slim kite through the centre, `angle` degrees
    // clockwise from up; its head printed solid in ultramarine, its tail paper outlined in ink.
    void FacingArrow(Painter2D p, Vector2 c, float angle, float length)
    {
        var tip = c + Dir(angle) * length;
        var tail = c - Dir(angle) * length * 0.62f;
        var left = c + Dir(angle - 90f) * length * 0.3f;
        var right = c + Dir(angle + 90f) * length * 0.3f;
        p.fillColor = Palette.Paper;
        p.strokeColor = Palette.Ink;
        p.lineWidth = Fine;
        Polygon(p, left, right, tail);
        p.Fill();
        p.Stroke();
        p.fillColor = Palette.Ultramarine;
        Polygon(p, left, tip, right);
        p.Fill();
        p.fillColor = Palette.Ink;
        Circle(p, c, length * 0.07f);
        p.Fill();
    }

    // Bar
    void DrawBar(Painter2D p, Rect r)
    {
        const float barHeight = 16f;
        float x0 = r.xMin + 12f, x1 = r.xMax - 12f;
        float y = r.center.y + 8f;
        // Segments between the sizes marked, alternately ink and paper, in a fine ink frame.
        float prev = 0f;
        for (int i = 0; i <= ticks.Length; i++)
        {
            float next = i < ticks.Length ? BarPosition(ticks[i]) : 1f;
            if (next > prev + 0.001f)
            {
                p.fillColor = i % 2 == 0 ? Palette.Ink : Palette.Paper;
                Box(p, Mathf.Lerp(x0, x1, prev), y, Mathf.Lerp(x0, x1, next), y + barHeight);
                p.Fill();
            }
            prev = next;
        }
        p.strokeColor = Palette.Ink;
        p.lineWidth = Fine;
        Box(p, x0, y, x1, y + barHeight);
        p.Stroke();
        foreach (float t in ticks)
        {
            float x = Mathf.Lerp(x0, x1, BarPosition(t));
            Segment(p, new Vector2(x, y + barHeight), new Vector2(x, y + barHeight + 12f));
        }
        // The pointer: an ultramarine wedge standing on the bar.
        float px = Mathf.Lerp(x0, x1, BarPosition(scale));
        p.fillColor = Palette.Ultramarine;
        Polygon(p, new Vector2(px, y - 2f), new Vector2(px - 20f, y - 40f), new Vector2(px + 20f, y - 40f));
        p.Fill();
    }

    void OnPointerDown(PointerDownEvent e)
    {
        if (kind != Kind.Bar) return;
        dragging = true;
        this.CapturePointer(e.pointerId);
        DragTo(e.localPosition.x);
        e.StopPropagation();
    }

    void OnPointerMove(PointerMoveEvent e)
    {
        if (!dragging || !this.HasPointerCapture(e.pointerId)) return;
        DragTo(e.localPosition.x);
    }

    void OnPointerUp(PointerUpEvent e)
    {
        if (!dragging) return;
        dragging = false;
        this.ReleasePointer(e.pointerId);
    }

    void DragTo(float x)
    {
        var r = contentRect;
        float t = Mathf.InverseLerp(r.xMin + 12f, r.xMax - 12f, x);
        float size = Mathf.Pow(10f, Mathf.Lerp(Mathf.Log10(minScale), Mathf.Log10(maxScale), t));
        ValueDragged?.Invoke(size);
    }

    // Ruler

    // The bust's proportions to his seat on the pedestal (Sturdza.prefab: the pedestal 0.47 m wide, 1.10 m high; the
    // bust 0.64 m wide, 0.66 m high, seated at 1.097 m), drawn 1.5 x wider so the slim figure reads.
    const float BustTall = 0.60f, BustWide = 0.59f * 1.5f, PedestalWide = 0.43f * 1.5f;

    // Where the ground line is while the model stands on it.
    float RestY(Rect r) => r.yMin + r.height * 0.72f;

    // The lowest part in sight above the ground, in metres: the base's (the pedestal's) underside, or the street
    // level (the bust himself) when it is hidden.
    float Foot => height + (baseVisible ? 0f : block);

    // The drawing's own sizes (pixels): the base's thickness, the pedestal's height; the academy's front is
    // AcademyUnit px per unit of its outline (68 x 47 units, ScanCoachDrawing's front).
    float BlockPixels => bust ? 92f : 22f;
    const float AcademyUnit = 2.4f;

    // The ruler's true scale: the drawing's base (pedestal) is as many pixels as its metres (so it follows the size).
    float PixelsPerMetre => BlockPixels / Mathf.Max(0.0001f, block);

    // How far the drawn model rises on the screen for its height, in pixels: as the ruler near the ground, less and
    // less further away (asinh: linear, then logarithmic).
    float Lift(float metres)
    {
        float most = bust ? 40f : 26f;
        return most * Asinh(metres * PixelsPerMetre / most);
    }

    // The model's lowest part in sight on the screen; the ruler is set so that its own height is there.
    float FootY(Rect r) => RestY(r) - Lift(Foot);

    static float Asinh(float x) => Mathf.Sign(x) * Mathf.Log(Mathf.Abs(x) + Mathf.Sqrt(x * x + 1f));

    void DrawRuler(Painter2D p, Rect r)
    {
        float footY = FootY(r);
        float ppm = PixelsPerMetre;
        float ground = RulerY(0f);
        float rulerX = r.xMin + RulerX;
        float left = r.xMin + 160f, right = r.xMax - 16f;

        // The ruler: an upright line with a tick for each round step, longer every fifth (with its height, a
        // Label: PlaceTickLabels), scrolling with the height.
        float step = TickStep;
        p.strokeColor = Palette.Ink;
        p.lineWidth = Fine;
        Segment(p, new Vector2(rulerX, r.yMin + 6f), new Vector2(rulerX, r.yMax - 6f));
        int first = Mathf.CeilToInt((RulerY(0f) - r.yMax) / ppm / step);
        int last = Mathf.FloorToInt((RulerY(0f) - r.yMin) / ppm / step);
        for (int i = first; i <= last; i++)
        {
            float y = RulerY(i * step);
            if (y < r.yMin + 6f || y > r.yMax - 6f) continue;
            Segment(p, new Vector2(rulerX - (i % 5 == 0 ? 24f : 12f), y), new Vector2(rulerX, y));
        }

        // The ground: a line with hatching under it, as in a section drawing.
        p.lineWidth = Line;
        Segment(p, new Vector2(rulerX, ground), new Vector2(right, ground));
        p.lineWidth = Fine * 0.75f;
        for (float x = left - 24f; x < right; x += 18f) // clear of the heights
            Segment(p, new Vector2(x, ground + 4f), new Vector2(x - 14f, ground + 18f));

        // The model, always the same size, standing at its lowest part in sight; a hidden base under it.
        float baseY = baseVisible ? footY : footY + BlockPixels;
        float blockTop = baseY - BlockPixels;
        if (bust) DrawBustSection(p, (left + right) * 0.5f, baseY, blockTop);
        else DrawAcademySection(p, Mathf.Lerp(left, right, 0.62f), left, right, baseY, blockTop);

        // The pointer on the ruler: the lowest part in sight.
        p.fillColor = Palette.Ultramarine;
        Polygon(p, new Vector2(rulerX + 4f, footY), new Vector2(rulerX + 30f, footY - 14f),
                new Vector2(rulerX + 30f, footY + 14f));
        p.Fill();
    }

    // The academy: the base across the drawing (hatched, or dashed when hidden), the street level on it in
    // ultramarine, and on the street the academy's front (ScanCoachDrawing's, as seen from the street): two storeys
    // of wings under a low roof, two windows a floor each side, the octagonal bay forward and taller under its dome.
    void DrawAcademySection(Painter2D p, float cx, float left, float right, float baseY, float streetY)
    {
        DrawBlock(p, left, streetY, right, baseY);
        Vector2 At(float x, float y) => new Vector2(cx + (x - 100f) * AcademyUnit, streetY + (y - 87f) * AcademyUnit);
        void Outline(params Vector2[] points)
        {
            Polygon(p, points);
            p.fillColor = Palette.Paper;
            p.Fill();
            p.strokeColor = Palette.Ink;
            p.lineWidth = Fine;
            p.Stroke();
        }
        Outline(At(68f, 87f), At(68f, 62f), At(132f, 62f), At(132f, 87f));                  // the wings
        Outline(At(66f, 62f), At(72f, 55f), At(128f, 55f), At(134f, 62f));                  // their roof
        p.lineWidth = 1.5f;
        Segment(p, At(68f, 74.5f), At(132f, 74.5f));                                        // between the floors
        Outline(At(88f, 87f), At(88f, 52f), At(112f, 52f), At(112f, 87f));                  // the bay
        p.BeginPath();                                                                       // its dome
        p.MoveTo(At(88f, 52f));
        p.BezierCurveTo(At(89f, 40f), At(111f, 40f), At(112f, 52f));
        p.ClosePath();
        p.fillColor = Palette.Paper;
        p.Fill();
        p.lineWidth = Fine;
        p.Stroke();
        p.lineWidth = 1.5f;
        Segment(p, At(93f, 52f), At(93f, 87f));                                             // its three faces
        Segment(p, At(107f, 52f), At(107f, 87f));
        Segment(p, At(88f, 56f), At(112f, 56f));                                            // the cornice
        // The windows: two a floor on each wing; in the bay a round one, an arched one above a plain one, and
        // narrow ones on its side faces.
        p.fillColor = Palette.Ink;
        foreach (float wx in new[] { 74f, 81f, 119f, 126f })
            foreach (float wy in new[] { 68f, 80f })
                FillBox(p, At(wx - 1.6f, wy - 3f), At(wx + 1.6f, wy + 3f));
        foreach (float wx in new[] { 90.5f, 109.5f })
            foreach (float wy in new[] { 68f, 80f })
                FillBox(p, At(wx - 0.8f, wy - 3f), At(wx + 0.8f, wy + 3f));
        Circle(p, At(100f, 59.5f), 1.6f * AcademyUnit);
        p.Fill();
        FillBox(p, At(98.2f, 65f), At(101.8f, 72f));
        p.BeginPath();
        p.Arc(At(100f, 65f), 1.8f * AcademyUnit, Angle.Degrees(180f), Angle.Degrees(360f));
        p.Fill();
        FillBox(p, At(98.2f, 78f), At(101.8f, 85f));
        // The street level, over the front's foot.
        p.strokeColor = Palette.Ultramarine;
        p.lineWidth = 5f;
        Segment(p, new Vector2(left - 20f, streetY), new Vector2(right, streetY));
    }

    static void FillBox(Painter2D p, Vector2 a, Vector2 b)
    {
        Box(p, a.x, a.y, b.x, b.y);
        p.Fill();
    }

    // The bust on his pedestal: the pedestal's plinth, shaft and cap (hatched, or dashed when hidden) from its foot
    // to his seat, and his silhouette above it, chest, shoulders, neck and head, in ink on paper.
    void DrawBustSection(Painter2D p, float cx, float footY, float seatY)
    {
        float tall = footY - seatY;
        float half = tall * PedestalWide * 0.5f;
        float band = tall * 0.08f;
        float shaft = half * 0.82f;
        DrawBlock(p, cx - half, footY - band, cx + half, footY);                  // plinth
        DrawBlock(p, cx - shaft, seatY + band * 0.75f, cx + shaft, footY - band); // shaft
        DrawBlock(p, cx - half, seatY, cx + half, seatY + band * 0.75f);         // cap

        float h = tall * BustTall, w = tall * BustWide * 0.5f;
        Vector2 At(float x, float y) => new Vector2(cx + x * w, seatY - y * h);
        p.BeginPath();
        p.MoveTo(At(-1f, 0f));
        p.LineTo(At(-1f, 0.18f));
        p.BezierCurveTo(At(-1f, 0.38f), At(-0.62f, 0.44f), At(-0.2f, 0.48f));
        p.LineTo(At(-0.2f, 0.6f));
        p.LineTo(At(0.2f, 0.6f));
        p.LineTo(At(0.2f, 0.48f));
        p.BezierCurveTo(At(0.62f, 0.44f), At(1f, 0.38f), At(1f, 0.18f));
        p.LineTo(At(1f, 0f));
        p.ClosePath();
        p.fillColor = Palette.Paper;
        p.Fill();
        p.strokeColor = Palette.Ink;
        p.lineWidth = Fine;
        p.Stroke();
        Ellipse(p, At(0f, 0.76f), 0.3f * w, 0.24f * h);
        p.Fill();
        p.Stroke();
    }

    // A box of the base or the pedestal: in sight, paper hatched and outlined; hidden, only a dashed outline.
    void DrawBlock(Painter2D p, float x0, float y0, float x1, float y1)
    {
        if (y0 > y1) (y0, y1) = (y1, y0);
        if (baseVisible)
        {
            p.fillColor = Palette.Paper;
            Box(p, x0, y0, x1, y1);
            p.Fill();
            Hatch(p, x0, y0, x1, y1);
            p.strokeColor = Palette.Ink;
            p.lineWidth = Fine;
            Box(p, x0, y0, x1, y1);
            p.Stroke();
            return;
        }
        p.strokeColor = Palette.Ink;
        p.lineWidth = Fine;
        Dashed(p, new Vector2(x0, y0), new Vector2(x1, y0));
        Dashed(p, new Vector2(x1, y0), new Vector2(x1, y1));
        Dashed(p, new Vector2(x1, y1), new Vector2(x0, y1));
        Dashed(p, new Vector2(x0, y1), new Vector2(x0, y0));
    }


    const float RulerX = 40f;

    // The ruler's step between ticks (metres): about 14 px.
    float TickStep => NiceStep(14f / PixelsPerMetre);

    // The heights of the long ticks (every fifth) beside them, except the ground's 0: "5 cm", "1 m", "-50 cm".
    void PlaceTickLabels()
    {
        var r = contentRect;
        int used = 0;
        if (kind == Kind.Ruler && r.width > 0f && r.height > 0f)
        {
            float step = TickStep * 5f;
            float ppm = PixelsPerMetre;
            int first = Mathf.CeilToInt((RulerY(0f) - r.yMax) / ppm / step);
            int last = Mathf.FloorToInt((RulerY(0f) - r.yMin) / ppm / step);
            for (int i = first; i <= last && used < 12; i++)
            {
                float y = RulerY(i * step);
                if (i == 0 || y < r.yMin + 16f || y > r.yMax - 16f) continue;
                if (used == tickLabels.Count)
                {
                    var label = new Label { pickingMode = PickingMode.Ignore };
                    label.AddToClassList("instrument__tick");
                    Add(label);
                    tickLabels.Add(label);
                }
                var tick = tickLabels[used++];
                tick.text = HeightText(i * step);
                tick.style.left = RulerX + 36f; // clear of the pointer
                tick.style.top = y - 16f;
                tick.style.display = DisplayStyle.Flex;
            }
        }
        for (int i = used; i < tickLabels.Count; i++) tickLabels[i].style.display = DisplayStyle.None;
    }

    // A height in cm under a metre, else in m; the decimal comma in Romanian.
    static string HeightText(float metres)
    {
        var invariant = System.Globalization.CultureInfo.InvariantCulture;
        string text = Mathf.Abs(metres) < 0.995f
            ? (metres * 100f).ToString("0.#", invariant) + " cm"
            : metres.ToString("0.##", invariant) + " m";
        return Localization.Current == Language.Romanian ? text.Replace('.', ',') : text;
    }

    static float NiceStep(float rough)
    {
        float power = Mathf.Pow(10f, Mathf.Floor(Mathf.Log10(Mathf.Max(1e-5f, rough))));
        float n = rough / power;
        return (n < 1.5f ? 1f : n < 3.5f ? 2f : n < 7.5f ? 5f : 10f) * power;
    }

    // Diagonal hatching inside a box (like the missing pieces of the arch).
    static void Hatch(Painter2D p, float x0, float y0, float x1, float y1)
    {
        p.strokeColor = Palette.Ink;
        p.lineWidth = 1.5f;
        float h = y1 - y0;
        for (float x = x0 - h; x < x1; x += 12f)
        {
            float ax = Mathf.Max(x, x0), ay = y1 - (ax - x);
            float bx = Mathf.Min(x + h, x1), by = y1 - (bx - x);
            if (bx > ax) Segment(p, new Vector2(ax, ay), new Vector2(bx, by));
        }
    }

    // Drawing helpers
    static Vector2 Dir(float degreesClockwiseFromUp)
    {
        float a = degreesClockwiseFromUp * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(a), -Mathf.Cos(a));
    }

    static void Circle(Painter2D p, Vector2 c, float radius)
    {
        p.BeginPath();
        p.Arc(c, radius, Angle.Degrees(0f), Angle.Degrees(360f));
        p.ClosePath();
    }

    static void Segment(Painter2D p, Vector2 a, Vector2 b)
    {
        p.BeginPath();
        p.MoveTo(a);
        p.LineTo(b);
        p.Stroke();
    }

    static void Polygon(Painter2D p, params Vector2[] points)
    {
        p.BeginPath();
        p.MoveTo(points[0]);
        for (int i = 1; i < points.Length; i++) p.LineTo(points[i]);
        p.ClosePath();
    }

    // A dashed line, as hidden edges are drawn: 10 px dashes, 8 px gaps.
    static void Dashed(Painter2D p, Vector2 a, Vector2 b)
    {
        float length = Vector2.Distance(a, b);
        if (length < 0.5f) return;
        Vector2 along = (b - a) / length;
        for (float t = 0f; t < length; t += 18f)
            Segment(p, a + along * t, a + along * Mathf.Min(length, t + 10f));
    }

    // An ellipse as four curves (0.5523 = the circle's control-point ratio).
    static void Ellipse(Painter2D p, Vector2 c, float rx, float ry)
    {
        const float k = 0.5523f;
        p.BeginPath();
        p.MoveTo(c + new Vector2(rx, 0f));
        p.BezierCurveTo(c + new Vector2(rx, ry * k), c + new Vector2(rx * k, ry), c + new Vector2(0f, ry));
        p.BezierCurveTo(c + new Vector2(-rx * k, ry), c + new Vector2(-rx, ry * k), c + new Vector2(-rx, 0f));
        p.BezierCurveTo(c + new Vector2(-rx, -ry * k), c + new Vector2(-rx * k, -ry), c + new Vector2(0f, -ry));
        p.BezierCurveTo(c + new Vector2(rx * k, -ry), c + new Vector2(rx, -ry * k), c + new Vector2(rx, 0f));
        p.ClosePath();
    }

    static void Box(Painter2D p, float x0, float y0, float x1, float y1) =>
        Polygon(p, new Vector2(x0, y0), new Vector2(x1, y0), new Vector2(x1, y1), new Vector2(x0, y1));
}
