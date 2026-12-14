# P7 Andrei, 27, software developer (RO, Anywhere, small room, evening light, flagship phone)

Simulated persona. Kit-only evidence; AR feel is marked "needs a real test". Voice/motion/sound not simulated (kit limit). I am from Iasi but live in Cluj, so In Iasi is not usable for me today; I know Iasi's places (Trei Ierarhi, Copou, Palatul Culturii), which helps the map.

## Walkthrough

CW = cognitive walkthrough (1 right effect tried / 2 action noticed / 3 action linked to goal / 4 progress seen).

### Task 1: First launch
| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S01-language (flow only) | Two flags | RO, fine | Choose Romana, Continue | -> S03 | 1-4 yes | Neutral |
| S03-places | Big title, then a large empty gap, then Academia card with blue bar; two greyed "In lucru" | Why the dead space at top? Greyed ones are filler for a pitch | Tap Academia | S05 (S02 consent appears first time over this page, not in a screenshot I opened) | 1 yes, 2 yes, 3 yes, 4 n/a | Curious |
| S02-consent (flow only) | Usage-data question, equal buttons | Appears over places page, before I know the app. Fine, "Nu trimite" | Decline | S03 | yes | Neutral |
| S05-modes-new | Two modes, "Oriunde" and "In Iasi", each "0 din 4 piese ale arcului"; Ask Sturdza greyed with "Se deschide dupa ce termini unul dintre cele doua moduri" | In Iasi = 9 km, 2-3 h, not from Cluj. Oriunde = 30 min, ok. Locked Sturdza = a reward, fine. Both modes use the same emblem, no hint which one I'm suggested | Tap Oriunde | S06b permission card | 1 yes, 2 yes, 3 yes, 4 n/a | Fine |
| S06b / Android | (flow) Camera + precise location, "nu salveaza si nu trimite" | Why does a tabletop thing need precise location? Answer: north. Reasonable, but I'd decline GPS indoors | Allow | S06 | 1 yes, 3 weak: location for a room feels odd; refusal = hard block (S07) | Wary |

### Task 2: Place and adjust
| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S08b-coach-place | Card with drawing and 3 steps; "Incepe scanarea". Behind it the slip already shows "Aseaza aici" (dimmed) | OK clear. Two buttons that both seem to start things | "Incepe scanarea" | S08 scan | yes x4 | Good |
| S08/S09 scan, ring | "Muta telefonul incet..." then yellow ring | Small room, evening light: tips about light and a patterned table help | Tap ring | Placed, S10e coach first time | 1 yes; needs real test for tracking in dim room | Patient |
| S10f-adjust-options | Model see-through with footprint; two switches; "Gata"; chevron | Two tabs "Optiuni / Reglaje fine" with grey inactive tab label that looks disabled. Switch "Transparent cat timp reglezi" ok | Toggle | - | 2 partly: inactive tab low contrast | Neutral |
| S10-adjust-move | Slip with arrows + compass dial takes ~half the screen; model mostly hidden behind it | I'm nudging a model I can't see. Must fold the slip (chevron) every time. Gestures on the view do work | Use gestures instead | Fine, gestures documented in S10e | 2 no for Fine controls (hidden result); 4 no | Annoyed |

