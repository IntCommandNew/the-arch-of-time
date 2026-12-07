# Ask Sturdza server

The small web service behind the app's "Ask Sturdza" mode. The app sends a visitor's question; the service asks
Claude (Anthropic's model Claude Haiku 5.5) to answer it as Prince Mihail Sturdza, the academy's founder, **only from
the project's own sources**, and sends back the answer in a fixed format. It runs on Google Cloud Run (project
`thearchoftime`, region europe-west1, Belgium).

Why a server: the API keys must never be inside the app, where anyone could take them out of the APK.

## What it does

`POST /ask` with the header `X-App-Token` and the body `{"question": "...", "appLanguage": "en" | "ro"}` returns:

| Field | Meaning |
|---|---|
| `status` | `answered`, `no_information` (the sources don't say), `not_understood` or `unsupported_language` |
| `language` | the language of the answer (ISO 639-1); the question's own language, whatever the app's language |
| `questionLanguage` | the language the question was written in (`und` if it can't be told) |
| `answer` | the answer, in a few spoken sentences, in the first person |
| `suggestion` | only with `no_information`: a short question the sources do answer, shown in the app as a tappable chip (empty otherwise) |
| `sources` | which sources were used: `academy_text`, `research_notes`, `quest_content` |

The sources sent with every question (prompt-cached, so they cost little after the first question):
`docs/sources/AcademiaMihaileana.md` (the history of the academy, from the texts of the UAIC Museum),
`docs/sources/ResearchNotes.md` and the quest's texts (`Assets/_Project/Content/QuestContent.json`).

`POST /warm` (header `X-App-Token`; body `{}`, ignored, as Google's front end refuses a POST without a body; answers
204) is sent by the app when the Ask Sturdza mode opens: the request starts the server if it was stopped (Cloud Run
stops it when nobody uses it), and the server fills Claude's prompt cache with the sources (the same request as a
question, cut at 1 token), so the first question is as fast as the others. It calls Claude at most once every 4
minutes; a question in between counts as a warm-up too.

Safety limits: questions of 1 to 500 characters, 10 questions a minute per caller, at most 2 server instances, a
monthly spending limit on the Anthropic account and a budget alert on the Google Cloud project. Questions are not
stored or logged (only their length).

## Files

- `AskSturdza/Program.cs`: the web service (ASP.NET Core, .NET 10) and the call to Claude.
- `AskSturdza/SturdzaPrompt.cs`: Sturdza's instructions, the sources and the answer format.
- `AskSturdza/Dockerfile`, `AskSturdza/.gcloudignore`: how Cloud Build packs it.
- `deploy.ps1`: copies the sources next to the service and deploys it (`powershell -File server\deploy.ps1` from the
  repository root; needs the Google Cloud CLI, logged in).

## Keys (not in this repository)

Stored in Google Secret Manager and given to the service as environment variables: `anthropic-api-key`
(ANTHROPIC_API_KEY), `app-token` (APP_TOKEN, the token the app sends), and `elevenlabs-api-key` (for the spoken
answers, later). The service runs as its own account, `ask-sturdza@thearchoftime.iam.gserviceaccount.com`, which may
read only these secrets.
