# Prompt log: Week 9, Claude Code conversation 05

| | |
|---|---|
| Week | 9 |
| Tool | Claude Code (command-line interface) |
| Conversation | Code 05 |
| Topic | PostHog usage analytics in the app |
| Date | 2026-11-29 |
| Prompts | 11 |

## Summary

A new Claude Code session. Claude Code read the local handoff file and checked the project and the Unity Editor, then added anonymous usage analytics with PostHog so the author can see where users get stuck: sent only after the user agrees, never with the location, the questions to Sturdza or camera images. It was built in two steps (the app's steps, then the detailed events and the finger gestures), each tested on the phone, and the session ended with a local backup and a new handoff file.

## Prompts

### Prompt 1

**Prompt:**

> in this folder we have a Unity AR Android application. to get started, read the handoff file from the docs folder. this file was created at the end of my last Claude Code CLI session of working on this project.

**Attachments:** None

**What was done:**

- Read the handoff file, the design system, the previous prompt log and the server's README; checked git (nothing of week 9 committed yet) and the Unity Editor (connected, no errors, only known warnings).
- Reported where the project stands and listed what could come next.

**Files created or changed:** docs/prompts/LogPromptWeek9_Code05.md (new)

### Prompt 2

**Prompt:**

> I would like to add posthog + analytics in the app so I can see how other users use the application so I can improve the UX if they get stuck on certain parts of the app or some things are confusing and non intuitive. can this be implemented?

**Attachments:** None

**What was done:**

- Checked PostHog's documentation: it has an official Unity SDK (in beta) for Android, with event capture, error tracking and a screenshot-based session replay.
- Answered that it can be done and proposed a plan: the official SDK behind one small wrapper, PostHog's EU servers, an opt-in question at first launch, no location, question texts or camera images ever sent, session replay off, and a list of events that show where users get stuck (time spent on each step, retries, wrong answers, giving up, errors). Asked the user to decide on the open points before starting.

**Files created or changed:** None

### Prompt 3

**Prompt:**

> sounds good. let's go with your suggestions. first, how can I make my part of the setup?

**Attachments:** None

**What was done:**

- Gave the user the steps for their part: a free PostHog account on the EU cloud, a project for the app, the project's settings (discard the users' IP addresses, session replay off), and where to save the project key on the PC so it never appears in the chat or on GitHub.

**Files created or changed:** None

### Prompt 4

**Prompt:**

