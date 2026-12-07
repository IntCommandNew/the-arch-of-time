# Persona P4 (Elena, history teacher): simulated usability walkthrough, The Arch of Time

**Persona.** Elena, 45, history teacher at a high school in Iasi. Plans to use the app with her class (25 pupils, 14-15), first in the classroom (Anywhere, building placed on her desk), then on a field trip (In Iasi). Her own phone, a projector. Language RO (`quest_ro.md`, `ui_ro.md`, `screens_ro/`). She cares about historical accuracy and sources, and about how long it takes. She is moderately tech-comfortable (phone, PowerPoint, Google Classroom), not a gamer.
**Method note.** Kit only. AR feel is "needs a real test". Screens opened: the 15 key ones, the 4 Anywhere ones, the 4 In Iasi ones, plus S34 (extra, guide far). AR photos not opened (ar-moments.md text used).

Elena's lens throughout: "Could I run this with 25 teenagers, in 45 to 50 minutes, and would I stand behind the history?"

---

## Task 1. First launch

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S01-language (not opened; flow text) | Two entries, each in its own language | "Romanian, obviously." | Taps Română | S03 | yes | Fine |
| S02-consent (text only) | "Ajuți la îmbunătățirea aplicației?" "Trimite datele de utilizare" / "Nu trimite" | "Pupils are minors. I'll say no on my phone, but what will 25 children's phones do? Do parents need to be told?" | Taps "Nu trimite" | S03 | yes (for her); but no guidance on the class situation | Cautious |
| S03-places | Big title "Locuri istorice", pink card "Academia Mihăileană", "Sugerat pentru tine"; two greyed places "În lucru". Empty top third. | "Clear. Only one place playable. Nice that it is the University's own." Reads the text: "demolată în 1963" and likes it. | Taps the academy | S05 | yes | Reassured |
| S05-modes-new | Title "The Arch of Time" (English, on a Romanian screen), "În Iași", "Oriunde", "Întreabă-l pe Sturdza" (grey), "0 din 4 piese ale arcului" | "Two modes, exactly my two plans. But how long does each take? It does not say. And why is Sturdza greyed out, with no reason?" | Taps "Oriunde" (class) | Android camera + location dialogs, then S06 | 1 yes, 2 yes, 3 yes; Ask Sturdza grey with no visible "unlocks after" text in the screenshot (the string `mode.ask.locked` exists in ui_ro but is not visible on the screen): no | Slightly uneasy (time unknown) |

## Task 2. Start in the mode (Anywhere, classroom desk)

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| Android permission dialogs (text) | Camera, then precise location | "Why does a desk model need my location? 'Alege Exactă'... It says it needs north." Accepts but wonders about the pupils' parents. | Allows | S06 | yes, but the reason is only on the blocked screen (S07), not before the dialog | Mildly suspicious |
| S09-scan-ground | Yellow ring, slip "Îndreaptă cercul spre locul dorit, apoi atinge „Așază aici"" | "A ring on my desk. Easy." (S08 says "podelei"/floor; I have a desk, will a desk work? Unknown.) | Taps "Așază aici" | S10 | 1-3 yes; 4 yes | OK |
| S10-adjust-move | Four tabs "Mută / Rotește / Mărime / Înălțime", arrows, readout "fără orientare încă", buttons "Așază din nou", "Transparent", "Gata" | "Many controls. 'fără orientare încă' - what orientation? I only want it to sit on the desk. I'll just tap 'Gata'." | Taps "Gata" | S11 | 1 yes, 2 yes (Gata), 3 partly (readout jargon), 4 yes | Slightly overloaded |

