# P1 Ioana: simulated usability walkthrough (In Iasi, Romanian)

**Persona.** Ioana, 19, first-year UAIC student. Phone all day (Instagram, TikTok, games). Curious but impatient, skips long text, wants something to share. A friend sent the link. Romanian UI. Mode: In Iasi, walking between classes, 30 minutes free, mid-range Android, daylight, earphones in.
**Screens used:** the 15 common key screens and S34, S35d, S36, S37 (RO), plus `ar-moments.md`. No AR photos opened. S01, S02, S06, S07 and the map screens were not opened, so those are text-only judgements.
**Overall:** she enjoys the look and the voice, but the "30 minutes" budget and the several-kilometre route clash. She gives up after about stop 1 or 2. Later tasks continue "as if someone helped".

## Task 1. First launch

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S01-language (text) | Two entries: English, Română | "Română, obviously" | Taps Română | S03 | yes | fine |
| S02-consent (text) | Question "Ajuți la îmbunătățirea aplicației?" and a paragraph | "Not reading that" | Taps "Nu trimite" (equal weight, no default) | S03 | yes | mild annoyance |
| S03-places | Big title, rose card "Academia Mihăileană" with "Sugerat pentru tine"; two greyed places "În lucru" | "That one then, the others don't work" | Taps the academy | S05 | yes (the rose card is clear). Check 4: no hint of what the app is (no picture, no "AR") | neutral, a bit bland |
| (Android dialogs) | Location dialog for the nearest-place suggestion, per `flow.md` | "OK, why not" | Allows it | Distance shown on the card | yes | fine |
| S05-modes-new | App title in English ("The Arch of Time"), three rows, two arch emblems, "0 din 4 piese ale arcului". "Întreabă-l pe Sturdza" is faded | "In Iași vs Oriunde: I'm out in town, so In Iași." Not sure what "piese ale arcului" means yet | Taps "În Iași" | Location permission, then S34 | yes. Weak: she can't tell what she will see (AR? a game?). The faded Ask row has no visible reason on this screen | curious but vague |

Knows what the app is about? Only roughly ("a history walk game with the old school"). Chose: yes.

## Task 2. Start in In Iasi: guide to the academy

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S34-guide-far | Compass dial, huge "170 m", "în față, puțin la stânga". Small grey text "Mergi spre el" and "Poziția ta (GPS) are o precizie de 5 m" | "170 m, that's nothing, I'm basically there." Ignores the GPS line and the title sentence | Walks toward it, glancing at the dial. The dial only works flat, screen up, which she won't do while walking | The dial reads "Aici" at the place (S34b, text only) | 1 yes. 2 yes. 3 partly: "Mergi spre el" (walk toward "him"?) is unclear. 4 yes, the distance counts down | engaged, it is game-like |
| S34b (text) | "Aici" and "Deschide camera ca să vezi academia" | "Camera, go" | Taps "Deschide camera" | Camera locates her exactly | yes | |
| S36-city-camera-piece (text for the waiting steps) | "Îndreaptă camera spre clădirile și strada din jurul tău", then "Căutăm locul tău exact: 6 m și 14° (e nevoie de 3 m și 5°). Continuă să privești în jur" | "What are m and degrees? Am I doing it wrong?" Waits 10 to 60 s. | Waves the phone around | "Așezăm academia...", then "Academia a stat aici. Plimbă-te în jurul ei" | 1 yes. 2 yes. 3 no: numbers without a goal. 4 partly: the numbers change, but nothing says "almost" | impatient |
| AR (A08, text) | The academy at full size over the street (about 35 m wide) | "Cool, this is the shareable part" | Walks around it. Needs a real test | | yes | delighted |

