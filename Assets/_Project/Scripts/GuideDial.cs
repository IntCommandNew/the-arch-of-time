using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// The dial of the in-city guide screen, drawn with Painter2D behind its child labels, like the compass ring
/// of an engraved city plan (docs/Design.md): a double ink ring with 32 ticks.
///   - Far: the distance and direction are written inside the ring. While the phone lies flat (screen up) the
///     ring is a compass: the cardinal points stand outside it, turning as the phone turns, and a needle in ink
///     on the ring points where the target is, from where the phone points.
///   - Near: the ring alone; warmer / colder is written inside it.
///   - Arrived: the ring is printed solid in ultramarine.
/// The needle and the cardinal points turn smoothly, like a damped compass: the heading comes every frame (Turn)
/// and jitters a little, so what is drawn eases towards it (the shorter way round).
/// </summary>
[UxmlElement]
public partial class GuideDial : VisualElement
{
    public enum Look { Far, Near, Arrived }

    const int Ticks = 32;
    // How quickly the needle follows (seconds to cover about two thirds of a turn); smaller = quicker.
    const float NeedleLag = 0.12f;
    const long FrameMs = 16;
    // A cardinal point under the tip of the needle fades to this, within this many degrees of it.
    const float CoveredOpacity = 0.3f;
    const float CoveredDegrees = 7f;

    Look look = Look.Far;
    bool showPointer;
    float angle;              // where the target is: 0 = straight ahead (top), positive = to the right
    float shownAngle;         // where the needle is drawn, easing towards angle
    float north = float.NaN;  // where north is on the dial (same convention), NaN = no cardinal points
    float shownNorth;
    Color tint = Palette.Ink;
    IVisualElementScheduledItem easing;
    readonly Label[] cardinals = new Label[4];  // N, E, S, W

    public GuideDial()
    {
        generateVisualContent += Draw;
        for (int i = 0; i < cardinals.Length; i++)
        {
            var label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList("dial__cardinal");
            label.style.position = Position.Absolute;
            label.style.translate = new Translate(Length.Percent(-50f), Length.Percent(-50f));
            label.style.display = DisplayStyle.None;
            cardinals[i] = label;
            Add(label);
        }
        RegisterCallback<GeometryChangedEvent>(_ => PlaceCardinals());
    }

    bool ShowsCardinals => look == Look.Far && !float.IsNaN(north);

    /// <summary>
    /// Sets what the dial shows. angle: where the target is, degrees from straight ahead, positive = to the
    /// right; northAngle: where north is, the same way, or NaN to hide the cardinal points.
    /// </summary>
    public void Set(Look newLook, bool pointer, float newAngle, float northAngle, Color newTint)
    {
        bool sameNorth = float.IsNaN(northAngle) ? float.IsNaN(north)
            : !float.IsNaN(north) && Mathf.Abs(Mathf.DeltaAngle(northAngle, north)) < 0.5f;
        if (newLook == look && pointer == showPointer && Mathf.Abs(newAngle - angle) < 0.5f && sameNorth &&
            newTint == tint)
            return;
        // What just appeared starts where it points; after that it turns towards each new angle.
        bool needleAppears = pointer && (!showPointer || newLook != look);
        bool cardAppears = !float.IsNaN(northAngle) && (float.IsNaN(north) || newLook != look);
        look = newLook;
        showPointer = pointer;
        angle = newAngle;
        north = northAngle;
        tint = newTint;
        if (needleAppears || !pointer) shownAngle = angle;
        if (cardAppears || float.IsNaN(north)) shownNorth = float.IsNaN(north) ? 0f : north;
        if (Mathf.Abs(Mathf.DeltaAngle(shownAngle, angle)) >= 0.1f ||
            (ShowsCardinals && Mathf.Abs(Mathf.DeltaAngle(shownNorth, north)) >= 0.1f))
            StartEasing();
        PlaceCardinals();
        MarkDirtyRepaint();
    }

    /// <summary>
    /// Turns the needle and the cardinal points, if they are shown, towards new angles (called every frame with the
    /// latest heading; Set decides what shows).
    /// </summary>
    public void Turn(float newAngle, float northAngle)
    {
        if (!showPointer && !ShowsCardinals) return;
        if (showPointer) angle = newAngle;
        if (ShowsCardinals && !float.IsNaN(northAngle)) north = northAngle;
        StartEasing();
    }

    void StartEasing()
    {
        if (easing == null) easing = schedule.Execute(Ease).Every(FrameMs);
        else easing.Resume();
    }