> [Image #1] what should I pick here?

**Attachments:** A screenshot of PostHog's setup wizard in a terminal, asking to select a framework (no Unity among the options).

**What was done:**

- Advised the user to close the wizard without picking anything: it is an automatic installer that edits a project's files, it has no Unity option, and its Android option would add PostHog's native Android library to the build files, which a Unity app does not use. The wizard is not needed: the project key from the PostHog website is enough, and Claude Code installs the Unity SDK.
- Checked that the wizard had not added or changed any file in the project.

**Files created or changed:** None

### Prompt 5

**Prompt:**

> the key file is saved

**Attachments:** None

**What was done:**

- Checked the key file's format without showing the key; read PostHog's Unity documentation and the SDK's source (v1.1.1): it keeps unsent events on the phone and retries them, it starts by itself only from a settings file in a Resources folder (not created here), and its opt-out is not remembered between launches, so the app stores the user's answer itself.
- Installed PostHog's Unity SDK, pinned to version 1.1.1.
- Wrote the analytics: a small wrapper that starts PostHog (EU servers, no person profiles, no session replay, no feature flags) only after the user says yes and stops it on a no; a script that sends each step of the app (language, modes, starting, scanning, placing, adjusting, exploring, the In Iasi guide and camera, Ask Sturdza) with the step before it and the time spent there, with the mode, language and kind of build; and an Editor tool that writes the git-ignored settings file from the key file.
- Designed with the frontend-design skill and the design system: a card over the modes page that asks once ("Help improve the app?"), says what is sent and what never is, with two answers of the same weight; and a "Usage data: Send / Don't send" line under the language line to change it later.
- Checked it in Play mode with real button presses, in Romanian and English (pictures of the card and the page), both answers, and one real send to PostHog from the Editor (marked as a development build); recorded it in the design system, the AI usage acknowledgement and the project notes, then started a release build for a phone test.

**Files created or changed:** Assets/_Project/Scripts/Analytics.cs, AnalyticsSettings.cs, UsageAnalytics.cs, Assets/_Project/Editor/AnalyticsSettingsWriter.cs (new); Assets/_Project/Scripts/AppController.cs, AppUI.cs, Assets/_Project/UI/MainUI.uxml, MainUI.uss, Assets/_Project/Content/UiText.json, Assets/_Project/Scenes/Main_AR.unity, Packages/manifest.json, Packages/packages-lock.json, .gitignore, docs/Design.md, docs/AIUsage.md

### Prompt 6

**Prompt:**

> I tested it, the events show up in PostHog

**Attachments:** None

**What was done:**

- Read the phone's log from the test: PostHog started after the yes, stopped on "Don't send" and started again on "Send"; placing, the In Iasi guide and the camera ran normally, with no errors.
- Went on with the detailed events that show where users struggle: why AR could not start, a failed placement, placing again, how many adjust buttons were used, leaving a mode, every quest card with the time spent on it, each quiz answer (right or wrong), each guess on the map and its misses, collected pieces and seals, the finished quest, the switches (see-through, hidden by real objects or buildings, the backdrop), the language change; in the In Iasi mode the time spent without a position, far, near and at the place, and how long the camera takes to show the academy or the piece; in Ask Sturdza how a question was asked (typed or spoken, its length but never its text) and how the answer went.
- Checked them in Play mode with real button presses through Anywhere, In Iasi and Ask Sturdza (one typed question to the real server); fixed two problems the test showed (the In Iasi stages were counted twice, and a card's reading time ran across two visits), and updated the notes, then made a new release build for a phone test.

**Files created or changed:** Assets/_Project/Scripts/Analytics.cs, UsageAnalytics.cs, AppController.cs, QuestFlow.cs, QuestMap.cs, ArchPieces.cs, ARStartupGate.cs, Assets/_Project/Scenes/Main_AR.unity, docs/AIUsage.md

### Prompt 7

**Prompt:**

> looks good. one thing I would like to change is the message on the window that tells you about information collection. the message sounds rather off now.

**Attachments:** None

**What was done:**

- Checked the phone's log from the test of the detailed events: no errors.
- Rewrote the consent card's text in English and Romanian as full sentences that say what is sent (which screens, how long, how the game goes, such as quiz answers and guesses on the map), why (to find the confusing parts), what is never sent (location, what you ask Sturdza, the camera image) and where to change the answer; checked both languages in pictures of the card.

**Files created or changed:** Assets/_Project/Content/UiText.json

### Prompt 8

**Prompt:**

> sounds good. do we need to add anything else to posthog or are we done with the implementation?

**Attachments:** None

**What was done:**

- Answered that the app's part is done, and listed what is left: one optional addition in the app (counting the finger gestures while adjusting), the PostHog side (filtering out the test data, a funnel, paths and a dashboard), checking the quiz and map events in a real playthrough, and, only if the app is published on Google Play, a privacy policy and the Data safety form.

**Files created or changed:** None

### Prompt 9

**Prompt:**

> yes, add the gesture counts and build it

**Attachments:** None

**What was done:**

- Counted the finger gestures while adjusting the academy or the bust: one-finger drags that move it (a still tap is not counted) and two-finger twists / pinches; they are sent with the adjust buttons' count when the user taps Done, Place again or Cancel.
- Checked it in Play mode, then started a release build (with the new consent text too). The Unity Editor crashed inside the build (an Editor worn out by the session's many reloads; not the app's code): put back the two XR Simulation settings files the build had moved away, removed the build's leftover files, reopened the Editor and checked the scene and its references, recorded how to recover in the project notes, then built again: no errors, the location library ARCore needs is in, installed on the phone.

**Files created or changed:** Assets/_Project/Scripts/AdjustController.cs, AppController.cs

### Prompt 10

**Prompt:**

> I tested it, the gestures show up in PostHog. however, how exactly should I view data from events?

**Attachments:** A screenshot of PostHog's Activity page listing the app's events.

**What was done:**

- Checked the phone's log from the test: no errors.
- Explained how to read the events in PostHog: opening one event to see its properties, adding properties as columns and filtering the Activity list, then the views that answer the real questions (trends with averages and breakdowns, a funnel, paths, a dashboard, SQL), with the first insights worth making for this app.

**Files created or changed:** None

### Prompt 11

**Prompt:**

> all tested. now, close the running shell programs, update the handoff file, and create a local backup commit.

**Attachments:** None

**What was done:**

- Stopped the three phone-log recordings still running on the PC.
- Rewrote the local handoff file for the next conversation and updated the project's local notes.
- Made a local backup of the whole project on a separate branch, without touching the main branch, and checked that it holds no keys or tokens (the PostHog key, like the others, stays in git-ignored files).

**Files created or changed:** docs/prompts/LogPromptWeek9_Code05.md; local only: docs/Handoff.md, the project's notes

## Outputs used in the project

| Output | Made in prompt | Notes |
|---|---|---|
| docs/prompts/LogPromptWeek9_Code05.md | 1 | This file |
| Assets/_Project/Scripts/Analytics.cs, AnalyticsSettings.cs, UsageAnalytics.cs, Editor/AnalyticsSettingsWriter.cs | 5 | Anonymous usage analytics with PostHog, after consent |
| Assets/_Project/UI/MainUI.uxml, MainUI.uss, Content/UiText.json, Scripts/AppUI.cs, AppController.cs | 5 | The consent card and the usage data line on the modes page |
| Assets/_Project/Scripts/AppController.cs, QuestFlow.cs, QuestMap.cs, ArchPieces.cs, ARStartupGate.cs, UsageAnalytics.cs | 6 | The detailed usage events (where users struggle) |
