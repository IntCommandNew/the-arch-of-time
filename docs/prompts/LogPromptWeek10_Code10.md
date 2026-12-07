# Prompt log: Week 10, Claude Code conversation 10

| | |
|---|---|
| Week | 10 |
| Tool | Claude Code (command-line interface) |
| Conversation | Code 10 |
| Topic | Reading the handoff file and planning a simulated-user test of the app (a prompt for an AI to play several users) |
| Date | 2026-12-06 |
| Prompts | 10 |

## Summary

A new Claude Code session in week 10. Claude Code read the local handoff file left by the previous session, started this session's prompt log and checked the state of the repository. The user then set a bigger step to finish before the week 10 push (by 7 December): a prompt for an AI (Claude Code) that simulates several users of the app, to find interface and experience problems before more features are built. The user shared notes from a meeting with the team of the larger project; Claude Code interpreted them and proposed a plan. On the user's answers, it researched UAIC's visual identity on the university's own sites (the 2012 identity manual, still the current one, the logo files, the University Museum's logo, the Faculty of Computer Science site) and wrote a guide to it for the app; compared the app with Immersive Oradea (the app the team named) and other heritage AR apps; and wrote the simulation prompt (seven personas, nine tasks, a screen-by-screen walkthrough, a heuristic evaluation and a synthesis into files for the team). Everything is kept in a local folder, not on GitHub. Then it built the test kit the simulated users work from: screenshots of every screen in English and Romanian taken from the running app, a flow map, photos of the augmented-reality moments from the team's phone videos, and every text of the app.

## Prompts

### Prompt 1

**Prompt:**

> read the handoff file

**Attachments:** None

**What was done:**

- Read the local handoff file: the marble Sturdza bust is finished and phone-tested, all of week 10 is still uncommitted, and the open items are the week 10 push, an About / version entry on the settings page and any further tuning of the bust.
- Started this session's prompt log.
- Checked the repository: `main` is still at the week 9 commit, the latest local backup holds all of week 10's work.

**Files created or changed:**

- `docs/prompts/LogPromptWeek10_Code10.md`

### Prompt 2

**Prompt:**

> we need to do a big step before we can mark this week progress as done, and we will work on this up untill 7 december. this is not a problems as long as we finish before 8 december. hence, any prompt log file from 7 december will be put as week 10, not week 11.
> what we will have to do is to create a prompt I can give to an AI, in my case Claude Code CLI that will simulate more users using the app. we will do this so we can see how a future user might use our app so we can improve the UI and UX from now before we keep implementing new things.
> so we can get started, read the notes I took from my last meeting with the team of the bigger project. the notes are in romanian and I don't have extra details on them besides what is already noted:
>
> [pasted: the user's meeting notes in Romanian, about 5 lines: heuristics, end-to-end flow, a scalable interface for an educational and entertainment app, a link to UAIC's visual identity manual for the design, the prompt can be written by AI]
>
> cateva functionalitati pe care le am eu si le au si ei ca se ne comparam, dar si ce au ei si nu am eu si ce am eu si nu au ei (referitor la alte aplicatii similare)
>
> how do you sugest we make use of this notes and how should we proceed?

**Attachments:** None

**What was done:**

- Recorded that week 10 runs through 7 December in the project's local instructions.
- Interpreted the meeting notes: a heuristic evaluation, end-to-end user flows, an interface that scales to the larger app, the UAIC visual identity manual as a design source, a comparison with similar apps (shared features, theirs only, ours only), and an AI-written test prompt.
- Found the existing list of similar products in `docs/StateOfTheArt.md` as the starting point for the comparison.
- Proposed a plan: a test kit (screenshots of every screen in both languages, the flow map, the texts), user personas, tasks and an evaluation method, a report format, then fixing the findings; asked the user for the identity manual's link and a few decisions.

**Files created or changed:**

- `docs/prompts/LogPromptWeek10_Code10.md`

### Prompt 3

**Prompt:**

> 1. create the identity manual: get information from real UAIC sites, especially the faculty of informatics ones.
> 2. I was not given any apps, beside this one: https://play.google.com/store/apps/details?id=com.colorfulcoding.oradeaar&hl=ro
> 3. local. we will make it public in the future if I see fit.
> 4. no
> all the findings we do after we run the simulations and the prompt we create must be saved in dedicated files so I can share them with the team.

**Attachments:** None

**What was done:**

- Created a local study folder, `docs/ux-study/`, kept off GitHub (excluded only in this copy of the repository).
- Found and read UAIC's visual identity manual (2012, still the one on the university's identity page, updated May 2026), downloaded the official logo files and the University Museum's logo, and measured the colours and fonts used today by uaic.ro and the Faculty of Computer Science's site (which publishes no manual of its own).
- Wrote `01_UAIC_Identity.md`: the university's name rules, the emblem and its meaning (the Academia Mihăileană is one of the three arms of the emblem's "Y"), the official colours, typefaces, photo rules, the mascot, a comparison with the app's current design and proposals for the team to decide on (nothing changed in the app).
- Researched Immersive Oradea (store page, press articles) and other heritage AR apps, and wrote `02_SimilarApps.md`: a feature table, what is shared, what only they have, what only this app has.
- Wrote `03_SimulationPrompt.md`: the prompt for a new Claude Code session, run from a copy of the folder outside the project so the simulated users know only what a real user would; seven personas, nine tasks, a screen-by-screen walkthrough with cognitive-walkthrough questions, a heuristic, AR, accessibility, learning and scalability review, severity ratings, and seven result files per run, including a one-page summary for the team.
- Wrote the folder's README with the plan for the test kit (screenshots of every screen in both languages, the flow map, the AR moments, all texts), the next step.

