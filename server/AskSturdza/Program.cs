using System.Diagnostics;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using Anthropic;
using Anthropic.Models.Messages;
using AskSturdza;

// Ask Sturdza: the app's question-and-answer server (Google Cloud Run). Both requests need the header X-App-Token.
// POST /ask        {"question": "...", "appLanguage": "en" | "ro"}: a typed question.
// POST /ask-audio  the recorded question as the body (audio/wav), header X-App-Language "en" | "ro": ElevenLabs
//                  turns it into text, then it is answered like a typed one.
// Both return {"status", "language", "questionLanguage", "question", "answer", "sources", "voice", "suggestion"}
// ("question" = the question as understood: the typed text, or what was heard; "voice" = Sturdza's voice can
// speak the answer's language; "suggestion" = a question to offer after no_information).
// POST /speak      {"text": "...", "language": "ro"}: the answer read by Sturdza's voice (ElevenLabs, the voice of
//                  his recorded lines), as MP3. The app asks for it only while its voice is on.
// POST /warm       body ignored ("{}"): sent by the app when the Ask Sturdza mode opens. The request itself
//                  starts the server; it also fills Claude's prompt cache with the sources (a 1-token call), so
//                  the first question reads them from the cache. At most once every few minutes; answers 204.
// The keys come from Secret Manager as environment variables (ANTHROPIC_API_KEY, ELEVENLABS_API_KEY, APP_TOKEN); they
// may end with a newline, so they are trimmed. Questions and recordings are never logged or kept, only their size.

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    // Per caller (Cloud Run puts the caller's address first in X-Forwarded-For): 10 questions a minute.
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(http =>
        RateLimitPartition.GetFixedWindowLimiter(CallerOf(http), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
        }));
});
var app = builder.Build();
app.UseRateLimiter();

string Env(string name) => (Environment.GetEnvironmentVariable(name) ?? "").Trim();
string model = Env("MODEL") is { Length: > 0 } configured ? configured : "claude-haiku-5-5";
// How much the model thinks before answering: low, medium or high (EFFORT; default medium).
Effort effort = Env("EFFORT") switch { "low" => Effort.Low, "high" => Effort.High, _ => Effort.Medium };
string speechModel = Env("STT_MODEL") is { Length: > 0 } stt ? stt : "scribe_v2";
// Sturdza's voice: the same ElevenLabs voice and model as his recorded lines in the app (NarrationLibrary).
string voiceId = Env("VOICE_ID") is { Length: > 0 } vid ? vid : "wsy3f26m7s6wq8zKCtJK";
string voiceModel = Env("TTS_MODEL") is { Length: > 0 } tts ? tts : "eleven_v4";
byte[] appToken = Encoding.UTF8.GetBytes(Env("APP_TOKEN"));
var claude = new AnthropicClient { ApiKey = Env("ANTHROPIC_API_KEY") };
var speech = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
speech.DefaultRequestHeaders.Add("xi-api-key", Env("ELEVENLABS_API_KEY"));
string systemPrompt = SturdzaPrompt.Build(Path.Combine(AppContext.BaseDirectory, "Sources"));
const int MaxQuestionLength = 500;
const int MaxAudioBytes = 3 * 1024 * 1024; // about 90 s of 16 kHz mono WAV; the app stops at 30 s
const int MinAudioBytes = 3200;            // 0.1 s: the speech service's minimum
const int MaxSpokenLength = 1200;          // characters read aloud at most (an answer is a few sentences)
// The prompt cache keeps the sources 5 minutes after their last use: warm again only when older than this.
var warmEvery = TimeSpan.FromMinutes(4);
long lastWarmTicks = 0; // Stopwatch timestamp of the last warm-up or answer (both leave the cache warm)

app.MapGet("/", () => "Ask Sturdza");

app.MapPost("/ask", async (HttpContext http, AskRequest request) =>
{
    if (!Authorized(http)) return Results.Unauthorized();
    string question = (request.Question ?? "").Trim();
    string appLanguage = request.AppLanguage == "ro" ? "ro" : "en";
    if (question.Length == 0 || question.Length > MaxQuestionLength)
        return Results.BadRequest(new { error = $"The question must be 1 to {MaxQuestionLength} characters." });
    return await AnswerAsync(question, appLanguage);
});

app.MapPost("/ask-audio", async (HttpContext http) =>
{
    if (!Authorized(http)) return Results.Unauthorized();
    string appLanguage = http.Request.Headers["X-App-Language"].ToString() == "ro" ? "ro" : "en";
    using var body = new MemoryStream();
    await http.Request.Body.CopyToAsync(body);
    if (body.Length > MaxAudioBytes) return Results.StatusCode(StatusCodes.Status413PayloadTooLarge);
    if (body.Length < MinAudioBytes) return Results.Ok(AskResponse.NotUnderstood(appLanguage, ""));

    string contentType = http.Request.ContentType is { Length: > 0 } type ? type : "audio/wav";
    string? heard = await TranscribeAsync(body.ToArray(), contentType);
    if (heard == null)
        return Results.Json(new { error = "The question could not be heard. Try again in a moment." },
            statusCode: StatusCodes.Status502BadGateway);
    heard = heard.Trim();
    if (heard.Length == 0) return Results.Ok(AskResponse.NotUnderstood(appLanguage, ""));
    if (heard.Length > MaxQuestionLength) heard = heard[..MaxQuestionLength];
    return await AnswerAsync(heard, appLanguage);
});

