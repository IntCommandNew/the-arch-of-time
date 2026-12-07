# Persona P2, Mihai (68, retired engineer): simulated walkthrough, Anywhere mode, Romanian

**Persona**: Mihai, 68, retired engineer. Reads every word, slowly, with reading glasses. Never used AR. Distrusts apps that ask for permissions. Afraid of "pressing the wrong thing". Language RO. Mode Anywhere, in his living room, sitting down. Phone has the large-font setting on; his grandson installed the app. He does not know Iasi history beyond school. He does know the city well enough to place a few big landmarks on a map.

Sources: `flow.md`, `quest_ro.md`, `ui_ro.md`, the 19 key RO screenshots, `ar-moments.md`. No AR photos opened. AR feel is "needs a real test".

**Important kit caveat for this persona**: `flow.md` says the interface text does not follow the phone's text-size setting ("to be confirmed on a phone"). So Mihai's large-font setting probably does nothing here. Everything he reads is judged at the size in the screenshots.

---

## Task 1. First launch

Screens S01, S02 are not in the key list. Walked from `flow.md` and `ui_ro.md` text only. S03, S04, S05 seen.

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S01-language | "Alege limba", two entries, "Română" with "Povestea, ecranele și vocea în limba română." | "Good, my language. Is the voice also Romanian? Yes, it says so." | Taps Română | S03 | 1-4 yes | Reassured |
| S02-consent | "Ajuți la îmbunătățirea aplicației?", long paragraph, then "Nu trimite niciodată locul în care ești..." | Reads all of it twice. "Anonymous, no location. But why would I?" | Taps "Nu trimite" (equal weight, no default) | S03; "can change in Settings" | 1-4 yes | Cautious, but respected |
| S03-places | "Locuri istorice", big rose card "Academia Mihăileană", "Sugerat pentru tine"; two greyed places "În lucru". Large empty space above the list. | "One place only. The other two are not ready. Fine." | Taps the academy | S05 (also Android location dialog "to suggest the nearest place") | 1-4 yes | Calm |
| (Android) location dialog on S03 | Not in kit as a screenshot. Precise / Approximate; While using / Only this time / Don't allow | "Why does a history app want to know where I am, before I have done anything?" | Hesitates; taps "Don't allow" (assumed) | S03 loses "la X distanță"; kit does not say if anything else is lost | 3 no: no reason given before the system dialog | Suspicious |
| S05-modes-new | Title "The Arch of Time" (English, in a Romanian app), "În Iași", "Oriunde" with "0 din 4 piese ale arcului", "Întreabă-l pe Sturdza" in soft ink. Gear top right. "Toate locurile" at the foot. | "Oriunde: place the academy on a table or in a room. That is me, sitting here. In Iași means walking in the city, not today." Does not understand why Sturdza is grey (no reason on screen). | Taps "Oriunde" | S06, permission dialogs | 1-3 yes; Ask Sturdza unlock reason is only in `mode.ask.locked`, not visible on the screenshot, so 3 partly no | Interested, slightly lost |

Understands the app: yes, mostly, from S03 blurb ("Înaintașa universității, demolată în 1963...") and S05 text. Has chosen: yes.