## Task 3. The quest

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S11-story-greeting-1 | Title "Bine ai venit, noule vizitator", then a 7-line paragraph; "Oprește vocea" left, big "Continuă" | Earphones: the voice reads it, so she doesn't read the wall of text. "Oprește vocea" is a good button | Listens for a few seconds, taps "Continuă" | Seals card | yes | OK, the voice helps |
| S11b (text) | The seals card, "Găsește sigiliul" | "Wax seals, collectibles. Nice." | Taps | S11c | yes | |
| S11c-seal-to-find | Slip: "Arcul 0 din 4 piese găsite", "Sigiliul este la stânga ta (2.1 m)", disabled grey "Colectează" | She turns, sees the seal, taps. Grey button reads as broken until the seal is centred | Turns, then "În vizor: atinge Colectează" | S12 | 1 yes. 2 yes. 3 partly: why is the button grey? (the hint explains it only if read). 4 yes | engaged, a collecting game |
| S12-secret-1 (text) | "Paraclisul academiei" secret card | Skims | Taps "Continuă" | S13 | yes | |
| S13-riddle-1 | Title "Coloana stângă", kicker "Unde este următoarea piesă?", riddle "Un domn m-a înălțat în 1639...". Big "Deschide harta" | "A riddle, ok. But I don't know Iași well, I'm from elsewhere." The map button suggests she opens a map and taps | Reads about 3 lines, and in In Iasi mode the map is not in this flow (S35 shows the riddle plus the guide) | Per S35d: the guide points her anyway | 1 yes. 2 yes. 3 no for her: the riddle needs local knowledge (Trei Ierarhi), and the button says "Deschide harta" but In Iasi has no map (button label here is per Anywhere screen, gap) | stuck, then relieved |
| S35d-guide-warmer | Riddle text on top; huge red "Mai cald" and "spre nord-est" inside the dial | "Hot-cold game, I get it!" The guide solves the riddle for her | Walks. Looks up between cars | "Aici" at the place (S35e, text) | yes, strongly. Check 4 yes ("Mai cald") | the best part of the guide |
| Route reality (`ar-moments.md`) | "The 4 stops are spread over central Iași (several kilometres on foot)" | "30 minutes? I have classes." | **Gives up after stop 1 or 2.** Continues below as if helped | Task 3 not finished in the session | no: checks 1 and 4 fail across the session; no way to see the distance to all stops up front | disappointed |
| S36-city-camera-piece | Grey "Colectează" and "Îndreaptă centrul ecranului spre piesă (la 5 m)" | Same pattern as the seal: aim and tap | Aims, taps | S16 | yes | |
| S16-knowledge-1 | Title "Mănăstirea Trei Ierarhi", about 70 words, "1 din 2", "Mai departe" | Voice reads it, she skips the text. 2 pages is OK | Taps "Mai departe" twice | S17 | yes | slightly bored |
| S17b-quiz-answered | Question, a/b/c, green right answer, the others faded, explanation, "Următoarea întrebare" | "A quiz, fun." Because she half-heard the voice, she is right 2 of 3 | Taps answers | Result card: "N din 3 corecte" or "Sigiliul acestui loc rămâne ascuns" | yes. 4: she sees green and a score | competitive, likes it |
| S21-progress (via S20 Menu) | Arch emblem with 1 blue piece, "1 din 4 piese găsite", "1 din 5 sigilii", "Scor 60 din 400", stops "Negăsită încă" | "Good, I see where I am." The score seems to show only in Anywhere (per flow) | Checks once | | yes | liked |
| S20 / S37-city-menu | Menu: "Progres", "Ascuns de clădiri Oprit/Pornit", "Setări", "Ieși din acest mod" | "Ascuns de clădiri? No idea, leave it." | Doesn't touch it | | no for the switch: no explanation what it does | confused, ignores it |

If she does reach the end (as if helped): S24-finale-1 "Arcul se înalță din nou", "Privește cum trec anii", then 1845, 1890 and 1963. Short and visual, she would like this (AR photos A09 to A11). She would not read the "1963" text carefully but would get "demolished, now a block of flats".

