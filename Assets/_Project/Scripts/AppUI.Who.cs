using UnityEngine.UIElements;

/// <summary>
/// "Who was Mihail Sturdza?" and the permission "why" card (part of AppUI). The first is a short card over the
/// modes page, opened by a quiet button there; its texts are only what the museum's texts tell. Neither is an app
/// state: closing one shows the page again.
/// </summary>
public partial class AppUI
{
    /// <summary>The "why we ask" card before Android's permission dialogs: Continue / Back.</summary>
    public event System.Action PermissionContinueClicked, PermissionBackClicked;

    VisualElement whoCard, permissionCard;
    Label permissionText;

    void SetUpWho()
    {
        whoCard = Find<VisualElement>("card-who");
        Wire(Find<Button>("btn-mode-who"), () => SetVisible(whoCard, true));
        Wire(Find<Button>("btn-who-close"), () => SetVisible(whoCard, false));
        SetVisible(whoCard, false);
        permissionCard = Find<VisualElement>("card-permission");
        permissionText = Find<Label>("permission-text");
        Wire(Find<Button>("btn-permission-continue"), () => PermissionContinueClicked?.Invoke());
        Wire(Find<Button>("btn-permission-back"), () => PermissionBackClicked?.Invoke());
        SetVisible(permissionCard, false);
    }

    public void ShowPermissionCard(string text)
    {
        if (permissionText != null) permissionText.text = text ?? "";
        SetVisible(permissionCard, true);
    }

    public void HidePermissionCard() => SetVisible(permissionCard, false);
}