## Task 2. Start the experience (Anywhere)

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| (Android) camera dialog | Text from `flow.md`: "Allow The Arch of Time to take pictures and record video?" | "Record video?! I only want to see a building." | Hesitates a long time; allows "only while using" (assumed) | Next dialog | 3 no: nothing in the app prepared him | Alarmed |
| (Android) location dialog "Precise/Approximate" | Not shown. App needs Precise (S07 text). | "I picked Approximate to be careful." | Taps Approximate | Per kit: app can't start. S07-blocked-permissions "Permisiuni necesare" | 4 no | Annoyed, then understands |
| S07-blocked-permissions | Text (not screenshot): "Locația exactă: imaginea AR o folosește ca să știe unde este nordul" plus "Când ești întrebat, alege „Exactă”" | "At last an explanation, and it is reasonable: the compass for the building direction. Why not before?" | Taps "Încearcă din nou", chooses Exactă | S06 "Pornim camera" | 1-4 yes after the explanation | Grudging trust |
| S08-scan-searching | "Mișcă telefonul încet deasupra podelei", "Așază aici" greyed (text only; the key screenshot is S09) | "Slowly over the floor. Does it have to be the floor? My rug is patterned, fine." | Sweeps phone slowly | Yellow ring appears (A01 text) | 1-4 yes. Time and failure on shiny floor: needs a real test | Concentrating |
| S09-scan-ground | Big yellow ring on grey; slip "Îndreaptă cercul spre locul dorit, apoi atinge „Așază aici”", big blue "Așază aici", small "Meniu" | "Clear. Ring on the middle of the room, then the big button." | Taps "Așază aici" | Academy appears small (S10) | 1-4 yes | Pleased: one obvious button |
| S10-adjust-move | Academy with a see-through overlay, a dense slip: hint, "×1.0", "fără orientare încă", "0.00 m", four tabs, four arrows, three buttons | "Many things. 'Fațada spre', 'fără orientare încă': I do not know what this means. 'Transparent': what does it do?" Reads each word. Ignores two-finger gestures. | Taps the arrows (moves it a bit), then "Gata" | S11 | 1 yes, 2 partly (arrows found, gestures not), 3 no for readouts and "Transparent", 4 yes (building moves) | Overloaded but safe |

Did Mihai choose rotation/size? He tries "Mărime" tab once, because he is an engineer and likes sliders; a first-time visitor may skip. Result of S10 text-only tabs beyond S10 not opened by me; I rely on `flow.md`.

