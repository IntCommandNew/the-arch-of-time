# Flow map: every screen, what it does, where each button leads

Screen IDs match the files in `screens_en/<ID>.png` (English) and `screens_ro/<ID>.png` (Romanian). Phone: Android, portrait only. The
app's camera screens show the real camera image behind the interface: in the screenshots it is replaced by a
plain grey background (see `ar-moments.md` for photos and phone screens over a real room). The phone's status bar is not shown.

**Shared controls.** A **gear** at the top right of every screen opens Settings. On the camera screens the paper
**slip** at the bottom is the main control: its first line says what to do now, the big button does it, and small
square icon buttons sit beside it: a **pencil** (Edit: move the model again), **three lines** (Menu), a **?** (how
this screen works), a **keyboard** (Ask Sturdza: type a question). On story cards a **speaker** button turns the
voice off or on. A way out on the left is a **back arrow**; a **cross** on the right closes a card or menu. On / off
choices are **switches**.

## The whole journey

```mermaid
flowchart TD
    A([First launch]) --> S01[S01 Choose your language]
    S01 --> S03[S03 Historic places]
    S03 -.first time only.-> S02[S02 Usage data question]
    S03 --> S05[S05 Modes page of the Academia Mihaileana]
    S03 -.gear, any screen.-> S04[S04 Settings] --> S04b[S04b About the app]
    S05 -.Who was Sturdza?.-> S05c[S05c card]
    S05 -->|In Iasi| P1[Permission card, location] --> G[S34 / S35 Guide: walk to the place]
    S05 -->|Anywhere| P2[S06b Permission card] --> ST[S06 Starting]
    S05 -->|Ask Sturdza, after a mode is completed| P2
    ST --> CO[S08b How to place, first time] --> SC[S08 / S09 Scan the ground, tap the ring]
    SC --> AD[S10 Adjust: Options, Fine controls]
    AD --> EX[Quest around the academy: S11 to S25]
    G --> CC[S36 Camera at the place]
    CC --> EX
    EX --> FIN[S24 Finale 1845, 1890, 1963]
    FIN --> PH[S26 Then and Now photo]
    ST --> SC2[Scan, place the bust: S27]
    SC2 --> ASK[S28 to S32 Ask Sturdza]
    EX -.Menu.-> M[S20 Play menu: progress, switches, leave]
    M --> S05
```

## Start

