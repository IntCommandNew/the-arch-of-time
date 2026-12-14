using System;
using UnityEngine.UIElements;

/// <summary>
/// The tutorial cards (part of AppUI), each shown by itself only the first time and again from the ? on its
/// slip (never from Settings: they belong to the screen they explain). Not app states: the camera goes on behind them.
/// - How to place: a moving drawing and three steps, the first time scanning starts; the ? on the scan slip.
/// - How to move it: the three gestures drawn moving (GestureCoachDrawing), each with one line, the first time the
///   academy (or the bust) is adjusted; the ? on the Adjust slip.
/// - How the map works (Anywhere): the map's key, each mark as drawn on the map (MapKeyGlyph) with one line on how
///   to guess and what each miss and hint costs, the first time the map opens; the ? on the map's slip.
/// </summary>
public partial class AppUI
{
    /// <summary>"Start scanning" on the how-to-place card.</summary>
    public event Action CoachClosed;

    /// <summary>The ? on the scan slip.</summary>
    public event Action HowToClicked;

    /// <summary>"Back to the camera" on the how-to-move card.</summary>
    public event Action GesturesCoachClosed;

    /// <summary>The ? on the map's slip.</summary>
    public event Action MapHelpClicked;

    /// <summary>The cross on the how-the-map-works card.</summary>
    public event Action MapHelpClosed;

    VisualElement coachCard, gesturesCard, mapHelpCard;
    Label coachTitle, gesturesTitle, gesturesDrag, gesturesTwist, gesturesPinch;
    Label mapHelpGuess, mapHelpMiss, mapHelpCircle, mapHelpSmall, mapHelpPlace;

    public bool IsCoachOpen => IsOpen(coachCard);

    public bool IsGesturesCoachOpen => IsOpen(gesturesCard);

    void SetUpCoach()
    {
        coachCard = Find<VisualElement>("card-coach");
        coachTitle = Find<Label>("coach-title");
        Wire(Find<Button>("btn-coach-start"), () =>
        {
            SetVisible(coachCard, false);
            CoachClosed?.Invoke();
        });
        Wire(Find<Button>("btn-scan-help"), () => HowToClicked?.Invoke());
        SetVisible(coachCard, false);

        gesturesCard = Find<VisualElement>("card-gestures");
        gesturesTitle = Find<Label>("gestures-title");
        gesturesDrag = Find<Label>("gestures-drag");
        gesturesTwist = Find<Label>("gestures-twist");
        gesturesPinch = Find<Label>("gestures-pinch");
        Wire(Find<Button>("btn-gestures-close"), () =>
        {
            SetVisible(gesturesCard, false);
            GesturesCoachClosed?.Invoke();
        });
        SetVisible(gesturesCard, false);

        mapHelpCard = Find<VisualElement>("card-map-help");
        mapHelpGuess = Find<Label>("map-help-guess");
        mapHelpMiss = Find<Label>("map-help-miss");
        mapHelpCircle = Find<Label>("map-help-circle");
        mapHelpSmall = Find<Label>("map-help-small");
        mapHelpPlace = Find<Label>("map-help-place");
        Wire(Find<Button>("btn-map-help"), () => MapHelpClicked?.Invoke());
        Wire(Find<Button>("btn-map-help-close"), () =>
        {
            SetVisible(mapHelpCard, false);
            MapHelpClosed?.Invoke();
        });
        SetVisible(mapHelpCard, false);
    }

    /// <summary>
    /// Shows the how-to-place card, titled and drawn for what is placed (the academy or the bust); its drawing plays
    /// from the start.
    /// </summary>
    public void ShowCoach(string title, bool bust)
    {
        if (coachTitle != null) coachTitle.text = title ?? "";
        var drawing = coachCard?.Q<ScanCoachDrawing>();
        if (drawing != null)
        {
            drawing.Bust = bust;
            drawing.Restart();
        }
        SetVisible(coachCard, true);
    }

    public void HideCoach() => SetVisible(coachCard, false);

    /// <summary>
    /// Shows the how-to-move card for the academy or the bust (Romanian says "it" in the model's gender, so each
    /// line has its two texts).
    /// </summary>
    public void ShowGesturesCoach(bool bust)
    {
        string model = bust ? "bust" : "academy";
        SetText(gesturesTitle, "gestures.title." + model);
        SetText(gesturesDrag, "gestures.drag." + model);
        SetText(gesturesTwist, "gestures.twist." + model);
        SetText(gesturesPinch, "gestures.pinch." + model);
        gesturesCard?.Query<GestureCoachDrawing>().ForEach(drawing => drawing.Restart());
        SetVisible(gesturesCard, true);
    }

    public void HideGesturesCoach() => SetVisible(gesturesCard, false);

    /// <summary>
    /// Shows the how-the-map-works card. Its numbers come from the score's rule (GameProgress.ScoreAfterMisses,
    /// QuestMap.MissesPerHint), so the card always says what the map does.
    /// </summary>
    public void ShowMapHelp()
    {
        int best = GameProgress.MaxStopScore;
        int hint = QuestMap.MissesPerHint;
        int Worth(int misses) => GameProgress.ScoreAfterMisses(misses);
        if (mapHelpGuess != null) mapHelpGuess.text = Localization.Ui("mapHelp.guess");
        if (mapHelpMiss != null) mapHelpMiss.text = Localization.Ui("mapHelp.miss", best - Worth(1), best);
        if (mapHelpCircle != null) mapHelpCircle.text = Localization.Ui("mapHelp.circle", hint, Worth(hint));
        if (mapHelpSmall != null) mapHelpSmall.text = Localization.Ui("mapHelp.smallCircle", 2 * hint, Worth(2 * hint));
        if (mapHelpPlace != null) mapHelpPlace.text = Localization.Ui("mapHelp.place", 3 * hint, Worth(3 * hint));
        SetVisible(mapHelpCard, true);
    }

    public void HideMapHelp() => SetVisible(mapHelpCard, false);
}