    void Ease(TimerState timer)
    {
        float k = 1f - Mathf.Exp(-Mathf.Clamp(timer.deltaTime / 1000f, 0f, 0.1f) / NeedleLag);
        bool moving = EaseTowards(ref shownAngle, angle, showPointer, k);
        moving |= EaseTowards(ref shownNorth, north, ShowsCardinals, k);
        if (!moving) easing.Pause();
        PlaceCardinals();
        MarkDirtyRepaint();
    }

    // Moves shown a step towards target; snaps (and reports no movement) when close or not shown.
    static bool EaseTowards(ref float shown, float target, bool active, float k)
    {
        float delta = active ? Mathf.DeltaAngle(shown, target) : 0f;
        if (Mathf.Abs(delta) < 0.1f)
        {
            if (active) shown = target;
            return false;
        }
        shown += delta * k;
        return true;
    }

    /// <summary>The cardinal points' letters in the current language.</summary>
    public void RefreshLanguage() => PlaceCardinals();

    // The cardinal points just outside the ring, where the plan's compass rose has them.
    void PlaceCardinals()
    {
        float size = Mathf.Min(layout.width, layout.height);
        bool show = ShowsCardinals && !float.IsNaN(size) && size > 0f;
        for (int i = 0; i < cardinals.Length; i++)
        {
            var label = cardinals[i];
            label.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
            if (!show) continue;
            label.text = Localization.Ui("compassShort." + i * 2);
            float at = shownNorth + i * 90f;
            float rad = at * Mathf.Deg2Rad;
            var position = new Vector2(layout.width, layout.height) * 0.5f +
                           new Vector2(Mathf.Sin(rad), -Mathf.Cos(rad)) * size * 0.465f;
            label.style.left = position.x;
            label.style.top = position.y;
            bool covered = showPointer && Mathf.Abs(Mathf.DeltaAngle(at, shownAngle)) < CoveredDegrees;
            label.style.opacity = covered ? CoveredOpacity : 1f;
        }
    }

    void Draw(MeshGenerationContext context)
    {
        // The whole element (the padding only keeps the labels inside the ring).
        var rect = new Rect(0f, 0f, layout.width, layout.height);
        float size = Mathf.Min(rect.width, rect.height);
        if (size <= 0f) return;
        var center = rect.center;
        float outer = size * 0.42f;
        float inner = outer - size * 0.035f;
        var p = context.painter2D;
        p.lineCap = LineCap.Butt;

        if (look == Look.Arrived)
        {
            // The band between the two rings printed solid.
            p.strokeColor = Palette.Ultramarine;
            p.lineWidth = outer - inner;
            p.BeginPath();
            p.Arc(center, (outer + inner) * 0.5f, Angle.Degrees(0f), Angle.Degrees(360f));
            p.Stroke();
        }

        // The double ring: a heavy outer line and a fine inner one.
        p.strokeColor = Palette.Ink;
        p.lineWidth = size * 0.008f;
        p.BeginPath();
        p.Arc(center, outer, Angle.Degrees(0f), Angle.Degrees(360f));
        p.Stroke();
        p.lineWidth = size * 0.003f;
        p.BeginPath();
        p.Arc(center, inner, Angle.Degrees(0f), Angle.Degrees(360f));
        p.Stroke();

        // 32 ticks inside the inner ring, longer every eighth (ahead, right, behind, left).
        p.strokeColor = Palette.WithAlpha(Palette.Ink, 0.7f);
        p.BeginPath();
        for (int i = 0; i < Ticks; i++)
        {
            float a = i * 360f / Ticks * Mathf.Deg2Rad;
            var dir = new Vector2(Mathf.Sin(a), -Mathf.Cos(a));
            float length = i % 8 == 0 ? size * 0.05f : i % 2 == 0 ? size * 0.028f : size * 0.016f;
            p.MoveTo(center + dir * inner);
            p.LineTo(center + dir * (inner - length));
        }
        p.lineWidth = size * 0.004f;
        p.Stroke();

        if (look != Look.Far || !showPointer) return;

        // The needle: a narrow lozenge across the ring (clear of the text inside), its point towards the target.
        float rad = shownAngle * Mathf.Deg2Rad;
        var ahead = new Vector2(Mathf.Sin(rad), -Mathf.Cos(rad));
        var side = new Vector2(-ahead.y, ahead.x);
        var tip = center + ahead * (outer + size * 0.07f);
        var waist = center + ahead * (outer - size * 0.01f);
        var tail = center + ahead * (inner - size * 0.07f);
        float half = size * 0.03f;
        p.fillColor = tint;
        p.BeginPath();
        p.MoveTo(tip);
        p.LineTo(waist + side * half);
        p.LineTo(tail);
        p.LineTo(waist - side * half);
        p.ClosePath();
        p.Fill();
    }
}