## Task 3. The quest

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S11-story-greeting-1 | Title "Bine ai venit, noule vizitator", 7 lines of story, "Oprește vocea", "Continuă". Voice starts by itself. | Reads along with the voice, finds the text a good size. "Is 1835 now? And the pieces are 'prin tot Iașul', but I am at home." | Taps "Continuă" | Seal card, then S11c | 1-4 yes. A small mismatch: pieces "all over Iași" vs around him | Charmed |
| S11c-seal-to-find | Slip "Arcul, 0 din 4 piese găsite", "Sigiliul este la stânga ta (2.1 m)", grey "Colectează". Seal itself not visible in the screenshot. | "The button is grey. Is it broken? Did I press something wrong?" Turns left slowly. | Turns the phone, then taps "Colectează" once it lights up | S12, secret card "Paraclisul academiei" | 2 yes, 3 partly: why the button is grey is never said on this slip (only "În vizor: atinge Colectează" later) | Uncertain, then proud |
| S13-riddle-1 | "Coloana stângă", "Unde este următoarea piesă?", riddle, "Deschide harta" | "A riddle with a 1639 date. I think Trei Ierarhi, with the stone lace." | Taps "Deschide harta" | S14 | 1-4 yes | Engaged, likes it |
| S14-map | Riddle repeated at the top, engraved map, labels, "Acest loc valorează 100 puncte", grey "Aici este?", "Înapoi" | "Nice old-style map. 'Aici este?' is grey, so I must tap the map first." Zooms with two fingers (a bit of fumbling). | Taps near "Mănăstirea Trei Ierarhi", then "Aici este?" | If right, S14e (Found, 60 or more points) | 1-4 yes. "Înapoi" next to the main button is small risk | Pleased |
| S14d-map-hint-circle (if he misses 3 times) | Circle, red crosses (tiny), "Nu aici. Un indiciu: locul este în interiorul cercului auriu." Points now 60. | "The text says golden circle, I see a blue ring with pink fill. Which is it?" Labels overlap the circle edge. | Taps inside circle | Next try | 3 no (text vs picture), 4 yes | Mildly confused |
| S15-piece-around (text only) | "Îndreaptă centrul ecranului spre piesă (la 1.9 m)" | Finds the stone column by turning in the chair | Taps Colectează | S16 | 1-4 yes (AR feel: needs a real test) | Delighted if it works |
| S16-knowledge-1 | "Mănăstirea Trei Ierarhi", "Coloana stângă, piesa 1 din 4", full history paragraph, "1 din 2", "Mai departe" | Reads it all, slowly, glasses. Likes real dates (20 noiembrie 1834). Voice finishes before he does. | "Mai departe" twice, then "Răspunde la întrebări" | S17 | 1-4 yes | Content: this is what he came for |
| S17b-quiz-answered | Question, answer "a" green, b and c faded, "Corect...", "Întrebarea 1 din 3", "Următoarea întrebare" | "Is this a test? I hope not graded." He answers from the page just read. Faded b, c are hard to read. | Taps "Următoarea întrebare" | Q2, Q3, S18 | 1-4 yes. Fade of other answers is low contrast | Focused, slightly anxious |
| S18-after-quiz and next stops | "N din 3 corecte"; seal or "Sigiliul rămâne ascuns" | If all right: pleased. If one wrong: "I will redo it" but there is no retry in the kit, only "Ia-o de la capăt" for the whole mode | Continues | Stops 2-4, same loop | 4 yes | Pride or mild regret |
| S20-menu | "Oriunde", "Progres", "Ascuns de obiecte reale" with "Oprit / Pornit", "Setări", "Ieși din acest mod", big "Înapoi la cameră" | "Ascuns de obiecte reale? No idea. Leave alone." Keeps away from "Ieși din acest mod" even though S22 would ask to confirm. | Taps "Progres" | S21 | 1-3 yes; the toggle has no explanation here | Careful |
| S21-progress | Arch drawing with blue column, "1 din 4 piese găsite", "1 din 5 sigilii", "Scor 60 din 400", seal circles, stop list, "Citește din nou", big "Înapoi", small "Ia-o de la capăt" | "Good: I can re-read. 5 seals but 4 stops? The first seal came from the start." The small, light "Ia-o de la capăt" is far from the big button. | Taps "Înapoi" | Camera | 1-4 yes | Reassured. Safe layout |
| S24-finale-1 | "Arcul se înalță din nou", "Privește cum trec anii", "Mai departe", voice | Reads, then looks at the screen: the 1845, 1890, 1963 text appear (S24 later cards from `quest_ro.md`) | "Mai departe" x several | S25 | 1-4 yes. 1890/1963 demolition: he feels the loss, a strong moment | Moved |
| S25-explore-done | "Arcul este reconstruit. Deschide progresul ca să recitești sau s-o iei de la capăt", big "Fă o fotografie „Atunci și acum”" | "Deschide progresul? There is no Progress button here, only Editează and Meniu." Takes a moment, then goes for the big button. | Taps the photo button | S26 | 2 partly no for the Progress hint | Satisfied, slightly puzzled |

Would Mihai complete all 4 stops? Probably yes, in 2 sittings (20-40 min with the phone held up is long; arm fatigue is a real issue: needs a real test). The quest is saved, but the placement is not, so on the second sitting he must scan and place again.

## Task 4. Who was Sturdza, why the building matters

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S03 / S11 / S16 | Blurb "Înaintașa universității, demolată în 1963"; welcome card signed "Mihail Sturdza, domnul Moldovei"; page 1 says he became domn in August 1834 | "He is a prince of 1834 who founded it. But who exactly? Nothing says what kind of ruler, or his dates." | Looks for a "about" page, finds none (`flow.md`: no help page) | Dead end | 3 no | Curious, unsatisfied |
| S21 / S16 re-read | "Citește din nou" | Re-reads pages. They tell the academy's story, not the man's. | - | - | 3 partly | Fair |
| S28 (later) | Ask Sturdza | Would ask there | See Task 5 | - | - | - |

Mihai learns: the academy opened 16 June 1835 in the Cazimir houses by Biserica Tălpălari; first course 20 Nov 1834 at Trei Ierarhi; arch finished September 1845; demolished 1890 (arch) and July 1963 (building); University 1860 under Cuza. About Sturdza himself he learns little: he founded it, he is "domn". Why the building matters is understood well from the finale and "Academia trăiește mai departe".

