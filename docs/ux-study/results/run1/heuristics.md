# Expert heuristic evaluation (synthesis)

Done from `kit/flow.md`, the kit's texts and the seven persona files. No extra screenshots opened: the persona files did not disagree on how a screen looks, so the 10-screenshot budget was not needed. Verdict scale: good / minor issues / problems. Finding numbers refer to `findings.md`.

## 1. Nielsen's 10 heuristics

| Heuristic | Verdict | Where | Findings |
|---|---|---|---|
| 1 Visibility of system status | problems | The exact-place wait (S36) shows numbers, not progress; the disabled "Collect" is unexplained (S11c, S15); no length estimate before a mode (S05); the lock on Ask Sturdza has no visible reason. Good: the scan hint and "N of 4 arch pieces", "Warmer / Colder". | F3, F4, F6, F13 |
| 2 Match with the real world | minor issues | Riddles assume Iași knowledge; "6 m and 14°"; Anywhere texts say "here"; "floor" vs "table". Good: the engraved map, the paper slips, a prince narrating. | F4, F15, F18 |
| 3 User control and freedom | problems | No retry after a wrong quiz (S18); voice off per card; "Start over" erases everything (S21c); leaving keeps progress (good, S22/S38 say it). | F10, F12 |
| 4 Consistency and standards | minor issues | English title on RO screens; S13 says "Open the map" in In Iasi where the map is Anywhere only; hint "gold circle" vs pink; S25 mentions a button not on the slip. | F15, F22, F23, F25 |
| 5 Error prevention | problems | Cold permission requests (S06/S07); no warning that the route is km long; safety while walking; placement lost when leaving. | F3, F5, F14, F16 |
| 6 Recognition rather than recall | minor issues | Adjust tabs and readouts need learning (S10); toggles not explained; no "Continue" button on return. Good: the slip's first line says what to do. | F14, F17, F26 |
| 7 Flexibility and efficiency | problems | No skip on long cards; no global voice switch; no class mode; Ask needs internet. | F9, F11, F12 |
| 8 Aesthetic and minimalist design | minor issues | Text-heavy cards; dense S10; empty top third on S03. Good: calm paper slips. | F11, F17, F27 |
| 9 Recognise, diagnose, recover from errors | minor issues | S07 explains refusals well (but only after); S36's failure message "Couldn't place it here (...). Look around, then try again" with "Try again" is good; Ask Sturdza's refusal explains but does not redirect. | F1, F5 |
| 10 Help and documentation | problems | No help page or tutorial (by design); no Sturdza bio; no sources; no teacher page. | F2, F9, F21 |

## 2. AR-specific checks

| Check | Verdict | Notes | Findings |
|---|---|---|---|
| Tells how to scan and what it waits for | good | S08 "Move your phone slowly over the ground", S09 "Aim the ring... then tap Place here". Wording "floor/ground" vs "table" differs. | F17 |
| Feedback when tracking is lost | problems (needs a real test) | In Iasi has "Couldn't place it here (...)" + "Try again" (S36), but Anywhere has no shown tracking-lost state; the kit has no photo. | F4; kit-gaps |
| Safety and awareness of surroundings while walking | problems | A camera/compass screen with eyes down; the kit shows "Walking ~90 m away closes the camera" (good) but no warning text on S34. | F16 |
| Arm fatigue | problems (real test) | 20 to 40 min held up in Anywhere; no rest points. | F20 |
| One-thumb reach | problems | Gear top right; Menu, Edit, voice buttons small. Main actions at the bottom: good. | F19 |
| Legibility outdoors in sun | problems (real test) | Pale grey text on cream; pale quiz colours. | F7 |

## 3. Accessibility (WCAG 2.2 for a mobile app)

| Check | Verdict | Notes | Findings |
|---|---|---|---|
| Text size / reflow | problems | Interface text does not follow the system setting; no in-app size. | F8 |
| Contrast | problems | Pale grey secondary text, faded wrong answers, washed-out labels on S14d. | F7, F22 |
| Touch targets | problems | Voice toggle, Edit, Menu, gear are small. | F19 |
| Information given by colour alone | problems | Quiz right/wrong in colour and shading; Collect enabled/disabled; Warmer red / Colder blue (has words too: good). | F6, F7 |
| Captions/text for what is spoken | good | Cards show the full spoken text. Ask Sturdza's answer shown and spoken. Finale cards are read aloud and shown. | K6 |
| One-handed use | problems | Dial needs the phone flat; photo aiming; gear. | F16, F19 |
| Time limits | good | No time limits shown. | none |
| Other: screen-reader support (TalkBack) | not judged | The interface is drawn by a game engine; kit says nothing about TalkBack. | kit-gaps |

## 4. Education and entertainment

| Aspect | Verdict | Notes | Findings |
|---|---|---|---|
| Learning content clear and accurate-sounding | good, with a gap | P2, P7 remember facts (1834, 1835, Asachi, Costinescu, 1845, 1963); P4 wants sources and notes wording inconsistencies; Sturdza himself stays thin. | F2, F21 |
| Memorable | minor issues | The finale and the Then & Now print are memorable; the knowledge pages are not. | F11 |
| Reward and motivation loop | minor issues | Pieces, seals, points, the finale are good for P5, P1; a lost seal cannot be recovered; no "reason to return". | F10, F24, F28 |
| Pacing | problems | Opening cards drag (S11, S16); the walk between In Iasi stops is long; the finale rushes by after a long build-up (not tested on a phone). | F3, F11 |

## 5. End-to-end flow

| Stage | Verdict | Notes | Findings |
|---|---|---|---|
| Install / first launch | minor issues | Language first, then consent, then location prompt on S03; no explanation of what the app is. P1: the modes page does not say what the app is. | F5, F27 |
| Choosing a place and mode | minor issues | Only one open place; modes lack length; Ask locked. | F3, F13 |
| Start the experience | problems | Permission walls; exact-place wait; Adjust density. | F4, F5, F17 |
| Quest | minor issues | Riddle/guide duplication; map in Anywhere only; quiz no retry. | F10, F15 |
| Finale and photo | good | Strong. "Take a photo" only works if the academy is in view; a hint appears. | K2, K8 |
| Ask Sturdza | problems | Locked, then refuses the first question. | F1, F13 |
| Dead ends / loops | minor issues | S07b (no ARCore) is a dead end by design; "Start over" is destructive; every return passes S03. | F14 |
| Coming back | problems | Placement lost; no Continue. | F14 |

## 6. Scalability to the larger app (10 to 20 places)

| Part | Verdict | Notes |
|---|---|---|
| Places page (S03) | will break first | A vertical list with a "Suggested for you" card works for 3 places. With 10 to 20 it needs filtering, a map and "nearest" ordering; the distance and nearest-place logic breaks for users far away (P7). |
| Modes page (S05) | problems | Each place has the same three entries; "In Iasi" has no meaning for places that are not in Iași or have no AR spot; "Ask Sturdza" is one per place or global? Unknown. |
| Play menu (S20/S37) | minor issues | Fits, but toggles are per place (backdrop only at the academy); will need consistent rules. |
| Settings (S04) | minor issues | Two settings today; will need voice, text size, offline data, reset progress. |
| Progress (S21) | problems | "N of 4 pieces", "Score N of 400" is per mode and per place; with many places, a global progress or passport is needed. |
| Languages | minor issues | Two segment buttons "English / Română" work; with more languages a list is needed. |
| Cost | will need attention | Each place adds an AR model, voice files, an Ask corpus and a download; offline use unknown (P3 on roaming). |