## Task 3. The quest (Anywhere)

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S11-story-greeting-1 | "Bine ai venit, noule vizitator", Sturdza as narrator, 1835 text, "Oprește vocea", "Continuă" | "Lovely register, a prince speaking. Text is accurate: Cazimir houses, Tălpălari church. But no sources named, and the voice is AI (the kit says so; the screen does not)." | Listens, taps Continuă | S11b | yes | Charmed, then critical |
| S11c-seal-to-find | Slip "Arcul, 0 din 4 piese găsite", "Sigiliul este la stânga ta (2.1 m)", "Colectează" greyed | "A seal floating in my classroom? Clear enough: turn left." Does not know what a seal is for yet (explained in S11b). | Turns, aims, Colectează (aim state needs a real test) | S12 secret card "Paraclisul academiei" | 1-4 yes | Curious |
| S13-riddle-1 | "Coloana stângă", "Un domn m-a înălțat în 1639...", "Deschide harta" | "I know this one: Trei Ierarhi, Vasile Lupu. Good riddle, genuine knowledge. But the pupils will not know." | Taps Deschide harta | S14 | yes | Pleased |
| S14-map | Engraved map, labelled landmarks, "Acest loc valorează 100 puncte", "Aici este?" greyed | "A map game with points: pupils will compete. Nice. Labels are real Iasi places." Notices the map label reads "Șos. Arcu" while the text says "Strada Arcu" (verify). | Taps Trei Ierarhi, Aici este? | S14e found, S15 | 1-4 yes | Engaged |
| S14d-map-hint-circle | After misses: gold circle, "Acest loc valorează 60 puncte", red crosses; circle hides some labels | "Fair hint system. But the circle's tint washes out the names inside it." | Taps inside circle | S14e | yes | OK, a bit tight on legibility |
| S15-piece-around | A floating column piece, "(la 5 m)" "Colectează" greyed | "Same mechanic as the seal. Good, consistent." | Aims and collects | S16 | yes | Fine |
| S16-knowledge-1 | "Mănăstirea Trei Ierarhi", "Coloana stângă, piesa 1 din 4", history text "1 din 2", "Mai departe", "Oprește vocea" | "Dense but accurate paragraph. The dates are right (20 Nov 1834 first course). Who says so? No source line, no 'Read more'. A 14-year-old will skip it or listen passively." | Reads, Mai departe | S16b, then quiz | 1-4 yes | Respect for the content, doubt about the sourcing |
| S17b-quiz-answered | Question, right answer green, other options faded, "Corect. ..." explanation, "Întrebarea 1 din 3" | "Good: immediate correction with a one-line explanation. Exactly what I'd write." Note: the answer is also a recall of text just heard, easy for pupils. | "Următoarea întrebare" | S18 | yes | Satisfied |
| S19 (text) / S21-progress | "Progresul tău": arch emblem, "1 din 4 piese găsite", "1 din 5 sigilii", "Scor 60 din 400", stops "Negăsită încă" | "Clear progress. For class I would like to compare scores. And 'Negăsită încă' hides the other stops' names, which is good for suspense but I cannot plan a lesson from it." | Back | camera | 1-4 yes | OK |
| Stops 2 to 4 (quest_ro) | Riddles about Colegiul Național, Parcul Expoziției replica arch, Palatul Universității | "Excellent curriculum content: arch of 1845, Kogălniceanu's lecture 1843. But 3 stops = Anywhere needs a map, 4 stops in a classroom is long." | Continues | -- | yes | Interested |
| S24-finale-1 | "Arcul se înalță din nou", "Mai departe"; then 1845 / 1890 / 1963 (texts) | "Strong ending. Finale text says 'noul Liceu Național', elsewhere 'Colegiul Național'. Pick one." | Mai departe through finale | S25 | yes | Moved by 1963 |
| S25-explore-done | "Arcul este reconstruit...", "Fă o fotografie „Atunci și acum"" | "Done. Time? Maybe 30 min on my own, 40+ with a class." | Takes photo | S26 | yes | Satisfied |

## Task 4. Who was Sturdza, why does the building matter

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S11/S16/S24 text | Narrated by Sturdza in first person; pages per place | "Where is a biography? Welcome card says he is 'domnul Moldovei' and founded it, nothing on his reign, politics, or the controversies. Fine for a quest, thin for a lesson." | Reads S21 "Citește din nou" | text again | 1 yes, 2 yes, 3 partly (no dedicated 'about' page), 4 yes | Wants more |
| S28-ask | Bust, "Întreabă-l pe Mihail Sturdza despre academie și istoria ei" | Uses Ask Sturdza as an encyclopedia | -- | -- | -- | -- |

