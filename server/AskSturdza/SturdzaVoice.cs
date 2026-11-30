namespace AskSturdza;

/// <summary>
/// The languages Sturdza's voice can speak: those of ElevenLabs' Eleven v4 model (its documentation, read on
/// 28 Nov 2026, lists these among "90+ languages"; ISO 639-1 codes, a few ISO 639-3 where it gives them).
/// An answer in another language is shown as text only.
/// </summary>
public static class SturdzaVoice
{
    static readonly HashSet<string> Languages = new(StringComparer.OrdinalIgnoreCase)
    {
        "af", "am", "ar", "hy", "as", "ast", "az", "be", "bn", "bs", "bg", "my", "yue", "ca", "ceb", "hr", "cs",
        "da", "nl", "en", "et", "fil", "fi", "fr", "ff", "gl", "ka", "de", "el", "gu", "ha", "he", "hi", "hu",
        "is", "id", "it", "ja", "jv", "kam", "kn", "kk", "ko", "ky", "lo", "lv", "ln", "lt", "lg", "lb", "mk",
        "ms", "ml", "mt", "zh", "mi", "mr", "mn", "ne", "no", "oc", "or", "ps", "fa", "pl", "pt", "pa", "ro",
        "ru", "sr", "sn", "sd", "sk", "sl", "so", "ckb", "es", "sw", "sv", "tg", "ta", "te", "th", "tr", "uk",
        "ur", "uz", "vi", "cy", "wo", "zu",
    };

    public static bool Speaks(string? language) => !string.IsNullOrWhiteSpace(language) && Languages.Contains(language);
}
