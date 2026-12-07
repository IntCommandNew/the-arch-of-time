# P5 Luca, 12, pupil: usability walkthrough (simulated)

**Persona:** Luca, 12. Plays Minecraft and Pokémon GO. Reads little and fast, taps first, reads later. Loves collecting and points. Bored by long narration.
**Language:** RO (switches to EN at task 7 to see if it is "cooler"; judged from `ui_en.md` text only).
**Mode / place:** Anywhere, at home on the floor. **Phone:** his parent's phone.
**Screens used:** the 15 common key screens + S09, S10, S14, S14d (Romanian). AR photos: none opened (text in `ar-moments.md` was enough). Needs-a-real-test items are marked.

---

## Task 1. First launch

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S01-language (text only) | "Alege limba", two entries | "Română, obviously." | Taps Română | -> S03 | yes | fine |
| S02-consent (text only) | "Ajuți la îmbunătățirea aplicației?" + a paragraph | "Wall of text. Parent's phone." | Taps the first button without reading ("Trimite datele de utilizare" or "Nu trimite", same weight) | -> S03 | yes (but a random choice, see P5-F9) | bored |
| S03-places | Big title, then a lot of empty space; one rose-coloured card "Academia Mihăileană" with "Sugerat pentru tine"; two greyed cards "În lucru" | "Only one is open. Why are two grey?" Taps the pink one. | Taps academy | -> S05 | yes | slightly let down: 2 of 3 locked |
| S04-settings | "Setări", Limba: English / Română (Română inked), Date de utilizare | Only opens it later, to switch to English | - | - | yes | ok |
| S05-modes-new | "The Arch of Time" (English title on RO screen), "În Iași", "Oriunde", "Întreabă-l pe Sturdza" (soft ink), "0 din 4 piese ale arcului" under each mode | "Pieces! 0 of 4. I want 4 of 4." "Oriunde" = home, I am on the floor. Ask Sturdza is greyed. | Taps Oriunde | -> permissions, S06 | yes. Pieces counter is a good hook. Lock reason ("Se deschide după ce termini...", `mode.ask.locked`) is in the texts, but I did not see it on the screen: unclear whether it shows. | curious, motivated |

Android permission dialogs (camera, precise location): Luca taps "While using the app" and "Precise" without reading; a parent beside him would hand over. Location for a mode that is not in the city is odd (the app says it is used for "where north is"); not visible on S05, only on the blocked screen.

## Task 2. Place the academy (Anywhere)

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S06-starting | Small card "Pornim camera" | "Loading." | waits | -> scan | yes | neutral |
| S09-scan-ground | Big yellow ring on floor; slip "Îndreaptă cercul spre locul dorit, apoi atinge „Așază aici”" and a big blue button | "Like Pokémon GO placing the Pokémon: tap the big button." Taps right away. | Taps "Așază aici" | -> S10, academy appears | yes. Floor scanning itself (S08, `scan.hint`: "Mișcă telefonul încet deasupra podelei") is not captured; needs a real test | excited |
| S10-adjust-move | Building appears (small); slip with ×1.0, "fără orientare încă", 0.00 m, four tabs, arrows, "Așază din nou / Transparent / Gata" | "Whoa. Too many buttons. What is 'Fațada spre fără orientare încă'?" Ignores it, pinches the building with two fingers to make it bigger (hint line is the only thing he half-reads), taps "Gata". | Pinch, then "Gata" | -> S11 | 1 yes, 2 partly (gestures only in the small hint line; tabs are visible), 3 no for the readouts, 4 yes (building changes) | playful, then impatient |