## Task 5. Ask Sturdza

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S05 | Ask Sturdza available only after completing a mode | "So I cannot preview it before the lesson. I must play through." | Completes Anywhere first | unlocks | 1 yes, 2 partly | Mildly annoyed |
| S28-ask | Marble bust, big "Ține apăsat ca să întrebi", "Scrie o întrebare", "Editează", "Meniu" | "In class typing is better; speaking will be noisy." | Taps "Scrie o întrebare" | S30 | yes | Curious |
| S32-ask-answer | Question "De ce ai înființat academia?" Answer: "Înscrisurile mele nu spun ce m-a îndemnat să înființez academia, așa că nu vreau să ghicesc..." | "Excellent. It does not invent. That is exactly what I'd want from a source-based narrator. But the answer is useless for 'why', which pupils will ask first." | "Oprește vocea", "Pune-i altă întrebare" | -- | yes | Impressed by honesty, frustrated by gap |

## Task 6. Then & Now photo

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S26-photo-preview | Printed page: engraving "1845-1890", user's photo, "2026", "Reconstruită de tine, 6 decembrie 2026", "Salvată în galerie", "Trimite fotografia" | "A nice keepsake. Caption says 'Reconstruită de tine'. In classroom the 'Now' picture is a desk-top model, not a real Iasi street: can't be 'Then & Now' in the real sense. On the field trip it will work. The 1845-1890 engraving has no source line (museum? archive?)." | "Trimite fotografia" | Android share sheet (not shown) | 1-4 yes | Delighted, but needs a credit |

## Task 7. Language, voice

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S04-settings | "Limba: English / Română" (Română inked), "Date de utilizare: Trimite / Nu trimite" | "Easy. Useful if I have an English class." Page has an empty upper half, a bit odd. | Taps English | Whole app switches | yes | Fine |
| S20-menu | "Progres", "Ascuns de obiecte reale", "Setări", "Ieși din acest mod" | "Where is the voice switch? Not in the menu; it is on every card ('Oprește vocea'). With 25 phones, voices would clash. I'd want one global mute." | Uses card button; on S11 label becomes "Pornește vocea" (ui_ro) | pauses/resumes | 1 yes, 2 partly (per-card only), 3 yes, 4 yes | Wants global switch |

## Task 8. Leave and come back

Elena closes the app after the lesson. Next day she expects to resume. The kit says progress is saved per mode but every launch opens on S03, and in Anywhere the academy must be placed again. She is fine with that for herself but asks: "If the class continues next lesson on 25 phones, does each phone remember its own? And can I reset a phone for the next class?" Reset exists only per phone ("Ia-o de la capăt", S21). **Gap in kit**: nothing says what happens to a half-finished quest if phones are shared.

## Task 9. The larger app

S03 shows "La Balenă" and "Primul sediu al Universității", both "În lucru". She likes them: "La Balenă" and the 1987 student protest, and the 1860 founding are real curriculum. She would come back and would tell colleagues, but there is no date, no way to be notified, no way to suggest content. **Gap**: "În lucru" does not say when.

## In Iasi (field trip), key screens

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S34-guide-far | "Unde a stat academia", compass, "170 m", "în față, puțin la stânga", "Poziția ta (GPS) are o precizie de 5 m", "Deschide camera" | "Very clear. Compass + metres, good for kids. 'Ține telefonul orizontal' will have to be explained." | Walks with the class | S34b | yes | Confident |
| S35d-guide-warmer | Riddle text, "E aproape. Urmează cadranul", big red "Mai cald", "spre nord-est" | "Hot/cold game, kids will love it. But the dial itself disappears behind the words, no needle." | Walks NE | S35e | 1-4 yes | Amused |
| S36-city-camera-piece | Floating column, "Îndreaptă centrul ecranului spre piesă (la 5 m)", "Colectează" greyed (the "finding your exact place" step is text only in the kit) | "10 to 60 seconds of pointing at buildings, with 25 teenagers on a pavement. Hmm." | Aims, collects | S16 | 1-3 yes, 4 unknown (**needs a real test**) | Apprehensive |
| S37-city-menu | "În Iași / Academia Mihăileană", "Ascuns de clădiri" (Oprit / Pornit), "Setări", "Ieși din acest mod" | "'Ascuns de clădiri' means nothing to a pupil without an explanation. The backdrop switch isn't shown here." | Leaves it Off | -- | 1 yes, 3 no (no explanation), | Neutral |

