# Prompt log: Week 10, Claude Code conversation 04

| | |
|---|---|
| Week | 10 |
| Tool | Claude Code (command-line interface) |
| Conversation | Code 04 |
| Topic | The "Then & Now" photo: usage events |
| Date | 2026-12-05 |
| Prompts | 5 |

## Summary

A new Claude Code session in week 10, for the last step of the "Then & Now" photo. Claude Code read the handoff file, then added anonymous usage events for the photo (sent only with the user's consent, never the photo itself), checked them in the Unity Editor and made a build for the phone. After reconnecting the phone, the user tested it: the events arrived in the project's analytics, and the phone's log was clean. With this, the "Then & Now" photo is finished. The session ended with a local backup and an updated handoff file for the next session.

## Prompts

### Prompt 1

**Prompt:**

> read the handoff file.

**Attachments:** None

**What was done:**

- Read the local handoff file, the project's notes on the photo and on usage analytics, and the last session's prompt log; checked git (the week's work is uncommitted, in a local backup) and the Unity Editor (connected, no errors).
- Proposed four usage events for the photo: a photo taken, refused because the academy was not in view, saved to the gallery, and shared; never the image, its file name or the location.

**Files created or changed:** None

### Prompt 2

**Prompt:**

> build step 5

**Attachments:** None

**What was done:**

- Added the four events to the app, sent only if the user agreed to share usage data: `photo_not_in_view` (how much of the screen the academy covered), `photo_taken` (whether the engraving was made), `photo_saved` (whether saving worked and how long it took) and `photo_shared` (whether Android's share menu opened; Android does not say which app was picked).
- Checked them in the Unity Editor: turned the camera away (refused), then took, saved and shared a photo; all four events appeared with the expected values.
- Built the app for the phone and updated the project's documents (the AI usage page, notes).

**Files created or changed:**

- `Assets/_Project/Scripts/AppController.cs`
- `docs/AIUsage.md`
- `docs/prompts/LogPromptWeek10_Code04.md`

### Prompt 3

**Prompt:**

> try to reconnect the phone.

**Attachments:** None

**What was done:**

- Reconnected the phone over Wi-Fi (the connection had dropped); its log showed the app had not been opened since the install, so recording the log on the computer was started again.

**Files created or changed:** None

### Prompt 4

**Prompt:**

> I tested it, check the log. the events show in PostHog.

**Attachments:** None

**What was done:**

- Read the phone's log: the photo was taken, the engraving made in 52 ms, the print saved to the gallery (428 KB, 157 ms), and a second photo refused because the academy was not in view; no warnings, errors or crashes.
- Marked the photo as finished in the AI usage page (no longer "in progress"), the notes and this log.

**Files created or changed:**

- `docs/AIUsage.md`
- `docs/prompts/LogPromptWeek10_Code04.md`

### Prompt 5

**Prompt:**

> create a local backup commit, then update the handoff file.

**Attachments:** None

**What was done:**

- Checked the changed files for keys and tokens (none found), then saved a local backup of the work (never pushed).
- Updated the local handoff file for the next session.

**Files created or changed:**

- `docs/prompts/LogPromptWeek10_Code04.md`

## Outputs used in the project

| Output | Where |
|---|---|
| Usage events for the "Then & Now" photo | `Assets/_Project/Scripts/AppController.cs` |
