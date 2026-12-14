# Findings, run 2: The Arch of Time (simulated study)

Merged from `persona_P1.md` to `persona_P7.md`. Severity: Nielsen 0-4. Sorted by severity, then by how many personas hit it. Everything is simulated; items about how AR feels in the hand are marked "needs a real test". Two screenshots (`S03-places`, `S10-adjust-move`) were opened in the synthesis to settle disagreements; both confirmed what the personas wrote.

## Severity 3: major

### F1. Ask Sturdza dodges "why did you found it?" and his follow-up offer has no "Yes"
- Screen(s): S32-ask-answer, S28-ask
- Seen by: P1, P2, P3, P5, P6, P7 (P4 praised the honesty)   Severity: 3   Effort: medium
- Heuristic(s): Help and documentation; Flexibility; Match with the real world (register)
- What happens: To the most natural question the bust says "Registrele mele nu spun de ce, dar vă pot spune când a fost inaugurat localul propriu al academiei. Doriți?" (EN: "My records do not say why... Shall I?"). The offer answers a different question, and the screen has no "Da/Yes" button: the user must find a chip, hold or type again. In RO he also switches to formal "vă / Doriți" while the story says "ai / îți" (P7, P5).
- Why it matters: The most novel feature ends in a dead end on the first try, for 6 of 7 personas. Same problem as run 1 F1, softer but still there.
- Suggested fix: (a) put a "Da" / "Yes" chip under any answer that ends in a question; (b) make the first example questions ones the sources can answer, and let him say what he does know about the founding (the 1834-1835 dates, the monastery) before declining. Use one register (tu) throughout.
- Needs a real test: yes (what people really ask)

### F2. Pale grey secondary text and faded options, weak for low vision and in sun
- Screen(s): S17b-quiz-answered, S03-places, S05-modes-new, S10f-adjust-options, S34-guide-far, S35d-guide-warmer, S32-ask-answer
- Seen by: P6, P2, P3, P7, P1   Severity: 3   Effort: small
- Heuristic(s): Aesthetic design; Accessibility (contrast, WCAG 1.4.3); Recognition
- What happens: Unchosen quiz answers fade almost to white on cream; "In the works", the descriptions on S05, "Walk towards it", the GPS line, the user's own question in S32 (grey italic) and the inactive tabs ("Fine controls") are pale. On `S03-places` the greyed places are clearly lighter than the body text.
- Why it matters: Outdoors in sun (P3, P6) and for older eyes (P2) the hints that say what to do next are the ones that disappear. Inactive tabs look disabled (P2, P7).
- Suggested fix: raise all secondary text to at least 4.5:1; keep "greyed" only for truly unavailable items and add a word ("Soon"); give unchosen quiz answers a border, not a fade.
- Needs a real test: yes (glare)