Whole In Iasi quest is "several kilometres on foot" (ar-moments) with 4 stops over central Iasi, which is a half-day trip, not a lesson. The kit does not say it anywhere in the app.

---

## Findings

### P4-F1. No time estimate anywhere before starting
- Screen(s): S03, S05-modes-new
- Persona: P4   Severity: 3   Effort: small
- Heuristic(s): Visibility of system status; help and documentation
- What happens: The modes page shows "0 din 4 piese ale arcului" but never how long a mode takes or how far In Iasi walks. The team's estimate (20-40 min Anywhere, longer In Iasi, several km) lives only in the kit.
- Why it matters: A teacher plans 45-minute lessons and a field trip with permission slips. Without time and distance she cannot decide, and could start something a class cannot finish.
- Suggested fix: Add one line per mode: "Aprox. 30 min" / "Aprox. 2 ore, 4 km pe jos"; plus "poți continua mai târziu" (progress saved).
- Needs a real test: yes (real durations with a class)

### P4-F2. No teacher/class support (one phone, projector, 25 pupils)
- Screen(s): S03, S05-modes-new, whole flow
- Persona: P4   Severity: 3   Effort: large
- Heuristic(s): Flexibility and efficiency; match with the real world
- What happens: The kit shows no class mode, no way to cast the camera view, no group score, no teaching notes, no worksheet. AR cannot be projected unless Elena mirrors the phone; nothing mentions it. Each pupil needs an Android phone with ARCore (S07b is a dead end: "Acest telefon nu suportă ARCore").
- Why it matters: The use she wants is not supported or even acknowledged. Some pupils will have iPhones or old phones and be excluded.
- Suggested fix: A short "Pentru profesori" page (device requirements, how to mirror, suggested 2-3 pupils per phone, reset, time) and a printable summary of the four stops with sources.
- Needs a real test: yes

### P4-F3. Historical content has no visible sources
- Screen(s): S11, S16-knowledge-1, S12, S26-photo-preview, S32-ask-answer
- Persona: P4   Severity: 3   Effort: medium
- Heuristic(s): Trust / help and documentation
- What happens: The pages are detailed (dates, names like Gustav Freiwald, A. Costinescu) but no card, the progress screen, or the photo says where it comes from. The brief says materials come from the UAIC Museum, yet the app never says so on a content card. The 1845-1890 engraving on the print has only "Academia și arcul ei".
- Why it matters: A historian cannot recommend or cite unlabelled facts. Pupils learn "the app said so".
- Suggested fix: A small "Sursa: Muzeul UAIC, ..." line on each knowledge page and secret, and credit under the engraving.
- Needs a real test: no

### P4-F4. Wording inconsistencies in the history texts
- Screen(s): quest_ro (stop 2, finale 1890), S24-finale
- Persona: P4   Severity: 2   Effort: small
- Heuristic(s): Consistency and standards
- What happens: Stop 2 says "Colegiul Național", the 1890 finale card says "noul Liceu Național". The welcome says "Suntem în anul 1835" while the Stop 1 text says the building was inaugurated 16 June 1835 and used from Oct 1834: a teacher catches this. "academia va crește peste drum" and "un arc ... îi va uni" mix 1835 narration with 1845 events, which is fine in character but not flagged as foresight. Seal-2 secret ("Pompierii domnului") is interesting but tangential to the academy.
- Why it matters: Pupils copy names; a teacher will question accuracy.
- Suggested fix: Use one institutional name per period with the date ("Liceul Național, azi Colegiul Național") and check the Pompierii secret's link to the academy.
- Needs a real test: no