**Files created or changed:**

- `docs/ux-study/README.md`, `01_UAIC_Identity.md`, `02_SimilarApps.md`, `03_SimulationPrompt.md` (local)
- `docs/ux-study/sources/` (the UAIC identity manual and logos, for reference; local)
- `docs/prompts/LogPromptWeek10_Code10.md`

### Prompt 4

**Prompt:**

> go ahead

**Attachments:** None

**What was done:**

- Wrote a small Editor helper (`KitShots`) that captures the app's screens at the phone's size in Play mode, presses its buttons as a tap would and sets up states that need the real world (aiming at a seal, guessing on the map, a GPS position for the In Iasi guide).
- Captured every screen of the app, in English and in Romanian, by running the whole journey: first launch, places, settings, modes, permissions, scanning, placing and adjusting, the quest (story, seals, riddles, the map, pieces, history pages, quiz), the play menu, progress, the finale, the Then & Now print, Ask Sturdza (with real answers from the server) and the In Iasi guide (compass, warmer, colder, here).
- Took photos of the augmented-reality moments from the team's phone videos (cropped to the camera view) and wrote what the user sees and hears.
- Wrote the flow map (every screen, its buttons and where they lead, a diagram of the journey, what is saved), the kit's guide, and the texts of the quest and of the interface in both languages.
- Checked every screenshot, kept the capture scripts with the study so the kit can be rebuilt after fixes, and reset the Editor's test progress.

**Files created or changed:**

- `docs/ux-study/kit/` (README, flow map, AR moments, screens, AR photos, texts; local)
- `Assets/_Project/Editor/KitShots.cs` (new Editor helper)
- `docs/ux-study/tools/` (the scripts that rebuild the screenshots; local)
- `docs/AIUsage.md` (change log: the screen-capture helper)
- `docs/prompts/LogPromptWeek10_Code10.md`

### Prompt 5

**Prompt:**

> since you mentioned it, I have to state that the models have not yet been officially captured on vieo or photo on the real site in Iasi, only in my test locations.

**Attachments:** None

**What was done:**

- Corrected the test kit: the photos of the augmented-reality moments are now described as taken at test locations (a room at home and streets used as stand-ins), not at the real places in Iași, and each In Iași photo is captioned "a test street".
- Recorded in the project's local instructions that no video or photo of the models at the real site exists yet.

**Files created or changed:**

- `docs/ux-study/kit/ar-moments.md`, `docs/ux-study/kit/README.md` (local)
- `docs/prompts/LogPromptWeek10_Code10.md`

### Prompt 6

**Prompt:**

> big problem: I tried to use the prompt on Opus 5.5 with medium efort and it absolutely tanked my ussage. I fear that even a full 5 hour ussage is not enough. what should I do?

**Attachments:** None

**What was done:**

- Looked for partial results of the run (none were left in the study copy).
- Explained where the usage goes (seven sub-agents each loading dozens of full-size screenshots, which are then carried through every later step) and proposed a cheaper plan: smaller screenshots in one folder per language, a text-first walkthrough that opens only key screenshots, one persona per session so a usage limit loses nothing, Sonnet for the personas, and an optional first run with four personas. Asked the user before changing the kit and the prompt.

**Files created or changed:**

- `docs/prompts/LogPromptWeek10_Code10.md`

### Prompt 7

**Prompt:**

> keep all personas and at the same time, but do the improvements. I will run with sonnet this time and see how it holds up.

**Attachments:** None

**What was done:**

- Made half-size copies of every screenshot (540 px wide, still readable), one folder per language; moved the full-size originals out of the kit, for the team; added a script that remakes the half-size copies.
- Split the interface texts into one file per language, so a persona reads only its own language.
- Rewrote the prompt: run with Sonnet, all seven personas at the same time (each sub-agent on Sonnet, writing its own file and answering in one line); text first, with a fixed list of 15 to 23 key screenshots per persona and at most 6 more; the merge reads only text and at most 10 screenshots; results in `results/run1/`, and a new session can resume where a usage limit stopped the last one.