## Task 4. Who was Sturdza, why does the academy matter

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S11 + S16 | Sturdza is only "domnul Moldovei" in the byline. The words "Eu am fondat academia" never appear | "A prince from the past. He founded the school, I think." | Nothing extra | She learns Sturdza = prince, 1835, academy demolished 1963 (S03 and finale) | partly: no one tells her why it matters to *her* until the final "Fiecare student din Iași pășește pe urmele ei" | mild |
| S05 "Întreabă-l pe Sturdza" | Faded, "Se deschide după ce termini..." only in ui text, not clearly on S05 | "Locked, whatever" | Skips | | no (see F9) | |

## Task 5. Ask Sturdza (as if helped to finish)

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S28-ask | Marble bust, "Ține apăsat ca să întrebi", "Scrie o întrebare" | "A talking statue! I'll film this for TikTok." | Holds the button, says "De ce ai înființat academia?" (like the screenshot) | S29 rose "Eliberează ca să întreabă", then the answer after 1 to 3 s | yes | excited |
| S32-ask-answer | Question in italics, answer: "Inscripțiile mele nu spun ce m-a îndemnat să înființez academia, așa că nu vreau să ghicesc" | "Boo. First question and he doesn't know. I asked the obvious one." Small hint "Poți să mă întrebi despre academie, despre oamenii ei sau despre locurile ei" | Reads it once, asks something sillier ("Ai avut telefon?") and expects a funny answer. What he says to off-topic questions is not shown (gap) | | 1 yes. 4 no: a refusal after the one question she most wants answered | disappointed, but the voice and the moving mouth are fun |

## Task 6. Then & Now photo

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S25-explore-done | Slip "Arcul este reconstruit...", big blue "Fă o fotografie „Atunci și acum”" | "Yes!" | Taps | S26 (needs the academy in view, else a hint) | yes | excited |
| S26-photo-preview | Printed-poster look: old engraving, "1845–1890", her photo, "2026", "Reconstruită de tine, 6 decembrie 2026", "The Arch of Time". "Salvată în galerie", "Trimite fotografia" | "This looks like something I'd post." Is it a Story-size portrait? It is tall and narrow | Taps "Trimite fotografia", sends to Instagram or a friend | Android share sheet | yes. Wants a wide choice of frames, but the one poster is fine. **The grey camera view in the screenshot is not what she will see** (needs a real test) | happy, the best deliverable |

## Task 7. Change language, turn voice off and on

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S04-settings | "Limba": English / Română, current one filled; "Date de utilizare" | "Easy" | Taps English | Whole app switches at once | yes. Reached from the gear (S03/S05) or "Setări" in S20 | fine |
| S11 "Oprește vocea" / "Pornește vocea" | On every card, left of the main button | Obvious. She turns it off when a friend calls, on again later | Taps both | Voice pauses or resumes | yes | keep |

## Task 8. Leave and come back the next day

She closes the app mid-walk. Next day: the app opens on **S03-places** (every launch). She expects to land in the quest "where I left it" and sees the places page, then S05 shows "1 din 4 piese ale arcului", which reassures her. She would tap the academy and "În Iași" and the guide would point to the next stop (progress is saved, S38 text: "data viitoare continui din același loc"). What she does not know: whether the walk should resume from the next stop or from the start. No notification or "continue" shortcut exists. She would not come back unprompted: nothing reminds her. See F10.

## Task 9. The larger app

S03: "La Balenă" ("reper al campusului studențesc și revolta studenților din 1987") and "Primul sediu al Universității", both "În lucru". "La Balenă" is a place she walks past, so she is interested (more than in the academy). She expects a date or a "notify me". Neither is shown, so she would probably forget. She might return if her friend says a new place is out.

# Findings