## Task 5. Ask Sturdza

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S05 Ask Sturdza | Now enabled (assumed, after finishing Oriunde). | "Talk to a statue? We will see." | Taps | S06, scan, place bust (S27 not opened, text only) | 1-3 yes | Wary of another scan |
| S28-ask | Marble bust, slip "Întreabă-l pe Mihail Sturdza despre academie și istoria ei", big blue "Ține apăsat ca să întrebi", smaller "Scrie o întrebare", "Editează", "Meniu" | "Hold and speak: the microphone, another permission, no. I will type." Taps "Scrie o întrebare". | Types "De ce ai înființat academia?" (S30 text-only); taps "Întreabă-l" | S31 "Sturdza se gândește...", then answer | 1-3 yes. Mic request on the big button path is an extra worry | Prefers typing |
| S32-ask-answer | Question in italic. Answer: "Înscrisurile mele nu spun ce m-a îndemnat să înființez academia, așa că nu vreau să ghicesc. Poți să mă întrebi despre academie, despre oamenii ei sau despre locurile ei." Voice speaks. | "Honest, I respect that. But I wanted the main reason. Give me an example of what I may ask." | Asks "Cine a proiectat arcul?" next (from the story) | Presumably answered; kit shows one answer only | 1-4 yes; the answer is a non-answer to the most natural question | Respectful, a little let down |

## Task 6. Then & Now photo

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S25-explore-done | "Fă o fotografie „Atunci și acum”" | "A photo of what? Of the academy in my living room? Fine." | Taps (academy must be in view, else hint "Îndreaptă camera spre academie...") | S26 | 1-4 yes | Curious |
| S26-photo-preview | Printed page: engraving "1845-1890 Academia și arcul ei", below the photo "2026", "Reconstruită de tine, 6 decembrie 2026". Slip "Salvată în galerie", "Trimite fotografia", "Închide". | "Beautiful, like an old plate. But my living room is not in it, the picture has a plain blue-grey." (In the real app the room shows behind; the kit uses a grey stand-in.) "It says saved. Where? 'In galerie' is clear enough." Sends it to his grandson. | "Trimite fotografia", chooses WhatsApp (Android sheet, not shown) | Android share sheet | 1-4 yes. Share sheet is system: another unknown | Proud |

## Task 7. Language and voice

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S04-settings | "Setări", "Limba" with English / Română side by side (Română inked), "Date de utilizare", "Înapoi". Large blank area above (content at the bottom). | "Changing language: tap English? That changes everything at once, no confirm? I'd better not." Taps English, reads, taps Română. | Reaches via gear (S03/S05) or Menu then "Setări" | Whole app switches at once | 1-4 yes. Switching mid-quest with no warning: kit does not say whether the quest card in progress changes | Slightly nervous, fine |
| S11 "Oprește vocea" | Small button left of the big one | "I want it quiet." Taps, then "Pornește vocea" | Pause/resume on that card | Kit: "pauses; resumes". Whether the choice carries to the next card is not in the kit (gap): "I don't know what happens now." | 1-4 yes on this card | Fine on a card, unsure globally |

## Task 8. Leaving and coming back

Mihai closes the app after stop 2 (tired arms). Next day he expects: the academy still standing where he put it, and to be on stop 3. The kit says progress is saved but the placement is not: he must scan and place again. The app opens on S03, not the quest; he must tap the academy, then "Oriunde" ("2 din 4 piese ale arcului", reassuring). He would worry he lost something, and be relieved by the counter. Nothing tells him in advance that he must place the building again.

## Task 9. The larger app

S03 shows "La Balenă" ("reper al campusului studențesc și revolta studenților din 1987") and "Primul sediu al Universității", both "În lucru". Mihai expects more such reconstructions, "Universitatea Veche" interests him; he lived through 1987 and would want to read the La Balenă piece. He would not know when they arrive; there is no date and no notification. He would come back only if reminded by his grandson. No "notify me" exists (and he would probably not want it).

