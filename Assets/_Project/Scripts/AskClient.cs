using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Sends a visitor's question to the Ask Sturdza server (server/ in the repository: Claude answers as Sturdza,
/// only from the project's sources) and hands back its answer. One question at a time; Cancel() drops an answer
/// still on its way (for example when the user leaves the mode). The question itself is never logged.
/// </summary>
public class AskClient : MonoBehaviour
{
    public enum Outcome
    {
        Answer,       // the server answered (its status says how: answered, no_information, ...)
        NoConnection, // no internet, or the server could not be reached
        Busy,         // too many questions in a minute (HTTP 429)
        Failed,       // the server could not make an answer, or the reply was unreadable
        NotSetUp,     // no server settings in this build, or the token was refused
    }

    /// <summary>The server's reply (see server/README.md).</summary>
    [Serializable]
    public class Answer
    {
        public string status;           // answered, no_information, not_understood, unsupported_language
        public string language;         // ISO 639-1 code of the answer's language
        public string questionLanguage; // ISO 639-1 code of the question's language, or "und"
        public string question;         // the question as understood: the typed text, or what was heard
        public string answer;
        public string[] sources;
        public bool voice;              // Sturdza's voice can speak the answer's language
        public string suggestion;       // a question the sources answer (with no_information), or empty
    }

    [Serializable]
    class SpeakRequest
    {
        public string text;
        public string language;
    }

    [Serializable]
    class Request
    {
        public string question;
        public string appLanguage;
    }

    [Tooltip("Settings/AskServer.asset (git-ignored; Tools > The Arch of Time > Write Ask server settings).")]
    [SerializeField] AskServerSettings settings;
    [Tooltip("Seconds to wait for an answer.")]
    [SerializeField] int timeoutSeconds = 40;

    public bool IsSetUp => settings != null && settings.IsSetUp;
    public bool IsAsking { get; private set; }

    int version;      // bumped by Cancel(): an answer for an older question is dropped
    int speakVersion; // bumped by CancelSpeak(): a voice for an older answer is dropped

    /// <summary>
    /// Gets the server ready for the first question: Cloud Run stops it when nobody uses it, and this request starts
    /// it again; the server then fills Claude's prompt cache with the sources (POST /warm, server/README.md).
    /// Sends nothing about the visitor. Fire and forget: nothing waits for it, and a failure only means the first
    /// answer is slower.
    /// </summary>
    public void Wake()
    {
        if (!IsSetUp) return;
        StartCoroutine(SendWake());
    }

