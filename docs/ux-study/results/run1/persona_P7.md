# P7 Andrei: simulated usability walkthrough of The Arch of Time (Romanian, Anywhere mode)

**Persona:** Andrei, 27, software developer, born in Iași, now living in Cluj (about 350 km from the academy's site). Tech-savvy. Notices bugs and inconsistencies and compares everything with apps he knows (IKEA Place, Pokémon GO, Google Maps/Lens, Google Arts & Culture). Small flat, little floor space.
**Language:** RO (`quest_ro.md`, `ui_ro.md`, `screens_ro/`). **Mode and place:** Anywhere, indoors, small room, evening light. **Phone:** recent Android flagship (the app is Android only; assumed).
**Method:** Kit text + flow map, the 19 key screens once each, `ar-moments.md` as text (no AR photos opened). AR-dependent points are marked "needs a real test".
**What he knows beforehand:** he is from Iași, so Trei Ierarhi, Colegiul Național, Parcul Expoziției and the University Palace are easy for him. He has only vague knowledge of Sturdza and the academy. He has heard "the one that was demolished" (the 1963 demolition).

CW = cognitive walkthrough: 1 tries the right effect, 2 notices the action, 3 connects action to goal, 4 sees progress.

---

## Task 1. First launch

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S01-language (kit text only) | App name, "Alege limba", English / Română | "My phone is in Romanian; why ask?" Not important. | Taps Română | S03 | yes | neutral |
| S02-consent (kit text) | "Ajuți la îmbunătățirea aplicației?", "Trimite" / "Nu trimite" of equal weight, "Niciodată locul în care ești, ce îl întrebi pe Sturdza sau ce vede camera" | As a dev he likes the plain explanation. | Taps "Trimite datele de utilizare" | S03 | yes | respected |
| S03-places | Title "Locuri istorice"; the academy on rose paper, "Sugerat pentru tine"; two greyed "În lucru". Top third of the screen is empty. | "Reconstruiește-i arcul și vezi-o ridicându-se din nou" is a clear one-liner. The Android location prompt came before I knew why. I'm in Cluj, so "suggested" is odd. | Taps the academy | S05 | yes | clear, slightly puzzled |
| S04-settings (checked in task 7) | Language and usage data, both as two-button switches | Tidy. | - | - | yes | fine |
| S05-modes-new | Title "The Arch of Time" (English) on an RO screen; "În Iași", "Oriunde", "Întreabă-l pe Sturdza"; "0 din 4 piese ale arcului" | "În Iași is out. I'm in Cluj, so Oriunde." Ask Sturdza looks faint but its description reads like a normal option. | Taps "Oriunde" | S06, Android camera + precise location prompts | yes | decided, a bit annoyed by the location demand |

## Task 2. Place the academy (Anywhere)

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| Android prompts / S06-starting | Camera, then location ("Exactă" per app text) | "Why GPS indoors to put a model on a table?" The "north" reason only appears on the blocked screen, after a refusal. He grants "Precise" reluctantly (a refusal would give S07). | Allows | S08/S09 | no (CW1: reason not shown up front) | suspicious |
| S09-scan-ground | Grey view, large yellow ring with a dot; "Îndreaptă cercul spre locul dorit, apoi atinge „Așază aici”" | The scan text says "podelea" (floor); the mode text said "masă" (table). In a tiny flat, floor is the worst place. Table or desk? He tries the desk. | Aims at the desk, taps "Așază aici" | S10 | yes (CW2) / no (CW3: floor vs table) | OK, slight doubt |
| S10-adjust-move | Model with yellow footprint; slip: "Trage ca să muți. Cu două degete: rotește ca să întorci, apropie-le ca să micșorezi"; readouts "×1.0 / Fațada spre / Înălțime"; tabs Mută/Rotește/Mărime/Înălțime; "Așază din nou", "Transparent", "Gata" | The gesture hint is good. The slip covers about a third of the view, so the front of the model hides behind it in a small room. "Transparent" doesn't show whether it is on. The arrows ↑↓ are unlabelled (forward/back?). "fără orientare încă" is shown in the Editor build. | Pinches to table size, drags, taps "Gata" | S11 | yes | competent; grumbles |

## Task 3. The quest

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S11-story-greeting-1 | "Bine ai venit, noule vizitator", Sturdza as narrator, long text, "Oprește vocea" and "Continuă". The voice autoplays. | It's evening and I have neighbours. "Aici, în casele lui Petrache Cazimir" is wrong; I'm in Cluj. Will "Oprește vocea" stay off on the next card? Unknown. | Taps "Oprește vocea", then "Continuă" | next card | yes | irritated by the autoplay |
| S11b (text) | "Academia își păstrează secretele sub sigilii de ceară... Răspunde corect la toate întrebările... un sigiliu va apărea" | He is warned that one mistake means no seal. | "Găsește sigiliul" | S11c | yes | fair warning |
| S11c-seal-to-find | Slip "Arcul, 0 din 4 piese găsite", "Sigiliul este la stânga ta (2.1 m)", grey "Colectează" | A seal 2 m away in a 3 m room may sit inside a wall or the neighbour's flat. Disabled Collect with a reason is fine. | Turns, centres the seal, taps Collect | S12 | yes (CW4: feedback on aiming is described only; needs a real test) | a bit playful |
| S12 / S13-riddle-1 | "Paraclisul academiei" secret; riddle "Coloana stângă": "Un domn m-a înălțat în 1639..." and "Deschide harta" | "Easy, that's Trei Ierarhi (Vasile Lupu)." | "Deschide harta" | S14 | yes | smug |
| S14-map | Engraved map; riddle repeated on top; "Atinge harta acolo unde crezi că este locul"; "Acest loc valorează 100 puncte"; grey "Aici este?"; "Înapoi" | Trei Ierarhi is labelled right there. It's trivial for me, but the look-alike dots are a trap for non-locals. | Taps the Trei Ierarhi dot, then "Aici este?" | found, 100 points, then S15 | yes | trivial |
| S14d-map-hint-circle (tested on purpose: 3 wrong taps) | Gold circle, red crosses, "Nu aici. Un indiciu: locul este în interiorul cercului auriu."; "Acest loc valorează 60 puncte" | The labels under the pink fill are washed out and the circle covers about 8 landmarks. Nice progressive hint. The 60-point cap is now clear. | Taps inside the circle | found | yes / readability no | likes the design |
| S15 (text) | Piece floats "la 1.9 m" | Same aiming as the seal. | Collect | S16 | yes | fine |
| S16-knowledge-1 | "Mănăstirea Trei Ierarhi / Coloana stângă, piesa 1 din 4", 7 lines of history, "1 din 2", "Mai departe" | Readable. The voice is off. "Mihail Sturdza a devenit domn în august 1834" is the first fact about him. | "Mai departe" | 2nd page, then quiz | yes | OK |
| S17b-quiz-answered | Question, answers a/b/c; the right one is green; "Corect. Cursul s-a deschis la Trei Ierarhi pe 20 noiembrie 1834..."; "Întrebarea 1 din 3" | Immediate feedback with an explanation. Good. | Taps (a), "Următoarea întrebare" | next question | yes | satisfied |
| S18 (text) | "3 din 3 corecte", seal appears | He gets 3/3 (the answers are in the page just read). He then deliberately fails once on stop 3 to test the branch: "Sigiliul acestui loc rămâne ascuns de data aceasta" and no retry is shown. | Continues | next riddle | no for the failure path (CW4: no way back) | annoyed |
| S20-menu, S21-progress | Menu: "Progres", "Ascuns de obiecte reale" (Oprit/Pornit), "Setări", "Ieși din acest mod", "Înapoi la cameră". Progress: arch emblem, "1 din 4 piese găsite", "Scor 60 din 400", 5 seal circles, stops "Negăsită încă" | Clear overview. The score only seems to count map points, not the quiz. "Progres" and "Setări" look like headings, not buttons. | Opens and closes | back to camera | yes | useful |
| S19-S24 (text, S24-finale-1 seen) | Stops 2 to 4 follow the same loop, then "Arcul se înalță din nou", then 1845 / 1890 / 1963. Finale text says "Înapoi acolo unde a stat academia" and "Acolo unde stătea se află acum o stradă și un bloc". | In my flat there is no street or block. The 1890 text says "Liceu Național" while the pages say "Colegiul Național". He still finishes, around 30 min in total. | "Mai departe" x several, "Încheie" | S25 | yes | satisfied, a bit tired |

## Task 4. Who was Sturdza and why does the building matter

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S05, S16, S21 | There is no "about Sturdza" page. Facts are scattered (domn from August 1834, "domnul Moldovei", fire brigade secret, and so on). | "Where is the bio?" He learns the building's importance from the legacy card ("Academia nu mai există, dar trăiește mai departe... Universitatea din Iași, Colegiul Național") and S16. | Looks in the menu, finds nothing, then goes to Ask Sturdza | S06 | no (CW2/3: no bio entry) | missing something |

## Task 5. Ask Sturdza

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S05b (kit text) / S06 / S27 | Ask Sturdza is now open; it needs another scan and placement of the bust | "Again: scan, place, adjust, Done. A shortcut would help." | Repeats | S28 | yes | meh |
| S28-ask | Marble bust, "Întreabă-l pe Mihail Sturdza despre academie și istoria ei", "Ține apăsat ca să întrebi", "Scrie o întrebare", "Editează", "Meniu". The pedestal and plaque are under the slip. | The quiet room makes him use typing. In the screenshot the first letter of "Ține" looks like Ţ with a cedilla (not the comma-below form used elsewhere). | "Scrie o întrebare", types "De ce a fost demolită academia în 1963?" | S30, S31, answer | yes | curious |
| S32-ask-answer (kit's real answer to another question) | "De ce ai înființat academia?" is answered with "Înscrisurile mele nu spun ce m-a îndemnat să înființez academia, așa că nu vreau să ghicesc. Poți să mă întrebi despre academie, despre oamenii ei sau despre locurile ei." | The most obvious question for a founder gets a refusal. Honest, no hallucination (he approves as a dev), but a letdown. Does Sturdza (d. 1884) know about 1963? The kit doesn't show what he says. "Pune-i altă întrebare" looks like a caption, not a button. | Holds a short follow-up | not shown | partial (CW3) | respects the honesty, wants more content |

## Task 6. Then & Now photo

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S25-explore-done | "Arcul este reconstruit. Deschide progresul ca să recitești sau s-o iei de la capăt"; "Fă o fotografie „Atunci și acum”" | Clear primary action. The phrase "s-o iei" has no clear antecedent (the arch is masculine). | Taps it | S26 | yes | glad |
| S26-photo-preview | Print: engraving 1845-1890 above; "Now" below with a large "2026"; "Reconstruită de tine, 6 decembrie 2026"; "The Arch of Time" in English; header "Iași"; "Salvată în galerie", "Trimite fotografia", "Închide" | Auto-save to gallery is excellent (compare Photos in Pokémon GO). But the header says "Iași" while I am in Cluj, in a room; "Then & Now" of nothing in the same place. | "Trimite fotografia", sends it to a friend | Android share sheet | yes | pleased, mild irony |

## Task 7. Language and voice

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S04-settings (via the gear on S03/S05, or Menu then "Setări") | "Limba": English / Română switch, "Povestea, ecranele și vocea." | One tap switches everything at once, including the voice. Good. | Taps English, then back to Română | whole app changes at once | yes | pleased |
| S11 and every card; S20; S04 | "Oprește vocea" / "Pornește vocea" only on the story cards | No voice setting in Settings or the Menu, and none on the camera slip. Unclear if the choice persists. A global switch is the standard solution. | Switches off, later on, per card | pause / resume | partial (CW2/3) | annoyed |

## Task 8. Leave and come back

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| Next evening: S03, S05b | Every launch opens the places page; the modes page shows "N din 4 piese ale arcului"; the placement is not saved. | "I expected to be dropped where I left off, with the academy still on my desk." Re-placing is two minutes of scanning. No "Continuă" button. Progress is saved, which he appreciates. What the back button does mid-quest is not in the kit. | Taps through, places again | back in the quest | no (CW4) | mildly annoyed |

## Task 9. The larger app

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S03-places | "La Balenă" ("un reper al campusului studențesc și revolta studenților din 1987") and "Primul sediu al Universității", both greyed, "În lucru" | As an ex-student from Iași, La Balenă is exciting. I would come back if told. There is no "notify me", date or progress. | Tries tapping; nothing happens | nothing shown | partial | interested but with no hook |

---

## Findings

### P7-F1. Precise location demanded in Anywhere mode, with the reason shown only after a refusal
- Screen(s): Android prompts, S06-starting, S07-blocked-permissions (`gate.bothIntro`, `gate.locationWhy`)
- Persona: P7   Severity: 3   Effort: medium
- Heuristic(s): User control and freedom; match between system and real world; error prevention
- What happens: Camera and "Exactă" location are both required to start Anywhere. The reason ("ca să știe unde este nordul, ca academia să fie orientată corect") appears only on the blocked screen. Settings says usage data never contains location, but not the Anywhere reason.
- Why it matters: a privacy-minded developer refuses or chooses approximate location, ends up on S07 and has an app that does not work in his own flat. Also, to place a model on a desk, orientation by north is irrelevant. The app text says "Exactă" while an RO Android dialog may say "Precisă" (needs checking on a real RO device).
- Suggested fix: Make location optional in Anywhere (north can default to "unknown", and "Spre sud" already exists). If not possible, explain the reason before the system prompt, and use the exact words of the Android dialog.
- Needs a real test: yes

### P7-F2. A wrong quiz answer permanently costs the seal and its secret, with no retry
- Screen(s): S18-after-quiz, S11b, S21-progress
- Persona: P7   Severity: 2   Effort: medium
- Heuristic(s): User control and freedom; error recovery
- What happens: "Sigiliul acestui loc rămâne ascuns de data aceasta: apare doar când toate răspunsurile sunt corecte." The only way to retry is "Ia-o de la capăt", which erases everything.
- Why it matters: one slip on a tricky question loses content (secret, letter from the prince). A completionist feels punished, and the "letter" ending needs all five seals.
- Suggested fix: Offer "Încearcă din nou" for that stop's quiz (or allow re-answering from "Citește din nou" in S21).
- Needs a real test: no

### P7-F3. Placement is forgotten and every launch starts on the places page
- Screen(s): S03-places, S05b, S10 (flow "What happens when you come back")
- Persona: P7   Severity: 2   Effort: medium
- Heuristic(s): Recognition over recall; flexibility and efficiency
- What happens: Progress is saved, the placement is not. Every launch lands on S03; there is no "Continuă" shortcut.
- Why it matters: in a small flat with a wall unit or desk, scan, place, adjust, "Gata" repeats every evening. IKEA Place and other AR apps keep or quickly restore the spot.
- Suggested fix: Offer "Continuă de unde ai rămas" on S03/S05 that goes straight to the camera and scan; remember size and height from last time.
- Needs a real test: no

### P7-F4. Voice autoplays and "Oprește vocea" is per card; no global control
- Screen(s): S11, S16, S17b, S04-settings, S20-menu
- Persona: P7   Severity: 2 (3 if the choice does not persist)   Effort: small
- Heuristic(s): User control; consistency
- What happens: The voice starts by itself on every card (see `ar-moments.md`). The only switch is on each card; it is not in S04 or S20, and the kit does not say whether the choice persists.
- Why it matters: evening, flat walls, neighbours or a partner. If the choice resets, he taps it on 15+ cards.
- Suggested fix: Add one voice setting in S04 and S20, remembered across cards. Consider asking once at S11 ("Voce: pornită / oprită").
- Needs a real test: yes

### P7-F5. Anywhere shares texts written for Iași ("aici", "Iași", "acolo unde a stat academia")
- Screen(s): S11 (welcome), S24-finale-1 and 1963 card, S26-photo-preview (header "Iași")
- Persona: P7   Severity: 2   Effort: small
- Heuristic(s): Consistency and standards; match with real world
- What happens: "Suntem în anul 1835... aici, în casele lui Petrache Cazimir"; "Înapoi acolo unde a stat academia"; "Acolo unde stătea se află acum o stradă și un bloc"; the print says "Iași".
- Why it matters: in Cluj on a desk, it is untrue, and a bug-spotter notices immediately and trusts less.
- Suggested fix: Anywhere variants ("Imaginează-ți că suntem la Iași, în 1835...", "Reconstruită de tine, acasă"), as `photo.nowFree` already tries.
- Needs a real test: no

### P7-F6. No "who was Sturdza" entry; the Ask feature is the only way, and it is locked until a mode is complete
- Screen(s): S05-modes-new, S16, S28, S32-ask-answer
- Persona: P7   Severity: 2   Effort: medium
- Heuristic(s): Help and documentation; recognition over recall
- What happens: He is a narrator the whole time, but nothing gives a short bio (born, ruled, why the academy). The first answer shown to "De ce ai înființat academia?" is a refusal ("Înscrisurile mele nu spun... nu vreau să ghicesc"). Also the locked state of Ask Sturdza shows no reason in the screenshot even though `mode.ask.locked` exists.
- Why it matters: task 4 takes 30 minutes, and the app's central persona is not explained.
- Suggested fix: Add a short "Cine a fost Sturdza?" card (S11 or progress page) and suggested starter questions in S28; show `mode.ask.locked` text on S05.
- Needs a real test: no (the starter-question idea: yes)

### P7-F7. Scan hint says "podea", mode text says "masă"
- Screen(s): S09-scan-ground, S08 (`scan.hint`, `mode.free.text`)
- Persona: P7   Severity: 2   Effort: small
- Heuristic(s): Consistency; match with real world
- What happens: "Mișcă telefonul încet deasupra podelei" and "Îndreaptă cercul spre locul dorit" vs "Așază academia pe o masă, într-o cameră sau într-un parc".
- Why it matters: with little floor space he is unsure whether a desk works and which surface scans (plain, shiny or dark surfaces fail, per `ar-moments.md`).
- Suggested fix: "Mișcă telefonul încet deasupra unei suprafețe (masă, podea)"; add a failure tip ("alege o suprafață cu textură, cu lumină bună").
- Needs a real test: yes (evening light, plain laminate)

### P7-F8. Seals and pieces float 2 to 3 m away; in a small room they may land in walls
- Screen(s): S11c-seal-to-find, S15-piece-around
- Persona: P7   Severity: 2   Effort: medium
- Heuristic(s): Flexibility; error prevention
- What happens: "Sigiliul este la stânga ta (2.1 m)"; a piece at "1.9 m".
- Why it matters: in a flat the target can be behind a wall or inside furniture. The slip does not say what to do then.
- Suggested fix: Spawn only in open space (use detected planes/depth), and limit the distance to the room's size, or offer "Mută-l aproape".
- Needs a real test: yes

### P7-F9. English app title and mixed vocabulary on RO screens
- Screen(s): S05-modes-new, S26-photo-preview ("The Arch of Time"); S09/S10 ("Editează" vs hint "Ajustează"); finale "Liceu Național" vs "Colegiul Național"
- Persona: P7   Severity: 1   Effort: small
- Heuristic(s): Consistency and standards
- What happens: the title, the print footer and the key terms are untranslated or inconsistent; "Mihăileană" vs "Mihăilene".
- Why it matters: to a dev it reads as unfinished localisation.
- Suggested fix: Pick one name per entity; decide whether the title is a brand and then keep it everywhere (or translate it).
- Needs a real test: no

### P7-F10. Cedilla glyph on "Ţine apăsat ca să întrebi" (screenshot)
- Screen(s): S28-ask, S32-ask-answer
- Persona: P7   Severity: 1   Effort: small
- Heuristic(s): Aesthetic consistency
- What happens: the capital looks like Ţ (cedilla) while the rest of the app uses comma-below ș/ț. The kit text has the correct character, so it is probably a font fallback.
- Why it matters: for Romanian readers, wrong diacritics look sloppy, especially on the main button.
- Suggested fix: Check the font glyph for U+021A in the button style.
- Needs a real test: yes (check on the phone)

### P7-F11. "Editează" and "Transparent" are unclear labels
- Screen(s): S11c, S25, S10-adjust-move
- Persona: P7   Severity: 1   Effort: small
- Heuristic(s): Visibility of system status; match with real world
- What happens: "Editează" on the camera slip reopens placement. "Transparent" does not show whether it is on, and the ↑↓ arrows are unlabelled.
- Why it matters: a user fears that "Editează" edits the story or the progress.
- Suggested fix: "Mută academia" (or "Repoziționează"); show the toggle state; label the arrows "înainte / înapoi".
- Needs a real test: no

### P7-F12. S14d: place labels inside the pink hint circle are washed out
- Screen(s): S14d-map-hint-circle
- Persona: P7   Severity: 2   Effort: small
- Heuristic(s): Visibility; error prevention
- What happens: names like "Piața Unirii", "Mănăstirea Golia", "Teatrul Național" turn pale under the fill, exactly where the player has to choose.
- Why it matters: the hint is meant to help, but it hurts readability after three misses.
- Suggested fix: Use an outline-only circle, or a lighter fill under the labels.
- Needs a real test: no

### P7-F13. The Then & Now idea works poorly in Anywhere
- Screen(s): S25, S26-photo-preview
- Persona: P7   Severity: 1   Effort: medium
- Heuristic(s): Match with real world
- What happens: "Atunci" is the engraving; "Acum" is my room with a model on a desk. The header "Iași" is wrong in Cluj.
- Why it matters: fun but not the "then and now" of a place; people may share it in a confusing way.
- Suggested fix: In Anywhere use a different caption and keep the "Then & Now" for In Iași; or "Acasă, 2026".
- Needs a real test: no

### P7-F14. Score logic is not explained
- Screen(s): S21-progress, S14, S24-finale-5
- Persona: P7   Severity: 1   Effort: small
- Heuristic(s): Visibility of system status
- What happens: "Scor 60 din 400" comes from map points only; quiz answers give seals, not points. Someone who knows Iași gets 400 effortlessly.
- Why it matters: the score does not measure what the app teaches, and it makes comparison with friends pointless.
- Suggested fix: Explain the score once ("Puncte din hartă"), or add quiz points.
- Needs a real test: no

### P7-F15. The other places have no hook
- Screen(s): S03-places
- Persona: P7   Severity: 1   Effort: small
- Heuristic(s): Help; user control
- What happens: "În lucru" with no date, no notification, no link to follow.
- Why it matters: interested users (like him, for La Balenă) leave without a reason to return.
- Suggested fix: Add "Anunță-mă" (opt-in) or an estimated date.
- Needs a real test: no

### P7-F16. S03 "Sugerat pentru tine" with distance for someone in another city
- Screen(s): S03-places (`site.suggestedAway`)
- Persona: P7   Severity: 1   Effort: small
- Heuristic(s): Match with real world
- What happens: from Cluj the academy would be "suggested" at several hundred km, and the In Iași mode is first on S05.
- Why it matters: it may suggest "this is not for me" even though Anywhere is offered.
- Suggested fix: When far away, show "Poți juca oriunde" instead of the distance.
- Needs a real test: yes

### P7-F17 (keep). Clear paper slip: first line says what to do, with a big button
- Screen(s): S09, S11c, S16, S25
- Persona: P7   Severity: 0
- What works: it removes the need for any tutorial; disabled Collect with a reason ("Sigiliul este la stânga ta (2.1 m)") is the kind of status he wants from any AR app.

### P7-F18 (keep). Quiz feedback and map hints
- Screen(s): S17b-quiz-answered, S14d
- Persona: P7   Severity: 0
- What works: instant right/wrong with a short explanation; the three-step hint ladder (tries, circle, smaller circle) is a good, fair design. Also: auto-saved photo, one-tap language switch, honest "I don't know" from Sturdza (no hallucination), and a concise privacy explanation.

### Gaps in the kit (things Andrei would want to know but cannot be answered)
- What Android's back button does in the camera and in the quest.
- Whether "Oprește vocea" persists across cards and sessions.
- What Sturdza says about events after 1884 (the demolition in 1963) and about contested topics.
- What the Ask-Sturdza lock looks like and says on S05.

---

## Closing answers (Andrei's voice)

- **Best moment:** the 1845 / 1890 / 1963 finale, mainly because I could see the arch built and demolished, and because it reminded me of the Strada Arcu name I walked past as a student. Also the hint circle on the map.
- **Worst moment:** the location prompt before I knew why, and the first answer from Sturdza ("nu vreau să ghicesc") to the question I'd expect to be answerable. Also re-placing the building the next evening.
- **What I learned:** the academy started at Trei Ierarhi on 20 November 1834 and moved into the Cazimir houses in 1835; Asachi proposed the arch, Costinescu drew it, and it was finished in 1845; it was demolished in 1963 and the university descends from it. About Sturdza I remember only that he was domn, founded it and approved the fire brigade. I'd have liked more about him.
- **Fun?** Yes, for 30 minutes. The map riddle is too easy for a local, the quiz is easy because the page was just read, and the cards are text-heavy.
- **Finish the quest?** Yes, I finished it (partly to test the app). A normal user in a small flat with an arm up for half an hour might stop after stop 2.
- **Recommend?** To Iași students, history fans and anyone with a family in Iași; not to someone expecting a game. With the Cluj/Iași wording fixed I'd send it to my sister.
- **Expected but missing:** persistent placement (IKEA Place style), a "Continuă" button, a bio of Sturdza, a global voice switch, a 360 or screenshot "share" that doesn't say Iași, more content for the open places, and more visible results from the "hidden by real objects" setting (what does it do in my room?).

## SUS (simulated)

| # | Statement | Score |
|---|---|---|
| 1 | I think I would like to use this system frequently | 2 |
| 2 | I found the system unnecessarily complex | 2 |
| 3 | I thought the system was easy to use | 4 |
| 4 | I would need the support of a technical person | 1 |
| 5 | The functions were well integrated | 4 |
| 6 | There was too much inconsistency | 3 |
| 7 | Most people would learn to use it very quickly | 4 |
| 8 | I found the system very cumbersome to use | 3 |
| 9 | I felt very confident using the system | 4 |
| 10 | I needed to learn a lot before I could get going | 1 |

Odd items: (2-1)+(4-1)+(4-1)+(4-1)+(4-1) = 13. Even items: (5-2)+(5-1)+(5-3)+(5-3)+(5-1) = 15. Sum 28 x 2.5 = 70. This is a simulated score, not a measurement from a real user.

SUS score: 70 (simulated)
