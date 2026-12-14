using UnityEngine;

/// <summary>
/// The palette of docs/Design.md for what is drawn in code (Painter2D elements); MainUI.uss has the same values.
/// The UAIC visual identity manual's colours (2012) for the interface's base (black, ultramarine, silver); our own,
/// from Iasi's printed matter of 1835 to 1858, for the paper and the coloured accents (the rose and green papers of
/// the 1858 Cap de bour stamps, the red wax of the prince's seals).
/// </summary>
public static class Palette
{
    public static readonly Color Paper = new Color32(238, 235, 228, 255);
    public static readonly Color PaperDeep = new Color32(224, 219, 209, 255);
    public static readonly Color Ink = new Color32(55, 52, 53, 255);         // UAIC black #373435
    public static readonly Color Ultramarine = new Color32(5, 65, 100, 255); // UAIC #054164
    public static readonly Color Silver = new Color32(230, 231, 232, 255);   // UAIC #E6E7E8
    public static readonly Color Rose = new Color32(227, 180, 170, 255);
    public static readonly Color Verdigris = new Color32(169, 195, 160, 255);
    public static readonly Color Wax = new Color32(140, 32, 28, 255);

    public static Color WithAlpha(Color c, float a) => new Color(c.r, c.g, c.b, a);
}