---

## Findings

### P2-F1. Permissions asked cold, explained only after a refusal
- Screen(s): S03-places, S05-modes-new, S06-starting, S07-blocked-permissions (text)
- Persona: P2   Severity: 3   Effort: small
- Heuristic(s): Visibility of system status; help users recognise and recover; trust
- What happens: Android asks for location on S03 and for camera ("take pictures and record video?") and "Precise/Approximate" location after "Oriunde". The reason ("ca să știe unde este nordul", "ca să arate academia în jurul tău") appears only on S07, after he refuses or picks Approximate.
- Why it matters: A permission-averse user may deny, quit, or stay suspicious. The location request on S03 comes before any value is shown.
- Suggested fix: Before each system dialog, show one short plain-Romanian card ("Camera: ca să vezi academia în camera ta. Nimic nu se înregistrează.") with one button. Say whether the app stores video or location. Delay the S03 location request until the user taps "Sugerat pentru tine" or, better, only ask in In Iași mode.
- Needs a real test: yes

### P2-F2. Text does not follow the phone's large-font setting
- Screen(s): all, esp. S10-adjust-move, S17b-quiz-answered, S21-progress
- Persona: P2   Severity: 3   Effort: large
- Heuristic(s): Flexibility and efficiency; accessibility
- What happens: `flow.md` says the UI ignores the system text size (to be confirmed). Main reading text is readable, but captions are small and light grey ("Întrebarea 1 din 3", "1 din 2", "piesa 1 din 4", "Date hartă ©", S10 readout labels "Mărime / Fațada spre / Înălțime").
- Why it matters: He relies on large font and reading glasses; the one setting he made does nothing, and the small grey text carries the status information.
- Suggested fix: Add an in-app text size choice in Settings (S04) and raise caption size and contrast; at least darken the grey captions.
- Needs a real test: yes (confirm on a phone)

### P2-F3. S10 adjust screen is dense and jargon-heavy
- Screen(s): S10-adjust-move, S10b/c/d
- Persona: P2   Severity: 2   Effort: medium
- Heuristic(s): Match between system and real world; recognition rather than recall
- What happens: Four tabs, three readouts, four arrows, three buttons. "Fațada spre", "fără orientare încă", "Transparent" and "Mărime ×1.0" are not self-explanatory. Gestures need two fingers.
- Why it matters: He fears pressing the wrong thing; he ends with "Gata" without understanding most options.
- Suggested fix: Show only Move by default with one line ("Dacă îți place unde stă, apasă Gata"); fold the rest under "Mai multe". Rename "Transparent" to "Vezi prin clădire". Hide the heading readout when there is no heading.
- Needs a real test: yes

### P2-F4. Grey "Colectează" is not explained
- Screen(s): S11c-seal-to-find
- Persona: P2   Severity: 2   Effort: small
- Heuristic(s): Visibility of system status
- What happens: Slip says "Sigiliul este la stânga ta (2.1 m)" and a greyed "Colectează". The reason it is grey ("until the seal is in the centre") is not on the slip. The "În vizor: atinge Colectează" text only shows later.
- Why it matters: A first-time user reads grey as "broken or I did something wrong".
- Suggested fix: Write the grey state's reason on the slip: "Întoarce telefonul până când sigiliul e în mijlocul ecranului."
- Needs a real test: yes

### P2-F5. Hint text and picture disagree ("cercului auriu")
- Screen(s): S14d-map-hint-circle
- Persona: P2   Severity: 2   Effort: small
- Heuristic(s): Consistency and standards
- What happens: Text says "Un indiciu: locul este în interiorul cercului auriu" but the circle shown is a blue outline with pink fill. The very small red crosses and place labels cross the circle edge.
- Why it matters: A literal reader looks for gold and doubts what he sees.
- Suggested fix: Make the circle gold or change the word to "cercul de pe hartă". Enlarge the miss markers.
- Needs a real test: no

