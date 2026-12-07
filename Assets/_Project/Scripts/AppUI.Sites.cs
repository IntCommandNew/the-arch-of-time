using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

/// <summary>
/// The places screen (part of AppUI): the first page of the app, the university's historic places as entries of a
/// title page. An open place leads to its modes; a place in the works can't be chosen. The suggested place (the
/// nearest one not completed, SiteSuggester) is on rose paper, its status line saying why.
/// </summary>
public partial class AppUI
{
    /// <summary>A place was chosen on the places screen.</summary>
    public event Action<Site> SiteChosen;

    /// <summary>"All places" on the modes page.</summary>
    public event Action AllSitesClicked;

    readonly Dictionary<Site, (Button entry, Label status)> siteEntries =
        new Dictionary<Site, (Button, Label)>();
    Label sitesNote;
    VisualElement sitesHead, sitesEntries;

    void SetUpSites()
    {
        siteEntries.Clear();
        AddSite(Site.Academy, "btn-site-academy", "site-academy-status");
        AddSite(Site.LaBalena, "btn-site-balena", "site-balena-status");
        AddSite(Site.FirstHome, "btn-site-first-home", "site-first-home-status");
        sitesNote = Find<Label>("sites-note");
        var screen = screens[AppScreen.Sites];
        sitesHead = screen?.Q<VisualElement>(className: "titlepage__head");
        sitesEntries = screen?.Q<VisualElement>(className: "titlepage__entries");
        Wire(Find<Button>("btn-mode-all-sites"), () => AllSitesClicked?.Invoke());
    }

    void AddSite(Site site, string buttonName, string statusName)
    {
        var entry = Find<Button>(buttonName);
        siteEntries[site] = (entry, Find<Label>(statusName));
        Wire(entry, () => SiteChosen?.Invoke(site));
    }

    /// <summary>
    /// A place's entry: open (can be chosen) or in the works; its status line (empty: none); suggested (rose).
    /// </summary>
    public void SetSiteEntry(Site site, bool open, string status, bool suggested)
    {
        if (!siteEntries.TryGetValue(site, out var parts)) return;
        parts.entry?.SetEnabled(open);
        parts.entry?.EnableInClassList("entry--suggested", suggested);
        SetHint(parts.status, status);
    }

    /// <summary>The line at the page's foot (e.g. "Finding the place nearest to you..."); empty hides it.</summary>
    public void SetSitesNote(string text) => SetHint(sitesNote, text);
}
