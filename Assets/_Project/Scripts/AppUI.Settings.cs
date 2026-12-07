using System;
using UnityEngine.UIElements;

/// <summary>
/// The settings page (part of AppUI): a full paper page over the current screen, opened by the gear at the top of
/// the places and modes pages. It holds the language and the usage-data answer, each with all its options and the
/// current one inked in, and one "Back". It is not an app state: closing it shows the screen underneath again, as
/// it was. A language change here redraws every screen's texts (AppUI and AppController listen to Localization).
/// </summary>
public partial class AppUI
{
    /// <summary>The settings page was opened (by a gear).</summary>
    public event Action SettingsOpened;

    /// <summary>The voice switch of the settings page was tapped (true: on).</summary>
    public event Action<bool> VoiceSwitchChosen;

    VisualElement settingsPage, settingsHead, settingsEntries;
    Button voiceOn, voiceOff;

    public bool IsSettingsOpen => IsOpen(settingsPage);

    void SetUpSettings()
    {
        settingsPage = Find<VisualElement>("settings");
        settingsHead = settingsPage?.Q<VisualElement>(className: "titlepage__head");
        settingsEntries = settingsPage?.Q<VisualElement>(className: "titlepage__entries");
        Wire(Find<Button>("btn-sites-settings"), OpenSettings);
        Wire(Find<Button>("btn-mode-settings"), OpenSettings);
        Wire(Find<Button>("btn-settings-back"), CloseSettings);
        voiceOn = Find<Button>("btn-voice-on");
        voiceOff = Find<Button>("btn-voice-off");
        Wire(voiceOn, () => VoiceSwitchChosen?.Invoke(true));
        Wire(voiceOff, () => VoiceSwitchChosen?.Invoke(false));
        SetVisible(settingsPage, false);
    }

    void OpenSettings()
    {
        if (IsSettingsOpen) return;
        SetVisible(settingsPage, true);
        SettingsOpened?.Invoke();
    }

    /// <summary>The voice switch of the settings page: the current answer inked in.</summary>
    public void MarkVoice(bool on)
    {
        voiceOn?.EnableInClassList("options__option--current", on);
        voiceOff?.EnableInClassList("options__option--current", !on);
    }

    public void CloseSettings() => SetVisible(settingsPage, false);

    /// After a language change the page's texts come in again, so the change can be seen.
    void RefreshSettingsTexts()
    {
        if (!IsSettingsOpen) return;
        PlayEnter(settingsHead, "is-refreshing");
        PlayEnter(settingsEntries, "is-refreshing");
    }
}