### Task 3: Quest
| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S11-story-greeting-1 | Long dense paragraph, speaker button, "Continua" | Wall of text; the voice reads it, ok. Note it is formal/old-fashioned tone but addresses me "tu" | Continue | S11b | yes | Mild |
| S11c-seal-to-find | Slip "0 din 4 piese gasite", "Indreapta centrul ecranului spre sigiliu (la 1.5 m)", "Colecteaza" greyed | Title says pieces, but I'm hunting a seal: the counter is about pieces, the task about a seal. Greyed Collect with no reason beyond the line | Turn around | S11d collect | 1 yes, 3 partly | Ok |
| S12-secret-1 | (flow) Secret card | Nice reward | Continue | S13 | yes | Pleased |
| S13-riddle-1 | "Coloana stanga" - riddle, "Deschide harta" | I know it: Trei Ierarhi. Nicely done | Open map | S14h first time | yes | Pleased |
| S14h-map-help | Modal over the map explaining X, circles, points | Gamified scoring, 100 points. A lot of rules before I have tried once; "Dupa 3 / dupa 6 / dupa 9" | Close | S14 | 3 weak: points mean nothing to me yet | Meh |
| S14c-map-miss | Engraved map, written clue appears, X far bottom right, "Acest loc valoreaza 90 de puncte", "Aici este?" greyed | Map is small-scale; labels clear. Misses cost points but a clue is free: OK. Greyed button after a miss until I tap again, fine | Tap Trei Ierarhi, "Aici este?" | Found, piece appears (S15) | yes x4 | Satisfied |
| S15 / S16-knowledge-1 | Piece in room; history page, 1 din 2, long paragraph, speaker | History is dense (names Veniamin, Asachi); read-aloud fine | Next | S16b | yes | Ok |
| S17b-quiz-answered | Right answer in green "Raspuns corect:", others greyed, explanation, "Urmatoarea intrebare" | Clear feedback, good | Answer, next | S18 | yes | Good |
| S18-after-quiz | "2 din 3 corecte ... Mai incearca o data intrebarile: daca toate sunt corecte, va aparea un sigiliu" | Retry once; after second miss no seal ever (flow). I can't see which one I missed; same questions reshuffled = I'll just guess by elimination | Try again | S18b | 1 yes; 4 no: no info what was wrong, no way to see "correct" once seal is lost | Irritated |
| S20-menu / S21-progress | Menu: Progres, switch, "Iesi din acest mod". Progress: emblem, "Scor 60 din 400", seals, stops, footnote | Good overview. "Scor 60" for stop 1 after one miss. Score in 400 shows I lost points but gives no way to retry. Stops 3-4 say "Negasita inca" (names hidden: good) | Read | Back | yes | Ok |
| S24-finale-1 -> S25-explore-done | "Arcul se inalta din nou" ... years 1845/1890/1963, then "Fa o fotografie 'Atunci si acum'" | Finale is the payoff; wording on 1963 sad and honest. Years carry it | Next to the end | S25 | yes | Moved |

### Task 4: Who was Sturdza
`S05c-who-sturdza` (flow description + ui_ro): 1795-1884, domn 1834-1849, academy, fire brigade, "in this app he is the bust beside the academy". It exists only on the modes page via "Cine a fost Sturdza?" and is 3 short paragraphs; I would find it. Quest cards mention him rarely. "De ce e important academia" is answered mostly by the finale legacy text.

### Task 5: Ask Sturdza
| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S28-ask | Bust, three chips (one with a typo-looking "Cand a fost terminat arcul?" = missing "ul"), mic button "Tine apasat ca sa intrebi", keyboard, pencil, menu | Slick. Bust placing needed (S27) again: re-scan to get here, one more chore | Type "De ce ai infiintat academia?" (my real question) | S31 thinking | 1-3 yes (keyboard icon unlabelled but familiar) | Curious |
| S32-ask-answer | "Registrele mele nu spun de ce, dar va pot spune cand a fost inaugurat localul propriu al academiei. Doriti?" with a new chip | He didn't answer the one obvious question. Also "va... Doriti?" is formal plural vs "ai" elsewhere. Honest refusal, but a dead end for the main "why" | Tap the chip | (kit shows S32b) | 4 no | Disappointed |

### Task 6: Photo
`S26-photo-preview`: print of 1845-1890 engraving above, my photo below, "2026 / Reconstruita de tine, 14 decembrie 2026", "Salvata in galerie", "Trimite fotografia". Good. My "now" photo shows the model on a plain background, since the room is only grey in the kit: needs a real test for how the photo looks with my real room. Heading "Atunci si acum" with "Atunci" at 1845-1890 only; no 1963 state. Keep: auto-saved to gallery.

### Task 7: Language and voice
S04-settings: Limba with flags, Vocea switch (on), Date de utilizare (off), About. Straightforward, all in one place; whole app switches at once. Voice switch described as also being the card speaker button. Nothing unclear. Does narration voice in the other language exist? ("Vocea lui nu vorbeste inca aceasta limba": voiceNoLanguage in ui_ro). I don't know what happens in one language with the other's voice: kit gap.

### Task 8: Come back next day
I'd expect my progress and my placement. Flow says progress saved ("Continua: oprirea 2 din 4") but the placement is NOT saved: scan and place again. As a developer that is understandable (AR anchors), but I'd be annoyed by redoing it in the same room; the how-to card won't reappear. Also app always opens on places page, an extra tap.

