# Fix plan after run 1

Written 7 December 2026 by Claude Code with the author, from [findings.md](findings.md). Each finding was first
checked against the app's texts and code: some are real problems, some came from the kit (what the simulated users
saw), not from the app. Work goes **one fix at a time**, each checked in the Unity Editor, then the whole batch is
tested on the phone together. The status column is updated as fixes land; run 2 then checks them.

## Batch 1: small, clear fixes

| # | Finding | What is wrong (checked) | Fix | Where | Check |
|---|---|---|---|---|---|
| 1 | **F23** The finished quest points to a button that isn't there | Real (a leftover of the 6 Dec play menu): the slip says "Open your progress to read again or start over", but Progress moved into the Menu. | Reword EN + RO: "The arch is rebuilt. In the Menu, Progress lets you read again or start over." / "Arcul este reconstruit. În Meniu, la Progres, poți reciti sau o poți lua de la capăt." | `UiText.json` `quest.complete` | Editor: S25 text; RO fits in two lines |
| 2 | **F22** The map's hint names a "gold circle" that is drawn rose | Real: `map.hintBig` says gold / auriu; the circle is rose with a blue outline. | Name it by what it is: "the marked circle" / "cercul marcat" (and the same word in `map.hintSmall`). Optionally lighten the circle's fill so the place names inside stay readable. | `UiText.json` `map.hintBig`, `map.hintSmall`; map circle colour in `MapView` if changed | Editor: S14d in both languages |
| 3 | **F13** Ask Sturdza locked with no visible reason | **Not an app bug.** The reason ("Opens once you finish one of the two modes above") is set by the app and shown on the phone; in the Editor a test setting (`askOpenInEditor`) opens the mode, so the kit's screenshot had no lock line. | Fix the **kit**: the capture script turns `askOpenInEditor` off for the first modes-page shot; re-shoot S05 for run 2. Mark F13 as a kit error. | `tools/run.sh` | Re-shot S05 shows the lock line |
| 4 | **F4** "Finding your exact place: 6 m and 14° (needs 3 m and 5°)" means nothing to a visitor | Real (In Iași, while the camera locates the visitor). | Replace the numbers with an instruction and a plain stage: "Finding exactly where you are. Slowly look at the buildings around you" -> "Almost there. Keep looking around"; after 20 s add "Tip: face a tall building or the end of the street". The numbers stay in the log only. | `AppController.RefreshCityCamera` (the `cityar.finding` line), new keys `cityar.findingFar` / `findingNear` / `findingTip` | Editor (texts by state); **phone test In Iași** |
| 5 | **F7** Small pale lines, colour-only quiz states | Partly real: the secondary colour (ink at 72 %) passes WCAG AA (about 5.7 : 1), but several lines are small (guide stage 30 px, GPS accuracy 26 px, dial direction 32 px at the 1080 px reference); the quiz marks right / wrong answers by colour only (the verdict "Right." / "Not quite." is in the explanation below). | Raise those lines to at least 34 px; mark the right answer and a wrong choice with a word or sign as well as the colour (e.g. "Right answer" / "Your answer" tags). | `MainUI.uss` (`.guide__stage`, `.guide__accuracy`, `.dial__small`), `AppUI.Quest.ShowQuizAnswer` | Editor at 1080 x 2340, RO; phone outdoors |
| 6 | **F6** "Collect" enabled and disabled look alike | **Unclear: the kit only showed the disabled button** (the personas never saw the enabled blue one). Real part: nothing but the hint's colour changes when the item comes into the aim. | Add the enabled state to the kit for run 2; in the app, a short vibration when the item comes into the aim (no new animation, per Design.md). | `ArchPieces` / `AppController` (aim change), `tools/run.sh` | **Phone** |
| 7 | **F3** No time or distance before In Iași | Real. The route academy -> 4 stops -> academy is about 6.8 km in straight lines, about 9 km on foot. | One line under each mode on the modes page: In Iași "About 9 km on foot through central Iași, 2 to 3 hours. Uses the camera, GPS and mobile data." / Anywhere "About 30 minutes, at a table or in a room." (**the author confirms the numbers**; RO too). | `UiText.json` `mode.city.text`, `mode.free.text` (or new lines) | Editor: S05 in RO (longest) |

After batch 1: one phone build, the author tests (In Iași for #4 only when convenient), then a local backup.

## Batch 2: Ask Sturdza (F1, all seven personas)

- Under "Hold to ask", 3 or 4 **tappable example questions** the museum's texts answer (e.g. "Who studied at the
  academy?", "Why was it demolished?", "What was the arch?"), in the visitor's language, changing after each answer.
- When the sources are silent, the answer **suggests what he can tell** instead ("My records don't say why, but I
  can tell you who taught here. Shall I?"), with the suggestion as a tappable question.
- Server: the system prompt in `server/AskSturdza/` (refusal style), then a Cloud Run redeploy; app: the chips under
  the button (`AppUI`, `AppController` Ask flow, `UiText.json`).

## Batch 3: medium findings

| Finding | Fix |
|---|---|
| F2 No place to learn who Sturdza was | A short "Who was Mihail Sturdza?" card from the modes page and the first story card (texts from the museum's sources). |
| F12 Voice is per card and autoplays | One voice switch (On / Off) in Settings and the play menu, remembered; a one-time "headphones?" line on the first card. |
| F5 Permissions asked cold | A short card before Android's camera / location dialogs saying why each is needed and that nothing is stored. |
| F14 No "Continue" when coming back | A "Continue: stop 3 of 4" line or entry on the places / modes page; tell at "Back to the modes?" that the academy is placed again next time. |
| F18 Anywhere texts speak of "here" in Iași | Anywhere versions of the opening cards' sentences; the photo's caption in Anywhere. |
| F10 No quiz retry | One retry of the missed questions after rereading the pages. |

## Not now (a decision or a real test first)

- **F8** Large-text setting: from an unverified note in the kit; check on the phone first (Android font size vs the
  app's text).
- **F9** Teachers and groups: larger-app scope.
- **F25** Romanian title: the app's name is the author's decision; the "cedilla" part is wrong (the texts use
  comma-below ș / ț only).
- **F15, F16, F17, F20** (riddles vs the guide, walking with the phone, the Adjust screen, arm fatigue): after real
  tests outdoors.
- The rest of severity 1 (F26 to F29): with batch 3 if time allows.

## Status

| # | Status |
|---|---|
| Batch 1 | Built and Play-mode tested (7 Dec 2026), phone-tested by the author on 7 Dec 2026 ("it looks good to me"); numbers 9 km / 2 to 3 h / 30 min kept by the author |
| Batch 2 | Built in the Editor (7 Dec 2026): example-question chips (app) + suggestion field (server deployed 7 Dec 2026, revision 00010); phone-tested by the author on 7 Dec 2026 ("it looks good to me") |
| Batch 3 | Started 7 Dec 2026: F2 (Who was Sturdza? card), F12 (voice switch in Settings) F5 (permission card) and F14 (Continue line on the modes page; the places page one is left for later) and F18 (Anywhere greeting / finale intro; 4 lines recorded, server revision 00011) and F10 (one quiz retry) and F12's headphones line built, lines recorded, Play-mode tested; phone-tested by the author on 7 Dec 2026 ("it looks good to me") |

Phone build with batches 1 to 3 installed on 7 December 2026; test results pending.