### F3. In Iași is 9 km and 2-3 hours with no short option, and its cost is only half shown
- Screen(s): S05-modes-new, S38-leave-city
- Seen by: P1, P3, P4, P6   Severity: 3   Effort: small (copy) to medium (a stop-by-stop mode)
- Heuristic(s): Visibility of system status; Flexibility and efficiency
- What happens: The page now says "Circa 9 km pe jos... 2 până la 3 ore. Folosește camera, GPS-ul și datele mobile." That is honest, but a student with 30 minutes (P1), a tourist on 40 % battery and roaming data (P3), a teacher with a 50-minute lesson (P4) and a one-handed visitor (P6) find nothing that says "do one stop now, continue later" (progress is saved per flow.md, but S05 doesn't say so), no stop list with distances, no data (MB) or battery hint.
- Why it matters: People who can't finish in one go don't start. Run 1 F3 is improved, not closed.
- Suggested fix: add a line "One stop takes about 15-20 minutes; your progress is saved" and show the four stops with distances before choosing; add a rough data/battery line.
- Needs a real test: yes (real durations)

### F4. Ask Sturdza stays locked until a whole mode is finished
- Screen(s): S05-modes-new
- Seen by: P1, P3, P4   Severity: 3   Effort: medium
- Heuristic(s): User control and freedom; Flexibility
- What happens: The reason is now written ("Se deschide după ce termini unul dintre cele două moduri de mai sus"), but the reward is 30 minutes or 2-3 hours away. P1 and P3 never get there in a real visit; P4's class can't use it in a lesson.
- Why it matters: The feature that sets the app apart is invisible to anyone who doesn't finish. Run 1 F13 is improved (reason now stated), the gate remains.
- Suggested fix: (a) unlock after the first stop, with a short "preview" question; (b) keep the lock, but show a sample answer on the greyed row so people see what they are working towards.
- Needs a real test: yes

### F5. The interface ignores the phone's text-size setting
- Screen(s): all, esp. S03, S05, S10f, S14c, S17b, S21, S34
- Seen by: P2, P6   Severity: 3   Effort: large
- Heuristic(s): Accessibility (WCAG 1.4.4 resize text); Flexibility
- What happens: `flow.md` says the interface text neither follows the phone's text size nor has its own size choice. Both personas who need large text are on it: small thin serif body text, small hints.
- Why it matters: A low-vision user and a 68-year-old cannot make the app readable, so they depend on the story being read aloud. Unchanged since run 1 F8.
- Suggested fix: follow the system font scale up to 200 %, or add three text sizes in Settings. Start with cards, quiz, slip.
- Needs a real test: yes

### F6. No way to use it with a class
- Screen(s): S05-modes-new, S21-progress
- Seen by: P4   Severity: 3 (for school use)   Effort: large
- Heuristic(s): Flexibility; Help and documentation
- What happens: One phone, one progress, no teacher page, no group mode, no projector view, no lesson timing. Unchanged since run 1 F9.
- Why it matters: A teacher is a multiplier: one class is 25 downloads. Without a school page the app is used by a teacher only privately.
- Suggested fix: (a) a one-page teacher guide (timings per stop, sources, worksheet), cheap; (b) later, a "demo on the projector" mode and a group code.
- Needs a real test: yes (with teachers)

## Severity 2: minor

### F7. Nothing brings the user back; the other places are dead cards
- Screen(s): S03-places, S05-modes-new
- Seen by: P1, P2, P3, P4, P5, P7   Severity: 2   Effort: small to medium
- Heuristic(s): Visibility; Flexibility
- What happens: "La Balena" and "Primul sediu al Universității" are greyed, "În lucru", no date, nothing to tap ("Anunță-mă"), no friend invite, no leaderboard. Every launch opens on S03.
- Why it matters: All seven would "look again", none has a way to be told. Same as run 1 F24/F27.
- Suggested fix: a "Notify me" toggle per place and a teaser image; "Share the app" after the finale.
- Needs a real test: no

### F8. A second wrong quiz round silently costs the seal; the wrong answer is not named
- Screen(s): S18-after-quiz, S18b-quiz-retry
- Seen by: P1, P2, P3, P4, P7   Severity: 2   Effort: small
- Heuristic(s): Visibility of system status; Error recovery
- What happens: "2 din 3 corecte... Mai încearcă o dată întrebările" with only one button; the card says a seal will appear but not why it matters (letter only if all five). After a second miss "the seal stays hidden" (flow.md), which no screen warns about. Answers are reshuffled, so elimination works (P7).
- Why it matters: Retry exists now (run 1 F10 improved) but a hidden penalty is a surprise.
- Suggested fix: name the missed question; on S18 say "One more try keeps the seal"; after the second miss show what the seal would have told.
- Needs a real test: no

### F9. The wait on "Finding exactly where you are" has no progress sign
- Screen(s): S36c-city-finding, S36d-city-finding-tip
- Seen by: P1, P3, P4, P6   Severity: 2 (P1 and P3 rated 3)   Effort: medium
- Heuristic(s): Visibility of system status
- What happens: One line, "Căutăm unde te afli exact. Privește încet clădirile din jurul tău", 10-60 s per the kit; the tip comes only after 20 s; the stone block already shows at the bottom (S36c), which P1 read as "done".
- Why it matters: In sun, on a drained battery, a grey screen for a minute reads as a freeze. The text is much better than run 1's "6 m and 14°" (F4, fixed) but the wait is still blind.
- Suggested fix: a slow progress ring or "Looking... 12 s", show the tip at 8 s, say how many seconds it usually takes.
- Needs a real test: yes

### F10. The map rules card is a block of penalty rules before the first tap
- Screen(s): S14h-map-help, S14c-map-miss
- Seen by: P2, P4, P5, P7   Severity: 2   Effort: small
- Heuristic(s): Aesthetic and minimalist design; Recognition
- What happens: Six rows ("o încercare greșită... scade 10 din cele 100 de puncte"; circles after 3 and 6 tries). P5 closes it unread, P2 is frightened by losing points, P7 would split it. After a miss "Acest loc valorează 90 de puncte" shows the loss.
- Why it matters: Rules are shown before there is anything to apply them to; points punish where children are least confident.
- Suggested fix: show two lines first (tap the map, a clue appears after a miss), keep the full key behind the ?; show points as a bonus, not a loss.
- Needs a real test: no

### F11. Riddle 1 needs local knowledge; In Iași the answer is free and instant
- Screen(s): S13-riddle-1, S35f-guide-answer-shown, S14c-map-miss
- Seen by: P1, P3, P5   Severity: 2   Effort: medium
- Heuristic(s): Match with the real world; Flexibility
- What happens: "Un domn m-a înălțat în 1639..." assumes knowledge of Iași; the written clue comes only after a wrong try that costs 10 points (Anywhere). In Iași "Arată răspunsul" gives the answer at once with no cost, and P1 used it without thinking.
- Why it matters: Visitors and children are stuck on step one or skip the riddle entirely.
- Suggested fix: show the written clue with the riddle in Anywhere (free first clue); in In Iași make the answer a second step ("Are you sure?") or give a hint first.
- Needs a real test: yes

### F12. The guide dial works only with the phone flat, which clashes with walking
- Screen(s): S34-guide-far, S35d-guide-warmer
- Seen by: P1, P3, P6   Severity: 2   Effort: medium
- Heuristic(s): AR safety and awareness; Flexibility
- What happens: The needle needs "screen up, held flat" while the card says "Look up at crossings". The words ("ahead, slightly to the left", "Warmer/Colder") do work without the needle, and "Open in a map app" is offered (kept: see Keep).
- Why it matters: One-handed walking with a flat phone in glare; eyes on the screen at crossings.
- Suggested fix: put "hold flat" next to the dial; make the text direction large; consider haptic-only steering.
- Needs a real test: yes

### F13. The Adjust screen: slip covers the model, switches are jargon, fine controls are on a pale second tab
- Screen(s): S10f-adjust-options, S10-adjust-move, S10g-adjust-folded
- Seen by: P4, P5, P7   Severity: 2   Effort: small to medium
- Heuristic(s): Recognition; Visibility; Aesthetic design
- What happens: In `S10-adjust-move` the slip covers the lower half of the screen, including the model's base, while the arrows move it. The first page is "Opțiuni" (two switches, "Transparent cât timp reglezi"), the real controls are under a pale "Reglaje fine" tab; the fold chevron isn't announced. P5 presses "Gata" at once and may end up with a tiny model.
- Why it matters: The one step every Anywhere user must do looks like a settings page.
- Suggested fix: open on the controls; show a size preset ("table / room / life size"); auto-fold the slip while a finger is on the model.
- Needs a real test: yes

### F14. Placement is not saved; the bust needs a second scan
- Screen(s): S22-leave-confirm, S27-ask-adjust
- Seen by: P2, P5, P7   Severity: 2   Effort: large
- Heuristic(s): Flexibility and efficiency
- What happens: "Data viitoare așezi din nou academia". Progress is saved ("Continuă: oprirea 2 din 4", run 1 F14 improved), but every return means a new scan, and Ask Sturdza another.
- Why it matters: Friction at each visit; in a small room (P7) the scan is the hard part.
- Suggested fix: remember the last surface type and skip the how-to card; offer "Place here again" as one tap. (Saving the placement itself is large and unreliable.)
- Needs a real test: yes

### F15. Story and knowledge pages are long, read aloud, with no skip
- Screen(s): S11-story-greeting-1, S16-knowledge-1, S12-secret-1
- Seen by: P1, P5 (P2 and P4 liked them)   Severity: 2   Effort: medium
- Heuristic(s): Aesthetic and minimalist design; Flexibility
- What happens: 7-9 lines of small serif text before one button. Skim readers tap on; the quiz then asks for names and dates from those pages.
- Why it matters: The part that teaches is skipped by the audience that most needs it; quiz failures follow.
- Suggested fix: a 2-line summary on top with "Read more"; pace the voice by card.
- Needs a real test: yes

### F16. The settings gear is top right, out of one-handed reach
- Screen(s): S03, S05, S11c, S34 (gear on every screen)
- Seen by: P6, P2   Severity: 2 (P6 rated 3)   Effort: small
- Heuristic(s): Accessibility (reachability, touch size)
- What happens: Language and usage data are only behind a small gear at the top right. The voice can also be switched from the speaker button on cards, so only language is fully hidden.
- Why it matters: For a one-handed user with a bag or child this is a stretch.
- Suggested fix: add a bottom "Settings" entry in the Menu; make the gear target at least 48 dp.
- Needs a real test: yes

### F17. Precise location is demanded for an indoor tabletop mode
- Screen(s): S06b-permission-card, S07-blocked-permissions
- Seen by: P2, P7   Severity: 2   Effort: medium
- Heuristic(s): Error prevention; Help
- What happens: The card explains why ("locația precisă, ca să știe unde e nordul"), a clear improvement (run 1 F5 improved), but refusing blocks the mode (S07), and Android's "Exactă / Aproximativă" dialog follows. Distrustful or indoors-only users hesitate.
- Why it matters: Users who refuse here can't play at all.
- Suggested fix: make north optional in Anywhere (play without compass, N/E/W hidden).
- Needs a real test: no

### F18. "Open camera" looks active at 170 m
- Screen(s): S34-guide-far, S35d-guide-warmer
- Seen by: P1, P4   Severity: 2   Effort: small
- Heuristic(s): Visibility of system status
- What happens: The big dark-blue "Deschide camera" button looks enabled in the screenshot; the kit says it is grey until near, and the screen doesn't say why.
- Why it matters: Tapping without effect looks like a bug (needs a real test to confirm the actual look).
- Suggested fix: when disabled show "Available when you are within 30 m".
- Needs a real test: yes

### F19. Icon buttons in Ask Sturdza are unlabelled and typing is a small icon
- Screen(s): S28-ask
- Seen by: P2, P7 (P3 notes hold-to-speak in a street)   Severity: 2   Effort: small
- Heuristic(s): Recognition rather than recall
- What happens: Keyboard, pencil (= move the bust) and menu have no words; "Ține apăsat ca să întrebi" is the one labelled action.
- Why it matters: Speaking aloud in the street or class is awkward; the quiet option is the least visible.
- Suggested fix: label "Scrie" next to the keyboard; replace the pencil with "Mută bustul".
- Needs a real test: no

### F20. Switch state shown by shape only
- Screen(s): S20-menu, S04-settings, S10f-adjust-options
- Seen by: P6, P2   Severity: 2   Effort: small
- Heuristic(s): Accessibility (WCAG 1.4.1 colour alone)
- What happens: Dark knob in a pale track (off) vs dark blue track (on) with no word.
- Why it matters: Low vision and glare make "is the voice on?" a guess.
- Suggested fix: add "On / Off" text beside each switch.
- Needs a real test: no

### F21. No visible sources or credit on history cards; the AI voice is not labelled where it speaks
- Screen(s): S16-knowledge-1, S26-photo-preview, S32-ask-answer
- Seen by: P4   Severity: 2   Effort: medium
- Heuristic(s): Help and documentation; Trust
- What happens: Dates and names without a source line; the museum is credited only in About ("How AI is used" is there too); the 1845-1890 engraving has no credit; S32 doesn't say the answer is AI-generated.
- Why it matters: A teacher can't cite it; others can't tell what is documented from what is told. Same as run 1 F21.
- Suggested fix: a "Sources" line under each knowledge page and a small "AI answer, from museum texts" tag on S32.
- Needs a real test: no

### F22. Narration autoplays in public places; headphone hint shows only once
- Screen(s): S11-story-greeting-1, S04-settings
- Seen by: P4 (P1 wore earphones)   Severity: 2   Effort: small
- Heuristic(s): Flexibility; Error prevention
- What happens: Every card is read aloud; the headphone note appears only on the first card. Voice off is saved globally (run 1 F12 fixed), but nothing asks first.
- Why it matters: A classroom of phones speaking at once; a quiet street.
- Suggested fix: on first launch ask "Read aloud? Headphones recommended".
- Needs a real test: no

### F23. Arm fatigue and standing to find seals while seated
- Screen(s): S08, S11c, S15, S09
- Seen by: P2   Severity: 2 (P2 rated 3)   Effort: large
- Heuristic(s): AR: arm fatigue
- What happens: Scanning and turning with the phone raised for about 30 minutes; the only break advice is "Un moment bun pentru o pauză" after a quiz.
- Why it matters: An older user quits before the end.
- Suggested fix: a "rest" button that pauses AR and keeps place; measure raised-arm time.
- Needs a real test: yes

### F24. No feedback while waving the phone to scan
- Screen(s): S08-scan-searching, S09-scan-ground
- Seen by: P5   Severity: 2   Effort: small
- Heuristic(s): Visibility of system status
- What happens: One line and a grey "Așază aici"; tips only after ~10 s; plain or shiny floors fail.
- Why it matters: A child keeps waving or gives up.
- Suggested fix: draw the detected floor patch as dots so movement shows progress.
- Needs a real test: yes

### F25. Sturdza is presented without critical context
- Screen(s): S05c-who-sturdza, S12-secret-1
- Seen by: P4   Severity: 2   Effort: small
- Heuristic(s): Match with the real world
- What happens: A friendly first-person narrator; nothing about his disputed reign or why the 1963 demolition was "pentru utilitate publică".
- Why it matters: A history teacher needs it for 14-15-year-olds.
- Suggested fix: a "For teachers" note or a neutral line in S05c; decide with the museum.
- Needs a real test: no

## Severity 1: cosmetic

### F26. Register mismatch: "ai/îți" in the story, "vă/Doriți" from Sturdza
- Screen(s): S32-ask-answer vs S11-story-greeting-1
- Seen by: P7, P5, P1   Severity: 1   Effort: small
- What happens: The narrator is informal and the bust formal; a child finds the bust "old".
- Suggested fix: pick one register per speaker, state it in the style guide.

### F27. Three counters (pieces, seals, score) overlap
- Screen(s): S21-progress, S11c-seal-to-find
- Seen by: P3, P7   Severity: 1   Effort: small
- What happens: The slip says "Arcul, 0 din 4 piese găsite" while the task is a seal; the score exists only in Anywhere yet shows on S21.
- Suggested fix: show only the counter that fits the current task.

### F28. Dead band at the top of the places and modes pages
- Screen(s): S03-places, S05-modes-new
- Seen by: P3, P7   Severity: 1   Effort: small
- What happens: About 200 px empty under the title (confirmed on the screenshot); with 10-20 places this page will need a layout anyway (see heuristics).
- Suggested fix: move the first card up.

### F29. Consent and permission texts are long for first-launch
- Screen(s): S02-consent, S06b-permission-card
- Seen by: P1, P5   Severity: 1   Effort: small
- What happens: "Ajuți la îmbunătățirea aplicației?" is a paragraph; both buttons equal weight, no default (deliberate, praised by P3).
- Suggested fix: two short lines and "Learn more".

### F30. "Cine a fost Sturdza?" is a pale outlined button at the foot of S05
- Screen(s): S05-modes-new, S05c-who-sturdza
- Seen by: P2, P5   Severity: 1   Effort: small
- What happens: The card exists (run 1 F2 fixed) but P5 never opens it and P2 doesn't connect the narrator with it.
- Suggested fix: link "Who is Sturdza?" from the first story card.

### F31. The photo share has no preview or caption, and the "Now" image looks like a rendering
- Screen(s): S26-photo-preview
- Seen by: P1   Severity: 1   Effort: small
- What happens: Strong one-tap share ("Trimite fotografia"), but no caption or hashtag; the kit photo looks like a plate, not a snapshot.
- Suggested fix: pre-fill a caption with the app link.
- Needs a real test: yes

## Keep

- **K1. Honest Sturdza**: "Registrele mele nu spun de ce" is trusted (P2, P4, P7); fix the dead end, not the honesty.
- **K2. Then & Now print**: saved automatically, one big share button, vertical card (P1, P3, P4, P5, P6, P7).
- **K3. Warmer / Colder guide** with a big distance and red/blue plus words, and "Open in a map app" (P1, P3, P6).
- **K4. Quiz feedback** (right/wrong tag plus a one-line explanation) and the hint ladder on the map (P3, P4, P7).
- **K5. Collecting loop**: red wax seal that glows, stone piece, score, five seals (P5, P1).
- **K6. Cards with one action** and the large bottom button; "You can lower the phone" lines (P6, P3).
- **K7. Global voice switch** with "Remembered for next time" and text for everything spoken (P3, P4, P6).
- **K8. Coach cards on first use** (S08b, S10e) and the explanation before the permission dialog (S06b) (P2, P7).
- **K9. Finale 1845 / 1890 / 1963** (P2, P3, P4, P7 named it a best moment; text-only in the kit, the AR rise and fall needs a real test).