### Task 9: Larger app
S03 shows "La Balena" (the 1987 student revolt landmark) and "Primul sediu": both "In lucru", no dates, no "notify me". I'd be curious about La Balena, would come back if told when it's ready; no way to subscribe is a gap (kit shows none).

## Findings

### P7-F1. Fine controls hide the model while adjusting
- Screen(s): S10-adjust-move, S10b, S10c, S10d
- Persona: P7   Severity: 3   Effort: small
- Heuristic(s): Visibility of system status, Flexibility
- What happens: the open slip covers about half of the screen; with the model near the screen bottom, "Muta" arrows move something that is mostly behind the slip. Folding via the chevron (S10g) is a separate extra tap that is not announced.
- Why it matters: a small-room user fine-tuning position/size sees no effect; this is where tech-savvy users spend time.
- Suggested fix: auto-shrink the slip while a Fine control is held, or show a floating mini preview; or auto-fold to a thin strip after 3 s idle.
- Needs a real test: yes

### P7-F2. Quiz retry gives no feedback on which answer was wrong; seal lost after 2nd miss
- Screen(s): S18-after-quiz, S18b-quiz-retry
- Persona: P7   Severity: 2   Effort: medium
- Heuristic(s): Error prevention, Help users recover
- What happens: "2 din 3 corecte ... Mai incearca o data intrebarile". Which was wrong isn't named; questions come back reshuffled, so guessing by elimination works.
- Why it matters: it rewards guessing instead of reading; losing the seal for good ("Sigiliul acestui loc ramane ascuns") feels punishing with no catch-up.
- Suggested fix: on retry mark the questions missed ("Intrebarea 2"), and offer re-reading the page; or never lock seals.
- Needs a real test: no

