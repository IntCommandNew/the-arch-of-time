using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// The settings gear (docs/Design.md, Settings page): printed solid in ink, like a type ornament, with eight square
/// teeth and a round hole cut through to the paper (so it shows the pressed paper behind it too).
/// Drawn in a 100 x 100 box scaled to the element's width; give the element a square size in USS. Printed in the
/// element's colour (USS `color`).
/// </summary>
[UxmlElement]
public partial class GearGlyph : VisualElement
{
    const int Teeth = 8;
    const float TipRadius = 48f;     // the teeth's outer edge
    const float RootRadius = 36f;    // the wheel's rim between the teeth
    const float HoleRadius = 15f;
    const float TipHalfAngle = 10f;  // degrees: half a tooth's width at its tip
    const float BaseHalfAngle = 13f; // degrees: half a tooth's width at its foot (slightly tapered)

    public GearGlyph()
    {
        pickingMode = PickingMode.Ignore;
        generateVisualContent += Draw;
    }

    void Draw(MeshGenerationContext context)
    {
        float s = contentRect.width / 100f;
        if (s <= 0f) return;
        var centre = new Vector2(50f, 50f) * s;
        var p = context.painter2D;
        p.fillColor = resolvedStyle.color; // ink on paper, silver on the identity band (MainUI.uss .gear)

        // The wheel and its teeth: one outline, tooth by tooth.
        p.BeginPath();
        float step = 360f / Teeth;
        for (int i = 0; i < Teeth; i++)
        {
            float a = i * step - 90f;
            Vector2 baseStart = Point(centre, RootRadius * s, a - BaseHalfAngle);
            if (i == 0)
                p.MoveTo(baseStart);
            else
                p.Arc(centre, RootRadius * s, Angle.Degrees(a - step + BaseHalfAngle),
                    Angle.Degrees(a - BaseHalfAngle));
            p.LineTo(Point(centre, TipRadius * s, a - TipHalfAngle));
            p.LineTo(Point(centre, TipRadius * s, a + TipHalfAngle));
            p.LineTo(Point(centre, RootRadius * s, a + BaseHalfAngle));
        }
        float last = (Teeth - 1) * step - 90f;
        p.Arc(centre, RootRadius * s, Angle.Degrees(last + BaseHalfAngle), Angle.Degrees(last + step - BaseHalfAngle));
        p.ClosePath();

        // The hole: a second ring in the same path, cut out by the odd-even fill.
        p.MoveTo(Point(centre, HoleRadius * s, 0f));
        p.Arc(centre, HoleRadius * s, Angle.Degrees(0f), Angle.Degrees(360f));
        p.ClosePath();
        p.Fill(FillRule.OddEven);
    }

    static Vector2 Point(Vector2 centre, float radius, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad;
        return centre + new Vector2(Mathf.Cos(r), Mathf.Sin(r)) * radius;
    }
}
