using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// The Adjust slip (part of AppUI; docs/Design.md, The Adjust slip). The gestures already move, turn and resize the
/// model, so the slip is small. A strip across its top folds the controls away and back (the back button unfolds
/// them first); under it two pages, one shown at a time (the last one remembered, separately for the academy and
/// the bust), two words underlined like tabs: Options (the options gestures can't set: the base, see-through, each
/// with all its options and the current one inked in) and Fine controls (a caption of what is known, the four words
/// and their instruments, AdjustInstrument: the dial between four arrow buttons, the ring, the scale bar, the ruler,
/// and under it "On the ground"). Place again (or Cancel after Edit), Done and the ? (how to move it) always stay.
/// </summary>
public partial class AppUI
{
    /// <summary>The slip's page was switched (true: Fine controls, false: Options).</summary>
    public event Action<bool> AdjustFineSwitched;

    /// <summary>The slip's controls were folded away (the strip).</summary>
    public event Action AdjustHidden;

    /// <summary>The ? on the Adjust slip: how to move the model.</summary>
    public event Action AdjustHelpClicked;

    // The academy's and the bust's (Ask Sturdza) page is remembered apart (user, 12 Dec 2026): 1 = Fine controls.
    const string AdjustFineKey = "AdjustFine";
    const string AdjustFineBustKey = "AdjustFineBust";

    VisualElement adjustBody, adjustMain, adjustFine;
    IconGlyph adjustFoldIcon;
    Label adjustCaption, adjustBaseName;
    AdjustInstrument rose, ring, scaleBar, ruler;
    Label ringNote, markMin, rulerGround, rulerStreet;
    readonly Label[] ringLetters = new Label[3];
    Button faceSouthButton, defaultSizeButton, maxSizeButton;
    float minScale = 0.25f, maxScale = 5f;
    AdjustReading lastReading;
    Button baseSwitch, seeThroughSwitch, pageOptions, pageFine;
    bool baseIsOn, seeThroughIsOn;
    Button placeAgainButton, cancelEditButton;
    readonly List<(Button tab, VisualElement tool)> adjustTabs = new List<(Button, VisualElement)>();
    int selectedTab;
    bool adjustForBust;

    /// <summary>The Fine controls page is shown for the model being adjusted (remembered between sessions).</summary>
    public bool AdjustFineOn => PlayerPrefs.GetInt(FineKey, 0) == 1;

    string FineKey => adjustForBust ? AdjustFineBustKey : AdjustFineKey;

    /// <summary>The slip's controls are folded away (the strip).</summary>
    public bool IsAdjustFolded => CurrentScreen == AppScreen.Adjust && adjustBody != null && !IsOpen(adjustBody);

