using UnityEngine.UIElements;

/// <summary>
/// The phone's back button, for the layers over a screen (part of AppUI). The top-most open layer closes by
/// pressing its own visible back button, so the back button and that button always do the same thing.
/// The screens underneath (states) go back in AppController.
/// </summary>
public partial class AppUI
{
    /// <summary>
    /// Closes the top-most open layer. True when a layer took the back press (also when it ignores it on purpose:
    /// a question that needs an answer, a story card); false when no layer is open.
    /// </summary>
    public bool PressBack()
    {
        // Top-most first: the later an element is in MainUI.uxml, the higher it is drawn.
        if (IsOpen(photoPreview)) return Press("btn-photo-close");
        if (IsOpen(analyticsConfirm)) return true; // needs an answer
        if (IsOpen(confirmStartOver)) return Press("btn-start-over-cancel");
        if (IsOpen(leaveConfirm)) return Press("btn-leave-cancel");
        if (IsOpen(mapHelpCard)) return Press("btn-map-help-close");
        if (IsOpen(gesturesCard)) return Press("btn-gestures-close");
        if (IsOpen(coachCard)) return Press("btn-coach-start");
        if (IsOpen(permissionCard)) return Press("btn-permission-back");
        if (IsOpen(whoCard)) return Press("btn-who-close");
        if (IsOpen(aboutPage)) return Press("btn-about-back");
        if (IsOpen(settingsPage)) return Press("btn-settings-back");
        if (IsOpen(questProgress)) return Press("btn-progress-back");
        if (IsOpen(questMap)) return Press("btn-map-back");
        if (IsOpen(questQuiz) || IsOpen(questSheet)) return true; // the story is read to its end
        if (menuOpen) return Press("btn-menu-back");
        if (IsOpen(askInputRow)) return Press("btn-ask-cancel");
        if (IsAdjustFolded) return Press("btn-adjust-fold"); // the folded Adjust slip unfolds first
        return false;
    }

    /// Presses a button as a tap would (its clicked handlers run); true if it is shown.
    bool Press(string name)
    {
        var button = root?.Q<Button>(name);
        if (button == null || !IsShownInTree(button)) return false;
        using (var e = NavigationSubmitEvent.GetPooled())
        {
            e.target = button;
            button.SendEvent(e);
        }
        return true;
    }

    /// Neither the element nor any parent is hidden.
    static bool IsShownInTree(VisualElement element)
    {
        for (var e = element; e != null; e = e.parent)
            if (e.ClassListContains("is-hidden")) return false;
        return true;
    }
}
