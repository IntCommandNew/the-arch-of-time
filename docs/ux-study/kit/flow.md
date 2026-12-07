# Flow map: every screen, what it does, where each button leads

Screen IDs match the files in `screens_en/<ID>.png` (English) and `screens_ro/<ID>.png` (Romanian). Phone: Android, portrait only. The
app's camera screens show the real camera image behind the interface: in the screenshots it is replaced by a
plain grey background (see `ar-moments.md` for real phone photos). The phone's status bar is not shown.

## The whole journey

```mermaid
flowchart TD
    A([First launch]) --> S01[S01 Choose your language]
    S01 --> S03[S03 Historic places]
    S03 -.first time only.-> S02[S02 Usage data question]
    S03 --> S05[S05 Modes page of the Academia Mihaileana]
    S03 -.gear.-> S04[S04 Settings]
    S05 -->|In Iasi| G[S34 / S35 Guide: walk to the place]
    S05 -->|Anywhere| ST[S06 Starting, permissions]
    S05 -->|Ask Sturdza, after a mode is completed| ST2[S06 Starting]
    ST --> SC[S08 / S09 Scan the ground, place]
    SC --> AD[S10 Adjust: move, turn, size, height]
    AD --> EX[Quest around the academy: S11 to S25]
    G --> CC[S36 Camera at the place]
    CC --> EX
    EX --> FIN[S24 Finale 1845, 1890, 1963]
    FIN --> PH[S26 Then and Now photo]
    ST2 --> SC2[Scan, place the bust: S27]
    SC2 --> ASK[S28 to S32 Ask Sturdza]
    EX -.Menu.-> M[S20 Play menu: progress, switches, settings, leave]
    M --> S05
```

## Start