    void SetUpAdjustPanel()
    {
        adjustBody = Find<VisualElement>("adjust-body");
        adjustMain = Find<VisualElement>("adjust-main");
        adjustFine = Find<VisualElement>("adjust-fine");
        adjustFoldIcon = Find<IconGlyph>("adjust-fold-icon");
        adjustCaption = Find<Label>("adjust-caption");
        adjustBaseName = Find<Label>("adjust-base-name");
        faceSouthButton = Find<Button>("btn-face-south");
        rose = Find<AdjustInstrument>("instrument-rose");
        ring = Find<AdjustInstrument>("instrument-ring");
        scaleBar = Find<AdjustInstrument>("instrument-bar");
        ruler = Find<AdjustInstrument>("instrument-ruler");
        ringNote = Find<Label>("ring-note");
        ringLetters[0] = Find<Label>("ring-n");
        ringLetters[1] = Find<Label>("ring-e");
        ringLetters[2] = Find<Label>("ring-w");
        markMin = Find<Label>("mark-min");
        rulerGround = Find<Label>("ruler-ground");
        rulerStreet = Find<Label>("ruler-street");

        // Tabs: each shows its own row of tools.
        string[] tabNames = { "move", "rotate", "size", "height" };
        for (int i = 0; i < tabNames.Length; i++)
        {
            var tab = Find<Button>("tab-" + tabNames[i]);
            var tool = Find<VisualElement>("tool-" + tabNames[i]);
            if (tab == null || tool == null) continue;
            int index = adjustTabs.Count;
            adjustTabs.Add((tab, tool));
            Wire(tab, () => SelectAdjustTab(index));
        }
        SelectAdjustTab(selectedTab);

        // Held buttons repeat, so a long press moves / turns / lifts smoothly.
        WireRepeat("btn-nudge-left", AdjustCommand.NudgeLeft);
        WireRepeat("btn-nudge-away", AdjustCommand.NudgeAway);
        WireRepeat("btn-nudge-closer", AdjustCommand.NudgeCloser);
        WireRepeat("btn-nudge-right", AdjustCommand.NudgeRight);
        WireRepeat("btn-rotate-left-1", AdjustCommand.Rotate, -1f);
        WireRepeat("btn-rotate-right-1", AdjustCommand.Rotate, 1f);
        WireRepeat("btn-lower", AdjustCommand.Lower);
        WireRepeat("btn-raise", AdjustCommand.Raise);
        WireRepeat("btn-size-down", AdjustCommand.ScaleStep, -1f);
        WireRepeat("btn-size-up", AdjustCommand.ScaleStep, 1f);
        Wire(faceSouthButton, () => Issue(AdjustCommand.FaceSouth));
        defaultSizeButton = Find<Button>("btn-default-size");
        maxSizeButton = Find<Button>("btn-max-size");
        Wire(defaultSizeButton, () => Issue(AdjustCommand.DefaultSize));
        Wire(maxSizeButton, () => Issue(AdjustCommand.MaxSize));
        Wire(Find<Button>("btn-on-ground"), () => Issue(AdjustCommand.OnGround));

        // The options.
        baseSwitch = Find<Button>("btn-base-switch");
        seeThroughSwitch = Find<Button>("btn-see-through-switch");
        pageOptions = Find<Button>("btn-adjust-options");
        pageFine = Find<Button>("btn-adjust-fine");
        Wire(baseSwitch, () => Issue(baseIsOn ? AdjustCommand.HidePlatform : AdjustCommand.ShowPlatform));
        Wire(seeThroughSwitch, () => SeeThroughChosen?.Invoke(!seeThroughIsOn));
        Wire(pageOptions, () => SetAdjustFine(false));
        Wire(pageFine, () => SetAdjustFine(true));

        // The way out, the fold strip, the ?.
        placeAgainButton = Find<Button>("btn-place-again");
        cancelEditButton = Find<Button>("btn-cancel-edit");
        Wire(placeAgainButton, () => PlaceAgainClicked?.Invoke());
        Wire(cancelEditButton, () => CancelEditClicked?.Invoke());
        Wire(Find<Button>("btn-done"), () => DoneClicked?.Invoke());
        Wire(Find<Button>("btn-adjust-fold"), () => SetAdjustFolded(!IsAdjustFolded));
        Wire(Find<Button>("btn-adjust-help"), () => AdjustHelpClicked?.Invoke());

        if (scaleBar != null) scaleBar.ValueDragged += OnScaleDragged;
        ruler?.RegisterCallback<GeometryChangedEvent>(OnRulerGeometryChanged);
        ApplyAdjustFine();
    }

    void TearDownAdjust()
    {
        if (scaleBar != null) scaleBar.ValueDragged -= OnScaleDragged;
        ruler?.UnregisterCallback<GeometryChangedEvent>(OnRulerGeometryChanged);
        adjustTabs.Clear();
    }

    /// <summary>
    /// Sets the slip up on entering Adjust: unfolded, for the bust (Ask Sturdza: no street level, his pedestal;
    /// "Life size" is his default and largest size) or the academy, and
    /// "Cancel" instead of "Place again" when editing a confirmed placement.
    /// </summary>
    public void PrepareAdjust(bool bust, bool editing)
    {
        adjustForBust = bust;
        SetVisible(maxSizeButton, !bust);
        RefreshAdjustTexts();
        SetVisible(cancelEditButton, editing);
        SetVisible(placeAgainButton, !editing);
        SetAdjustFolded(false);
        ApplyAdjustFine();
    }

    /// <summary>What the slip and its instruments show of the model (AppController.RefreshAdjustPanel).</summary>
    public struct AdjustReading
    {
        public string Caption;
        public bool BaseVisible;
        public bool HasBearing;
        public float Bearing, BearingAccuracy;  // degrees, when HasBearing
        public float FrontInView;               // degrees clockwise from the view's "away"
        public float Scale;
        public float Height;                    // metres: the base's (the pedestal's) underside above the ground
        public float BlockHeight;               // metres above that: the street level, or the bust's seat
    }

    /// <summary>The slip's live state: the caption, the options, the instruments.</summary>
    public void SetAdjustState(AdjustReading reading)
    {
        lastReading = reading;
        if (adjustCaption != null) adjustCaption.text = reading.Caption ?? "";
        baseIsOn = reading.BaseVisible;
        SetSwitch(baseSwitch, baseIsOn);

        // Face south and the ring's letters only with a heading; else a line on where north is found.
        faceSouthButton?.SetEnabled(reading.HasBearing);
        SetVisible(faceSouthButton, reading.HasBearing);
        foreach (var letter in ringLetters) SetVisible(letter, reading.HasBearing);
        SetVisible(ringNote, !reading.HasBearing);

        float[] ticks = adjustForBust ? BustTicks : AcademyTicks;
        foreach (var instrument in new[] { rose, ring, scaleBar, ruler })
            instrument?.Set(adjustForBust, reading.FrontInView, reading.HasBearing, reading.Bearing,
                reading.BearingAccuracy, reading.Scale, minScale, maxScale, ticks, reading.Height,
                reading.BlockHeight, reading.BaseVisible);
        PlaceRulerNotes();
    }