## Task 3. The quest

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S11-story-greeting-1 | Title "Bine ai venit, noule vizitator", ~90 words of text, voice starts by itself; "Oprește vocea" and "Continuă" | "Too long. Voice is talking. Skip." Taps "Oprește vocea" if the voice annoys him, else just "Continuă". Does not read. | "Continuă" | -> S11b | yes (button), 4 n/a | bored |
| S11b (text) | "Academia își păstrează secretele sub sigilii de ceară..." long again | Does not read. Sees "Găsește sigiliul". | Taps | -> S11c | yes | impatient |
| S11c-seal-to-find | Building, slip "Arcul, 0 din 4 piese găsite", "Sigiliul este la stânga ta (2.1 m)", a grey "Colectează" | "A seal! Like a Pokémon. Turn left." Turns around the floor. | Turns, taps "Colectează" when it lights up | -> S12 | 1 yes, 2 yes (greyed button ties to the aim), 3 yes, 4 yes ("N din 4"). Meter-based distance in a small room: needs a real test | thrilled |
| S12-secret-1 (text) | "Paraclisul academiei" a short paragraph | Reads two lines. "Cool, a secret." | "Continuă" | -> S13 | yes | mildly pleased |
| S13-riddle-1 | Title "Coloana stângă", "Un domn m-a înălțat în 1639...", voice reads it, "Deschide harta" | "A riddle. I do not know 'Trei Ierarhi'." Taps the big button. | "Deschide harta" | -> S14 | yes | challenged |
| S14-map | Engraved map, ~10 landmarks, "Acest loc valorează 100 puncte", greyed "Aici este?" | "Points! 100! Guess." Taps "Mănăstirea Trei Ierarhi"? He does not know it; the name "Colegiul Național" is his school's name type, so he taps school-like names first. | Taps landmarks | -> S14b/c: "Nu aici. Încă 2 încercări până la un indiciu." | 1 yes, 2 yes, 3 partly (riddle has to be read; map screen repeats it at top, good), 4 yes (-10 per miss is visible) | competitive, then annoyed |
| S14d-map-hint-circle | Gold circle, "Un indiciu: locul este în interiorul cercului auriu", now "60 puncte", two red crosses | "I lost 40 points. Whatever." Taps the nearest name in the circle. | taps; "Aici este?" | -> S14e found, 60 points -> S15 | yes. Points loss makes him want to do better next time | wants the points back |
| S15-piece-around (text) | "Îndreaptă centrul ecranului spre piesă (la 1.9 m)" | Same as the seal. Hunts it. | Collect | -> S16 | yes | happy, this is the fun bit |
| S16-knowledge-1 | "Mănăstirea Trei Ierarhi", ~70 words, "1 din 2", voice reading, "Mai departe" | Reads nothing, taps "Mai departe" twice. | taps | -> S17 | yes, but wasteful: quiz needs this text (see P5-F2) | bored |
| S17b-quiz-answered | Question, a/b/c, green right answer, one-line explanation, "Întrebarea 1 din 3", "Următoarea întrebare" | Guesses. First try: the answers are long sentences, he picks the one with "1834" copied from the question text. Right: green. | taps a/b/c | green/red + explanation | 1-4 yes. Instant feedback is good. | engaged (tests his luck) |
| S18 (text) | "2 din 3 corecte"; "Sigiliul acestui loc rămâne ascuns de data aceasta" if wrong | "I want the seal! Can I try again?" No retry offered in kit. | "Continuă" | -> S19 | no for goal "get seal": no way to retry (kit: not shown) | cheated |
| S21-progress | Arch emblem with one blue column, "1 din 4 piese găsite", "1 din 5 sigilii", "Scor 60 din 400", five seal circles, 4 stops | "Score! 60 of 400. Seals: 1 of 5. I want all five." | taps "Înapoi" | camera | yes. Best screen for a collector | motivated |
| S20-menu | "Oriunde", Progres, "Ascuns de obiecte reale", Setări, "Ieși din acest mod", "Înapoi la cameră" | Opens by accident when trying to find the score; closes. | "Înapoi la cameră" | camera | yes | ok |

He goes through stops 2 to 4 the same way (riddle -> map -> piece -> pages -> quiz). Stops 2 and 3 riddles are harder (Colegiul Național, "Replica arcului din Parcul Expoziției"); he reaches the 6-miss circle and maybe the 9-miss reveal (kit: "the place shown after 9") with 30-40 points. He does the 4 stops but with fading attention at the 3rd (about 10 minutes of reading cards in total).

**Finale (S24-finale-1, S25):** S24-finale-1 "Arcul se înalță din nou" + the 1845/1890/1963 years (text). Luca likes the pieces flying and the arch crumbling ("it is like TNT") but the 1963 line "Acolo unde stătea se află acum o stradă și un bloc" is read in a flat way. He taps "Mai departe" each time. S25-explore-done: big blue "Fă o fotografie „Atunci și acum”" tap-target; he is happy.