    IEnumerator SendWake()
    {
        float start = Time.realtimeSinceStartup;
        // A body of "{}": Google's front end refuses a POST without one (HTTP 411, no Content-Length).
        using var request = new UnityWebRequest(settings.url.TrimEnd('/') + "/warm", UnityWebRequest.kHttpVerbPOST)
        {
            uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes("{}")),
            downloadHandler = new DownloadHandlerBuffer(),
            timeout = 30,
        };
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("X-App-Token", settings.token.Trim());
        yield return request.SendWebRequest();
        int ms = Mathf.RoundToInt((Time.realtimeSinceStartup - start) * 1000f);
        Debug.Log($"[AskClient] Wake {request.result} in {ms} ms (HTTP {request.responseCode})");
    }

    /// <summary>A spoken answer is on its way.</summary>
    public bool IsFetchingVoice { get; private set; }

    /// <summary>
    /// Asks the server for the answer read by Sturdza's voice; done gets the clip, or null if it could not be made
    /// (no connection, or no ElevenLabs credits left).
    /// </summary>
    public void Speak(string text, string language, Action<AudioClip> done)
    {
        CancelSpeak();
        if (!IsSetUp)
        {
            done?.Invoke(null);
            return;
        }
        StartCoroutine(FetchVoice(text, language, ++speakVersion, done));
    }

    /// <summary>Forgets a spoken answer on its way.</summary>
    public void CancelSpeak()
    {
        speakVersion++;
        IsFetchingVoice = false;
    }

    IEnumerator FetchVoice(string text, string language, int myVersion, Action<AudioClip> done)
    {
        IsFetchingVoice = true;
        float start = Time.realtimeSinceStartup;
        string url = settings.url.TrimEnd('/') + "/speak";
        var body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(new SpeakRequest { text = text, language = language }));
        using var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST)
        {
            uploadHandler = new UploadHandlerRaw(body),
            downloadHandler = new DownloadHandlerAudioClip(url, AudioType.MPEG),
            timeout = timeoutSeconds,
        };
        request.SetRequestHeader("Content-Type", "application/json; charset=utf-8");
        request.SetRequestHeader("X-App-Token", settings.token.Trim());
        yield return request.SendWebRequest();

        if (myVersion != speakVersion) yield break; // cancelled meanwhile
        IsFetchingVoice = false;
        AudioClip clip = null;
        if (request.result == UnityWebRequest.Result.Success)
            clip = DownloadHandlerAudioClip.GetContent(request);
        int ms = Mathf.RoundToInt((Time.realtimeSinceStartup - start) * 1000f);
        Debug.Log($"[AskClient] Voice {(clip != null ? "ready" : "failed")} in {ms} ms (HTTP {request.responseCode}, " +
                  $"{text.Length} chars, {language}" + (clip != null ? $", {clip.length:0.0} s)" : ")"));
        done?.Invoke(clip);
    }

    /// <summary>Asks a question; done is called on the main thread once the reply (or a failure) is in.</summary>
    public void Ask(string question, string appLanguage, Action<Outcome, Answer> done)
    {
        if (!IsSetUp)
        {
            done?.Invoke(Outcome.NotSetUp, null);
            return;
        }
        Cancel();
        var request = new Request { question = question, appLanguage = appLanguage };
        var body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(request));
        StartCoroutine(Send("/ask", body, "application/json; charset=utf-8", appLanguage,
            $"question {question.Length} chars", ++version, done));
    }

    /// <summary>Asks a spoken question (a WAV recording): the server hears it, then answers like a typed one.</summary>
    public void AskSpoken(byte[] wav, string appLanguage, Action<Outcome, Answer> done)
    {
        if (!IsSetUp)
        {
            done?.Invoke(Outcome.NotSetUp, null);
            return;
        }
        Cancel();
        StartCoroutine(Send("/ask-audio", wav, "audio/wav", appLanguage, $"recording {wav.Length / 1024} KB",
            ++version, done));
    }

    /// <summary>Forgets the question on its way (its answer will not be handed back).</summary>
    public void Cancel()
    {
        version++;
        IsAsking = false;
    }

    IEnumerator Send(string path, byte[] body, string contentType, string appLanguage, string what, int myVersion,
                     Action<Outcome, Answer> done)
    {
        IsAsking = true;
        float start = Time.realtimeSinceStartup;
        using var request = new UnityWebRequest(settings.url.TrimEnd('/') + path, UnityWebRequest.kHttpVerbPOST)
        {
            uploadHandler = new UploadHandlerRaw(body),
            downloadHandler = new DownloadHandlerBuffer(),
            timeout = timeoutSeconds,
        };
        request.SetRequestHeader("Content-Type", contentType);
        request.SetRequestHeader("X-App-Token", settings.token.Trim());
        request.SetRequestHeader("X-App-Language", appLanguage);
        yield return request.SendWebRequest();

        if (myVersion != version) yield break; // cancelled meanwhile
        IsAsking = false;
        int ms = Mathf.RoundToInt((Time.realtimeSinceStartup - start) * 1000f);

        Outcome outcome;
        Answer answer = null;
        long code = request.responseCode;
        if (request.result == UnityWebRequest.Result.ConnectionError) outcome = Outcome.NoConnection;
        else if (code == 429) outcome = Outcome.Busy;
        else if (code == 401) outcome = Outcome.NotSetUp;
        else if (request.result != UnityWebRequest.Result.Success) outcome = Outcome.Failed;
        else
        {
            try
            {
                string json = Encoding.UTF8.GetString(request.downloadHandler.data);
                answer = JsonUtility.FromJson<Answer>(json);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[AskClient] Unreadable reply: {e.Message}");
            }
            outcome = answer != null && !string.IsNullOrWhiteSpace(answer.answer) ? Outcome.Answer : Outcome.Failed;
        }

        Debug.Log($"[AskClient] {outcome} in {ms} ms (HTTP {code}, {what}" +
                  (answer != null ? $", status {answer.status}, language {answer.language})" : ")"));
        done?.Invoke(outcome, answer);
    }
}