    static readonly float[] AcademyTicks = { 0.5f, 1f, 2f };
    static readonly float[] BustTicks = { 0.5f };

    /// <summary>The model's sizes: the scale bar's ends and its marks (the usual size, the largest).</summary>
    public void SetScaleRange(float min, float max)
    {
        minScale = Mathf.Max(0.001f, min);
        maxScale = Mathf.Max(minScale * 1.01f, max);
        if (markMin != null) markMin.text = SizeText(minScale);
        // The bust's usual size is his largest, life size: one mark at the bar's end.
        if (defaultSizeButton != null)
            defaultSizeButton.text = adjustForBust ? Localization.Ui("adjust.lifeSize") : SizeText(1f);
        if (maxSizeButton != null) maxSizeButton.text = SizeText(maxScale);
        PlaceMark(markMin, 0f);
        PlaceMark(defaultSizeButton, adjustForBust ? 1f : Mathf.InverseLerp(Mathf.Log10(minScale),
            Mathf.Log10(maxScale), 0f));
        PlaceMark(maxSizeButton, 1f);
    }

    static string SizeText(float size)
    {
        string number = size.ToString(size < 1f ? "0.##" : "0", System.Globalization.CultureInfo.InvariantCulture);
        if (Localization.Current == Language.Romanian) number = number.Replace('.', ',');
        return TextSymbols.Times + number;
    }

    // A mark under the scale bar, centred on its place (or set against the bar's end).
    static void PlaceMark(VisualElement mark, float t)
    {
        if (mark == null) return;
        mark.style.left = Length.Percent(t * 100f);
        float shift = t < 0.1f ? 0f : t > 0.9f ? -100f : -50f;
        mark.style.translate = new Translate(Length.Percent(shift), 0);
    }

    // The ruler's words follow its lines: "ground", and "street level" for the academy.
    void PlaceRulerNotes()
    {
        if (ruler == null) return;
        float ground = ruler.RulerY(0f);
        float street = ruler.StreetY;
        if (rulerGround != null)
        {
            // The ground line slides out of the drawing as the model rises (or sinks): its word goes with it.
            rulerGround.style.top = ground + 22f;
            SetVisible(rulerGround, ground > 0f && ground + 62f < ruler.contentRect.height);
        }
        if (rulerStreet != null)
        {
            rulerStreet.style.top = street - 52f;
            SetVisible(rulerStreet, !adjustForBust);
        }
    }

    void OnRulerGeometryChanged(GeometryChangedEvent _) => PlaceRulerNotes();

    void OnScaleDragged(float size) => Issue(AdjustCommand.Scale, size);

    /// <summary>The see-through switch.</summary>
    public void SetSeeThroughOn(bool on)
    {
        seeThroughIsOn = on;
        SetSwitch(seeThroughSwitch, on);
    }

    /// Texts that depend on the model (the bust's pedestal is masculine in Romanian).
    void RefreshAdjustTexts()
    {
        SetScaleRange(minScale, maxScale); // the marks' words and numbers
        SetText(adjustBaseName, adjustForBust ? "adjust.pedestal" : "adjust.base");
    }

    void SetAdjustFine(bool on)
    {
        if (on == AdjustFineOn) return;
        PlayerPrefs.SetInt(FineKey, on ? 1 : 0);
        PlayerPrefs.Save();
        ApplyAdjustFine();
        AdjustFineSwitched?.Invoke(on);
    }

    void ApplyAdjustFine()
    {
        bool on = AdjustFineOn;
        SetVisible(adjustFine, on);
        SetVisible(adjustMain, !on);
        pageFine?.EnableInClassList("tab--selected", on);
        pageOptions?.EnableInClassList("tab--selected", !on);
    }

    void SetAdjustFolded(bool folded)
    {
        bool wasFolded = IsAdjustFolded;
        SetVisible(adjustBody, !folded);
        if (adjustFoldIcon != null) adjustFoldIcon.icon = folded ? IconGlyph.Kind.FoldUp : IconGlyph.Kind.FoldDown;
        if (folded && !wasFolded) AdjustHidden?.Invoke();
    }

    void SelectAdjustTab(int index)
    {
        selectedTab = Mathf.Clamp(index, 0, Mathf.Max(0, adjustTabs.Count - 1));
        for (int i = 0; i < adjustTabs.Count; i++)
        {
            adjustTabs[i].tab.EnableInClassList("tab--selected", i == selectedTab);
            SetVisible(adjustTabs[i].tool, i == selectedTab);
        }
    }

    static void SetText(TextElement element, string key)
    {
        if (element != null) element.text = Localization.Ui(key);
    }

}