### P4-F5. Narrator voice is AI-made but the screen does not say so
- Screen(s): S11-story-greeting-1, S28-ask
- Persona: P4   Severity: 2   Effort: small
- Heuristic(s): Honesty / help
- What happens: The kit says the voice is AI-made, the card only shows "Mihail Sturdza, domnul Moldovei". Ask Sturdza answers (S32) are generated, though the screen does not state this, and the "Înscrisurile mele nu spun..." refusal shows it is source-bound but a pupil may think Sturdza "really said" things.
- Why it matters: Media literacy: a teacher must tell pupils what is invented. Pupils may quote "Sturdza said".
- Suggested fix: Discreet line: "Voce sintetică, texte după sursele Muzeului UAIC" on the first card and on S28.
- Needs a real test: no

### P4-F6. Ask Sturdza's honest refusal is good, but it makes the "why" question unanswerable
- Screen(s): S32-ask-answer
- Persona: P4   Severity: 2   Effort: medium
- Heuristic(s): Help users recognize recovery
- What happens: "Înscrisurile mele nu spun ce m-a îndemnat să înființez academia, așa că nu vreau să ghicesc. Poți să mă întrebi despre academie, despre oamenii ei sau despre locurile ei." The answer is honest, with a pointer to what to ask.
- Why it matters: Positive for accuracy (keep). But the very first question a pupil asks ("why did you found it?") gets a non-answer; no suggested questions on S28.
- Suggested fix: Keep the behaviour. Add 2-3 tappable example questions on S28 that the sources can answer.
- Needs a real test: yes

### P4-F7. Ask Sturdza locked with no visible reason; teacher can't preview
- Screen(s): S05-modes-new
- Persona: P4   Severity: 2   Effort: small
- Heuristic(s): Visibility of system status
- What happens: "Întreabă-l pe Sturdza" is grey and does nothing; the unlock text (`mode.ask.locked`: "Se deschide după ce termini unul dintre cele două moduri de mai sus") is not visible in the screenshot.
- Why it matters: Elena wonders if the app is broken, and cannot test it before the lesson.
- Suggested fix: Show the locked-reason line on the screen; consider a teacher unlock.
- Needs a real test: no

### P4-F8. App title stays English in the Romanian interface
- Screen(s): S05-modes-new (also S03 subtitle area)
- Persona: P4   Severity: 1   Effort: small
- Heuristic(s): Consistency and standards
- What happens: Big title "The Arch of Time" on a Romanian page; photo stamp too. The ui_ro key `app.title` is also English.
- Why it matters: Minor, but pupils and parents may find it odd; a Romanian name ("Arcul Timpului") would sound more school-appropriate.
- Suggested fix: Translate the title or state it is the app's brand name.
- Needs a real test: no

### P4-F9. Location permission required for a desk-top Anywhere session
- Screen(s): S06, S07-blocked-permissions (text)
- Persona: P4   Severity: 2   Effort: medium
- Heuristic(s): Match with the real world / privacy
- What happens: Location is required to start the camera even in Anywhere; the reason ("ca să știe unde este nordul") appears only if permission is refused, not before the Android dialog.
- Why it matters: Teaching 14-15 year olds: parents/school may object to location access; Elena wants to explain it before pupils tap "Don't allow".
- Suggested fix: One pre-permission sentence on S06/S05 for Anywhere, and consider not requiring location there.
- Needs a real test: yes

### P4-F10. Adjust screen is jargon-heavy for a classroom setup
- Screen(s): S10-adjust-move
- Persona: P4   Severity: 2   Effort: small
- Heuristic(s): Recognition rather than recall; minimalist design
- What happens: Readouts "×1.0", "fără orientare încă", "Fațada spre", 4 tabs, 3 buttons ("Așază din nou", "Transparent", "Gata"). Elena just taps "Gata", but the building will face an arbitrary way; a teacher wants it quick for 25 phones.
- Why it matters: Setup time multiplies by class size.
- Suggested fix: Offer "Gata" as the visually obvious default, hide the readouts under "Avansat".
- Needs a real test: yes

