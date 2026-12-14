using System;
using UnityEngine.UIElements;

/// <summary>
/// The play menu (part of AppUI): one quiet "Menu" button on every play slip (guide, scan, explore, In Iasi camera,
/// Ask Sturdza) opens a sheet headed by the mode's name, with a cross at its head that closes it: Progress, the
/// display switches (hidden by real objects / buildings; the In Iasi backdrop) and Leave this mode (Settings is the
/// gear). AppController says which rows apply where it is opened (OpenMenu) and sets the switches
/// (SetOcclusionSwitch, SetBackdropSwitch). The menu stays open until its cross (or leaving the mode): Progress,
/// Settings (the gear) and the leave question open over it, and closing them comes back to it. A story card or the
/// quiz that comes up hides it while it is shown (so the two sheets never stack); then the menu is back.
/// On the In Iasi guide the page stays in sight above the menu (no tint, its foot hidden, the rest fitted into the
/// room left), so the compass can still be followed.
/// </summary>
public partial class AppUI
{
    /// <summary>"Menu" on a play slip.</summary>
    public event Action MenuClicked;

    /// <summary>"Progress" in the menu.</summary>
    public event Action MenuProgressClicked;

    /// <summary>A display switch's option in the menu (true = on).</summary>
    public event Action<bool> OcclusionChosen;
    public event Action<bool> BackdropChosen;

    const float GuideMenuGap = 24f; // between the guide's dial and the menu under it

    VisualElement playMenu, menuSheet, menuOcclusion, menuBackdrop, guideScreen;
    Label menuTitle, menuOcclusionName, menuOcclusionNote;
    Button menuProgress, menuBack;
    Button occlusionSwitch, backdropSwitch;
    bool occlusionIsOn, backdropIsOn;

    // Open as far as the user is concerned (it may be hidden for a moment under a card or the quiz).
    bool menuOpen;

    public bool IsMenuOpen => menuOpen;

    void SetUpMenu()
    {
        playMenu = Find<VisualElement>("play-menu");
        menuSheet = Find<VisualElement>("menu-sheet");
        menuTitle = Find<Label>("menu-title");
        menuProgress = Find<Button>("btn-menu-progress");
        menuOcclusion = Find<VisualElement>("menu-occlusion");
        menuOcclusionName = Find<Label>("menu-occlusion-name");
        menuOcclusionNote = Find<Label>("menu-occlusion-note");
        menuBackdrop = Find<VisualElement>("menu-backdrop");
        occlusionSwitch = Find<Button>("btn-menu-occlusion-switch");
        backdropSwitch = Find<Button>("btn-menu-backdrop-switch");
        menuBack = Find<Button>("btn-menu-back");

        foreach (var slip in new[] { "guide", "scan", "explore", "city", "ask" })
            Wire(Find<Button>($"btn-{slip}-menu"), () => MenuClicked?.Invoke());
        Wire(menuProgress, () => MenuProgressClicked?.Invoke());
        Wire(occlusionSwitch, () => OcclusionChosen?.Invoke(!occlusionIsOn));
        Wire(backdropSwitch, () => BackdropChosen?.Invoke(!backdropIsOn));
        Wire(Find<Button>("btn-menu-leave"), () => LeaveModeClicked?.Invoke());
        Wire(menuBack, CloseMenu);
        SetVisible(playMenu, false);
        guideScreen = Find<VisualElement>("screen-guide");
        menuSheet?.RegisterCallback<GeometryChangedEvent>(_ => FitGuideOverMenu());
    }

    /// The guide with the menu open under it (see above), or as it normally is.
    void ShowGuideOverMenu(bool over)
    {
        playMenu?.EnableInClassList("sheet-layer--clear", over);
        guideScreen?.EnableInClassList("guide--over-menu", over);
        FitGuideOverMenu();
    }

    /// The guide ends where the menu begins.
    void FitGuideOverMenu()
    {
        if (guideScreen == null || menuSheet == null) return;
        float menuTop = menuSheet.layout.y, height = playMenu.layout.height;
        bool fit = guideScreen.ClassListContains("guide--over-menu") && menuSheet.layout.height > 0f;
        guideScreen.style.paddingBottom = fit ? height - menuTop + GuideMenuGap : StyleKeyword.Null;
    }

    /// <summary>
    /// Opens the menu: its title (the mode's name) and which rows apply here; a cross at its head closes it. The
    /// switches (and whether the backdrop's row shows) are set separately.
    /// </summary>
    public void OpenMenu(string title, bool progress, bool occlusion)
    {
        if (playMenu == null) return;
        if (menuTitle != null) menuTitle.text = title ?? "";
        SetVisible(menuProgress, progress);
        SetVisible(menuOcclusion, occlusion);
        bool wasOpen = menuOpen;
        menuOpen = true;
        ShowScreen(CurrentScreen); // shows the menu (UpdateMenuVisibility) and hides the slip under it
        if (!wasOpen) PlayEnter(menuSheet, "sheet--enter");
    }

    public void CloseMenu()
    {
        if (!menuOpen) return;
        menuOpen = false;
        ShowScreen(CurrentScreen); // the slip comes back
    }

    /// Shown while open, except under a story card or the quiz (they rise in its place; it is back after them).
    void UpdateMenuVisibility() => SetVisible(playMenu, menuOpen && !IsOpen(questSheet) && !IsOpen(questQuiz));

    /// <summary>
    /// The occlusion switch: its name (real objects / buildings), its line (what it does, or that this phone can't
    /// do it), whether it is on, and whether this phone can do it (if not, the switch is off and faded).
    /// </summary>
    public void SetOcclusionSwitch(string name, string note, bool on, bool available)
    {
        if (menuOcclusionName != null) menuOcclusionName.text = name ?? "";
        if (menuOcclusionNote != null) menuOcclusionNote.text = note ?? "";
        occlusionIsOn = on && available;
        MarkSwitch(occlusionSwitch, occlusionIsOn, available);
    }

    /// <summary>
    /// The backdrop switch (In Iasi, at the academy): whether its row shows, whether it is on, whether it can be used
    /// now (not during the finale).
    /// </summary>
    public void SetBackdropSwitch(bool visible, bool on, bool enabled)
    {
        SetVisible(menuBackdrop, visible);
        backdropIsOn = on && enabled;
        MarkSwitch(backdropSwitch, backdropIsOn, enabled);
    }

    /// A switch that may not be usable now: off and faded then.
    static void MarkSwitch(Button button, bool on, bool enabled)
    {
        button?.SetEnabled(enabled);
        SetSwitch(button, on);
    }
}