### P2-F6. S25 points to a Progress button that is not on that slip
- Screen(s): S25-explore-done
- Persona: P2   Severity: 2   Effort: small
- Heuristic(s): Consistency; Match between text and interface
- What happens: "Deschide progresul ca să recitești sau s-o iei de la capăt" but the slip has only "Fă o fotografie...", "Editează", "Meniu". Progress is inside Meniu (S20).
- Why it matters: He hunts for a button that does not exist and fears "Meniu" has "Ieși din acest mod" next to it.
- Suggested fix: Say "Din Meniu, deschide Progres..." or add a "Progres" button on this slip.
- Needs a real test: no

### P2-F7. No place to learn who Sturdza was
- Screen(s): S11, S16, S21, S28
- Persona: P2   Severity: 3   Effort: medium
- Heuristic(s): Help and documentation; match between expectation and content
- What happens: He is introduced only as "Mihail Sturdza, domnul Moldovei". The cards tell the academy's story. A short biography or a "Despre Sturdza" page does not exist in the kit. Ask Sturdza is the only route, and it is locked until a mode is complete.
- Why it matters: The person who most reads the texts wants the central character explained early. Quest value is lower for him without it.
- Suggested fix: Add a "Cine a fost Sturdza?" card (5 lines, with dates) on the welcome sequence or under Progress; add suggested questions chips on S28.
- Needs a real test: no

### P2-F8. Sturdza's answer to the obvious question is a refusal
- Screen(s): S32-ask-answer
- Persona: P2   Severity: 2   Effort: medium
- Heuristic(s): Help users recover; recognition rather than recall
- What happens: "De ce ai înființat academia?" gets "Înscrisurile mele nu spun ce m-a îndemnat... nu vreau să ghicesc." Honest, but he gets no suggestion beyond a generic "Poți să mă întrebi despre academie, despre oamenii ei sau despre locurile ei."
- Why it matters: He does not know what he can ask; the first try ends in a disappointment.
- Suggested fix: Show 3 tappable example questions that are known to work (e.g. "Cine a proiectat arcul?"). Keep the honest "records do not tell" behaviour: it is a strength.
- Needs a real test: yes

### P2-F9. Placement not saved; he is not told before leaving
- Screen(s): S22-leave-confirm, S05
- Persona: P2   Severity: 2   Effort: small
- Heuristic(s): Visibility of system status; error prevention
- What happens: S22 says "Academia este scoasă de aici. Progresul tău rămâne salvat." That is reassuring. But nothing says he must scan and place again next time, and closing the app skips S22 entirely.
- Why it matters: Next day he expects the academy exactly where it was and the quest to resume; he may feel he lost work.
- Suggested fix: On S05 under "Oriunde": "Progres salvat. Data viitoare așază din nou academia." Mention it in S22.
- Needs a real test: no

### P2-F10. Quiz: faded wrong answers are hard to read; no retry
- Screen(s): S17b-quiz-answered, S18-after-quiz
- Persona: P2   Severity: 1   Effort: small
- Heuristic(s): Visibility; error recovery
- What happens: After answering, the other options turn very pale. A mistake means "Sigiliul acestui loc rămâne ascuns"; the only way to redo is "Ia-o de la capăt", which wipes everything.
- Why it matters: Slow readers want to see why the other answers are wrong. A seal missed is permanent for him.
- Suggested fix: Keep the other answers at normal contrast. Offer "Încearcă din nou întrebările" per stop.
- Needs a real test: no

### P2-F11. Menu toggle "Ascuns de obiecte reale" has no explanation
- Screen(s): S20-menu
- Persona: P2   Severity: 1   Effort: small
- Heuristic(s): Recognition; help
- What happens: The row sits between "Progres" and "Setări" with only "Oprit / Pornit". The explanatory sentence exists only on S37 (the backdrop row).
- Why it matters: He skips it; unknown toggles feel risky.
- Suggested fix: One grey line under the title: "Obiectele reale din fața academiei o ascund, ca la o clădire adevărată."
- Needs a real test: no