## Task 4. Who was Sturdza and why does the building matter

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S11 / S16 / finale | Sturdza is "domnul Moldovei" (greeting) and "founded" via "Mihail Sturdza a devenit domn, în august 1834" | "A prince. He made a school. School is gone. Now a road and an apartment block." That is all that stays. | - | - | partly: no single "who was he" page, only scattered lines | satisfied-ish |
| S21-progress, "Citește din nou" | Link to re-read each stop's pages | Does not use. | - | - | n/a | - |

## Task 5. Ask Sturdza

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S05b (text) | "Întreabă-l pe Sturdza" now open | "Unlocked! Like a reward." | Taps | -> S06, scan, S27 placing bust | yes | rewarded |
| S28-ask | Big marble bust, "Ține apăsat ca să întrebi", "Scrie o întrebare" | "Talk to a statue? Cool." Holds the button and says "Ce ai mâncat azi?" then, as a test, something silly. | Hold | S29, answer | yes. Microphone permission dialog first time. Voice recognition on a noisy home floor: needs a real test | delighted |
| S32-ask-answer | Question in italics, answer "Înscrisurile mele nu spun ce m-a îndemnat să înființez academia, așa că nu vreau să ghicesc." | He asked "De ce ai înființat academia?" and got "I do not know". "Boring. Useless." Tries a second question ("Câți ani ai?"). | "Pune-i altă întrebare" | - | 1-3 yes, 4 no: the answer is a refusal to a very natural question | disappointed |

## Task 6. Then & Now photo

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S25 -> S26-photo-preview | Print: engraving "1845-1890" over his photo "2026", "Reconstruită de tine, 6 decembrie 2026", "Salvată în galerie", "Trimite fotografia" | "A collectible card of my building!" Sends it to a friend on the parent's phone. | "Trimite fotografia" | Android share sheet (not in kit) | yes. The photo shows the building on a grey-blue background in the screenshot (real room in the real app) | proud |

## Task 7. Change language and voice

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S20-menu -> Setări (S04) | Language toggle "English / Română" | "Let me try English." | Taps English | whole app switches at once | 1 yes, 2 partly (path: Menu -> Setări, or gear on S03/S05, hidden behind two taps) | curious |
| EN text check (`ui_en.md`) | "Place here", "Collect", "Hold to ask", "The seal is behind you, to the right (2 m)", "Not quite.", "Every answer was right." | "Shorter words. Sounds more like a game." Sentences like "Aim the ring at the spot" read faster than the RO "Îndreaptă cercul spre locul dorit". RO stays heavier ("Mișcă telefonul încet deasupra podelei"). Voice would be English too. | stays on EN for a bit; Pokémon GO is in EN | - | yes | pleased: EN is "cooler" and shorter |
| Voice off/on | "Oprește vocea" / "Pornește vocea" on every card | Taps "Oprește vocea" on every long card (he does it again next card: the setting seems to be per card, see P5-F5), then taps "Pornește vocea" once to see if it still works. | taps | pause/resume that card | 1 yes, 2 yes, 3 yes, 4 partly (does not know if it stays off for later cards: kit says "on each card") | annoyed to repeat |

## Task 8. Leave and come back next day

Luca closes the app (no leave button used). Next day: opens, sees S03 again. Expects to continue at "2 din 4 piese" and a score. The kit says progress, pieces, seals and score are saved; **the placement is not**: he has to scan the floor and place the building again (S09/S10) each time. He expects the building "where I left it", not a new scan, but accepts it. He expects a reminder or "daily" thing (Pokémon GO). None in the kit. He does not know whether there is an "end" with a badge beyond the letter from the prince.

## Task 9. The larger app

S03: "La Balenă" and "Primul sediu al Universității" are grey, "În lucru". Luca expects: more buildings to collect "like Pokémon", maybe a badge for each place, and a total score across places. He would come back "if my friends play" or if a new place unlocks. He does not understand "La Balenă" and "Universitatea Veche" (history he does not know). He would not check back without a notification (none in the kit).

---

## Findings

