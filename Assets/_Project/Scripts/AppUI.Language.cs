using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

/// <summary>
/// The language lists (part of AppUI; docs/Design.md, Language list): on the first page and on the settings page,
/// one ink box with a ruled row per language: its flag, its name in its own language, and a round mark, inked in
/// for the language in use. Both lists are built here from one table, so a new language is one line below (plus
/// its column in the texts and its FlagGlyph flag). On the first page a tap chooses (the page's words follow at
/// once) and Continue goes on; on the settings page a tap switches at once.
/// </summary>
public partial class AppUI
{
    /// <summary>Continue on the first page (the language chosen there).</summary>
    public event Action LanguageContinueClicked;

    /// Every language the app speaks, in the lists' order: the language, its name's text key, its flag.
    static readonly (Language language, string nameKey, FlagGlyph.Flag flag)[] LanguageOptions =
    {
        (Language.English, "language.english", FlagGlyph.Flag.UnitedKingdom),
        (Language.Romanian, "language.romanian", FlagGlyph.Flag.Romania),
    };

    readonly List<(Language language, Button row)> languageRows = new List<(Language, Button)>();

    void SetUpLanguageLists()
    {
        languageRows.Clear();
        root.Query<VisualElement>(className: "language-list").ForEach(list =>
        {
            list.Clear();
            for (int i = 0; i < LanguageOptions.Length; i++)
            {
                var option = LanguageOptions[i];
                var row = new Button { name = $"{list.name}-{option.language.ToString().ToLowerInvariant()}" };
                row.AddToClassList("language-option");
                if (i > 0) row.AddToClassList("language-option--next");
                var flag = new FlagGlyph { flag = option.flag };
                flag.AddToClassList("language-option__flag");
                var label = new Label(Localization.Ui(option.nameKey)) { pickingMode = PickingMode.Ignore };
                label.AddToClassList("language-option__name");
                var mark = new VisualElement { pickingMode = PickingMode.Ignore };
                mark.AddToClassList("language-option__mark");
                var dot = new VisualElement { pickingMode = PickingMode.Ignore };
                dot.AddToClassList("language-option__dot");
                mark.Add(dot);
                row.Add(flag);
                row.Add(label);
                row.Add(mark);
                var language = option.language;
                Wire(row, () => LanguageChosen?.Invoke(language));
                list.Add(row);
                languageRows.Add((language, row));
            }
        });
        Wire(Find<Button>("btn-language-continue"), () => LanguageContinueClicked?.Invoke());
        MarkCurrentLanguage();
    }

    /// Both lists: the language in use has its mark inked in.
    void MarkCurrentLanguage()
    {
        var current = Localization.Current;
        foreach (var (language, row) in languageRows)
            row.EnableInClassList("language-option--current", language == current);
    }
}
