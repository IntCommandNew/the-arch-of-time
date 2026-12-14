using System;
using UnityEngine.UIElements;

/// <summary>
/// The settings page (part of AppUI): a full paper page over the current screen, opened by the gear at the top right
/// of every screen but the language page (one gear for the whole app, over the screens and sheets). It holds the
/// language list (AppUI.Language), the voice and the usage-data answer as switches, the About row, and the back
/// arrow. It is not an app state: closing it shows the screen underneath again, as
/// it was. A language change here redraws every screen's texts (AppUI and AppController listen to Localization).
/// </summary>
public partial class AppUI
{
    /// <summary>The settings page was opened (by a gear).</summary>
    public event Action SettingsOpened;

    /// <summary>The voice switch of the settings page was tapped (true: on).</summary>
    public event Action<bool> VoiceSwitchChosen;

    VisualElement settingsPage, settingsHead, settingsEntries, gear;
    Button voiceSwitch;
    bool voiceIsOn;

    public bool IsSettingsOpen => IsOpen(settingsPage);

    void SetUpSettings()
    {
        settingsPage = Find<VisualElement>("settings");
        settingsHead = settingsPage?.Q<VisualElement>(className: "titlepage__head");
        settingsEntries = settingsPage?.Q<VisualElement>(className: "titlepage__entries");
        gear = Find<Button>("btn-gear");
        Wire((Button)gear, OpenSettings);
        Wire(Find<Button>("btn-settings-back"), CloseSettings);
        voiceSwitch = Find<Button>("btn-voice-switch");
        Wire(voiceSwitch, () => VoiceSwitchChosen?.Invoke(!voiceIsOn));
        SetVisible(settingsPage, false);
    }

    void OpenSettings()
    {
        if (IsSettingsOpen) return;
        SetVisible(settingsPage, true);
        SettingsOpened?.Invoke();
    }

    /// <summary>The voice switch of the settings page.</summary>
    public void MarkVoice(bool on)
    {
        voiceIsOn = on;
        SetSwitch(voiceSwitch, on);
    }

    /// A switch (every on / off setting): the knob to the right and ultramarine while on. Set from code it changes
    /// at once (a panel opening shows its state, it doesn't play it); only a tap makes it slide (AnimateSwitch).
    static void SetSwitch(Button button, bool on) => button?.EnableInClassList("switch--on", on);

    /// Every switch slides for a moment after a tap (the answer to the tap), and only then.
    void SetUpSwitches() => root.Query<Button>(className: "switch").ForEach(button =>
        Wire(button, () => AnimateSwitch(button)));

    static void AnimateSwitch(Button button)
    {
        button.AddToClassList("switch--animate");
        button.schedule.Execute(() => button.RemoveFromClassList("switch--animate")).ExecuteLater(400);
    }

    public void CloseSettings()
    {
        CloseAbout();
        SetVisible(settingsPage, false);
    }

    /// The gear shows on every screen but the language page (the first launch's choice comes before settings).
    void UpdateGear(AppScreen screen) => SetVisible(gear, screen != AppScreen.Language);

    /// After a language change the page's texts come in again, so the change can be seen.
    void RefreshSettingsTexts()
    {
        if (!IsSettingsOpen) return;
        PlayEnter(settingsHead, "is-refreshing");
        PlayEnter(settingsEntries, "is-refreshing");
    }
}
