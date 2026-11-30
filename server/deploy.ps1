# Deploys the Ask Sturdza server to Google Cloud Run (project thearchoftime, region europe-west1).
# Run from the repository root:  powershell -File server\deploy.ps1
# The keys are not in this repository: Cloud Run reads them from Secret Manager (anthropic-api-key,
# elevenlabs-api-key, app-token).

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$service = Join-Path $PSScriptRoot "AskSturdza"

# The texts Sturdza answers from (the same files the app and the docs use).
$sources = Join-Path $service "Sources"
New-Item -ItemType Directory -Force $sources | Out-Null
Copy-Item -Force (Join-Path $root "docs\sources\AcademiaMihaileana.md"), (Join-Path $root "docs\sources\ResearchNotes.md"),
    (Join-Path $root "Assets\_Project\Content\QuestContent.json") $sources

gcloud run deploy ask-sturdza `
    --project thearchoftime `
    --region europe-west1 `
    --source $service `
    --service-account "ask-sturdza@thearchoftime.iam.gserviceaccount.com" `
    --set-secrets "ANTHROPIC_API_KEY=anthropic-api-key:latest,ELEVENLABS_API_KEY=elevenlabs-api-key:latest,APP_TOKEN=app-token:latest" `
    --set-env-vars "MODEL=claude-haiku-5-5,EFFORT=medium" `
    --allow-unauthenticated `
    --min-instances 0 --max-instances 2 --concurrency 20 `
    --cpu 1 --memory 512Mi --timeout 60 `
    --quiet
