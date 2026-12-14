using System;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// The About page (part of AppUI; docs/Design.md, Settings page): a full paper page over the settings page, opened
/// by its "About the app" row. The university's identity band, the app's name and version, then the project, how AI
/// is used (with the full account online), your data, augmented reality (Google's ARCore disclosure and its links),
/// the sources and licences, and the colophon. Its back arrow
/// returns to the settings page as it was.
/// </summary>
public partial class AppUI
{
    /// <summary>The developer entry's button: complete both modes perfectly (for testing).</summary>
    public event Action DeveloperCompleteClicked;

    /// The developer entry shows after this many taps on the version line within DevTapWindow seconds (as Android's
    /// own developer options do), and stays on (PlayerPrefs).
    const int DevTaps = 7;
    const float DevTapWindow = 4f;
    const string DevUnlockedKey = "dev.unlocked";

    int devTapCount;
    float devFirstTap;
    VisualElement aboutDev;
    Label aboutDevNote, aboutDevLocked;

    /// The developer actions that change the saved progress: only while no mode is open (DeveloperProgressAllowed).
    /// A new one only needs its name here.
    static readonly string[] DevProgressButtons = { "btn-dev-complete" };

    /// The public AI usage acknowledgement (docs/AIUsage.md in the project's repository).
    const string AIUsageUrl = "https://github.com/IntCommandNew/the-arch-of-time/blob/main/docs/AIUsage.md";

    /// The links Google's ARCore disclosure requires (developers.google.com/ar/develop/privacy-requirements).
    const string ArCoreUrl = "https://play.google.com/store/apps/details?id=com.google.ar.core";
    const string GooglePrivacyUrl = "https://policies.google.com/privacy";

    VisualElement aboutPage, aboutHead, aboutEntries, aboutMuseumPlate;
    ScrollView aboutScroll;
    Image aboutMuseumLogo;
    Label aboutVersion;

    public bool IsAboutOpen => IsOpen(aboutPage);

    void SetUpAbout()
    {
        aboutPage = Find<VisualElement>("about");
        aboutHead = aboutPage?.Q<VisualElement>(className: "about__head");
        aboutEntries = aboutPage?.Q<VisualElement>(className: "about__entries");
        aboutScroll = Find<ScrollView>("about-scroll");
        AddScrollFades(aboutScroll);
        aboutVersion = Find<Label>("about-version");
        aboutMuseumPlate = Find<VisualElement>("about-museum-plate");
        aboutMuseumLogo = Find<Image>("about-museum-logo");
        if (aboutMuseumLogo != null)
        {
            aboutMuseumLogo.scaleMode = ScaleMode.ScaleToFit;
            aboutMuseumLogo.image = museumLogo;
        }
        // Without the museum's file (a clone of the repository) the plate goes; the text names the museum.
        SetVisible(aboutMuseumPlate, museumLogo != null);
        Wire(Find<Button>("btn-about"), OpenAbout);
        Wire(Find<Button>("btn-about-back"), CloseAbout);
        Wire(Find<Button>("btn-about-ai"), () => Application.OpenURL(AIUsageUrl));
        aboutDev = Find<VisualElement>("about-dev");
        aboutDevNote = Find<Label>("about-dev-note");
        aboutDevLocked = Find<Label>("about-dev-locked");
        aboutVersion?.RegisterCallback<ClickEvent>(_ => OnVersionTapped());
        Wire(Find<Button>("btn-dev-complete"), () => DeveloperCompleteClicked?.Invoke());
        SetVisible(aboutDev, PlayerPrefs.GetInt(DevUnlockedKey, 0) == 1);
        Wire(Find<Button>("btn-about-arcore"), () => Application.OpenURL(ArCoreUrl));
        Wire(Find<Button>("btn-about-google-privacy"), () => Application.OpenURL(GooglePrivacyUrl));
        Wire(Find<Button>("btn-about-google-data"), () => Application.OpenURL(GoogleArDataUrl));
        SetVisible(aboutPage, false);
        ShowAboutVersion();
    }

    void OpenAbout()
    {
        if (IsAboutOpen) return;
        ShowAboutVersion();
        SetVisible(aboutDevNote, false); // what was done on an earlier visit
        RefreshDeveloperLock();
        if (aboutScroll != null) aboutScroll.scrollOffset = Vector2.zero; // always from its title
        SetVisible(aboutPage, true);
    }

    /// <summary>The saved progress may be changed by a developer action: on the places and the modes pages only (in
    /// a mode, the quest, the pieces and the open cards hold the progress they started from).</summary>
    public bool DeveloperProgressAllowed => CurrentScreen == AppScreen.Sites || CurrentScreen == AppScreen.Mode;

    void RefreshDeveloperLock()
    {
        bool allowed = DeveloperProgressAllowed;
        foreach (var name in DevProgressButtons) Find<Button>(name)?.SetEnabled(allowed);
        SetVisible(aboutDevLocked, !allowed);
    }

    public void CloseAbout() => SetVisible(aboutPage, false);

    void OnVersionTapped()
    {
        if (IsShownInTree(aboutDev)) return;
        float now = Time.realtimeSinceStartup;
        if (devTapCount == 0 || now - devFirstTap > DevTapWindow)
        {
            devTapCount = 0;
            devFirstTap = now;
        }
        if (++devTapCount < DevTaps) return;
        devTapCount = 0;
        PlayerPrefs.SetInt(DevUnlockedKey, 1);
        PlayerPrefs.Save();
        SetVisible(aboutDev, true);
        ShowDeveloperNote("about.devShown");
    }

    /// <summary>
    /// A line under the developer entry's button (what was just done), in the current language; gone when the page is
    /// opened again.
    /// </summary>
    public void ShowDeveloperNote(string key)
    {
        if (aboutDevNote != null) aboutDevNote.text = Localization.Ui(key);
        SetVisible(aboutDevNote, true);
    }

    void ShowAboutVersion()
    {
        if (aboutVersion != null)
            aboutVersion.text = Localization.Ui("about.version").Replace("{0}", Application.version);
    }

    /// After a language change (made on the settings page underneath) the page's texts come in again.
    void RefreshAboutTexts()
    {
        ShowAboutVersion();
        if (!IsAboutOpen) return;
        PlayEnter(aboutHead, "is-refreshing");
        PlayEnter(aboutEntries, "is-refreshing");
    }
}