### P7-F3. Ask Sturdza dodges the most obvious question
- Screen(s): S32-ask-answer
- Persona: P7   Severity: 3   Effort: medium
- Heuristic(s): Match with real world, Help and documentation
- What happens: to "De ce ai infiintat academia?" the reply is "Registrele mele nu spun de ce, dar va pot spune cand a fost inaugurat localul propriu al academiei. Doriti?" The offered alternative is unrelated to the question.
- Why it matters: the reward feature fails on the first natural "why"; honest, but the user leaves empty-handed. Chips (S28) show only how/when questions, steering away from "why".
- Suggested fix: add museum material for "why" (reform, schools, Sturdza's reasons) or provide a short stock answer; offer a related fact about the same topic, not a random date.
- Needs a real test: yes (more questions)

### P7-F4. Register mismatch: tu vs. formal plural
- Screen(s): S32-ask-answer vs S11-story-greeting-1
- Persona: P7   Severity: 1   Effort: small
- Heuristic(s): Consistency and standards
- What happens: story addresses "Bine ai venit... Iti voi da", but Sturdza's answer says "va pot spune... Doriti?".
- Why it matters: breaks the narrator voice; I notice such things.
- Suggested fix: pick one (tu) for the narrator and the AI prompt.
- Needs a real test: no

### P7-F5. Placement not saved; redo scan every session and again for Ask Sturdza
- Screen(s): S22-leave-confirm, flow "comes back", S27
- Persona: P7   Severity: 2   Effort: large
- Heuristic(s): Efficiency of use, Recognition rather than recall
- What happens: "data viitoare asezi din nou academia" and the bust needs a second scan and adjust.
- Why it matters: repeated friction in a small room; the how-to card won't help on the second time (flow).
- Suggested fix: remember last size/heading; "Place at same size" default; skip coaching but pre-select last settings; let Ask Sturdza reuse the academy spot (bust beside academy).
- Needs a real test: yes

### P7-F6. Map help shown before any use, with scoring rules in one block
- Screen(s): S14h-map-help
- Persona: P7   Severity: 1   Effort: small
- Heuristic(s): Minimalist design
- What happens: six legend rows, "100 de puncte", 3/6/9 tries, all at once before the first guess.
- Why it matters: I'd skip it and learn from S14c; the score stays unexplained until the footnote (S21).
- Suggested fix: show only move/tap rows first; explain points after the first miss (S14c already does a clue).
- Needs a real test: no

### P7-F7. Counter says pieces while the task is a seal
- Screen(s): S11c-seal-to-find
- Persona: P7   Severity: 1   Effort: small
- Heuristic(s): Match system and real world
- What happens: slip headline "Arcul, 0 din 4 piese gasite" while the line asks to aim at the seal ("sigiliu (la 1.5 m)"); the greyed "Colecteaza" offers no reason.
- Why it matters: mild confusion at the very first task.
- Suggested fix: show the headline "Sigiliul" or add "Sigiliu: 0 din 5" next to pieces.
- Needs a real test: no

### P7-F8. Dead top of places and modes pages; greyed Sturdza and "In lucru"
- Screen(s): S03-places, S05-modes-new
- Persona: P7   Severity: 1   Effort: small
- Heuristic(s): Aesthetic and minimalist design
- What happens: ~200 px of empty space under the title on both pages; two of three places greyed and not tappable, no date, no notify.
- Why it matters: the first page tells me 2/3 of the product doesn't exist; there is nothing to do with that info.
- Suggested fix: use the gap for a one-line pitch ("O poveste in AR despre prima casa a universitatii"), add "Anunta-ma" for the other places.
- Needs a real test: no

### P7-F9. Precise location demanded for an indoor tabletop mode
- Screen(s): S06b-permission-card, S07-blocked-permissions
- Persona: P7   Severity: 2   Effort: medium
- Heuristic(s): Match system and real world, User control
- What happens: "Locatia precisa, ca sa stie unde e nordul"; refusing blocks the mode (S07). I would hesitate in my apartment.
- Why it matters: a privacy-minded developer may refuse and leave; "Face south" in Turn shows north is optional indoors (S10b "Nordul apare aici cand esti afara").
- Suggested fix: make location optional in Anywhere (no compass lock), ask only if the user chooses to orient.
- Needs a real test: no

### P7-F10. Unlabelled icon buttons, grey inactive tabs
- Screen(s): S28-ask, S10f-adjust-options
- Persona: P7   Severity: 1   Effort: small
- Heuristic(s): Recognition rather than recall
- What happens: keyboard, pencil and menu icons have no labels (the pencil = "move again" is not guessable); inactive tabs ("Reglaje fine") look disabled.
- Why it matters: slower discovery; the keyboard route is the one I use.
- Suggested fix: tooltip/label the pencil ("Muta") and give tabs a clear tab look.
- Needs a real test: no

### P7-F11. Keep: tutorials, map, quiz feedback and photo
- Screen(s): S08b-coach-place, S14c-map-miss, S17b-quiz-answered, S26-photo-preview
- Persona: P7   Severity: 0   Effort: -
- What works: placing card (3 steps), the map with the free written clue and the points shown, quiz feedback with an explanation, and a keepsake photo saved automatically; clean Romanian, S04 settings simple.
- Needs a real test: no

### P7-F12. Kit gaps (I don't know what happens now)
- Screen(s): S01, S02 (not opened), lighting in small room
- Persona: P7
- I don't know what happens: with weak tracking in dim evening light (AR; needs a real test), when the Romanian voice is unavailable, how the 1963 state looks in a room.

## Voice questions
- Best moment: guessing Trei Ierarhi from the riddle, then the green quiz feedback and the finale with years. 
- Worst: Ask Sturdza not answering "why", and the slip hiding the model while I adjust.
- Learned / remember: the academy was opened in 1835 near Biserica Talpalari; Sturdza prince 1834-1849; arch by Costinescu proposed by Asachi, finished 1845, demolished 1890; building demolished 1963 (now a street and a block); the UAIC descends from it. I would remember the street name Arcu.
- Fun? Yes, 20 minutes' worth, reading-heavy. I would finish; I'd recommend it to a history-minded friend or a student in Iasi, less to a casual gamer (lots of text).
- Expected but missing: skip/speed for the voice, search, a way to review quiz errors, notification for new places, share to socials directly (has share sheet), leaderboard (has score but nobody to compare with), offline, dark mode; In Iasi from Cluj: a "preview" mode of the real site.

## SUS (simulated, P7)
1 use frequently 2; 2 unnecessarily complex 2; 3 easy to use 4; 4 need support 1; 5 functions integrated 4; 6 too inconsistent 3; 7 learn quickly 4; 8 cumbersome 2; 9 confident 4; 10 lots to learn first 1.
Odd: (1+3+3+3+3)=13; even: (3+4+2+3+4)=16; (13+16)*2.5 = 72.5.

**SUS (simulated): 72.5**
