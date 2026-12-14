using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// One mark of the map's key on the how-the-map-works card: drawn by the map's own code (QuestMapView), so it looks
/// exactly as on the map: the pin of a guess, a miss's cross, the big and the small hint circle, the place
/// shown, the academy.
/// Drawn at the map's size, centred in the element (give it about 96 x 96 px).
/// </summary>
[UxmlElement]
public partial class MapKeyGlyph : VisualElement
{
    public enum Kind { Guess, Miss, Circle, SmallCircle, Place, Academy }

    const float BigRadius = 44f;
    const float SmallRadius = 26f;

    Kind kind;

    [UxmlAttribute]
    public Kind mark
    {
        get => kind;
        set
        {
            kind = value;
            MarkDirtyRepaint();
        }
    }

    public MapKeyGlyph()
    {
        pickingMode = PickingMode.Ignore;
        generateVisualContent += Draw;
    }

    void Draw(MeshGenerationContext context)
    {
        var painter = context.painter2D;
        // The painter's origin is the element's outer corner (borders included): centre on the content box.
        Vector2 centre = contentRect.center;
        switch (kind)
        {
            case Kind.Guess: QuestMapView.DrawPin(painter, centre); break;
            case Kind.Miss: QuestMapView.DrawMiss(painter, centre); break;
            case Kind.Circle: QuestMapView.DrawHintCircle(painter, centre, BigRadius); break;
            case Kind.SmallCircle: QuestMapView.DrawHintCircle(painter, centre, SmallRadius); break;
            case Kind.Place: QuestMapView.DrawPlace(painter, centre); break;
            case Kind.Academy: QuestMapView.DrawAcademy(painter, centre); break;
        }
    }
}
