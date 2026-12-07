using System;
using UnityEngine.UIElements;

/// <summary>
/// The play menu (part of AppUI): one quiet "Menu" button on every play slip (guide, scan, explore, In Iasi camera,
/// Ask Sturdza) opens a sheet headed by the mode's name: Progress, the display switches (hidden by real objects /
/// buildings; the In Iasi backdrop), Settings and Leave this mode, with one main button back. AppController says
/// which rows apply where it is opened (OpenMenu) and sets the switches (SetOcclusionSwitch, SetBackdropSwitch).
/// The menu stays open until "Back to the camera" (or leaving the mode): Progress, Settings and the leave question
/// open over it, and closing them comes back to it. A story card or the quiz that comes up hides it while it is
/// shown (so the two sheets never stack); then the menu is back.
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

    VisualElement playMenu, menuSheet, menuOcclusion, menuBackdrop;
    Label menuTitle, menuOcclusionName, menuOcclusionNote;
    Button menuProgress, menuBack;
    Button occlusionOff, occlusionOn, backdropOff, backdropOn;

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
        occlusionOff = Find<Button>("btn-menu-occlusion-off");
        occlusionOn = Find<Button>("btn-menu-occlusion-on");
        backdropOff = Find<Button>("btn-menu-backdrop-off");
        backdropOn = Find<Button>("btn-menu-backdrop-on");
        menuBack = Find<Button>("btn-menu-back");

        foreach (var slip in new[] { "guide", "scan", "explore", "city", "ask" })
            Wire(Find<Button>($"btn-{slip}-menu"), () => MenuClicked?.Invoke());
        Wire(menuProgress, () => MenuProgressClicked?.Invoke());
        Wire(occlusionOff, () => OcclusionChosen?.Invoke(false));
        Wire(occlusionOn, () => OcclusionChosen?.Invoke(true));
        Wire(backdropOff, () => BackdropChosen?.Invoke(false));
        Wire(backdropOn, () => BackdropChosen?.Invoke(true));
        Wire(Find<Button>("btn-menu-settings"), OpenSettings);
        Wire(Find<Button>("btn-menu-leave"), () => LeaveModeClicked?.Invoke());
        Wire(menuBack, CloseMenu);
        SetVisible(playMenu, false);
    }

    /// <summary>
    /// Opens the menu: its title (the mode's name), which rows apply here, and the main button's text (what it goes
    /// back to). The switches (and whether the backdrop's row shows) are set separately.
    /// </summary>
    public void OpenMenu(string title, bool progress, bool occlusion, string backText)
    {
        if (playMenu == null) return;
        if (menuTitle != null) menuTitle.text = title ?? "";
        SetVisible(menuProgress, progress);
        SetVisible(menuOcclusion, occlusion);
        if (menuBack != null) menuBack.text = backText ?? "";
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
    /// The occlusion switch: its name (real objects / buildings), whether it is on, and whether this phone can do it
    /// (if not, a line says so and both options are off).
    /// </summary>
    public void SetOcclusionSwitch(string name, bool on, bool available)
    {
        if (menuOcclusionName != null) menuOcclusionName.text = name ?? "";
        SetVisible(menuOcclusionNote, !available);
        MarkOptions(occlusionOff, occlusionOn, on, available);
    }

    /// <summary>
    /// The backdrop switch (In Iasi, at the academy): whether its row shows, whether it is on, whether it can be used
    /// now (not during the finale).
    /// </summary>
    public void SetBackdropSwitch(bool visible, bool on, bool enabled)
    {
        SetVisible(menuBackdrop, visible);
        MarkOptions(backdropOff, backdropOn, on, enabled);
    }

    static void MarkOptions(Button off, Button on, bool isOn, bool enabled)
    {
        off?.SetEnabled(enabled);
        on?.SetEnabled(enabled);
        off?.EnableInClassList("options__option--current", enabled && !isOn);
        on?.EnableInClassList("options__option--current", enabled && isOn);
    }
}