### P5-F1. Opening cards are long; voice plus text, no way to skip
- Screen(s): S11-story-greeting-1, S11b, S16-knowledge-1, S13-riddle-1
- Persona: P5   Severity: 3   Effort: medium
- Heuristic(s): Recognition rather than recall (no), Aesthetic and minimalist design, flexibility and efficiency
- What happens: S11 is ~90 words ("Bine ai venit la Academia Mihăileană! Suntem în anul 1835, ..."), S16 ~70 words, followed by a second page; the voice reads it all aloud automatically. The only options are "Oprește vocea" and "Continuă"/"Mai departe".
- Why it matters: Luca skips everything. The game's emotional hook (a prince asks you to rebuild an arch) is lost before the first real action. At home, a 12-year-old also may not want a voice talking in a living room.
- Suggested fix: Cut the greeting to 2-3 short lines (hook + goal "find 4 pieces"); give a "Sari" or "Continuă" that works immediately; remember "voice off" across cards; show the long text only under "Citește mai mult".
- Needs a real test: yes (does the voice engage or annoy children?)

### P5-F2. Quiz depends on reading pages he skips
- Screen(s): S16-knowledge-1, S17b-quiz-answered
- Persona: P5   Severity: 3   Effort: medium
- Heuristic(s): Match between system and real world, User control
- What happens: He taps "Mai departe" through the 2 history pages, then gets 3 questions whose answers are in those pages ("Unde s-a deschis primul curs...", "În ce an a fost inaugurat localul propriu al academiei?"). He guesses. He gets a seal only if all 3 are right (S18: "Sigiliul acestui loc rămâne ascuns de data aceasta").
- Why it matters: he loses seals (the thing he wants) and learns nothing. Nothing tells him in advance that the questions come from the pages ("Răspunde la întrebări" is on the last page's button only).
- Suggested fix: Say before the pages: "Citește: urmează 3 întrebări; ai nevoie de toate pentru sigiliu." Let the pages stay visible during the quiz (a "Recitește" button), or offer one retry of the wrong question.
- Needs a real test: no

### P5-F3. No retry for the seal after a wrong answer
- Screen(s): S18-after-quiz (text), S21-progress
- Persona: P5   Severity: 2   Effort: small
- Heuristic(s): User control and freedom
- What happens: One wrong answer = "Sigiliul acestui loc rămâne ascuns de data aceasta"; the kit shows no "try again" (only "Ia-o de la capăt" for the whole mode, which deletes everything: S21c).
- Why it matters: a collector who sees "1 din 5 sigilii" and the empty circles wants to fill them; a full restart is far too heavy.
- Suggested fix: "Încearcă din nou" for the stop's quiz (score may drop, like map misses), or show a "Sigilii lipsă" retry on S21.
- Needs a real test: no

### P5-F4. Map guessing: points and hints are good, but the places are unknown to a 12-year-old
- Screen(s): S14-map, S14d-map-hint-circle
- Persona: P5   Severity: 2   Effort: medium
- Heuristic(s): Match between system and real world
- What happens: Riddle about "Mănăstirea Trei Ierarhi" is read at the top of the map; the map has ~10 names and the answer is one of them. After 3 misses the hint circle appears with "60 puncte". Luca does not know the places. He solves it by elimination and by tapping names that sound familiar ("Colegiul Național", "Gara Iași", "Palatul Culturii").
- Why it matters: it works as a game (points visible, -10 per miss, a gold circle) and is the most Pokémon-like part, but the riddle text mostly rewards local knowledge, not reading the clue. He would be frustrated at stop 3 and 4 (long riddles like "Pe bulevardul care urcă spre dealul Copoului...").
- Suggested fix: shorter riddles; allow a tap on a landmark label to show a one-line description ("mănăstire, 1639"); keep the circle hints.
- Needs a real test: yes (children's success rate at stops 3 and 4)

### P5-F5. Voice off is per card, not remembered
- Screen(s): S11, S13, S16, S17b ("Oprește vocea" repeated on every card)
- Persona: P5   Severity: 2   Effort: small
- Heuristic(s): Consistency, Efficiency of use
- What happens: `ar-moments.md` says each card has "Turn the voice off / on"; it does not say that the choice persists. A button on every card suggests per-card. Luca would tap it ~15 times.
- Why it matters: repeated friction for a user who wants silence; or he gives up and listens to 10 minutes of narration.
- Suggested fix: one global voice switch (S04 Settings and in the first card), remembered.
- Needs a real test: yes (kit does not state whether the setting persists)

### P5-F6. Adjust screen: too many controls and unclear readouts
- Screen(s): S10-adjust-move
- Persona: P5   Severity: 2   Effort: medium
- Heuristic(s): Aesthetic and minimalist design, Recognition rather than recall
- What happens: Four tabs, arrow buttons, "×1.0", "fără orientare încă / Fațada spre", "0.00 m / Înălțime", "Așază din nou", "Transparent", "Gata" in one card. The gesture instruction is a small line at the top.
- Why it matters: Luca pinches and taps "Gata" without understanding the rest. He never learns "Transparent". Fine for him: he gets the building up and running. The risk is a building placed too small or facing away.
- Suggested fix: default to a simple view (drag/pinch hint + "Gata"), put Turn/Height under "Mai multe"; give "fără orientare încă" a plain reason.
- Needs a real test: yes

### P5-F7. Scoring and progress screen: keep (praise)
- Screen(s): S05-modes-new, S21-progress, S14-map
- Persona: P5   Severity: 0   Effort: -
- Heuristic(s): Visibility of system status
- What happens: "0 din 4 piese ale arcului" on the modes page, the arch emblem with blue columns, five seal circles, "Scor 60 din 400" and "Acest loc valorează 100 puncte" give real collector goals.
- Why it matters: This is what makes a 12-year-old continue. Keep, and consider making the seals and score visible on the camera slip too (only "N din 4 piese găsite" is there, S11c).
- Needs a real test: no

### P5-F8. Ask Sturdza refuses a natural question
- Screen(s): S32-ask-answer
- Persona: P5   Severity: 3   Effort: medium
- Heuristic(s): Help users recognise and recover from errors, Match between system and real world
- What happens: Question "De ce ai înființat academia?" returns "Înscrisurile mele nu spun ce m-a îndemnat să înființez academia, așa că nu vreau să ghicesc. Poți să mă întrebi despre academie, despre oamenii ei sau despre locurile ei."
- Why it matters: the first thing a child asks is "why did you...?" or personal questions; a refusal in a flat tone feels like a bug. Luca would not ask a third question. The unlock reward becomes a letdown.
- Suggested fix: show 3 tappable example questions that work ("Cine a proiectat arcul?", "Când a fost demolată academia?") on S28; make refusals shorter and offer a related fact.
- Needs a real test: yes (real answers to child questions, speech recognition at home)

### P5-F9. Usage data question: both buttons the same weight, no default
- Screen(s): S02-consent (text), S04-settings
- Persona: P5   Severity: 1   Effort: small
- Heuristic(s): Error prevention
- What happens: "Ajuți la îmbunătățirea aplicației?" + paragraph, then "Trimite datele de utilizare" / "Nu trimite". Luca taps one without reading, on his parent's phone.
- Why it matters: a child decides about data on an adult's device. Small but real (privacy, plus the parent is not asked).
- Suggested fix: one short line, "Nu trimite" as the safe default; for under-16s consider no question at all.
- Needs a real test: no

### P5-F10. Placement is not saved between visits
- Screen(s): S09-scan-ground, S10-adjust-move (flow: "What happens when you come back")
- Persona: P5   Severity: 2   Effort: medium
- Heuristic(s): Flexibility and efficiency
- What happens: next day he must scan the floor and place and adjust again before continuing.
- Why it matters: a 2-minute chore with no story reward; for a child on the floor of a different room it is also a repeat of F6.
- Suggested fix: a "Așază acolo unde era" quick option using the last size and orientation; skip adjust screen on repeat.
- Needs a real test: yes

### P5-F11. English is shorter and sounds more game-like
- Screen(s): all (ui_en vs ui_ro)
- Persona: P5   Severity: 1   Effort: small
- Heuristic(s): Match between system and real world
- What happens: EN "Aim the ring at the spot, then tap "Place here"" vs RO "Îndreaptă cercul spre locul dorit, apoi atinge „Așază aici”". EN "Hold to ask" vs RO "Ține apăsat ca să întrebi". "Not quite." vs "Nu chiar.". The Romanian screen also mixes "The Arch of Time" (English) with Romanian text.
- Why it matters: a Romanian kid prefers EN because of games; but it shows the RO UI strings are longer. Not a defect; a hint to trim RO.
- Suggested fix: shorten RO strings: "Țintește cercul, apoi „Așază aici”"; same pass for the cards.
- Needs a real test: no

### P5-F12. Menu and settings are hard to find; "Ieși din acest mod" in a list with Progres
- Screen(s): S20-menu, S04-settings
- Persona: P5   Severity: 1   Effort: small
- Heuristic(s): Visibility of system status
- What happens: the language and "Setări" are reachable only through "Meniu" (camera) or the gear (S03, S05). In S20 "Ieși din acest mod" is the same size as "Progres".
- Why it matters: Luca opens it by mistake, finds the language switch by luck. Low risk because S22 asks for confirmation.
- Suggested fix: none urgent; maybe language flag on S05.
- Needs a real test: no

### P5-F13. "Atunci și acum" photo as a collectible: keep (praise)
- Screen(s): S25-explore-done, S26-photo-preview
- Persona: P5   Severity: 0   Effort: -
- What happens: the finished print (engraving above, his photo below, date, "Salvată în galerie", "Trimite fotografia") is the best end reward; shared immediately.
- Suggested fix: offer an optional name or avatar line ("Reconstruită de Luca"), and add "Atunci și acum" photos per stop.
- Needs a real test: no

### P5-F14. Places page empty top half and two locked places
- Screen(s): S03-places, S05-modes-new
- Persona: P5   Severity: 1   Effort: small
- Heuristic(s): Aesthetic and minimalist design
- What happens: the whole upper half of S03 and S05 is blank; the only open place is one pink card; two grey cards "În lucru". No reason to come back is shown, and no counter for "places collected".
- Why it matters: first impression of an unfinished app; but the roadmap hint ("În lucru") is understood.
- Suggested fix: use the space for the arch emblem or a teaser; show "3 locuri, 1 deschis" as a collection counter.
- Needs a real test: no

---

## Closing answers (Luca's voice)

- **Best moment:** finding the red wax seal behind me in the room and tapping "Colectează", and the score "60 din 400". Also the photo card.
- **Worst moment:** the first screen after "Continuă": a whole page of text and a man talking. Also asking Sturdza "why" and he says he does not know.
- **What I learned:** the Academia Mihăileană was a school in Iași made by prince Sturdza in 1835, there was an arch over the street (Strada Arcu), the arch was torn down in 1890 and the school in 1963, and there is a road and a block there now. I do not remember the names of Asachi or Freiwald. I remember "1845, 1890, 1963".
- **Fun?** The seals, pieces and the map points: yes. The reading: no.
- **Finish the quest?** Probably to stop 3, because of the arch hunting and score; stop 4 only if a friend is watching or competing.
- **Recommend?** To friends who like Pokémon GO or Minecraft, if the text were halved. Not to someone who dislikes reading. I would show it to my history teacher.
- **Expected but missing:** a character or avatar, badges ("medals") for each place, a leaderboard or friend comparison, sounds and music (kit says none), something to build myself (like Minecraft: place the pieces by hand, not auto-fly), daily rewards, and being able to see the building from inside.

## SUS (simulated, Luca)

| # | Statement | Score |
|---|---|---|
| 1 | I would like to use this frequently | 3 |
| 2 | Unnecessarily complex | 2 |
| 3 | Easy to use | 4 |
| 4 | Need technical support | 2 |
| 5 | Functions well integrated | 4 |
| 6 | Too much inconsistency | 2 |
| 7 | Most people would learn it quickly | 4 |
| 8 | Cumbersome | 3 |
| 9 | Felt confident | 3 |
| 10 | Needed to learn a lot first | 2 |

Odd items (score-1): 2+3+3+3+2 = 13. Even items (5-score): 3+3+3+2+3 = 14. Sum 27 x 2.5 = 67.5. This is a simulated score, not real user data.

SUS score: 67.5 (simulated)