### P2-F12. English title on the Romanian modes page
- Screen(s): S05-modes-new
- Persona: P2   Severity: 1   Effort: small
- Heuristic(s): Consistency
- What happens: Large "The Arch of Time" title remains in English while everything else is Romanian. (S05 `app.title`.)
- Why it matters: A mild "is this translated properly?" signal for a monolingual older user.
- Suggested fix: Use "Arcul Timpului" (or keep as a deliberate brand name and say so once).
- Needs a real test: no

### P2-F13. Holding the phone up for 20 to 40 minutes
- Screen(s): all camera screens
- Persona: P2   Severity: 2   Effort: medium
- Heuristic(s): Flexibility; comfort
- What happens: Per `ar-moments.md` the whole quest needs the phone held up; reading cards (S11, S16) happens over the camera view.
- Why it matters: A retired person sitting down tires quickly. He cannot rest the phone while a card is read.
- Suggested fix: Allow the camera to pause while a card is open (phone down), resume on "Continuă". Show a "Pauză" option in the menu.
- Needs a real test: yes

### P2-F14. Keep: calm, large, readable cards with one obvious button
- Screen(s): S09, S11, S16, S21
- Persona: P2   Severity: 0   Effort: -
- What works: Paper-style slip, serif text at reading size, one big blue primary button, small secondary ones. Confirm dialogs (S21c, S22) protect against wrong taps; "Ia-o de la capăt" is small and far from the main button. Voice can be stopped on each card. Full spoken text is always shown.
- Needs a real test: no

### P2-F15. Keep: honest, well-sourced content
- Screen(s): S16-knowledge-1, S32-ask-answer, finale
- Persona: P2   Severity: 0   Effort: -
- What works: Real dates and names, the quiz answers come from the page just read, and Sturdza says when the sources do not say. For an engineer this builds trust.
- Needs a real test: no

---

## Closing answers (Mihai)

**Best moment**: The finale: watching 1845, then 1890 and 1963, and reading "acolo se află acum o stradă și un bloc de locuințe". The loss comes through.

**Worst moment**: The two permission dialogs, one after another, with no explanation, and the grey "Colectează" that made me think I had broken it.

**What I learned**: The academy opened in 1835 in the houses of Petrache Cazimir near Biserica Tălpălari. The first lecture was at Trei Ierarhi in November 1834. Asachi proposed the arch (finished 1845), the arch and the main building were demolished in 1890 and 1963, and the University of Iași grew from it in 1860. About Sturdza himself: only that he was the ruling prince who founded it, and he is honest about what he does not know.

**Fun?** Yes, once the camera was running. The map riddle is the best part. Four stops with a quiz each is a lot of reading for one sitting.

**Would I finish?** Yes, over two evenings, with my grandson near. I would be annoyed to place the building again.

**Recommend?** To retired teachers, history fans and grandchildren who want to show something to grandparents, but only with someone to help with the permissions.

**Expected and not found**: A short "Cine a fost Sturdza?" page. A text-size setting. A real "help" screen. The ability to put the phone down while listening. Example questions for the bust. A date for the other two places.

## SUS (simulated, Mihai)

| # | Statement | Score |
|---|---|---|
| 1 | I think I would like to use this system frequently | 2 |
| 2 | I found it unnecessarily complex | 3 |
| 3 | I thought it was easy to use | 3 |
| 4 | I would need the support of a technical person | 4 |
| 5 | The functions were well integrated | 4 |
| 6 | There was too much inconsistency | 2 |
| 7 | Most people would learn it very quickly | 2 |
| 8 | I found it very cumbersome to use | 3 |
| 9 | I felt very confident using it | 2 |
| 10 | I needed to learn a lot before I could get going | 4 |

Odd items (score-1): 1, 2, 3, 1, 1 = 8. Even items (5-score): 2, 1, 3, 2, 1 = 9. Sum 17 x 2.5 = 42.5. This is a simulated score, not a real measurement.

SUS score: 42.5 (simulated)
