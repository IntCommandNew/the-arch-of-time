# Prompt log: Week 10, Claude Code conversation 01

| | |
|---|---|
| Week | 10 |
| Tool | Claude Code (command-line interface) |
| Conversation | Code 01 |
| Topic | Getting the Ask Sturdza server ready when the mode opens: waking it and warming Claude's prompt cache |
| Date | 2026-12-05 |
| Prompts | 7 |

## Summary

A new Claude Code session at the start of week 10. Claude Code read the local handoff file and checked the project and the Unity Editor, then made the app wake the Ask Sturdza server as soon as the mode opens, so the first answer no longer waits for the server to start; it measured from the server's logs how much of the slow first answer this removes, then added a warm-up of Claude's prompt cache on the server, so the first answer is as fast as the others, made a new build for the phone checked the logs of the user's test on the phone, made a local backup, and ended with a new handoff file for the next session, which will build the "Then & Now" photo.

## Prompts

### Prompt 1

**Prompt:**

> read the handoff file.

**Attachments:** None

**What was done:**

- Read the handoff file, the design system, the previous prompt log and the server's README; checked git (everything of week 9 pushed; one project settings file changed by a build, harmless) and the Unity Editor (connected, no errors, no leftover build files).
- Reported where the project stands and what comes next (the "Then & Now" photo, then refinement, and the optional wake-up of the Ask Sturdza server), and asked what to work on.

**Files created or changed:** None

### Prompt 2

**Prompt:**

> let's first try the server wake

**Attachments:** None

**What was done:**

- Read the server's logs on Google Cloud to see where the slow first answer comes from: about 2 seconds for the server to start again after a quiet time, and about 2 to 3 more seconds because the first question has to store the sources in Claude's prompt cache (later questions read them from it).
- Made the app wake the server as soon as the "Ask Sturdza" mode is chosen: a plain request to the server's front page, which needs no token, calls no paid service and sends nothing about the visitor; the server is then up while the visitor places the bust. Measured it: a sleeping server answered in 2.1 seconds, an awake one in 0.2 seconds.
- Tested it in the Unity Editor by pressing the real "Ask Sturdza" button: the app woke the server and went on to placing the bust, with no errors.
- Added it to the AI usage acknowledgement and the project's notes.

**Files created or changed:** Assets/_Project/Scripts/AskClient.cs, Assets/_Project/Scripts/AppController.cs, docs/AIUsage.md, docs/prompts/LogPromptWeek10_Code01.md (new); local only: the project's notes

### Prompt 3

**Prompt:**

> add the cache warm-up too, then build for the phone

**Attachments:** None

**What was done:**

- Checked Anthropic's guidance on warming the prompt cache: the usual way (a request that asks for no answer at all) is refused together with the fixed answer format the server uses, and a warm-up only helps if it is the same request as a real question.
- Added a warm-up to the server: when the app wakes it, the server sends Claude the same request as a question, cut after one word, which stores the sources in the cache; it does this at most once every four minutes (the cache keeps them five), and a question answered in between counts as one. The real questions and the warm-up are now built by the same code, so they cannot drift apart. The app's wake-up request now asks for this warm-up, with the app's token.
- Updated the server's README, the AI usage acknowledgement and the project's notes.
- The server could not be deployed from this session (the deploy was not allowed), so the user deployed it.
- Tested the new server: the first warm-up started it and stored the sources in about 5 seconds, a second one right after was skipped, a request without the app's token was refused, and a real question asked next read the sources from the cache (about 4 seconds, as fast as the others). The test also showed that Google's servers refuse a request without any content, so the app's wake-up now sends a small empty one.
- Made a release build for the phone, then a second one with that fix.

**Files created or changed:** server/AskSturdza/Program.cs (deployed by the user), server/README.md, Assets/_Project/Scripts/AskClient.cs, Assets/_Project/Scripts/AppController.cs, docs/AIUsage.md, docs/prompts/LogPromptWeek10_Code01.md; local only: the project's notes

### Prompt 4

**Prompt:**

> I connected the phone via cable

**Attachments:** None

**What was done:**

- Found the phone over the cable, read its new network address and switched it to debugging over Wi-Fi, so the cable could be unplugged.
- Checked the second build (it contains the location library ARCore needs, and left no stray files), installed it on the phone over Wi-Fi, cleared the phone's log and started recording the app's log on the computer for the test.

**Files created or changed:** None (the build is outside the repository); local only: the project's instructions (the new addresses)

### Prompt 5

**Prompt:**

> I tested it. I also tested a second time after closing the app. it feels like it goes faster now.

**Attachments:** None

**What was done:**

- Read the app's log and the server's log from the test: no errors and no crash. When the mode opened, the sleeping server started and stored the sources in Claude's cache; the first question, asked about 17 seconds later, read them from the cache and was answered in about 4 seconds on the server (about 5 seconds in the app, which includes turning the recording into text), as fast as the later ones. On the second launch the server was still warm, so the warm-up was skipped.
- Stopped the log recording and recorded the result in the project's notes.

**Files created or changed:** docs/prompts/LogPromptWeek10_Code01.md; local only: the project's notes and instructions

### Prompt 6

**Prompt:**

> make a local backup commit.

**Attachments:** None

**What was done:**

- Checked the changed files for keys and tokens (none), then made a local backup of the project on a separate branch, after the previous backup, without touching the main branch.

**Files created or changed:** docs/prompts/LogPromptWeek10_Code01.md; the local backup branch

### Prompt 7

**Prompt:**

> update the handoff file so I can implement the photo feature in the next session.

**Attachments:** None

**What was done:**

- Looked up where a mode ends in the code (the quest's finale and its last phase) and checked that the app has no photo, saving or sharing code yet.
- Rewrote the local handoff file for the next conversation around the "Then & Now" photo: what is planned, where it fits in the app, the questions to ask the user first (which camera, since the AR camera is the back one; the look of the result; when it is offered; saving and sharing), technical notes on capturing, saving and sharing on Android, and the project's state after this session (the server wake-up, not committed to the main branch yet; the latest backup; the phone's new address).

**Files created or changed:** docs/prompts/LogPromptWeek10_Code01.md; local only: docs/Handoff.md

## Outputs used in the project

| Output | Made in prompt | Notes |
|---|---|---|
| docs/prompts/LogPromptWeek10_Code01.md | 1 | This file |
| Assets/_Project/Scripts/AskClient.cs, AppController.cs (wake-up) | 2 | The app wakes the Ask Sturdza server when the mode opens |
| server/AskSturdza/Program.cs (POST /warm), server/README.md | 3 | The server warms Claude's prompt cache when the app wakes it |