| ID | Screen | What it shows | Actions and where they lead |
|---|---|---|---|
| S01-language | Choose your language | Only at the very first launch. App name ("The Arch of Time" / "Arcul timpului"), "Academia Mihăileană, Iași", the arch emblem, a list of two languages with flags: English, Română (the chosen one marked). | Choose, then "Continue" -> S03. It can be changed later in Settings. |
| S02-consent | Usage data question | Only once, over the places page, the first time it opens: "Help improve the app?", what is sent and what never is. | "Send usage data" or "Don't send" (same weight, no default) -> S03. Changeable in Settings. The phone's back button does nothing here (it needs an answer). |
| S03-places | Historic places (first page at every launch) | At the top the university's band (dark blue block, silver band with the university's emblem and "Alexandru Ioan Cuza University of Iași"); title "Historic places"; three places: Academia Mihăileană (open; a thick blue bar on its left, "Suggested for you" and, on the phone, the distance when under 50 km), La Balenă and "The university's first home" (greyed, "In the works", can't be chosen). | Tap the academy -> S05. Gear -> S04. The page asks for location (Android dialog, photo `phone/P01`) to suggest the nearest place. |
| S04-settings | Settings | Back arrow, the university's band; **Language** (the same list with flags), **Voice** (switch: "Read the story aloud, and Sturdza's answers. Remembered for next time."), **Usage data** (switch, with what it means), a row "About the app". | Choosing a language switches the whole app at once. Back arrow -> where it was opened from. About the app -> S04b. |
| S04b-about, S04c-about-more, S04d-about-end | About the app (one scrolling page; the three shots are its top, middle and end) | "The Arch of Time", version; **The project** (part of a larger project of the university, the University Museum's logo and contribution); **How AI is used** (the voices, the answers in Ask Sturdza, some 3D models and code; "Read it all online"); **Your data**; **Augmented reality** (Google Play Services for AR and three links to Google's pages); **Sources and licences** (map data, usage data service); the typefaces. Faded edges and a chevron show there is more above / below. | Links open the browser. Back arrow -> S04. |
| S05-modes-new, S05b-modes-progress | Modes page ("The Arch of Time") | Three entries: **In Iași** ("Walk to the real places where the academy's story happened. About 9 km on foot through central Iași, 2 to 3 hours. Uses the camera, GPS and mobile data."), **Anywhere** ("Place the academy on a table, in a room or in a park, then find the pieces of its arch around you. About 30 minutes, at a table or in a room."), each with an arch emblem and "N of 4 arch pieces" (or "Continue: stop 2 of 4", or "The arch is rebuilt"); **Ask Sturdza** (before a mode is complete: soft ink and "Opens once you finish one of the two modes above"). At the foot: "All places", "Who was Sturdza?". | In Iași -> a permission card (location) -> S34. Anywhere -> S06b. Ask Sturdza -> S06b (bust). All places -> S03. Who was Sturdza? -> S05c. |
| S05c-who-sturdza | Who was Mihail Sturdza? | A card: his dates (1795 to 1884), Prince of Moldavia 1834 to 1849, what he founded (the academy, the first military fire brigade), and that in this app he is the marble bust beside the academy whom you can ask once a mode is finished. | Cross -> S05. |

## Starting the camera (Anywhere and Ask Sturdza)

| ID | Screen | What it shows | Actions |
|---|---|---|---|
| S06b-permission-card | Before Android asks | Before Android's own questions, the app says why: the camera to place the academy, precise location to know which way is north; the app doesn't save or send camera images or the position. The first time, also Google's notice ("To power this session, Google will process sensor data..."). | "Learn more" (Google's page), "Continue" -> Android's dialogs, "Back" -> S05. |
| (Android) | System permission dialogs | Android asks: camera ("Allow The Arch of Time to take pictures and record video?") and location ("Precise" / "Approximate"; "While using the app" / "Only this time" / "Don't allow"; photo `phone/P01`). Both are required: the app can't start the camera without precise location. | Answer -> S06. |
| S06-starting | Starting the camera | A small card: "Starting the camera" + what it waits for ("Waiting for camera permission...", "Checking ARCore...", "Installing ..."). | Waits by itself. |
| S07-blocked-permissions | Permissions needed | If a permission was refused: why each is needed, "When asked, choose Precise". | "Try again" (asks again), "Open settings" (Android's app settings). |
| S07b-blocked-unsupported | AR not supported | The phone doesn't support ARCore. | No action (dead end, by design). |

## Placing the academy (Anywhere; the bust in Ask Sturdza the same way)

| ID | Screen | What it shows | Actions |
|---|---|---|---|
| S08b-coach-place | How to place the academy | **Only the first time** the camera opens (later from the ? on the slip): a card with a moving drawing (a phone, a floor grid, the ring) and three steps: "Point the camera at the floor or a table, a step or two ahead." "Move the phone slowly from side to side until a ring appears." "Tap the ring, or 'Place here'." Photo `phone/P02`. | "Start scanning" -> S08. |
| S08-scan-searching | Scanning | "Move your phone slowly over the floor, a table or the ground"; "Place here" greyed. After about 10 s without a floor, the line gives tips in turn ("More light helps the camera see the floor", "Plain or shiny floors are hard to see: try a rug or a table with a pattern", "Step back a little and aim a bit further ahead"). | Move the phone. ? -> the card again. Menu -> S20. |
| S09-scan-ground | Ground found | A yellow ring with a dot on the floor, with the outline of the academy's footprint (photo `phone/P04`); "Aim the ring at the spot, then tap the ring or 'Place here'"; "Place here" enabled. | Tap the ring or Place here -> S10e / S10f (the academy appears on the spot, at its usual table-top size). |
| S10e-gestures-coach | How to move the academy | **Only the first time** something is placed (later from the ? on the Adjust slip): drag with one finger to move it, turn two fingers around each other to turn it, spread / pinch to resize; "For small, exact steps, open Fine controls on the slip." Photo `phone/P05`. | Cross -> S10f. |
| S10f-adjust-options, S10g-adjust-folded | Adjust slip: Options | Two pages, **Options** and **Fine controls**. Options: "Show the base" (switch: the stone base under the academy) and "See-through while adjusting" (switch: the academy is transparent while adjusting, with its footprint outlined, to see what is behind; photos `phone/P06`, `P07`). Bottom row: "Place again", "Done", "?". A chevron at the top folds the slip down to a thin strip (S10g) to free the view. | Gestures on the camera view always work. Done -> S11. Place again -> S08. Chevron: fold / unfold. |
| S10-adjust-move, S10b-adjust-turn, S10c-adjust-size, S10d-adjust-height | Adjust slip: Fine controls | A line says what the model is now ("At its usual size, base on the ground"; on the phone e.g. "0.65 times its usual size, front towards the south-east, base on the ground"). Four tabs: **Move** (four arrows around a dial; the model's front drawn as an arrow), **Turn** (a compass rose, turn buttons left / right, "Face south" = how it really stood; N / E / W appear only outdoors once the camera knows where it is: "North appears here when you are outdoors..."), **Size** (a scale bar with - / +, marks ×0.25, ×1, ×5 = real size), **Height** (a ruler with the academy drawn on it, up / down, "On the ground"). Photos `phone/P08` to `P11`. | As above. |

## The quest (Anywhere; In Iași the same cards appear at the real places)

| ID | Screen | What it shows | Actions |
|---|---|---|---|
| S11-story-greeting-1 | Story card: welcome | "Welcome, new visitor", spoken by Mihail Sturdza (a recorded voice reads every card aloud). The first time, a small line: "The story is read aloud: headphones help. The voice can be turned off in Settings." | "Continue". Speaker button: voice off / on (the same choice as in Settings, remembered). |
| S11b-story-greeting-2 | Story card: the seals | "The academy's seals": secrets under wax seals; the first appears near you. | "Find the seal" -> S11c. |
| S11c-seal-to-find, S11d-collect-ready | Camera with the slip | Slip: "The arch, 0 of 4 pieces found", a hint where the seal is ("The seal is to your left (1.7 m)"), "Collect" greyed (S11c). A big red wax seal floats in the room (photos `phone/P13`, `P14`). When it is in the centre of the screen, it glows, the line says "In sight: tap 'Collect'" in blue and Collect turns dark blue (S11d). | Collect -> S12. Pencil -> S10. Menu -> S20. |
| S12-secret-1 | Secret card | "The academy's chapel", a secret of the academy, with the seal's image. | Continue -> S13. |
| S13-riddle-1 | Riddle card | "The left column", "Where is the next piece?", a riddle in the first person ("A prince raised me in 1639... Where am I?"). | "Open the map" -> S14h (first time) / S14. |
| S14h-map-help | How the map works | **Only the first time** the map opens (later from the ? on the map): moving and zooming (one finger, the + / - buttons, two fingers); a key: the academy's mark ("The academy stood here: use it to find your way on the map"), a tap = a ring, then "Is it here?"; a wrong try leaves an X and takes 10 off the place's 100 points, the first one also brings a written clue under the riddle; a circle after 3 wrong tries (at most 60 points), a smaller one after 6 (at most 30), the place shown after 9 (10 points). | Cross -> S14. |
| S14-map ... S14e-map-found | Map of Iași (Anywhere only) | The riddle above an engraved map of central Iași with landmarks (English names in English) and the academy's mark; + / - zoom buttons, a scale, a north arrow. "Tap the map where you think the place is. Drag to move, pinch to zoom", "This place is worth 100 points". A guess is a ring (S14b) -> "Is it here?". A miss (S14c): an X, "Not here. There is now a clue above the map", and the written clue appears under the riddle ("Look for a monastery near the Palace of Culture."). After 3 misses a circle shows the area: "Not here. The place is inside the marked circle" (S14d). Found (S14e): "Found: Trei Ierarhi Monastery", "60 points for this place". | Is it here? / Find its piece -> S15. Back arrow -> the camera (the riddle can be reopened from the slip). ? -> S14h. |
| S15-piece-around | Camera: the piece | The arch piece (a stone block) floats near the user, kept clear of walls (photos A05, `phone/P19`, `P20`); "Aim the centre of the screen at the piece (1.5 m away)". | Collect (when aimed) -> S16. |
| S16-knowledge-1, S16b-knowledge-2 | Knowledge pages | The place's history, 2 pages ("1 of 2"), read aloud. A small line: "You can lower the phone while you read or listen." | Next; the last page: "Answer the questions" -> S17. |
| S17-quiz-question, S17b-quiz-answered, S17c-quiz-answered-2 | Quiz | 3 questions per stop, 3 answers each (a, b, c), read aloud. After a tap: the right answer green and tagged "Right answer:", a wrong choice red and tagged "Your answer:", then "Right." / "Not quite." and a short explanation. "Question 1 of 3". | "Next question"; after the third -> S18. |
| S18-after-quiz, S18b-quiz-retry, S18c-quiz-perfect | Quiz result | Not all right (S18, "2 of 3 right"): "Not every answer was right. Try the questions once more: if they are all right, a seal will appear." -> "Try again" -> the same questions once more (S18b, answers shuffled again). All right (S18c, "3 of 3 right"): a seal appears near you; "A good moment for a break: lower the phone, your progress is saved." After a second miss the seal of this stop stays hidden. | Find the seal -> the seal and its secret -> the next riddle (S19). |
| S19-next-riddle, S19b-explore-idle | Next riddle / the slip between steps | The slip's first line says what to do now; the main button does it ("Open the map"). | As above, 4 stops in total. |
| S20-menu | Play menu (from the Menu button on any camera slip) | Mode name and place, a cross at the right; rows: Progress, "Hidden by real objects" (switch: "Walls, furniture or people in front cover what you placed, as if it really stood there"; on phones with depth), "Leave this mode". | Cross closes it. Progress -> S21. Leave -> S22. |
| S21-progress, S21b-progress-complete | Your progress | Back arrow; the arch emblem (found pieces in blue), "N of 4 pieces found", "N of 5 seals", "Score N of 400" (Anywhere only), five seal circles, the four stops (a place stays "Not found yet" until found; the current one with a thick blue bar), "Read again" for read pages; a small footnote explains the score and the seals. | Back arrow; "Start over" (at the foot) -> S21c. |
| S21c-start-over-confirm | Start the quest over? | "Everything found in this mode is forgotten: pieces, seals and score." | Start over / Cancel. |
| S22-leave-confirm | Back to the modes? | "The academy is removed from here. Your progress stays saved; next time you place the academy again." | "Back to the modes" -> S05 / "Stay". |

## The finale and the photo

| ID | Screen | What it shows | Actions |
|---|---|---|---|
| S23-secret-5 | The last secret | Found when all four stops are done. | Continue -> S24. |
| S24-finale-1 ... S24-finale-6 | Finale | Cards and big years over the camera: "The arch rises again" -> **1845** (the pieces rise and join the academy, photos A09, A10) -> **1890** (the arch is torn down) -> **1963** (the academy is demolished; "there is now a street and an apartment block") -> "The academy lives on" (final score) -> "A letter from the prince" (only if all five seals were found). Each read aloud. | Next ... Finish -> S25. |
| S25-explore-done | Quest complete | "The arch is rebuilt. In the Menu, Progress lets you read again or start over"; main button "Take a 'Then & Now' photo". | Photo -> S26 (only if the academy is in view; otherwise a hint asks to turn to it). |
| S26-photo-preview | Then & Now print | A printed page: the engraved academy of 1845-1890 above, the user's photo of today ("Now") below, "Rebuilt by you, <date>", "The Arch of Time". Saved automatically to the gallery (Pictures/The Arch of Time): "Saved to your gallery". | "Share the photo" (Android share sheet), cross. |

## Ask Sturdza (after a mode is complete)

| ID | Screen | What it shows | Actions |
|---|---|---|---|
| S27-ask-adjust, S27b-ask-height | Placing the bust | The same permission card, scan and Adjust slip, for a life-size marble bust of Mihail Sturdza on a pedestal: Options "Show the pedestal", "See-through while adjusting"; Fine controls as for the academy (Size up to "Life size"; Height draws the bust on its pedestal, S27b). Photos `phone/P27` to `P31`. | Done -> S28. |
| S28-ask | Ask | The bust (animated: he blinks, looks at you, turns his head, nods when he starts speaking, his mouth follows his voice); "Ask Mihail Sturdza about the academy and its history"; three example questions to tap ("What was the arch?", ...); "Hold to ask" (speak while holding; asks for microphone permission the first time), keyboard, pencil, menu. | Tap an example -> it is asked. Hold to ask -> S29. Keyboard -> S30. |
| S29-ask-holding | Recording | The button turns rose: "Release to ask". | Release -> thinking -> answer. |
| S30-ask-typing, S30c-ask-empty, S30b-ask-typed | Typing | "Type your question first, then ask him", a text field, "Cancel", "Ask him" (the phone's keyboard opens). Sending empty keeps the line as a reminder. | Ask him -> S31. |
| S31-ask-thinking, S32-ask-answer, S32b-ask-answer-2 | Answer | The question in italics, "Sturdza is thinking...", then his answer as text, **spoken aloud in his voice** (in the question's language), a speaker button. He answers only from the museum's sources; when they don't say, he says so and offers what he can tell (S32: "My records do not say why, but I can tell you when the academy's own building was opened. Shall I?"). Under it "Ask him another question" with new examples. Answers take a few seconds (needs internet). | Tap an example, hold or type again. |
| S33-leave-ask | Leaving Ask Sturdza | "Back to the modes?": "Mihail Sturdza's bust is removed from here." | As S22. |

## In Iași (at the real places)

| ID | Screen | What it shows | Actions |
|---|---|---|---|
| S34-guide-far | Guide to the academy | Camera off. Title "Where the academy stood", "Walk to the place where the academy stood, on Strada Arcu", a button "Open in a map app", "Walk towards it"; a compass dial (N, E, S, W; the needle works with the phone held flat, screen up), the distance ("170 m") and the direction ("ahead, slightly to the left"); "Look up at crossings. The phone buzzes when you're close."; "Your position (GPS) is precise to 5 m". The screen stays on while guiding. | "Open in a map app" -> the phone's map app with a pin on the place (photo `phone/P36`); coming back, the guide carries on. "Open the camera" (greyed until the place is near), Menu (photo `phone/P37`). |
| S34b-guide-here | Arrived | The phone buzzes; the dial: "Here", "Open the camera to see the academy". | Open the camera -> the camera locates the user precisely, then the academy appears at full size where it stood (photos A08, A13). |
| S35-guide-piece-far ... S35e-guide-piece-here, S35f-guide-answer-shown | Guide to a piece | The riddle as the instruction (the riddle card before it said: "The compass leads you there. Can you work out the place before you arrive? If not, the next page has a 'Show the answer' button."). A small button "Show the answer" (S35f: "The answer: Trei Ierarhi Monastery", no penalty; then "Open in a map app" too). Far: distance + compass; close (under ~50 m): "It's close. Follow the dial", "Warmer" (red) / "Colder" (blue) + "to the north-east", a buzz; at the place: "Here", "Open the camera and look around for the piece". | Open the camera -> S36. |
| S36-city-camera-piece, S36b-city-point, S36c-city-finding, S36d-city-finding-tip, S36e-city-placing | Camera at a place | Before the content appears, the slip says in turn: "Point the camera at the buildings and the street around you" (S36b), "Finding exactly where you are. Slowly look at the buildings around you" (S36c), "Almost there. Keep looking around" (after 20 s with "Tip: face a tall building or the end of the street", S36d), "Placing the piece..." (S36e). If it fails: "Couldn't place it here (...)" with "Try again". Then the piece (S36) or, at the academy, "The academy stood here. Walk around it". | Collect, Menu. Walking ~90 m away closes the camera and returns to the guide. |
| S37-city-menu | Play menu, In Iași | As S20, with "Hidden by buildings" (switch: today's buildings in front of the academy hide it). At the academy also "Backdrop" (switch: a box of grey pavement and sky hides today's street around the academy, photos A12, A13). | As S20. |
| S38-leave-city | Leaving In Iași | "Back to the modes?": "Your progress stays saved: you carry on from the same place next time." | As S22. |

## What happens when

| When | What the app does |
|---|---|
| The phone's **back button** (or back gesture) | Closes whatever is on top, exactly as its own back arrow / cross / Cancel would: a card, the map, progress, the menu, Settings, About, a confirmation. Not on a story card or quiz (read to its end) or the usage-data question (needs an answer). With nothing on top: on the places page or language page the app goes to the background; on the modes page -> the places page; while scanning or starting -> the modes page; while adjusting -> place again (or cancel the edit); during a quest or Ask Sturdza -> "Back to the modes?" (S22). |
| The **voice** is turned off | One choice for the whole app (the speaker button on a card and the switch in Settings are the same), remembered for next time. The text is always on the card. |
| **Tracking** is weak or lost (Anywhere) | The app shows no message of its own; the academy may drift until the camera finds its surroundings again (needs a real test). The pencil (Edit) or "Place again" lets the user place it again. |
| **Ask Sturdza** is chosen before a mode is complete | It can't be chosen; "Opens once you finish one of the two modes above". |
| The user **comes back** the next day | The language, the voice and usage-data choices and **all quest progress** are saved per mode (pieces, seals, score, pages read). The placement is **not** saved: in Anywhere you place the academy again (the how-to-place card doesn't show again; the ? brings it back), and the quest continues where it was ("Continue: stop 2 of 4" on the modes page, photo `phone/P25`). Every launch opens on the places page (S03). Ask Sturdza stays open once a mode has been completed. |
| No internet | Ask Sturdza can't answer; In Iași needs mobile data to find the exact place. The rest works offline. |

## Things the app does not have (so a persona doesn't look for them)

- No account, no login, no in-app purchases, no ads. No offline map download. The help is the ? card of each
  screen (placing, moving, the map), shown by itself the first time. No accessibility settings of its own: the
  interface text does not follow the phone's text-size setting and has no text-size choice. No subtitles beyond the
  cards' text (the cards show the full text that is spoken). No sound effects or music, only voices. The two other
  places are "In the works".

## Index of the screenshots

Each ID exists as `screens_en/<ID>.png` and `screens_ro/<ID>.png`:

- `S01-language`
- `S02-consent`
- `S03-places`
- `S04-settings`
- `S04b-about`
- `S04c-about-more`
- `S04d-about-end`
- `S05-modes-new`
- `S05b-modes-progress`
- `S05c-who-sturdza`
- `S06-starting`
- `S06b-permission-card`
- `S07-blocked-permissions`
- `S07b-blocked-unsupported`
- `S08-scan-searching`
- `S08b-coach-place`
- `S09-scan-ground`
- `S10-adjust-move`
- `S10b-adjust-turn`
- `S10c-adjust-size`
- `S10d-adjust-height`
- `S10e-gestures-coach`
- `S10f-adjust-options`
- `S10g-adjust-folded`
- `S11-story-greeting-1`
- `S11b-story-greeting-2`
- `S11c-seal-to-find`
- `S11d-collect-ready`
- `S12-secret-1`
- `S13-riddle-1`
- `S14-map`
- `S14b-map-guess`
- `S14c-map-miss`
- `S14d-map-hint-circle`
- `S14e-map-found`
- `S14h-map-help`
- `S15-piece-around`
- `S16-knowledge-1`
- `S16b-knowledge-2`
- `S17-quiz-question`
- `S17b-quiz-answered`
- `S17c-quiz-answered-2`
- `S18-after-quiz`
- `S18b-quiz-retry`
- `S18c-quiz-perfect`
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
- `S27b-ask-height`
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
- `S35f-guide-answer-shown`
- `S36-city-camera-piece`
- `S36b-city-point`
- `S36c-city-finding`
- `S36d-city-finding-tip`
- `S36e-city-placing`
- `S37-city-menu`
- `S38-leave-city`