### P4-F11. Voice switch is per card, no global mute
- Screen(s): S11-story-greeting-1, S20-menu
- Persona: P4   Severity: 2   Effort: small
- Heuristic(s): User control and freedom; flexibility
- What happens: "Oprește vocea" is a button on each card; the menu S20 has no voice item (only Progres, "Ascuns de obiecte reale", Setări, "Ieși din acest mod"). Voice auto-plays when a card opens.
- Why it matters: 25 phones speaking Romanian at once, or pupils with no headphones, is chaos. She must silence every card on every phone.
- Suggested fix: A global "Voce: Pornit/Oprit" in Settings and the Menu, remembered across sessions; first-run question about headphones.
- Needs a real test: yes

### P4-F12. Teaching progress and score are not usable for a class
- Screen(s): S21-progress
- Persona: P4   Severity: 2   Effort: large
- Heuristic(s): Flexibility
- What happens: "Scor 60 din 400", seals, per-stop status, but only on one phone; no name, no export. The "Negăsită încă" labels hide stop names (good for suspense).
- Why it matters: She cannot grade or compare, and score is a motivator she would like to use.
- Suggested fix: A shareable "Rezultat" card (like the Then & Now print) with score and seals; optional.
- Needs a real test: no

### P4-F13. In Iasi: exact-place finding and group walking are unknown
- Screen(s): S34-guide-far, S36-city-camera-piece
- Persona: P4   Severity: 3   Effort: medium
- Heuristic(s): Visibility of system status; error prevention
- What happens: "Finding your exact place" (6 m and 14°) takes 10-60 seconds of pointing at buildings; the kit has no screenshot. Failure message "Nu a putut fi așezată aici (...). Privește în jur, apoi încearcă din nou". The ar-moments photos are from test streets, not the real Strada Arcu.
- Why it matters: Standing 25 pupils on a pavement while a phone fails to find its place, near traffic, is a real safety and management problem. The risk is unverified.
- Suggested fix: Test at the real stops with a class; add a "plan B" (read the card without AR).
- Needs a real test: yes

### P4-F14. Field-trip length and route are not planned by the app
- Screen(s): S34-guide-far, S35d-guide-warmer
- Persona: P4   Severity: 2   Effort: medium
- Heuristic(s): Help and documentation
- What happens: The guide shows distance to the next target only; nothing tells her the total route (the four stops across central Iasi, several km), order, toilets/shelter, or where to meet.
- Why it matters: She needs to prepare a route and a time budget. Pupils can also wander off.
- Suggested fix: Preview map of the four places in the "Pentru profesori" page; let the stops be done in any order.
- Needs a real test: no

### P4-F15. Real surroundings and pupil safety
- Screen(s): S36-city-camera-piece, S34-guide-far
- Persona: P4   Severity: 2   Effort: small
- Heuristic(s): Error prevention
- What happens: The camera screen asks to "Îndreaptă camera spre clădirile și strada" and aim at floating pieces; the guide asks to hold the phone flat. No "uită-te în jur" warning about traffic.
- Why it matters: Teenagers walking with eyes on screens in a city.
- Suggested fix: One-time safety card before In Iasi starts.
- Needs a real test: no

### P4-F16. Ask Sturdza requires internet
- Screen(s): S28-ask
- Persona: P4   Severity: 1   Effort: small
- Heuristic(s): Visibility
- What happens: The kit says answers need internet and "Nu există conexiune: verifică internetul" appears only after trying. School wifi may be blocked or slow with 25 phones.
- Why it matters: A class may hit "Prea multe întrebări într-un minut" (`ask.busy`).
- Suggested fix: Mention internet need on the Ask card; test load with 25 simultaneous users.
- Needs a real test: yes