### P1-F1. The route is too long for the time a student has
- Screen(s): S05-modes-new, S34-guide-far, S35d-guide-warmer, `ar-moments.md`
- Persona: P1   Severity: 3   Effort: medium
- Heuristic(s): Match with the real world, user control, visibility of status
- What happens: On S05 "În Iași" promises "Mergi pe urmele academiei, prin locurile reale ale poveștii ei", with no length or time. The first guide screen shows "170 m", which suggests it is all nearby. `ar-moments.md` says the 4 stops are "several kilometres on foot", 20 to 40+ minutes of holding the phone up.
- Why it matters: Ioana, who has 30 free minutes, starts, completes 1 or 2 stops, and drops. She would not know it was long until she is already walking away from class.
- Suggested fix: On S05 show a rough time and distance ("circa 1,5 ore, 4 locuri în centrul Iașului") and allow stopping at a stop and resuming (already saved). Show all 4 stops on a small route overview. Consider a short "10 minutes: first stop and the academy" path.
- Needs a real test: yes (actual walking time)

### P1-F2. Riddle in In Iasi relies on local knowledge, and its button says "Deschide harta"
- Screen(s): S13-riddle-1, S35d-guide-warmer
- Persona: P1   Severity: 2   Effort: small
- Heuristic(s): Consistency, error prevention
- What happens: S13 shows "Un domn m-a înălțat în 1639...", main button "Deschide harta". In In Iasi the flow (S35) shows the riddle with a guide instead. S35 does not say "follow the dial to find the answer"; only "E aproape. Urmează cadranul" (when close).
- Why it matters: A student from another county does not know Trei Ierarhi. She wonders whether to solve it (and how), then gets "Mai cald" and just walks. The riddle becomes decoration.
- Suggested fix: For In Iasi, a line like "Nu știi unde? Cadranul te duce acolo." and a different button ("Pornește la drum", already in the UI texts as `quest.riddleWalk`). Confirm the S13 button in the In Iasi flow (the kit shows only the Anywhere version: gap).
- Needs a real test: yes

### P1-F3. Waiting text for "finding your exact place" has meaningless numbers
- Screen(s): S36-city-camera-piece (text only)
- Persona: P1   Severity: 3   Effort: small
- Heuristic(s): Visibility of status, help users recognise errors
- What happens: "Căutăm locul tău exact: 6 m și 14° (e nevoie de 3 m și 5°). Continuă să privești în jur". It can last 10 to 60 s.
- Why it matters: She does not know what "14°" means or how to look around (which buildings? how fast?). On a busy pavement between classes she would give up or tap away.
- Suggested fix: A progress bar or "aproape gata" cue, plus one plain line ("Mișcă-te încet și privește fațadele clădirilor, nu cerul"). Keep the numbers small, as a detail.
- Needs a real test: yes

### P1-F4. Long text walls on story and knowledge cards
- Screen(s): S11-story-greeting-1, S16-knowledge-1
- Persona: P1   Severity: 2   Effort: medium
- Heuristic(s): Aesthetic and minimalist design
- What happens: S11 is about 80 words, S16 about 70 words per page, 2 to 4 pages per stop. The voice reads them, so earphones save her, but the card text does not shorten with it.
- Why it matters: Without earphones she scrolls past it. She retains little: after the session she remembers "1835, prince, arch, demolished 1963", not the Cazimir, Freiwald, Asachi names.
- Suggested fix: One image or one big fact per page ("20 noiembrie 1834: primul curs, aici"), details behind "Citește mai mult". Keep the voice.
- Needs a real test: no

### P1-F5. Disabled "Colectează" looks broken
- Screen(s): S11c-seal-to-find, S36-city-camera-piece
- Persona: P1   Severity: 2   Effort: small
- Heuristic(s): Visibility of status
- What happens: The big grey "Colectează" says nothing; the reason is a small line above ("Sigiliul este la stânga ta (2.1 m)"). It turns enabled only when "În vizor: atinge Colectează".
- Why it matters: She taps the grey button first, nothing happens, and thinks the app is stuck. In daylight a grey disabled button may be hard to tell from an enabled one.
- Suggested fix: Put the reason in the button ("Caută sigiliul: la stânga") and give a clear "ready" state (colour change, pulse, haptic).
- Needs a real test: yes (glare)