app.MapPost("/warm", async (HttpContext http) =>
{
    if (!Authorized(http)) return Results.Unauthorized();
    await WarmAsync();
    return Results.NoContent();
});

app.MapPost("/speak", async (HttpContext http, SpeakRequest request) =>
{
    if (!Authorized(http)) return Results.Unauthorized();
    string text = (request.Text ?? "").Trim();
    string language = (request.Language ?? "").Trim().ToLowerInvariant();
    if (text.Length == 0 || text.Length > MaxSpokenLength)
        return Results.BadRequest(new { error = $"The text must be 1 to {MaxSpokenLength} characters." });
    if (!SturdzaVoice.Speaks(language))
        return Results.UnprocessableEntity(new { error = "His voice does not speak this language." });
    byte[]? audio = await SpeakAsync(text, language);
    return audio == null
        ? Results.Json(new { error = "His voice is not available right now." },
            statusCode: StatusCodes.Status502BadGateway)
        : Results.File(audio, "audio/mpeg");
});

app.Run();

bool Authorized(HttpContext http) =>
    appToken.Length > 0 && TokenMatches(http.Request.Headers["X-App-Token"].ToString(), appToken);

/// The recorded question as text (ElevenLabs speech to text; it finds the language by itself), or null on failure.
async Task<string?> TranscribeAsync(byte[] audio, string contentType)
{
    var clock = Stopwatch.StartNew();
    try
    {
        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(audio);
        file.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        form.Add(file, "file", "question.wav");
        form.Add(new StringContent(speechModel), "model_id");
        form.Add(new StringContent("false"), "tag_audio_events"); // no "(laughter)" in the question
        using var response = await speech.PostAsync("https://api.elevenlabs.io/v1/speech-to-text", form);
        string json = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"[speech] HTTP {(int)response.StatusCode} after {clock.ElapsedMilliseconds} ms: " +
                              json[..Math.Min(200, json.Length)]);
            return null;
        }
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        string text = root.TryGetProperty("text", out var t) ? t.GetString() ?? "" : "";
        string language = root.TryGetProperty("language_code", out var l) ? l.GetString() ?? "" : "";
        double probability = root.TryGetProperty("language_probability", out var p) && p.ValueKind ==
            JsonValueKind.Number ? p.GetDouble() : 0;
        Console.WriteLine($"[speech] {clock.ElapsedMilliseconds} ms, {audio.Length / 1024} KB, heard " +
                          $"{text.Length} chars, language {language} ({probability:0.00})");
        return text;
    }
    catch (Exception e)
    {
        Console.WriteLine($"[speech] failed after {clock.ElapsedMilliseconds} ms: {e.GetType().Name}: {e.Message}");
        return null;
    }
}

/// The text read by Sturdza's voice (MP3), or null on failure (for example no ElevenLabs credits left).
async Task<byte[]?> SpeakAsync(string text, string language)
{
    var clock = Stopwatch.StartNew();
    try
    {
        string body = JsonSerializer.Serialize(new { text, model_id = voiceModel, language_code = language });
        using var content = new StringContent(body, Encoding.UTF8, "application/json");
        using var response = await speech.PostAsync(
            $"https://api.elevenlabs.io/v1/text-to-speech/{voiceId}?output_format=mp3_44100_64", content);
        if (!response.IsSuccessStatusCode)
        {
            string error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[voice] HTTP {(int)response.StatusCode} after {clock.ElapsedMilliseconds} ms: " +
                              error[..Math.Min(200, error.Length)]);
            return null;
        }
        byte[] audio = await response.Content.ReadAsByteArrayAsync();
        Console.WriteLine($"[voice] {clock.ElapsedMilliseconds} ms, {text.Length} chars, {language}, " +
                          $"{audio.Length / 1024} KB");
        return audio;
    }
    catch (Exception e)
    {
        Console.WriteLine($"[voice] failed after {clock.ElapsedMilliseconds} ms: {e.GetType().Name}: {e.Message}");
        return null;
    }
}

/// The request for an answer. The warm-up sends the same one (only max_tokens differs, which is not part of the
/// cached prefix), so the cache entry it writes is the one the questions read.
MessageCreateParams AnswerRequest(string question, string appLanguage, int maxTokens) => new()
{
    Model = model,
    MaxTokens = maxTokens,
    System = new List<TextBlockParam>
    {
        new() { Text = systemPrompt, CacheControl = new CacheControlEphemeral() },
    },
    OutputConfig = new OutputConfig
    {
        Effort = effort,
        Format = new JsonOutputFormat { Schema = SturdzaPrompt.AnswerSchema() },
    },
    Messages =
    [
        new UserMessageParam
        {
            Content = $"App language (only for the not_understood and unsupported_language messages): " +
                      $"{appLanguage}\n\nQuestion:\n{question}",
        },
    ],
};