**Files created or changed:**

- `docs/ux-study/03_SimulationPrompt.md`, `kit/README.md`, `kit/flow.md`, `kit/ar-moments.md`, `kit/screens_en/`, `kit/screens_ro/`, `kit/texts/ui_en.md`, `kit/texts/ui_ro.md`, `screens_full/`, `tools/` (local)
- `docs/prompts/LogPromptWeek10_Code10.md`

### Prompt 8

**Prompt:**

> the results are in. from now on, we can make the ux study public on GitHub so it is easier to distribute. since the results are as 'run1', we should keep using this format so, after we fix some problems and run the study again, we can se a history of how things evolved over time (run2, run3, ...).

**Attachments:** None

**What was done:**

- Read the results of run 1 (average simulated SUS 63.6, top findings) and checked the study folder for personal data and keys (none).
- Made the study visible to git for GitHub, keeping only the university's own files (identity manual, logos) and the full-size screenshots on the author's computer; replaced the study's references to those files with links.
- Set up the run history: a "Runs" table in the study's README (run 1 with its date, app version, model, score and links), a "This run:" line at the top of the prompt, and the steps for the next run.
- Corrected two errors in the comparison with similar apps that the first (Opus) attempt had noticed: 4 stops, not 5, and the placement is not remembered.
- Wrote the prompt logs of the two sessions that ran the study (Code11, the Opus attempt stopped by the usage limit; Code12, run 1 on Sonnet) from their transcripts, and recorded the study in the AI usage acknowledgement.

**Files created or changed:**

- `docs/ux-study/README.md`, `03_SimulationPrompt.md`, `01_UAIC_Identity.md`, `02_SimilarApps.md`, `results/run1/` (added by the user)
- `docs/prompts/LogPromptWeek10_Code11.md`, `docs/prompts/LogPromptWeek10_Code12.md`
- `docs/AIUsage.md`
- `docs/prompts/LogPromptWeek10_Code10.md`

### Prompt 9

**Prompt:**

> before the week 10 push, I would like to start working on fixing the app. what should we work on first?

**Attachments:** None

**What was done:**

- Went through the 29 findings of run 1 and checked the objective ones against the app's texts and code: the finished-quest line still sends the user to a progress button that moved into the menu; the map's hint speaks of a "gold" circle that is drawn rose; the reason why Ask Sturdza is locked exists in the texts and is set by the code, yet it didn't show in the screenshot (to investigate); no cedilla letters are in the texts.
- Proposed an order: first a batch of small, objective fixes in one phone test, then Ask Sturdza's starter questions and more helpful refusals (the top finding, seen by all seven personas), then the other medium findings; left the findings that need a decision or a real test for later.

**Files created or changed:**

- `docs/prompts/LogPromptWeek10_Code10.md`

### Prompt 10

**Prompt:**

> create an implementation plan for them, then create a local backup commit, then update the handoff file.

**Attachments:** None

**What was done:**

- Checked each finding of the first batch in the app's code and styles: F23 and F22 are real text problems; F13 is not an app problem (an Editor-only test setting opened Ask Sturdza during the capture, so the kit's screenshot had no lock line); for F6 the kit showed only the disabled Collect button; F7's secondary colour passes contrast rules but several lines are small; the In Iași route is about 9 km on foot.
- Wrote the fix plan (`docs/ux-study/results/run1/fix-plan.md`): batch 1 (seven small fixes, each with the cause, the fix, where and how to check it), batch 2 (Ask Sturdza's example questions and more helpful refusals), batch 3 (medium findings), and what waits for a decision or a real test; linked it from the study's run table.
- Checked the changed files for keys and tokens, made a local backup commit (not pushed) and updated the local handoff file for the next conversation.

**Files created or changed:**

- `docs/ux-study/results/run1/fix-plan.md`, `docs/ux-study/README.md`
- `docs/prompts/LogPromptWeek10_Code10.md`

## Outputs used in the project

| Output | Where |
|---|---|
| This prompt log | `docs/prompts/LogPromptWeek10_Code10.md` |
| The UX study: UAIC identity guide, similar apps, simulation prompt | `docs/ux-study/` |
| The test kit for the simulated users | `docs/ux-study/kit/` |
| An Editor helper that captures the screens | `Assets/_Project/Editor/KitShots.cs` |
| The UX study made public, with a numbered run history | `docs/ux-study/` |
| The fix plan after run 1 | `docs/ux-study/results/run1/fix-plan.md` |