### P1-F6. Ask Sturdza: first natural question gets a refusal
- Screen(s): S32-ask-answer
- Persona: P1   Severity: 2   Effort: small
- Heuristic(s): Help users recover, match with the real world
- What happens: To "De ce ai înființat academia?" he says "Inscripțiile mele nu spun ce m-a îndemnat să înființez academia, așa că nu vreau să ghicesc". The hint to ask about "academie, oamenii ei, locurile ei" follows.
- Why it matters: For a young, impatient user the "why" question is the first one. A refusal on it kills the delight. The behaviour for silly or off-topic questions is not shown (gap), and she will test it.
- Suggested fix: Show 3 tappable example questions that work ("Cine a proiectat arcul?", "Câți elevi aveau internat?"); give a short in-character answer ("Nu știu de ce, dar știu că...").
- Needs a real test: yes

### P1-F7. Ask Sturdza is locked behind finishing a mode, which is long In Iasi
- Screen(s): S05-modes-new
- Persona: P1   Severity: 2   Effort: small
- Heuristic(s): Visibility of system status, recognition
- What happens: The row "Întreabă-l pe Sturdza" is faded; the reason (`mode.ask.locked`, "Se deschide după ce termini unul dintre cele două moduri de mai sus") is not visible on the screenshot.
- Why it matters: The most "wow" feature (talking statue) is invisible to someone who stops early. She will not even know it exists. A person who gives up after stop 2 never finds it.
- Suggested fix: Show the unlock line under the faded row on S05, or let a short demo question run after the first piece.
- Needs a real test: no

### P1-F8. "Ascuns de clădiri" has no explanation
- Screen(s): S20-menu, S37-city-menu
- Persona: P1   Severity: 1   Effort: small
- Heuristic(s): Help and documentation
- What happens: Oprit/Pornit switch, no sub-line. (At the academy "Decorul" does have one.)
- Why it matters: She leaves it, or toggles it and sees the academy disappear behind real buildings, thinking it is a bug.
- Suggested fix: One grey line: "Clădirile reale din fața academiei o pot acoperi, ca în realitate."
- Needs a real test: yes

### P1-F9. Modes page does not say what the app is
- Screen(s): S03-places, S05-modes-new
- Persona: P1   Severity: 2   Effort: small
- Heuristic(s): Recognition rather than recall
- What happens: Text on S03/S05 describes content ("Înaintașa universității, demolată în 1963") but never says "realitate augmentată" or what you do on the phone. The app title on S05 is English (The Arch of Time) in the Romanian UI.
- Why it matters: A friend's link got her here; without the friend's pitch she would not know why to pick it over TikTok. "Piese ale arcului" is meaningless before the story starts.
- Suggested fix: One short line on S05 ("Vezi academia dispărută reconstruită în AR pe stradă") plus a preview image; translate or explain the title.
- Needs a real test: no

### P1-F10. Nothing invites her back
- Screen(s): S03-places, S38-leave-city
- Persona: P1   Severity: 2   Effort: medium
- Heuristic(s): Flexibility, user control
- What happens: Every launch opens S03, no "Continuă" shortcut; the other two places say only "În lucru" with no date or notification.
- Why it matters: Next day she must tap the academy, then "În Iași", then the guide. Nothing says what the next stop is until she is in the guide. The retention hook is missing.
- Suggested fix: On S03 show "Continuă: oprirea 2 din 4" on the academy card; offer "Anunță-mă" for the other places.
- Needs a real test: no

### P1-F11. Settings: a long paragraph for a yes/no
- Screen(s): S04-settings
- Persona: P1   Severity: 0   Effort: small
- Heuristic(s): n/a
- What happens: The screen is clear: language and "Trimite / Nu trimite" in the same visual weight. She finds it fast. Not a problem; the consent paragraph in S02 is the only wordy spot.
- Why it matters: Noted for balance.
- Suggested fix: none
- Needs a real test: no