/// Fills the prompt cache with the sources, unless a warm-up or an answer did it a moment ago.
/// max_tokens 0 (the usual way) is refused together with structured outputs, so it asks for 1 token.
async Task WarmAsync()
{
    long now = Stopwatch.GetTimestamp();
    long last = Interlocked.Read(ref lastWarmTicks);
    if (last != 0 && Stopwatch.GetElapsedTime(last, now) < warmEvery)
    {
        Console.WriteLine("[warm] skipped, the cache is still warm");
        return;
    }
    Interlocked.Exchange(ref lastWarmTicks, now);
    var clock = Stopwatch.StartNew();
    try
    {
        var response = await claude.Messages.Create(AnswerRequest("warm-up", "en", 1));
        var usage = response.Usage;
        Console.WriteLine($"[warm] {clock.ElapsedMilliseconds} ms, cache read {usage.CacheReadInputTokens}, " +
                          $"written {usage.CacheCreationInputTokens}");
    }
    catch (Exception e)
    {
        Interlocked.Exchange(ref lastWarmTicks, 0); // the next warm-up tries again
        Console.WriteLine($"[warm] failed after {clock.ElapsedMilliseconds} ms: {e.GetType().Name}: {e.Message}");
    }
}

/// Claude answers the question as Sturdza, from the sources, in the fixed format.
async Task<IResult> AnswerAsync(string question, string appLanguage)
{
    var clock = Stopwatch.StartNew();
    try
    {
        var response = await claude.Messages.Create(AnswerRequest(question, appLanguage, 4000));
        Interlocked.Exchange(ref lastWarmTicks, Stopwatch.GetTimestamp()); // the cache is warm again

        var usage = response.Usage;
        Console.WriteLine($"[ask] {clock.ElapsedMilliseconds} ms, stop {response.StopReason}, question " +
                          $"{question.Length} chars, tokens in {usage.InputTokens} (cache read " +
                          $"{usage.CacheReadInputTokens}, written {usage.CacheCreationInputTokens}) out " +
                          $"{usage.OutputTokens}");

        if (response.StopReason == "refusal") return Results.Ok(AskResponse.NotUnderstood(appLanguage, question));
        string json = string.Concat(response.Content.Select(b => b.Value).OfType<TextBlock>().Select(t => t.Text));
        var answer = JsonSerializer.Deserialize<ModelAnswer>(json);
        if (answer == null || string.IsNullOrWhiteSpace(answer.answer))
            return Results.Ok(AskResponse.NotUnderstood(appLanguage, question));
        Console.WriteLine($"[ask] status {answer.status}, language {answer.language}, question language " +
                          $"{answer.question_language}, sources {string.Join("+", answer.sources ?? [])}");
        return Results.Ok(new AskResponse(answer.status, answer.language, answer.question_language, question,
            answer.answer.Trim(), answer.sources ?? [], SturdzaVoice.Speaks(answer.language),
            (answer.suggestion ?? "").Trim()));
    }
    catch (Exception e)
    {
        Console.WriteLine($"[ask] failed after {clock.ElapsedMilliseconds} ms: {e.GetType().Name}: {e.Message}");
        return Results.Json(new { error = "The answer could not be made. Try again in a moment." },
            statusCode: StatusCodes.Status502BadGateway);
    }
}

static bool TokenMatches(string sent, byte[] expected) =>
    CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(sent.Trim()), expected);

static string CallerOf(HttpContext http)
{
    string forwarded = http.Request.Headers["X-Forwarded-For"].ToString();
    string first = forwarded.Split(',')[0].Trim();
    return first.Length > 0 ? first : http.Connection.RemoteIpAddress?.ToString() ?? "unknown";
}

record AskRequest(string? Question, string? AppLanguage);

record SpeakRequest(string? Text, string? Language);

/// <summary>The model's answer, as the structured output's schema says (snake_case field names).</summary>
record ModelAnswer(string status, string language, string question_language, string answer, string[]? sources,
                   string? suggestion);

record AskResponse(string Status, string Language, string QuestionLanguage, string Question, string Answer,
                   string[] Sources, bool Voice, string Suggestion = "")
{
    const string NotUnderstoodRo = "Iart\u0103-m\u0103, nu am \u00EEn\u021Beles \u00EEntrebarea. " +
        "\u00CEntreab\u0103-m\u0103 din nou, cu alte cuvinte.";
    const string NotUnderstoodEn = "Forgive me, I did not understand the question. Ask me again in other words.";

    /// <summary>When nothing usable was heard or answered: ask again, in the app's language.</summary>
    public static AskResponse NotUnderstood(string appLanguage, string question) => new("not_understood",
        appLanguage, "und", question, appLanguage == "ro" ? NotUnderstoodRo : NotUnderstoodEn, [], true);
}