### P4-F17. KEEP: quiz feedback and map game
- Screen(s): S17b-quiz-answered, S14-map, S14d-map-hint-circle
- Persona: P4   Severity: 0   Effort: --
- Heuristic(s): --
- What happens: Immediate green/faded feedback with a one-line explanation ("Corect. Cursul s-a deschis la Trei Ierarhi pe 20 noiembrie 1834..."); the map with a scoring and graduated hint circle teaches geography of Iasi and is competitive.
- Why it matters: Fits teaching; pupils can compare points.
- Suggested fix: Keep.
- Needs a real test: no

### P4-F18. KEEP: honest, readable, period-appropriate presentation
- Screen(s): S11, S16, S26, S34
- Persona: P4   Severity: 0   Effort: --
- What happens: Paper cards, serif type, large buttons, "Continuă"/"Mai departe", the compass guide and the Then & Now print look serious and school-appropriate; the finale's 1845/1890/1963 arc is a strong lesson in how and why heritage disappears.
- Suggested fix: Keep.
- Needs a real test: no

### P4-F19. "Atunci și acum" photo in classroom is not real "now"
- Screen(s): S26-photo-preview, S25-explore-done
- Persona: P4   Severity: 1   Effort: small
- Heuristic(s): Match with the real world
- What happens: In Anywhere the print says "Reconstruită de tine, 6 decembrie 2026" with the model on a desk, so "Atunci și acum" is slightly misleading; only In Iasi ("Unde se afla, ...") makes sense.
- Why it matters: Minor, but a teacher would keep it to the field trip.
- Suggested fix: Rename the Anywhere button to "Fă o fotografie cu academia".
- Needs a real test: no

---

## Closing answers (Elena)

**Best moment.** The 1963 finale and the honest "nu vreau să ghicesc" from Sturdza. Both show respect for facts.

**Worst.** Not knowing how long it takes, and finding nothing for me as a teacher: no sources, no class notes, no way to see a pupil's result.

**What I learned/remember.** The academy opened in 1835 in the Cazimir houses by the Tălpălari church, first course at Trei Ierarhi in Nov 1834, the arch (finished 1845, proposed by Asachi, drawn by Costinescu), demolished 1890, the academy demolished in 1963, and that the street name Arcu comes from it. I knew some, but the arch and the Voinescu houses were new.

**Fun?** Yes, the riddle + map + seal is a real game, and pupils would like the points. In class on a desk it is a gimmick; on the street it could be the real thing.

**Would I finish the quest?** Yes, in Anywhere in one or two lessons. The In Iasi walk only as a planned half-day trip, if a test at the real stops works.

**Recommend?** To history colleagues in Iasi, for grades 8-10, as a field activity; with a teacher guide, yes. To pupils directly, on their own, probably only the gamers.

**Expected but not there.** A teacher page, sources/bibliography, a "Despre Sturdza" biography page, estimated duration, a global mute, a way to see all pupils' scores, offline use, iPhone support, a short "What is this?" at first launch, and a link to the UAIC Museum. Compared to Google Arts & Culture or a Kahoot: those give the teacher a code, a leaderboard and a clear time.

## SUS (simulated)

| # | Statement | Score |
|---|---|---|
| 1 | I think I would like to use this system frequently | 3 |
| 2 | I found the system unnecessarily complex | 2 |
| 3 | I thought the system was easy to use | 3 |
| 4 | I would need the support of a technical person to use it | 3 |
| 5 | I found the various functions well integrated | 4 |
| 6 | I thought there was too much inconsistency | 2 |
| 7 | Most people would learn to use it very quickly | 4 |
| 8 | I found the system very cumbersome to use | 2 |
| 9 | I felt very confident using the system | 3 |
| 10 | I needed to learn a lot before I could get going | 2 |

Odd items (score-1): 2+2+3+3+2 = 12. Even items (5-score): 3+2+3+3+3 = 14. Total 26 x 2.5 = 65. This is a simulated score, not a measurement from real users.

SUS score: 65 (simulated)
