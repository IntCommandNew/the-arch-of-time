# Heuristic evaluation, run 2

Expert pass over the kit's screens (text from `kit/flow.md`, personas' findings, and the screenshots `S03-places` and `S10-adjust-move`). Verdicts: **good** / **minor** (minor issues) / **problems**. Links point to `findings.md`.

## 1. Nielsen's 10 heuristics

| Heuristic | Verdict | Where / why | Findings |
|---|---|---|---|
| 1 Visibility of system status | problems | Good: progress counters, "Continuă: oprirea 2 din 4", distance + Warmer/Colder. Weak: S36c wait, S08 scan, disabled "Open camera", silent seal loss after the second quiz miss, no message when tracking is lost (flow.md) | F8, F9, F18, F24 |
| 2 Match with the real world | minor | Period voice and wax seals fit; riddles assume Iași knowledge; "Fine controls", "Transparent cât timp reglezi" are jargon; tu/vă mismatch | F11, F13, F26 |
| 3 User control and freedom | minor | Back button rules are consistent, "Place again", "Back to the modes?" confirms. Ask Sturdza locked behind a whole mode | F4 |
| 4 Consistency and standards | good | One slip pattern, one big button, cross/arrow rules. Exception: three counters, switch states by shape | F20, F27 |
| 5 Error prevention | minor | Pre-permission card is good; refusing precise location blocks the mode; second quiz miss unannounced; Anywhere needs north | F8, F17 |
| 6 Recognition rather than recall | minor | Coach cards on first use, "?" on each slip. Unlabelled icons in Ask; pale inactive tabs | F19, F13 |
| 7 Flexibility and efficiency | problems | No short mode, no skip on long cards, free answer in In Iași but not a hint, no way to ask quietly at a glance | F3, F11, F15 |
| 8 Aesthetic and minimalist design | minor | Cards are calm and consistent; map rules card, long story pages, dead band at the top of S03/S05 | F10, F15, F28 |
| 9 Recognise, diagnose, recover from errors | minor | Map hints ladder, "Couldn't place it here... Try again" good; S07 recovery text good; quiz retry unspecific | F8 |
| 10 Help and documentation | minor | ? cards, About with "How AI is used". No sources on cards, no teacher help, Ask has no starter that the sources can answer | F1, F6, F21 |

## 2. AR-specific checks

| Check | Verdict | Notes | Findings |
|---|---|---|---|
| Telling the user how to scan and what the app waits for | good / minor | S08b three steps and moving drawing; tips after 10 s. No visual feedback of detected floor | F24 |
| Feedback when tracking is lost | problems (gap) | "The app shows no message of its own" (flow.md): the building may drift. Needs a real test | Kit gap KG-1 |
| Safety and awareness of surroundings while walking | minor | "Look up at crossings. The phone buzzes when you're close", camera off while guiding (good). The dial needs the phone flat; the camera at the place needs slow looking around | F12 |
| Arm fatigue | problems (real test) | Break advice only after a quiz; 30 min Anywhere; unknown time with the phone raised | F23 |
| One-thumb reachability | minor | Main controls on the bottom slip, good; gear top right; placement gestures need two fingers, with arrow alternatives | F16 |
| Legibility outdoors in sun | problems | Pale grey hints; paper-coloured slips are bright but secondary text fades | F2 |

## 3. Accessibility (WCAG 2.2 as applied to a mobile app)

| Check | Verdict | Notes | Findings |
|---|---|---|---|
| Text size (1.4.4) | problems | Ignores system font scale, no in-app size | F5 |
| Contrast (1.4.3 / 1.4.11) | problems | Pale hints, faded quiz options, grey inactive tabs, greyed places | F2 |
| Touch targets (2.5.8) | minor | Slip icon buttons are square and decent in S10; gear is small | F16 |
| Colour alone (1.4.1) | minor | Warmer/Colder have words (good); quiz has tags "Răspunsul corect/Alegerea ta" (good); switches rely on shape/colour | F20 |
| Captions / text for the spoken (1.2) | good | Cards show the full spoken text; Ask answers appear as text | Keep K7 |
| One-handed use (2.5.1/2.5.4) | minor | Bottom slip good; two-finger gestures have fine-control alternatives (S10e says so) | F16 |
| Time limits (2.2) | good | No timers; progress saved | n/a |

## 4. Education and entertainment

| Aspect | Verdict | Notes | Findings |
|---|---|---|---|
| Learning content clear and memorable | good / minor | Short pages, quiz with explanations; the dates and names are asked right after reading (F15). What P2, P3, P7 remember: chapel, fire brigade, the arch, 1963 demolition. Sources missing | F15, F21 |
| Reward loop (curiosity, challenge, collecting, finale) | good / minor | Seals, pieces, points, finale are well liked; the best reward (Ask Sturdza) is behind the longest gate; points punish a child on the map | F4, F10 |
| Pacing | problems | Slow start: welcome page, coach card, scan, adjust, story, seal, secret, riddle, map rules, map: the first real "play" comes after many cards (P1, P5). Finale rushes into the photo, fine | F15, F13 |

## 5. End-to-end flow

| Stage | Verdict | Notes | Findings |
|---|---|---|---|
| Install to first launch | good | Language, consent, places in three screens; heavy consent text | F29 |
| Choosing | minor | S05 honest, but In Iași length and locked Ask | F3, F4 |
| Starting AR | problems | Permissions (explained, but required), scan, Adjust (dense) | F13, F17, F24 |
| Quest | minor | Clear loop; map rules and quiz hidden penalty | F8, F10 |
| Finale and photo | good | Print saved, share easy | F31 |
| Ask Sturdza | problems | Second scan, then a dead-end first answer | F1, F14 |
| Coming back | minor | Progress saved, placement is not, every launch on S03 | F14 |
| Dead ends / loops | minor | "Show the answer" -> map app -> back to the guide (fine); S07b unsupported phones, by design | n/a |

## 6. Scalability to the larger app (10-20 places, more quests and languages)

What breaks first, in order:

| Area | Verdict | Why | Findings |
|---|---|---|---|
| Places page (S03) | problems | A vertical list of big cards with an empty band: with 10-20 places it needs sorting by distance, grouping (by faculty), search and a map; "Suggested for you" shows only the nearest; "În lucru" cards pile up | F7, F28 |
| Modes page (S05) | minor | Built for one place with two modes plus Ask; with several quests per place the three-entry page won't hold; the Ask lock logic is per place | F4 |
| Settings | good | Language list scales; usage data fine; voice global | n/a |
| Play menu | good | Per-mode switches fit (Hidden by buildings, Backdrop) | n/a |
| Progress (S21) | minor | Per-mode, per-place; no overview across places; score is for Anywhere only | F27 |
| Languages | minor | Voice and Ask answers in the question's language (good); each language needs recorded voices and screens | n/a |
| Identity | minor | University band on the places page (shared frame) is the right model; one emblem per place is still to design | `comparison.md` |
