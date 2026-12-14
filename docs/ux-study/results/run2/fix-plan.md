# Fix plan after run 2

Written 14 December 2026 by Claude Code with the author, from [findings.md](findings.md). As after run 1, each
finding was first checked against the app's texts and code: some are real problems, some come from the kit (what the
simulated users saw), and some touch a decision the author has already made. This is a **proposal**: the author decides
what is built, and the work starts in week 12. It goes **one fix at a time**, each checked in the Unity Editor, then
each batch is tested on the phone together. The status column is updated as fixes land; run 3 then checks them.

## What the check found

| # | Finding (severity) | Checked | Verdict |
|---|---|---|---|
| F1 | Ask Sturdza dodges "why did you found it?"; "Shall I?" has no Yes (3) | Real. The server's instructions make him offer another fact when the sources are silent, and the app only shows the three example questions. | Fix (batch 2) |
| F2 | Pale secondary text, faded options (3) | Partly real. The secondary ink (72 %) passes WCAG AA, but anything disabled is drawn at 40 % opacity: the quiz's other answers once one is chosen, greyed places and rows. | Fix (batch 1) |
| F3 | In Iași is 9 km with no short option; cost half shown (3) | Real: progress is saved after every stop, but the modes page doesn't say so. | Fix the text (batch 1); a stop list is for later |
| F4 | Ask Sturdza locked until a whole mode is finished (3) | Real, by design (the reward at the end of a quest). | **Author's decision** |
| F5 | Text ignores the phone's text size (3) | Real (run 1 F8). | Planned: F8 in week 12 |
| F6 | No use with a class (3) | Real (run 1 F9). | Dropped on 13 Dec 2026 (the larger app's scope) |
| F7 | Nothing brings the user back; dead place cards (2) | Real. | The larger app's scope (a "Continue" entry on the places page is kept for later) |
| F8 | A second wrong quiz round costs the seal without warning (2) | Partly real: after the second miss the card says the seal stays hidden, but nothing says so before the retry. | Fix (batch 1) |
| F9 | "Finding exactly where you are" has no progress sign (2) | Real (the tip comes after 20 s). The stone block visible behind it in S36c is a kit error: the capture wrote the waiting line over a piece already placed. | Fix (batch 3); kit fix |
| F10 | The map's help card is a block of penalties (2) | Real. | Fix (batch 1) |
| F11 | Riddle 1 needs local knowledge; In Iași the answer is free (2) | Real. The free answer in In Iași was the author's choice for F15 (no penalty). | Anywhere part: fix (batch 3); In Iași part: **author's decision** |
| F12 | The dial needs a flat phone (2) | Partly kit: when the phone isn't flat the dial already says "Hold the phone flat, screen up" (not shown in the kit). The needle stays flat-only (author, 14 Dec 2026). | Kit fix; no app change |
| F13 | The Adjust slip covers the model; controls on a pale second tab (2) | Real: the slip opens on the page used last, which is Options the first time. | Fix (batch 3), with the author |
| F14 | Placement not saved; the bust needs a second scan (2) | Real, by design: saving the placement was removed in week 6. | Not now |
| F15 | Long story pages, no skip (2) | Real; other personas liked them. | **Author's decision** |
| F16 | The gear is out of one-handed reach (2) | Real; one gear at the top right of every screen was the author's decision (11 Dec 2026). | Check the gear's touch size only (batch 1) |
| F17 | Precise location demanded for a tabletop mode (2) | Real, and a technical limit: with Geospatial on, ARCore won't start the camera without precise location, and the mode can't be switched at runtime (it froze the app). | Not possible with the current setup |
| F18 | "Open the camera" looks active far away (2) | **Kit error**: in the Unity Editor the button is always enabled (for testing); on the phone it is grey until the place is reached (phone frame P35). The real part: nothing says why it is grey. | Kit fix; a line under the grey button (batch 1) |
| F19 | Ask Sturdza's icon buttons have no words (2) | Real; icon buttons were the author's direction (11 Dec 2026). | **Author's decision** (also the open item: spoken names for TalkBack) |
| F20 | Switch state shown by shape only (2) | Real (WCAG 1.4.1). | Fix (batch 1) |
| F21 | No source lines on history cards; AI answers not labelled (2) | Partly: About names the museum and how AI is used, but not on the cards. | Fix the Ask label (batch 2); sources per card: **author's decision** |
| F22 | Narration autoplays in public (2) | Real; the voice switch is remembered. | Fix (batch 3) |
| F23 | Arm fatigue (2) | Needs a real test (run 1 F20's break lines were added). | After real tests |
| F24 | No feedback while scanning (2) | Real (tips after 10 s). | After real tests |
| F25 | Sturdza without critical context (2) | A content question. | **With the museum** |
| F26 | Register: "ai" in the story, "vă / Doriți" from Sturdza (1) | Real: the server's instructions don't fix the Romanian register. | Fix (batch 2) |
| F27 | Three counters overlap (1) | Partly kit: the score shows only in Anywhere; S21 is an Anywhere screen. The slip's "0 of 4 pieces" while a seal is out is real. | Small, with batch 3 |
| F28 | Empty band at the top of the places and modes pages (1) | Real. | With the places page's layout for more places |
| F29 | Consent text long (1) | Same as run 1 F29. | Dropped (author, 13 Dec 2026: not too long) |
| F30 | "Who was Sturdza?" easy to miss (1) | Real. | Fix (batch 1) |
| F31 | The photo share has no caption (1) | Real; there is no public link for the app yet. | Later (when the app is published) |

## Batch 1: small, clear fixes

| Finding | Fix | Where |
|---|---|---|
| F2 | Chosen-against quiz answers and other disabled items keep their text at full ink (a lighter frame or fill shows the state, not faded text); greyed places get a word ("Coming later") | `MainUI.uss` (`:disabled` rules), `AppUI.Quest` |
| F3 | One line under In Iași: "You can do one stop at a time: your progress is saved after each." (EN + RO) | `UiText.json` `mode.city.text` |
| F8 | On "Try again": "One more try: if every answer is right, the seal appears; if not, it stays hidden." The missed question named on the result card | `UiText.json` `quiz.notPerfectRetry`, `QuestFlow.ShowQuizResult` |
| F10 | The map's help card opens with two lines (tap where you think it is; a miss brings a clue); the points and circles behind "More" or the ? | `AppUI.Coach`, `UiText.json` `mapHelp.*` |
| F16 | Check the gear's touch area is at least 48 dp; enlarge the hit area if not (the drawing stays the same size) | `MainUI.uss`, `GearGlyph` |
| F18 | Under the grey "Open the camera": "Opens when you reach the place" | `AppController.RefreshGuide`, `UiText.json` |
| F20 | "On" / "Off" written beside each switch | `MainUI.uss`, the switch builder |
| F30 | "Who was Sturdza?" also from the first story card (a small link under the text) | `QuestFlow`, `AppUI.Who` |

## Batch 2: Ask Sturdza (F1, F21, F26)

- When his answer ends with an offer ("Shall I?"), a **"Yes, tell me"** chip under it asks for exactly that.
- When the sources are silent on "why", he first says what they do tell about the founding (the dates, the monastery,
  the Cazimir houses), then offers more.
- One Romanian register for him: "tu", like the story cards (decide with the author).
- A small line under every answer: "Answered by AI from the museum's texts".
- Server: the instructions in `server/AskSturdza/SturdzaPrompt.cs`, then a Cloud Run redeploy; app: the chip and the
  line (`AppUI`, `AppController` Ask flow, `UiText.json`).

## Batch 3: medium fixes

| Finding | Fix |
|---|---|
| F9 | A slow moving mark on the slip while the camera finds the visitor, the tip at 8 s instead of 20 s |
| F11 (Anywhere) | The written clue shown with the riddle from the start (free), the next help after a miss |
| F13 | The Adjust slip opens on Fine controls the first time; a size line in plain words ("table size", "room size", "real size") |
| F22 | The first story card asks once: "Read aloud? Headphones help", with Yes / Not now |
| F27 | While a seal is out, the slip names the seal, not the pieces count |

## Decisions for the author

- **F4**: open Ask Sturdza earlier (after the first stop), or show a sample answer on the locked row, or keep it as the
  quest's reward.
- **F11 (In Iași)**: keep "Show the answer" free and instant, or ask "Are you sure?" / give a hint first.
- **F15**: a two-line summary with "Read more" on long cards, or keep the full cards.
- **F19**: short words beside Ask Sturdza's icons (keyboard, pencil), or keep icons only.
- **F21**: a source line under each knowledge page.
- **F25**: a neutral line about Sturdza's reign (with the museum).

## Not now

- **F5**: F8, text size, is planned for week 12.
- **F6, F7, F28, F31**: the larger app's scope, or after the app is published.
- **F14, F17**: by design or a technical limit (see the table).
- **F23, F24**: after real tests outdoors.
- **F29**: dropped earlier.

## Kit fixes for run 3

- S34 / S35: capture "Open the camera" greyed as on the phone (the Editor enables it for testing).
- S36c-e: capture the waiting lines before any piece is placed.
- Add the guide's "Hold the phone flat, screen up" state.

## Status

| # | Status |
|---|---|
| Batch 1 | Not started (week 12) |
| Batch 2 | Not started |
| Batch 3 | Not started |
| Decisions | Waiting for the author |