### P1-F12. KEEP: the voice, with earphones
- Screen(s): S11, S16, S17b
- Persona: P1   Severity: 0   Effort: small
- What happens: Narration is automatic, with an obvious "Oprește vocea" / "Pornește vocea" on each card. With earphones in while walking it is the only way she takes in the story.
- Suggested fix: keep.
- Needs a real test: yes (voice quality, outdoor noise)

### P1-F13. KEEP: the Mai cald / Mai rece guide and the then-and-now poster
- Screen(s): S35d-guide-warmer, S26-photo-preview
- Persona: P1   Severity: 0   Effort: small
- What happens: "Mai cald" in huge red type is understood in one second and is playful. The poster (S26) is the shareable result she came for; it is saved to the gallery automatically.
- Suggested fix: keep. Maybe offer a portrait Story crop and a short caption for sharing.
- Needs a real test: no

### P1-F14. KEEP: quiz feedback
- Screen(s): S17b-quiz-answered
- Persona: P1   Severity: 0   Effort: small
- What happens: Green right answer, faded wrong ones, a one-line explanation, "Întrebarea 1 din 3". Game-like and short.
- Suggested fix: keep.
- Needs a real test: no

### P1-F15. Guide dial needs the phone flat while walking
- Screen(s): S34-guide-far
- Persona: P1   Severity: 2   Effort: medium
- Heuristic(s): Match with the real world, flexibility
- What happens: The compass works flat, screen up; otherwise the dial tells how to hold it (`guide.holdFlat`). The distance and text direction ("în față, puțin la stânga") help but the arrow depends on the dial.
- Why it matters: She walks with the phone upright, looking at it like Maps. She would hold it flat for a moment, then give up and use Google Maps (which she knows). Also "Mergi spre el" is vague.
- Suggested fix: Make the arrow work upright (like Maps), or offer "Deschide în Google Maps" for the place.
- Needs a real test: yes

# Closing answers (Ioana)

**Best moment:** "Mai cald" in red, and the poster at the end. Also the talking statue, if I got there.
**Worst:** Waiting for "Căutăm locul tău exact: 6 m și 14°" with cars going by, and realising the whole thing is kilometres, not 170 m.
**What do I remember?** Sturdza was a prince, the academy was from 1835, a school that was knocked down in 1963 near Strada Arcu, there was an arch. I do not remember the other names (Cazimir, Asachi, Costinescu...). Trei Ierarhi looks pretty.
**Fun?** Yes, in short bursts: the seal hunt, the quiz, the guide. Not the text.
**Would I finish?** Not in one go. Maybe a second day with a friend, if it were shorter. Probably not alone.
**Recommend?** To friends with a free afternoon, history or architecture fans, first-years who like exploring the city; not for a 10-minute break.
**Expected but missing:** a short intro clip or picture of what I will see; a "10 minutes" option; a leaderboard or something to compare with friends (apps like Pokémon GO or Geoguessr have it); a Story-size, filtered photo; a way to see all stops on a map at once; notifications for new places.

## SUS (simulated, Ioana)

| # | Statement | Score |
|---|---|---|
| 1 | I think I would like to use this frequently | 3 |
| 2 | I found it unnecessarily complex | 2 |
| 3 | I thought it was easy to use | 4 |
| 4 | I would need the support of a technical person | 2 |
| 5 | The functions were well integrated | 4 |
| 6 | Too much inconsistency | 2 |
| 7 | Most people would learn it quickly | 4 |
| 8 | Very cumbersome to use | 2 |
| 9 | I felt very confident | 3 |
| 10 | I needed to learn a lot before I could get going | 1 |

Odd items: (3-1)+(4-1)+(4-1)+(4-1)+(3-1) = 13. Even items: (5-2)+(5-2)+(5-2)+(5-2)+(5-1) = 16. Total 29 x 2.5 = 72.5. This is a simulated score from a persona, not a measurement of real users.

SUS score: 72.5 (simulated)