| ID | Screen | What it shows | Actions and where they lead |
|---|---|---|---|
| S01-language | Choose your language | Only at the very first launch. App name, "Academia Mihăileană, Iași", the arch emblem, two entries: English, Română (each described in its own language). | Tap a language -> S03. It can be changed later in Settings. |
| S02-consent | Usage data question | Only once, over the places page, the first time it opens: "Help improve the app?", what is sent and what never is. | "Send usage data" or "Don't send" (same weight, no default) -> S03. Changeable in Settings. |
| S03-places | Historic places (first page at every launch) | Title, "Alexandru Ioan Cuza University of Iași", three places: Academia Mihăileană (open; on rose paper with "Suggested for you" and, on the phone, the distance), La Balenă and "The university's first home" (greyed, "In the works", can't be chosen). A gear at the top right. | Tap the academy -> S05. Gear -> S04. The page asks for location (Android dialog) to suggest the nearest place. |
| S04-settings | Settings | Language (English / Română side by side, current one inked), Usage data (Send / Don't send). | Tapping a language switches the whole app at once. "Back" -> where it was opened from. |
| S05-modes-new, S05b-modes-progress | Modes page ("The Arch of Time") | Three entries: **In Iași** (walk to the real places), **Anywhere** (place the academy on a table, in a room or in a park), each with an arch emblem and "N of 4 arch pieces"; **Ask Sturdza** (only after a mode is complete: before that it is soft ink and can't be chosen). Gear at the top right. "All places" at the foot. | In Iași -> location permission -> S34. Anywhere -> S06. Ask Sturdza -> S06 (bust). All places -> S03. |

## Starting the camera (Anywhere and Ask Sturdza)

| ID | Screen | What it shows | Actions |
|---|---|---|---|
| (Android) | System permission dialogs | Android asks: camera ("Allow The Arch of Time to take pictures and record video?") and location ("Precise" / "Approximate"; "While using the app" / "Only this time" / "Don't allow"). Both are required: the app can't start the camera without precise location. | Not shown as screenshots. |
| S06-starting | Starting the camera | A small card: "Starting the camera" + what it waits for ("Waiting for camera permission...", "Checking ARCore...", "Installing ..."). | Waits by itself. |
| S07-blocked-permissions | Permissions needed | If a permission was refused: why each is needed, "When asked, choose Precise". | "Try again" (asks again), "Open settings" (Android's app settings). |
| S07b-blocked-unsupported | AR not supported | The phone doesn't support ARCore. | No action (dead end, by design). |

## Placing the academy (Anywhere)

| ID | Screen | What it shows | Actions |
|---|---|---|---|
| S08-scan-searching | Scanning | "Move your phone slowly over the ground"; "Place here" disabled. A yellow ring appears on the floor once found (photo A01). | Move the phone. Menu -> S20 (no Progress while scanning). |
| S09-scan-ground | Ground found | "Aim the ring at the spot, then tap Place here"; "Place here" enabled. | Place here -> S10 (the academy appears at a small size on the spot). |
| S10-adjust-move, S10b-adjust-turn, S10c-adjust-size, S10d-adjust-height | Adjust | "Drag to move. Two fingers: twist to turn, pinch to resize"; readouts: size (×1.0), which way the front faces (on the phone e.g. "faces S"; the Editor showed "no heading yet"), height. Four tabs: **Move** (4 arrows), **Turn** (-10°, -1°, +1°, +10°; "Face south" for the real orientation), **Size** (slider up to the real building, "Default size", "Max size" = real size, "Hide base"), **Height** (down / up, "Street", "Base"). Bottom row: "Place again", "See-through" (a toggle: the academy becomes transparent to see what is behind), "Done". | Gestures on the camera view also work. Done -> S11. Place again -> S08. |

## The quest (Anywhere; In Iași the same cards appear at the real places)

| ID | Screen | What it shows | Actions |
|---|---|---|---|
| S11-story-greeting-1 | Story card: welcome | "Welcome, new visitor", spoken by Mihail Sturdza (recorded voice reads it aloud). | "Continue". "Turn the voice off" (pauses; "Turn the voice on" resumes). |
| S11b-story-greeting-2 | Story card: the seals | "The academy's seals": secrets under wax seals; the first appears near you. | "Find the seal" -> S11c. |
| S11c-seal-to-find | Camera with the slip | Slip: "The arch, 0 of 4 pieces found", a hint where the seal is ("The seal is ahead, slightly to the left (2.0 m)"), "Collect" disabled until the seal is in the centre of the screen, then the hint says "In sight: tap Collect" and Collect is enabled. A big red wax seal floats in the room (photo A04). | Collect -> S12. Edit -> S10. Menu -> S20. |
| S12-secret-1 | Secret card | "The academy's chapel", a secret of the academy, with the seal's image. | Continue -> S13. |
| S13-riddle-1 | Riddle card | "The left column", "Where is the next piece?", a riddle in the first person ("A prince raised me in 1639... Where am I?"). | "Open the map" -> S14. |
| S14-map ... S14e-map-found | Map of Iași (Anywhere only) | An engraved map of central Iași with landmarks (the real answer is one of many look-alike landmarks). "Tap the map where you think the place is. Drag to move, pinch to zoom", "This place is worth 100 points". A guess is a red ring (S14b) -> "Is it here?". A miss: a red cross, "Not here. 2 more tries before a hint." (S14c), -10 points per miss. After 3 misses a circle shows the area: "A hint: the place is inside the gold circle" (S14d; at most 60 points; a smaller circle after 6, the place shown after 9). Found (S14e): "Found: Trei Ierarhi Monastery", "60 points for this place". | Is it here? / Find its piece -> S15. Back -> the camera (the riddle can be reopened from the slip). |
| S15-piece-around | Camera: the piece | The arch piece (a stone column) floats near the user (photo A05); "Aim the centre of the screen at the piece (1.9 m away)". | Collect (when aimed) -> S16. |
| S16-knowledge-1, S16b-knowledge-2 | Knowledge pages | The place's history, 2 to 4 pages ("1 of 2"), read aloud. | Next; the last page: "Answer the questions" -> S17. |
| S17-quiz-question, S17b-quiz-answered, S17c-quiz-answered-2 | Quiz | 3 questions per stop, 3 answers each (a, b, c), read aloud. After a tap: right answer green, a wrong choice red, a short explanation. "Question 1 of 3". | "Next question"; after the third -> S18. |
| S18-after-quiz | Quiz result | "0 of 3 right": if every answer is right, a seal (and its secret) appears; otherwise "The seal of this place stays hidden this time". | Continue -> the next riddle (S19). |
| S19-next-riddle, S19b-explore-idle | Next riddle / the slip between steps | The slip's first line says what to do now; the main button does it ("Open the map"). | As above, 4 stops in total. |
| S20-menu | Play menu (from "Menu" on any camera slip) | Mode name and place; rows: Progress, "Hidden by real objects" (Off / On: real objects in front of the academy hide it, on phones with depth), Settings, Leave this mode. | "Back to the camera" closes it. Progress -> S21. Leave -> S22. |
| S21-progress, S21b-progress-complete | Your progress | The arch emblem (found pieces in blue), "N of 4 pieces found", "N of 5 seals", "Score N of 400" (Anywhere only), five seal circles, the four stops (a place stays "Not found yet" until found; the current one on rose paper), "Read again" for read pages. | Back; "Start over" -> S21c. |
| S21c-start-over-confirm | Start the quest over? | "Everything found in this mode is forgotten: pieces, seals and score." | Start over / Cancel. |
| S22-leave-confirm | Back to the modes? | "The academy is removed from here. Your progress stays saved." | "Back to the modes" -> S05 / "Stay". |

## The finale and the photo

| ID | Screen | What it shows | Actions |
|---|---|---|---|
| S23-secret-5 | The last secret | Found when all four stops are done. | Continue -> S24. |
| S24-finale-1 ... S24-finale-6 | Finale | Cards and big years over the camera: "The arch rises again" -> **1845** (the pieces rise and join the academy, photos A09, A10) -> **1890** (the arch is torn down) -> **1963** (the academy is demolished; "there is now a street and an apartment block") -> "The academy lives on" (final score) -> "A letter from the prince" (only if all five seals were found). Each read aloud. | Next ... Finish -> S25. |
| S25-explore-done | Quest complete | "The arch is rebuilt. Open your progress to read again or start over"; main button "Take a "Then & Now" photo". | Photo -> S26 (only if the academy is in view; otherwise a hint asks to turn to it). |
| S26-photo-preview | Then & Now print | A printed page: the engraved academy of 1845-1890 above, the user's photo of today ("Now") below, "Rebuilt by you, <date>", "The Arch of Time". Saved automatically to the gallery (Pictures/The Arch of Time). | "Share the photo" (Android share sheet), "Close". |

## Ask Sturdza (after a mode is complete)

| ID | Screen | What it shows | Actions |
|---|---|---|---|
| S27-ask-adjust | Placing the bust | Same scan / adjust steps, for a life-size marble bust of Mihail Sturdza on a pedestal ("Hide pedestal", "Life size"). | Done -> S28. |
| S28-ask | Ask | The bust (animated: he blinks, looks at you, nods when he starts speaking, his mouth follows his voice); "Ask Mihail Sturdza about the academy and its history"; "Hold to ask" (speak while holding; asks for microphone permission the first time). | Hold to ask -> S29. Type a question -> S30. Edit, Menu. |
| S29-ask-holding | Recording | The button turns rose: "Release to ask". | Release -> thinking -> answer. |
| S30-ask-typing, S30c-ask-empty, S30b-ask-typed | Typing | A text field, "Cancel", "Ask him" (the phone's keyboard opens). Sending empty: "Type your question first, then ask him". | Ask him -> S31. |
| S31-ask-thinking, S32-ask-answer, S32b-ask-answer-2 | Answer | The question in italics, "Sturdza is thinking...", then his answer as text, **spoken aloud in his voice** (in the question's language), "Turn the voice off". He answers only from the museum's sources; when they don't say, he says so (S32: "My records do not tell of my reasons..."). Answers take about 1 to 3 seconds (needs internet). | "Ask him another question", Hold / Type again. |
| S33-leave-ask | Leaving Ask Sturdza | "Back to the modes?" card. | As S22. |

## In Iași (at the real places)

| ID | Screen | What it shows | Actions |
|---|---|---|---|
| S34-guide-far | Guide to the academy | Camera off. Title "Where the academy stood", "Walk to the place where the academy stood, on Strada Arcu", a compass dial (N, E, S, W; works with the phone held flat, screen up; held otherwise, the dial says how to hold it), the distance ("170 m") and the direction ("ahead, slightly to the left"), "Your position (GPS) is precise to 5 m". | "Open the camera" (always available, even far away), Menu. |
| S34b-guide-here | Arrived | The dial: "Here", "Open the camera to see the academy". | Open the camera -> the camera locates the user precisely, then the academy appears at full size where it stood (photos A08, A13). |
| S35-guide-piece-far ... S35e-guide-piece-here | Guide to a piece | The riddle as the instruction (the user must work out the place; the guide still points to it). Far: distance + compass; close (under ~50 m): "It's close. Follow the dial", "Warmer" (red) / "Colder" (blue) + "to the north-east"; at the place: "Here", "Open the camera and look around for the piece". | Open the camera -> S36. |
| S36-city-camera-piece | Camera at a place | Before the content appears, the slip shows (not captured, text only): "Point the camera at the buildings and the street around you", then "Finding your exact place: 6 m and 14° (needs 3 m and 5°). Keep looking around", then "Placing the academy..." / the piece. If it fails: "Couldn't place it here (...). Look around, then try again" with "Try again". At the academy: "The academy stood here. Walk around it". | Collect, Menu. Walking ~90 m away closes the camera and returns to the guide. |
| S37-city-menu | Play menu, In Iași | As S20, with "Hidden by buildings" (Off / On: real buildings hide the academy). At the academy also "Backdrop" (Off / On: a box of grey pavement and sky hides today's street around the academy, photos A12, A13). | As S20. |
| S38-leave-city | Leaving In Iași | "Back to the modes?": "Your progress stays saved: you carry on from the same place next time." | As S22. |

## What happens when you come back

- The language, the usage-data answer and **all quest progress are saved** per mode (pieces, seals, score,
  pages read). The placement is **not** saved: in Anywhere you place the academy again at each visit (the quest
  continues where you left it).
- Every launch opens on the places page (S03); the modes page shows "N of 4 arch pieces" per mode.
- Ask Sturdza stays open once a mode has been completed.

## Things the app does not have (so a persona doesn't look for them)

- No account, no login, no in-app purchases, no ads. No tutorial video or help page (the slip's first line is the
  guidance). No offline map download. No accessibility settings of its own, and the interface text does not grow with the phone's
  text-size setting (the interface is drawn by the game engine; to be confirmed on a phone). No subtitles beyond the cards' text (the cards show the full
  text that is spoken). The two other places are "In the works".

## Index of the screenshots

Each ID exists as `screens_en/<ID>.png` and `screens_ro/<ID>.png`:

- `S01-language`
- `S02-consent`
- `S03-places`
- `S04-settings`
- `S05-modes-new`
- `S05b-modes-progress`
- `S06-starting`
- `S07-blocked-permissions`
- `S07b-blocked-unsupported`
- `S08-scan-searching`
- `S09-scan-ground`
- `S10-adjust-move`
- `S10b-adjust-turn`
- `S10c-adjust-size`
- `S10d-adjust-height`
- `S11-story-greeting-1`
- `S11b-story-greeting-2`
- `S11c-seal-to-find`
- `S12-secret-1`
- `S13-riddle-1`
- `S14-map`
- `S14b-map-guess`
- `S14c-map-miss`
- `S14d-map-hint-circle`
- `S14e-map-found`
- `S15-piece-around`
- `S16-knowledge-1`
- `S16b-knowledge-2`
- `S17-quiz-question`
- `S17b-quiz-answered`
- `S17c-quiz-answered-2`
- `S18-after-quiz`
- `S19-next-riddle`
- `S19b-explore-idle`
- `S20-menu`
- `S21-progress`
- `S21b-progress-complete`
- `S21c-start-over-confirm`
- `S22-leave-confirm`
- `S23-secret-5`
- `S24-finale-1`
- `S24-finale-2`
- `S24-finale-3`
- `S24-finale-4`
- `S24-finale-5`
- `S24-finale-6`
- `S25-explore-done`
- `S26-photo-preview`
- `S27-ask-adjust`
- `S28-ask`
- `S29-ask-holding`
- `S30-ask-typing`
- `S30b-ask-typed`
- `S30c-ask-empty`
- `S31-ask-thinking`
- `S32-ask-answer`
- `S32b-ask-answer-2`
- `S33-leave-ask`
- `S34-guide-far`
- `S34b-guide-here`
- `S35-guide-piece-far`
- `S35b-guide-piece-near`
- `S35c-guide-colder`
- `S35d-guide-warmer`
- `S35e-guide-piece-here`
- `S36-city-camera-piece`
- `S37-city-menu`
- `S38-leave-city`
