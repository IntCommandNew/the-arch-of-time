using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// The university's identity band at the top of its pages (part of AppUI; docs/Design.md, Identity): an
/// ultramarine block, which reaches up into the notch strip, over a silver band carrying the UAIC logo, as on the
/// university's letterhead (UAIC visual identity manual, 2012). The logo files are the university's own and are
/// kept off GitHub: without them the band shows the university's name in text.
/// </summary>
public partial class AppUI
{
    [Header("Identity (the university's files, not in the repository)")]
    [Tooltip("The UAIC logo, English version (the university's PNG, never redrawn).")]
    [SerializeField] Texture2D uaicLogoEnglish;
    [Tooltip("The UAIC logo, Romanian version.")]
    [SerializeField] Texture2D uaicLogoRomanian;
    [Tooltip("The University Museum's logo (the About page).")]
    [SerializeField] Texture2D museumLogo;

    const float IdentityBlockHeight = 104f; // matches .identity__block in MainUI.uss
    const float EdgeOverlap = 2f;

    readonly List<VisualElement> identityBlocks = new List<VisualElement>();
    readonly List<(Image logo, Label name)> identityLogos = new List<(Image, Label)>();

    void SetUpIdentity()
    {
        identityBlocks.Clear();
        identityLogos.Clear();
        root.Query<VisualElement>(className: "identity").ForEach(band =>
        {
            var block = band.Q<VisualElement>(className: "identity__block");
            if (block != null) identityBlocks.Add(block);
            var logo = band.Q<Image>(className: "identity__logo");
            if (logo != null) logo.scaleMode = ScaleMode.ScaleToFit;
            identityLogos.Add((logo, band.Q<Label>(className: "identity__name")));
        });
        ShowIdentityLogos();
    }

    /// The logo in the current language; the name in text if the file is missing.
    void ShowIdentityLogos()
    {
        var texture = Localization.Current == Language.Romanian ? uaicLogoRomanian : uaicLogoEnglish;
        if (texture == null) texture = uaicLogoEnglish != null ? uaicLogoEnglish : uaicLogoRomanian;
        foreach (var (logo, name) in identityLogos)
        {
            if (logo != null) logo.image = texture;
            SetVisible(logo, texture != null);
            SetVisible(name, texture == null);
        }
    }

    /// The ultramarine block grows up into the notch strip (its lower edge stays where it was).
    void ApplyIdentitySafeArea(float topInset)
    {
        foreach (var block in identityBlocks)
        {
            // 2 px more than the inset, so no hairline of the page shows above it (rounding at the screen's edge).
            block.style.marginTop = -(topInset + EdgeOverlap);
            block.style.height = IdentityBlockHeight + topInset + EdgeOverlap;
        }
    }
}
