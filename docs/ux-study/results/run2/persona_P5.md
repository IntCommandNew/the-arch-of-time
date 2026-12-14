# P5 - Luca, 12, pupil (RO, switches to EN once) - Anywhere, at home on the floor, parent's phone

Sources used: flow.md, ar-moments.md, quest_ro, ui_ro, ui_en (read once), 21 RO screens (16 key + 5 extras). No AR photos or phone frames opened; AR feel is judged from text only. Simulated persona, not a real child.

## Task 1 - First launch

| Screen | Sees | Thinks | Does | Result | CW (1/2/3/4) | Feeling |
|---|---|---|---|---|---|---|
| S01-language (text only) | Two flags | "Romana, ok" | Taps Română, Continuă | -> S03 | y/y/y/y | Calm |
| S02-consent (text only) | Long text, two same-weight buttons | "Nu citesc. Parintele decide" | Taps whichever is closer ("Nu trimite") | -> S03 | y/y/n: the child cannot judge it, but that is by design/n: no progress cue | Bored |
| S03-places | Beige page, big title "Locuri istorice", a big blank gap, then "Academia Mihăileană" with blue bar; two greyed places | "Unde e jocul? Doar unul se poate apasa" | Taps Academia | -> S05 | y/y/y/y | OK |
| S05-modes-new | Two same-looking rows with arch pictures, lots of grey text; "0 din 4 piese ale arcului" in blue | "Piese de colectat, cool. In Iasi = 9 km, nu. Oriunde = 30 min, la mine acasa" | Taps Oriunde | -> permission card (S06b) | y/y/y/y (the "pieces" counter hooks him) | Interested |
| S06b + Android (text only) | Card about why camera/location | "Iar text. Dau Continua si Permite" (parent's phone, he allows everything) | Continua, Allow | -> S06 | y/y/y/y | Impatient |

Does he know what the app is about? Only "build a school with an arch from pieces". He does not read "Who was Sturdza?" (small grey button, S05 foot).

## Task 2 - Place and adjust

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S08b-coach-place | Card with drawing and 3 steps; big blue "Începe scanarea" | "Desenul e destul. Start" | Taps the button without reading | -> S08 | y/y/y/y; the drawing carries it | OK |
| S08/S09 (text) | Line "Mișcă telefonul încet..." | "Unde e cercul? Floor is plain laminate" | Waves phone fast, then slowly | After ~10 s tips ("Podelele uniforme sau lucioase se văd greu: încearcă un covor...") | y/y/y/n: nothing shows progress during scanning (needs a real test) | Impatient |
| S10f-adjust-options | A big (see-through) building, slip with two switches "Arată baza", "Transparent cât timp reglezi", buttons "Așază din nou" / "Gata" | "Ce-s astea? Gata!" | Taps Gata at once (never moves, turns, or sizes it) | -> S11 | y/y/y/y | Eager |
| S10-adjust-move (Fine controls) | Four arrow buttons and a compass dial; the tabs "Mută / Rotește / Mărime / Înălțime" are small grey words | "Cu degetul e mai simplu" | Pinches/drags on the model (gesture card S10e, text only: he skips it) | Probably works; kit shows no motion | y/n: "Reglaje fine" is a grey heading, not a button-looking thing/y/y | Neutral |

Wanted: to make the building big like in Minecraft. Pinch-to-resize is only in a card he skips; a "tap to make it bigger" would hook him (needs a real test whether he finds pinch by himself).

## Task 3 - The quest

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S11-story-greeting-1 | Wall of text (8 lines), voice reads it; button "Continuă" | "Prea lung. Skip." | Taps Continuă right away (voice cut? unknown: I don't know if tapping Continuă stops the voice) | -> S11b | y/y/n: he has no idea what he must do yet/n | Bored |
| S11b (text) "Sigiliile academiei" | More text | "Iar..." | "Găsește sigiliul" | -> S11c | y/y/y/y | Bored |
| S11c-seal-to-find | Building; slip: "Arcul / 0 din 4 piese găsite", "Îndreaptă centrul ecranului spre sigiliu (la 1.5 m)", grey "Colectează" | "Ooo, o comoara. Unde e?" Turns around the room | Turns phone until it glows, taps Colectează | -> S12 "Paraclisul academiei" | y/y/y/y; this is the first fun moment | Excited |
| S12-secret-1 (text) | A history card about a chapel | Reads half of one line | Continuă | -> S13 | y/y/n/n | Bored |
| S13-riddle-1 | Riddle: "Un domn m-a înălțat în 1639 ... Unde sunt?"; button "Deschide harta" | "Nu stiu. Harta, tap tap" | Opens the map | -> S14h first time | y/y/n: no clue what "1639 piatră sculptată ca o dantelă" means/y | Lost |
| S14h-map-help | Big card, 6 items, symbols; points rules | "Nu citesc. X." Closes it (cross) | -> S14 | y/y/n: he misses that wrong tries cost 10 points each | Impatient |
| S14c-map-miss | Real map of Iași, names; "Nu aici. Deasupra hărții ai acum un indiciu." "Acest loc valorează 90 de puncte"; clue "Caută o mănăstire aproape de Palatul Culturii." | "Puncte! Pierd puncte? Atunci o iau cu grija." Hunts with the clue, taps next to "Palatul Culturii" | "Mănăstirea Trei Ierarhi" label right there, Aici este? | Found, 90 or so points | y/y/y/y; points and clue work well, he likes it | Engaged |
| S15-piece-around (text) | "Îndreaptă centrul ecranului spre piesă (la 1.5 m)" | Turns around, taps | Collect | -> S16 | y/y/y/y | Excited |
| S16-knowledge-1 | Dense page about 1834, Epitropia, mitropolitul Veniamin | "Nume lungi. Nu." Taps Mai departe twice | -> quiz | y/y/n: he sees the quiz is next, and he must read to answer | Annoyed |
| S17b-quiz-answered | Q "Unde s-a deschis primul curs...", right answer green "Răspuns corect: La Mănăstirea Trei Ierarhi" | Guesses a/b/c fast; one is wrong | Next | Green/red feedback | y/y/y/y. He gets 2 of 3 on first try most probably | Competitive |
| S18-after-quiz | "2 din 3 corecte": "Nu toate răspunsurile au fost corecte. Mai încearcă o dată..." "Încearcă din nou" | "Aaa. Trebuie sa citesc ca sa iau sigiliul. OK." | Tries again, reads now (as he wants the seal) | Second try; if all right a seal appears | y/y/y/y; the retry is clear, a good motivator | Determined |
| S19 / S20-menu / S21-progress | Menu has "Progres", switch "Ascuns de obiecte reale", "Ieși din acest mod". Progress shows 5 seal circles, "Scor 60 din 400", stops 1..4, "Negăsită încă" | "Colectie! 2 din 5 sigilii. Vreau toate." Likes the score | Opens Progress | Clear | y/y/y/y; a real keep: seals and score drive him | Motivated |
| S24-finale-1..6 | "Arcul se înalță din nou", years 1845/1890/1963 | If he gets here: loves the pieces rising | Taps Mai departe | I don't know how long the 6 cards are; 4 stops are about 30 min in total, a lot for him | y/y/y/y | Pleased |

Where he gives up: likely after stop 2 (the second 2-page history + quiz, around min 15 to 20). Realistic: parent says "continue", and he goes on to the finale for the pieces. I carry on as if helped.

## Task 4 - Who was Sturdza

S05c is behind the small grey "Cine a fost Sturdza?" button (text only; flow). He would not go there. He learns about Sturdza from the card sources: "domn al Moldovei", opening the academy, fire brigade (S12 secret "Pompierii domnului" appears with seal 2: fireman = he likes this). What he remembers: "A prince with a moustache who made a school and the first pompieri; the school was demolished; an arch." The 1835/1845/1890/1963 dates would be mixed up.

## Task 5 - Ask Sturdza

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S28-ask | Marble bust (cool), 3 chips ("Ce era arcul?"), big blue "Ține apăsat ca să întrebi" with mic | "E ca Siri. Ii pun o intrebare dementa." | Holds the button: "Ești mai tare ca Pokémon?" (asked by voice; or types) | I don't know what the answer looks like for an off-topic question (kit gap; only S32 shows one "not in records" answer) | y/y/y/y | Excited |
| S32-ask-answer | "De ce ai înființat academia?" -> "Registrele mele nu spun de ce, dar vă pot spune când a fost inaugurat localul propriu al academiei. Doriți?" and chips | "Nu a raspuns!! Prea politicos. De ce zice 'vă'?" Taps a chip because easy | Taps "Când a fost inaugurat..." | Another answer, spoken | y/y/n/y: the "Doriți?" has no yes button: he must type "da" or tap a chip | Disappointed |

## Task 6 - Then & Now photo

S25-explore-done: big blue button "Fă o fotografie „Atunci și acum”" (y/y/y/y, easy to see). S26-photo-preview: engraved old building above, his own model below, "2026", "Reconstruită de tine, 14 decembrie 2026", "Salvată în galerie", "Trimite fotografia". He is pleased and shares it with friends. But the "now" photo is a grey/blue background with a 3D model, not a real room (editor shot; real result needs a real test). The wording "Atunci și acum" is clear to him.

## Task 7 - Language and voice

Gear on every screen (top right) -> S04-settings: "Limba" with flags, switch "Vocea" (on = blue), "Date de utilizare" off. Easy. He tries English "to see if it's cooler": ui_en shows "The Arch of Time", "Anywhere", "Place here"; the story text stays long. Voice is the same Sturdza voice in a different language (kit: spoken in the question's language). He sees no difference in coolness; mentions the mode names in English are "more normal" ("Anywhere"). He turns voice off in 3 taps (gear, switch, back) and on again, y/y/y/y. Note: the speaker button on each card does the same thing: good.

## Task 8 - Come back next day

He expects: the building still on the floor, pieces and score where they were. Kit: progress is saved ("Continuă: oprirea 2 din 4"), but the placement is NOT saved; he has to scan and place again ("data viitoare așezi din nou academia"). He starts at S03 every time (flow). He would be annoyed to place it again but ok it's fast. Also he expects a daily reward/streak: none.

## Task 9 - The larger app

S03: "La Balenă" and "Primul sediu al Universității" are greyed, "În lucru" (in the works). He doesn't know either place, they sound like school stuff ("revolta studenților din 1987"). What he expects: new levels like Pokémon routes. Would he come back? Only if told by a friend or class; no notification, no "notify me", no teaser. Probably no.

## Findings

### P5-F1. Walls of text before any action
- Screen(s): S11-story-greeting-1, S11b, S12-secret-1, S16-knowledge-1, S16b, S13-riddle-1
- Persona: P5   Severity (Nielsen 0 none,1 cosmetic,2 minor,3 major,4 catastrophe): 3   Effort guess: medium
- Heuristic(s): aesthetic and minimalist design, match with the user's world
- What happens: S11 greeting has about 8 lines ("Bine ai venit la Academia Mihăileană! Suntem în anul 1835..."); stop pages are 6 to 8 lines of dates and names; the voice reads all of it. A 12-year-old taps "Continuă"/"Mai departe" without reading.
- Why it matters: he skips the content, then can't solve riddles or quiz, and then he sees the quiz as a punishment. The learning goal fails for this user.
- Suggested fix: 2-line cards with a "Read more" for the rest; one fun fact per card; lines like "Find the red seal" first, story after collecting.
- Needs a real test: yes

### P5-F2. Riddle 1 is too hard to start with
- Screen(s): S13-riddle-1, S14c-map-miss
- Persona: P5   Severity: 3   Effort: medium
- Heuristic(s): match system and real world, error prevention
- What happens: "Un domn m-a înălțat în 1639 și mi-a îmbrăcat zidurile în piatră sculptată ca o dantelă..." needs knowledge of Iași that a child at home (maybe not even from Iași) doesn't have. The written clue only comes after a wrong try, and it costs 10 points.
- Why it matters: first wrong try is "forced"; he feels punished before knowing the rules (he closed S14h unread).
- Suggested fix: first clue free and visible at once for the first stop, or a "Hint" button that costs nothing for stop 1; pre-select the right region.
- Needs a real test: yes

### P5-F3. Help cards are skipped (map rules, gestures, placing)
- Screen(s): S14h-map-help, S10e-gestures-coach, S08b-coach-place
- Persona: P5   Severity: 2   Effort: small
- Heuristic(s): help and documentation, recognition rather than recall
- What happens: S14h has 6 lines of rules including "scade 10 din cele 100 de puncte". He closes it. Pinch/turn gestures are only in a card.
- Why it matters: loses points by surprise; never learns he can resize the academy (his best "toy").
- Suggested fix: 3 icons only, no text; show a pulsing "pinch" hand on the model the first time.
- Needs a real test: yes

### P5-F4. Adjust step looks like a settings screen
- Screen(s): S10f-adjust-options, S10-adjust-move
- Persona: P5   Severity: 2   Effort: small
- Heuristic(s): visibility of system status, recognition
- What happens: "Opțiuni"/"Reglaje fine" are grey, switches have unclear names ("Transparent cât timp reglezi"). He presses "Gata" at once; the academy can be tiny or on top of his shoes (a mistake he finds only after).
- Why it matters: placement may be poor and he doesn't know it can be changed (pencil icon later).
- Suggested fix: after placing, a short "Looks good? Make it bigger / Done" prompt.
- Needs a real test: yes

### P5-F5. Ask Sturdza ignores a playful question; "Doriți?" is a dead end
- Screen(s): S32-ask-answer, S28-ask
- Persona: P5   Severity: 2   Effort: small
- Heuristic(s): flexibility, match with user's world
- What happens: his answer "Registrele mele nu spun de ce, dar vă pot spune când a fost inaugurat localul propriu al academiei. Doriți?" has no "Da" button; he needs to type or tap a chip. Formal "vă/Doriți" sounds old to a child.
- Why it matters: first impression of the "magic" bust fizzles; he leaves Ask after 1 or 2 tries.
- Suggested fix: a "Da" button after offers; one-line answers; "tu" form for children.
- Needs a real test: yes (the quality of the real answers)

### P5-F6. Placement is lost the next day
- Screen(s): S22-leave-confirm, S05b-modes-progress (flow)
- Persona: P5   Severity: 1   Effort: large
- Heuristic(s): visibility of system status, user control
- What happens: "data viitoare așezi din nou academia".
- Why it matters: small annoyance; with the card not shown again it is quick.
- Suggested fix: keep it, but tell "Place again" on the modes page.
- Needs a real test: no

### P5-F7. Larger app has no hook to return
- Screen(s): S03-places
- Persona: P5   Severity: 1   Effort: medium
- Heuristic(s): visibility of system status
- What happens: two greyed places "În lucru", no teaser picture, no "tell me".
- Why it matters: no retention for kids; a collection (badge per place) would.
- Suggested fix: show a silhouette/badge per place and a count.
- Needs a real test: no

### P5-F8. Camera scanning gives no feedback while he waves the phone
- Screen(s): S08-scan-searching (text), S09
- Persona: P5   Severity: 2   Effort: small
- Heuristic(s): visibility of system status
- What happens: only a line and a grey "Așază aici"; tips come after ~10 s; floors "uniforme sau lucioase" fail.
- Why it matters: a laminate floor at home may block him on step 1; he gives up fast.
- Suggested fix: show dots on detected surface; suggest "try the table or a rug" from the start.
- Needs a real test: yes

### P5-F9. Heavy consent and about text for a child
- Screen(s): S02-consent, S06b-permission-card
- Persona: P5   Severity: 1   Effort: small
- Heuristic(s): consistency, aesthetic design
- What happens: long text; two same-weight buttons; he picks one randomly or asks parent.
- Why it matters: a data choice made by chance on a parent's phone.
- Suggested fix: short text; default "Don't send"; ask a parent in one line.
- Needs a real test: no

### P5-F10. Keep: seals, pieces, points and retry
- Screen(s): S11c-seal-to-find, S14c-map-miss, S18-after-quiz, S21-progress, S25
- Persona: P5   Severity: 0   Effort: -
- Heuristic(s): feedback, motivation
- What happens: the red wax seal that glows, "Colectează", the stone piece to find, "Scor 60 din 400", five seal circles, "2 din 3 corecte ... va apărea un sigiliu", and the "Atunci și acum" print make it a collecting game.
- Why it matters: this is what keeps a Pokémon GO kid.
- Suggested fix: add small rewards (sound/vibration on collect, a badge on S25).
- Needs a real test: yes (how AR collecting feels)

### P5-F11. Who was Sturdza is hidden; voice/English gives no extra
- Screen(s): S05-modes-new, S05c
- Persona: P5   Severity: 1   Effort: small
- Heuristic(s): visibility
- What happens: "Cine a fost Sturdza?" is a grey outlined button at the foot; he never opens it. English UI ("Anywhere", "Place here") is not "cooler", the story is as long.
- Why it matters: he doesn't know who the narrator is.
- Suggested fix: show a face of Sturdza on the first story card with one line "I was the prince who founded this school".
- Needs a real test: no

## Answers in my own voice

- Best moment: the red seal glowing in the room, then the "Colectează" tap. Also "2 din 5 sigilii".
- Worst moment: S11 and S16, text and voice that go on and on; and the riddle I didn't understand.
- Did I learn? A bit: a prince, Sturdza, made a school in 1835, there was an arch, it was torn down. Pompierii were the funny one. I can't say the dates.
- Fun? Half. The collecting is fun, the reading is school. I'd finish only because of the points/seals; I'd not finish alone if I fail the quiz twice (seal stays hidden: S18 retry).
- Recommend? To a friend who likes treasure hunts, if the texts were short. Not to someone who only plays shooters.
- Expected and missing (vs Pokémon GO/Minecraft): sound and music (the app has only the voice), rewards/animations when I find a piece, a character to dress or collect, a friends/score list, making the building huge and walking inside it (in Anywhere it is table size), short missions of 3 minutes.

## SUS (simulated, as Luca)

| # | Statement | Score |
|---|---|---|
| 1 | I would like to use this frequently | 3 |
| 2 | Unnecessarily complex | 2 |
| 3 | Easy to use | 3 |
| 4 | Would need a technical person's support | 3 |
| 5 | Functions well integrated | 4 |
| 6 | Too much inconsistency | 2 |
| 7 | Most people would learn quickly | 3 |
| 8 | Very cumbersome | 2 |
| 9 | Felt very confident | 3 |
| 10 | Needed to learn a lot first | 3 |

Contributions: odd (score-1): 2+2+3+2+2 = 11; even (5-score): 3+2+3+3+2 = 13; total 24 x 2.5 = 60. (Simulated; not a real measurement.)

**SUS (simulated): 60.0**
