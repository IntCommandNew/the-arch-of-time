using UnityEngine;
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

    /// Google's page for its Geospatial / Cloud Anchors notice ("Learn more", ARCore privacy requirements).
    public const string GoogleArDataUrl =
        "https://support.google.com/ar?p=how-google-play-services-for-ar-handles-your-data";

    VisualElement whoCard, permissionCard, permissionGoogle;
    Label permissionTitle, permissionText;

    void SetUpWho()
    {
        whoCard = Find<VisualElement>("card-who");
        Wire(Find<Button>("btn-mode-who"), () => SetVisible(whoCard, true));
        Wire(Find<Button>("btn-who-close"), () => SetVisible(whoCard, false));
        SetVisible(whoCard, false);
        permissionCard = Find<VisualElement>("card-permission");
        permissionTitle = Find<Label>("permission-title");
        permissionText = Find<Label>("permission-text");
        permissionGoogle = Find<VisualElement>("permission-google");
        Wire(Find<Button>("btn-permission-learn"), () => Application.OpenURL(GoogleArDataUrl));
        Wire(Find<Button>("btn-permission-continue"), () => PermissionContinueClicked?.Invoke());
        Wire(Find<Button>("btn-permission-back"), () => PermissionBackClicked?.Invoke());
        SetVisible(permissionCard, false);
    }

    /// <summary>
    /// The card before the camera view starts: why Android will ask (text; null when it has nothing to ask) and, the
    /// first time, Google's notice that it processes sensor data for the Geospatial API (googleNotice).
    /// </summary>
    public void ShowPermissionCard(string text, bool googleNotice)
    {
        bool asks = !string.IsNullOrEmpty(text);
        if (permissionTitle != null)
            permissionTitle.text = Localization.Ui(asks ? "permission.title" : "permission.noticeTitle");
        if (permissionText != null) permissionText.text = text ?? "";
        SetVisible(permissionText, asks);
        SetVisible(permissionGoogle, googleNotice);
        SetVisible(permissionCard, true);
    }

    public void HidePermissionCard() => SetVisible(permissionCard, false);
}
