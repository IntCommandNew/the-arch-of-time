# Merged findings: The Arch of Time, simulated study run 1

Merged from the seven persona files (P1 Ioana, P2 Mihai, P3 Sarah, P4 Elena, P5 Luca, P6 David, P7 Andrei). Severity: Nielsen 0-4. Sorted by severity, then by how many personas hit it. Everything is simulated from the kit (text + screenshots); items marked "needs a real test" depend on how AR, glare, arm fatigue or the phone's settings really behave.

Note on the kit: where `kit/flow.md` and `02_SimilarApps.md` disagree (placement saved across launches), `flow.md` was followed (see kit-gaps.md).

---

## Severity 3: major

### F1. Ask Sturdza refuses the most natural first question
- Screen(s): S32-ask-answer, S28-ask
- Seen by: P1, P2, P3, P4, P5, P6, P7   Severity: 3   Effort: medium
- Heuristic(s): Help users recover from errors; Match with the real world; Flexibility
- What happens: The question every persona thinks of first, "why did you found the academy?" (RO "De ce ai înființat academia?"), gets "Inscripțiile mele nu spun ce m-a îndemnat să înființez academia, așa că nu vreau să ghicesc" ("my inscriptions do not say what moved me to found the academy, so I do not want to guess"). Nothing suggests questions he can answer.
- Why it matters: The first taste of the feature that is the app's headline ("only we have") is a refusal. P4 and P7 respect the honesty (keep it), but P1, P5 and P2 conclude "he knows nothing" and stop asking.
- Suggested fix: (a) Show 3 to 4 tappable example questions the museum's texts do answer under the "Hold to ask" button; (b) make the refusal useful: "I can't tell why, but I can tell you who built it and when. Ask me that?" with chips. Keep the honest refusal.
- Needs a real test: yes (how real users phrase questions; how often refusals happen)

### F2. No place to learn who Sturdza was (the "why it matters" is spread over cards)
- Screen(s): S03-places, S05-modes-new, S11-story-greeting-1, S16-knowledge-1, S28-ask
- Seen by: P2, P3, P4, P6, P7 (P1 and P5 never ask)   Severity: 3   Effort: medium
- Heuristic(s): Help and documentation; Recognition rather than recall
- What happens: Task 4 ("who was Sturdza, why does the building matter") has no direct answer. The only route is Ask Sturdza, which is locked until a mode is finished, and he refuses the "why" question (F1). Pieces of the answer are scattered over story and knowledge cards. P7 after the whole quest: "About Sturdza I remember only that he was domn, founded it and approved the fire brigade."
- Why it matters: The app's central character stays a name. A tourist (P3) or teacher (P4) cannot find the context they came for.
- Suggested fix: (a) A 30-second "Who was Mihail Sturdza?" card, reachable from S05 and from the story cards, with portrait; (b) a "People and dates" page on the progress screen (S21), unlocked as pages are read.
- Needs a real test: no

### F3. In Iasi: no time, distance, data or battery estimate before starting
- Screen(s): S05-modes-new, S34-guide-far, S37-city-menu
- Seen by: P1, P3, P4, P6   Severity: 3   Effort: small
- Heuristic(s): Visibility of system status; Error prevention
- What happens: S05 offers "In Iași" with no length. The route is several km on foot over four stops plus a walk back for the finale; each stop needs camera, GPS and (for Ask) internet. P1 has 30 minutes; P3 is on roaming data with 40 % battery; P4 must plan a class trip; P6 has a child and a bag.
- Why it matters: Users commit without knowing the cost, then abandon halfway, or return to the academy just for the finale (P3-F8).
- Suggested fix: On S05 add a line under each mode: "About 90 min, 4.2 km on foot, uses camera and GPS; works on mobile data (~X MB)" and, for Anywhere, "About 25 min, sitting". Let the user do stops in any order or stop and resume (progress is already saved).
- Needs a real test: yes (real walking time and data use)

### F4. "Finding your exact place: 6 m and 14° (needs 3 m and 5°)" is meaningless
- Screen(s): S36-city-camera-piece (text-only message)
- Seen by: P1, P3, P4, P6   Severity: 3   Effort: small
- Heuristic(s): Match with the real world; Visibility of system status
- What happens: While the app locates the user precisely it shows two technical numbers and "Keep looking around". Nobody knows what to do, how long it takes (P4: 10 to 60 s), or whether it works. Outdoors, in sun, at low battery (P3), small type (P6).
- Why it matters: This wait is on the critical path of every In Iasi stop. People will think it is frozen, lower the phone and quit, or wave the phone randomly.
- Suggested fix: (a) Replace numbers with a progress bar and an instruction: "Slowly look at the buildings around you, left to right"; (b) after 20 s add "Still searching, try facing a taller building"; keep the numbers only in a "details" tap.
- Needs a real test: yes

### F5. Camera and precise location demanded cold; the reason appears only after a refusal
- Screen(s): S06-starting, S07-blocked-permissions, (Android dialogs), S03-places
- Seen by: P2, P4, P7 (P6 and P3 accept without issue)   Severity: 3   Effort: medium
- Heuristic(s): Error prevention; Visibility of system status; Match with the real world
- What happens: S03 asks for location at once (to suggest the nearest place). In Anywhere the Android camera and location dialogs appear first; the explanation ("When asked, choose Precise") shows only on S07 after a refusal. P2 distrusts permission requests; P7 does not see why a room needs precise location; P4 (desk in class) asks the same.
- Why it matters: Distrustful users refuse, land on a dead-end-ish error and may quit. Anywhere seems not to need location at all, which feels like tracking.
- Suggested fix: (a) A short pre-permission card before the Android dialog: "The camera shows the academy in your room. Location helps keep it steady. Nothing is stored."; (b) check whether Anywhere can run without precise location, and drop the requirement if so.
- Needs a real test: yes (refusal rates)

### F6. "Collect" disabled vs enabled look too alike; the aiming hint is small
- Screen(s): S11c-seal-to-find, S15-piece-around
- Seen by: P1, P2, P6   Severity: 3   Effort: small
- Heuristic(s): Visibility of system status; Consistency; Accessibility (WCAG 1.4.11, 1.4.1)
- What happens: The button is greyed until the seal or piece is centred; the hint "The seal is ahead, slightly to the left (2.0 m)" changes to "In sight: tap Collect" in small type. P1: "looks broken". P6 cannot tell the two states apart outdoors. P2 is not told why it is grey.
- Why it matters: This is the core mechanic; failing here stalls the quest for low-vision and cautious users.
- Suggested fix: (a) Give the enabled state a strong colour and a short pulse, and a centre reticle that turns solid when aimed; (b) say once: "Aim the centre at the seal until the button lights up", larger text and a vibration when aimed.
- Needs a real test: yes

### F7. Pale grey secondary text and colour-only states, weak outdoors and for low vision
- Screen(s): S03-places, S05-modes-new, S17b-quiz-answered, S14d-map-hint-circle, S32-ask-answer, S34-guide-far
- Seen by: P6, P2, P7, P1   Severity: 3   Effort: small
- Heuristic(s): Accessibility (WCAG 1.4.3, 1.4.1); Aesthetic and minimalist design
- What happens: Descriptions on S03, the question echo on S32 (pale italic), "Suggested for you" and the greyed third quiz option are pale on cream. Right/wrong in the quiz is pale green/red; the third answer is only greyed. P6: unreadable in sun; P2: faded wrong answers.
- Why it matters: The period look costs legibility for exactly the users (older, low vision, outdoors) the In Iasi mode targets.
- Suggested fix: Raise secondary text to at least 4.5:1 contrast (ink, not grey); add an icon and word ("Correct"/"Not quite") to quiz states; keep the paper look.
- Needs a real test: yes (outdoor glare, measure contrast)

### F8. Interface text ignores the phone's large-text setting
- Screen(s): all, especially S03, S10-adjust-move, S11, S16
- Seen by: P2, P6   Severity: 3   Effort: large
- Heuristic(s): Accessibility (WCAG 1.4.4); Flexibility and efficiency
- What happens: `flow.md` states the interface does not follow the system text size ("to be confirmed on a phone") and the app has no accessibility settings of its own. P2 (large font) and P6 (largest text) both rely on it.
- Why it matters: For both, the text stays at the design size; they read every word slowly (P2) or cannot read (P6).
- Suggested fix: (a) Add an in-app text size (Normal / Large / Extra large) in Settings, affecting cards and buttons; (b) read the system font scale at launch and apply it.
- Needs a real test: yes

### F9. No support for use in a class or with a group
- Screen(s): S05-modes-new, S21-progress, S26-photo-preview
- Seen by: P4   Severity: 3   Effort: large
- Heuristic(s): Flexibility and efficiency; Help and documentation
- What happens: Elena has 25 pupils and one phone with a projector. Nothing shows how to mirror the AR view, run the quest in groups, or use the score ("Score N of 400", Anywhere only) per team. No teacher notes or worksheet. The photo in a classroom shows a desk, not a real "Now".
- Why it matters: A teacher is a multiplier audience; without class support she would try it once and not repeat it.
- Suggested fix: (a) A "For teachers" page: time per mode, learning goals, printable quiz; (b) group mode (shared screen, team scores). Start with (a).
- Needs a real test: yes (interview real teachers)

---

## Severity 2: minor

### F10. One wrong quiz answer loses the seal for good, with no retry
- Screen(s): S17b-quiz-answered, S18-after-quiz
- Seen by: P2, P5, P7   Severity: 2   Effort: medium
- Heuristic(s): User control and freedom; Error prevention
- What happens: S18 says "The seal of this place stays hidden this time" if not every answer is right. The kit shows no way to retry (P7: "permanently costs the seal and its secret"). Total of five seals also gates "A letter from the prince".
- Why it matters: Fun fails for the child (P5) who guesses; the "letter" reward becomes unreachable without "Start over" (which erases everything, S21c).
- Suggested fix: Offer "Try the questions again" once (after rereading) or allow only the missed question to be retried.
- Needs a real test: no

### F11. Long story and knowledge cards with auto voice and no skip
- Screen(s): S11-story-greeting-1, S16-knowledge-1
- Seen by: P1, P5, P7   Severity: 2   Effort: medium
- Heuristic(s): Aesthetic and minimalist design; Flexibility and efficiency
- What happens: Dense paragraphs read aloud as they open. The quiz depends on those pages (P5 skips, then fails the quiz, F10). P1 skips long texts.
- Why it matters: The target younger audience will skip and then be punished by the quiz.
- Suggested fix: Split pages into 3 to 4 lines, show a "Skip" next to "Continue", and state before the quiz which pages cover the answers ("Read again" link on each question).
- Needs a real test: yes

### F12. Voice control is per card, not global and not clearly remembered; voice autoplays in public
- Screen(s): S11-story-greeting-1, S20-menu, S04-settings
- Seen by: P2, P3, P4, P5, P6, P7   Severity: 2   Effort: small
- Heuristic(s): User control and freedom; Consistency; Flexibility
- What happens: "Turn the voice off" exists on each story card only; not in S04 or S20, not on the camera slip. The kit does not say whether the choice persists. The voice starts by itself, with no prompt about headphones (P3, P4 in a classroom, P7).
- Why it matters: A class or a tram stop is a bad place for unexpected audio; users must find the small toggle on every card.
- Suggested fix: One voice setting (On / Off) in S04 and S20, remembered, plus a one-time "Use headphones?" hint at S11.
- Needs a real test: no

### F13. Ask Sturdza is locked with no visible reason, and unlocked only after a whole mode
- Screen(s): S05-modes-new
- Seen by: P1, P3, P4, P7   Severity: 2   Effort: small
- Heuristic(s): Visibility of system status; User control and freedom
- What happens: "Ask Sturdza" is soft ink and cannot be chosen until a mode is complete; the kit does not show what it says. In Iasi the unlock may be an hour of walking away (P1, P3). A teacher cannot preview it (P4).
- Why it matters: The best feature looks broken, and the people who most want it (tourist, teacher) cannot reach it.
- Suggested fix: (a) Tap on the locked row shows "Unlocked when you finish a mode: 1 of 4 pieces found" ; (b) offer a free sample question on the modes page.
- Needs a real test: no

### F14. Placement is not saved; every launch opens on the places page; no "Continue"
- Screen(s): S03-places, S05b-modes-progress, S22-leave-confirm
- Seen by: P1, P2, P4, P5, P6, P7   Severity: 2   Effort: medium
- Heuristic(s): Recognition rather than recall; Flexibility and efficiency
- What happens: Progress is saved (good) but the academy must be placed again at each visit in Anywhere, and each launch opens on S03. Users are not told before leaving (P2). P7 compares with IKEA Place; `02_SimilarApps.md` lists placement as remembered, which contradicts `flow.md`.
- Why it matters: Coming back the next day costs two minutes of re-scanning and the user wonders if progress is lost.
- Suggested fix: (a) A "Continue: stop 3 of 4" button on S03 and S05; (b) tell the user at S22 "Next time you will place the academy again", or save the size and height.
- Needs a real test: no

### F15. Riddles assume local knowledge, and in In Iasi the guide already gives the answer
- Screen(s): S13-riddle-1, S35-guide-piece-far, S14-map
- Seen by: P1, P3, P5, P6, P7   Severity: 2   Effort: medium
- Heuristic(s): Match with the real world; Consistency
- What happens: "A prince raised me in 1639... Where am I?" needs Iași knowledge (P1, P3, P5, a child; P7 as a local finds it too easy). In In Iasi the compass already points to the place, so the riddle is decoration; the kit says "Open the map" is Anywhere only, yet S13's button reads "Open the map" (P1, P3 unsure). The map's real answer is one of many look-alike landmarks.
- Why it matters: Riddle and guide send two messages; the challenge is either impossible (tourist) or pointless (anyone following the arrow).
- Suggested fix: (a) In In Iasi use "Start walking" (the UI text already has `quest.riddleWalk`) and show the riddle as flavour; (b) in Anywhere give a first clue from the city names on the map.
- Needs a real test: no

### F16. Guide dial needs the phone held flat; no route; walking with eyes on the screen
- Screen(s): S34-guide-far, S35d-guide-warmer
- Seen by: P1, P3, P4, P6   Severity: 2   Effort: medium
- Heuristic(s): Match with the real world; Error prevention (safety)
- What happens: A straight-line compass and distance (e.g. "170 m", "ahead, slightly to the left") with the phone held flat, screen up. No street route, no warning about traffic, no way to pause. P3 keeps a map app open; P6 holds the phone with one hand while carrying a bag or a child's hand; P4 worries about 25 pupils at crossings.
- Why it matters: Real streets bend; the arrow can point through buildings. People look down while walking in a city.
- Suggested fix: Add a "Show on map" button that opens a map app at the stop, a safety line on S34 ("Look up at crossings"), and haptics or a spoken cue for direction.
- Needs a real test: yes

### F17. The Adjust screen is dense and full of jargon
- Screen(s): S10-adjust-move, S10b, S10c, S10d
- Seen by: P2, P4, P5, P7   Severity: 2   Effort: medium
- Heuristic(s): Recognition rather than recall; Aesthetic and minimalist design
- What happens: Four tabs (Move, Turn, Size, Height), readouts ("×1.0", "faces S", "no heading yet" in the Editor), "Hide base", "See-through", "Face south", plus gesture help. The scan hint says "floor" while the mode text says "table" (P7).
- Why it matters: A first-time user (P2, P5) only needs "put it down and look at it"; the screen asks for decisions about orientation and height.
- Suggested fix: Default to a one-step "Done" screen with "Make bigger/smaller" only, and hide Turn/Height/Base under "More"; replace "faces S" with a small compass or drop it.
- Needs a real test: yes

### F18. In Anywhere, texts speak of Iași and "here"; the "Then & Now" photo has no real "Now"
- Screen(s): S11-story-greeting-1, S13-riddle-1, S09-scan-ground, S26-photo-preview
- Seen by: P4, P7   Severity: 2   Effort: small
- Heuristic(s): Match with the real world; Consistency
- What happens: Quest texts talk about "here" and "where the academy stood", which is false on a desk or in a flat in Cluj (P7). S09 says "floor"/"ground", S05 says "table". The "Now" half of the photo shows a classroom or living room, not Iași.
- Why it matters: Weakens the sense of place in the mode that most people (not in Iași) will use.
- Suggested fix: A separate set of Anywhere sentences for the opening cards; call the photo "You and the academy" in Anywhere.
- Needs a real test: no

### F19. Small controls and out-of-reach top-right gear
- Screen(s): S03-places, S05-modes-new, S11-story-greeting-1, S28-ask, S20-menu
- Seen by: P6, P2   Severity: 2   Effort: small
- Heuristic(s): Accessibility (WCAG 2.5.8 target size); Flexibility
- What happens: "Turn the voice off", "Edit", "Menu", "Type a question" and the gear are small; the gear sits top right, out of thumb reach. "Ask him another question" looks like plain text (P6). Photo-taking needs aiming and a tap, unseen with one hand (P6).
- Why it matters: One-handed and low-vision users miss them.
- Suggested fix: 48 dp minimum, move frequent controls to the bottom, make "Ask him another question" a real button.
- Needs a real test: yes

### F20. Arm fatigue and floating pieces in a small room
- Screen(s): S11c-seal-to-find, S15-piece-around, ar-moments
- Seen by: P2, P7   Severity: 2   Effort: medium
- Heuristic(s): AR-specific (arm fatigue); Error prevention
- What happens: A full Anywhere quest holds the phone up for 20 to 40 minutes (P2 would stop after stop 2). Seals and pieces float about 2 to 3 m away, which in a small flat may land inside walls (P7).
- Why it matters: Sessions end early; items may be unreachable.
- Suggested fix: Offer "Rest" screens between stops with the phone down; let the user place pieces closer ("small room" setting).
- Needs a real test: yes

### F21. No visible sources; the narrator's voice is synthetic but not labelled
- Screen(s): S16-knowledge-1, S11-story-greeting-1
- Seen by: P4 (P2 praised the content as honest)   Severity: 2   Effort: medium
- Heuristic(s): Help and documentation; Visibility of system status
- What happens: History pages carry no references; wording differs between pages (P4-F4). The voice is AI-made but nothing says so.
- Why it matters: A teacher needs sources to rely on it; honesty about the voice matters for trust.
- Suggested fix: A "Sources" link on each page and an About screen: "Texts by the UAIC Museum; voice synthesised".
- Needs a real test: no

### F22. The hint circle on the map is described differently from how it looks; labels wash out
- Screen(s): S14d-map-hint-circle
- Seen by: P2, P7   Severity: 2   Effort: small
- Heuristic(s): Consistency; Visibility of system status
- What happens: Text says "the place is inside the gold circle" while the circle is pink/rose (P2); labels inside the circle are washed out (P7).
- Why it matters: The user doubts which area is meant.
- Suggested fix: Call it "the marked circle" and keep label contrast inside.
- Needs a real test: no

### F23. S25 points to a Progress button that is not on that slip
- Screen(s): S25-explore-done
- Seen by: P2   Severity: 2   Effort: small
- Heuristic(s): Consistency; Visibility of system status
- What happens: "Open your progress to read again or start over" while the slip shows only the photo button and Menu.
- Why it matters: The user searches for a button that is one level deeper (Menu > Progress).
- Suggested fix: Reword: "Menu > Progress" or add the button.
- Needs a real test: no

### F24. Nothing invites the user back or to share beyond the photo
- Screen(s): S25-explore-done, S03-places, S26-photo-preview
- Seen by: P1, P4, P7   Severity: 2   Effort: medium
- Heuristic(s): Flexibility; Aesthetic design
- What happens: The finale is the only high point. After it, there is no streak, no badge, no challenge to a friend, no preview of the next place (P1: "wants something to share").
- Why it matters: Retention depends on the larger app; P1 and P7 would come back only once it is richer.
- Suggested fix: A "Next place: La Balenă" teaser with a notify button, a shareable "I rebuilt the arch" card.
- Needs a real test: yes

---

## Severity 1: cosmetic

### F25. English app title on Romanian screens; mixed vocabulary; a cedilla glyph
- Screen(s): S05-modes-new, S01-language, S28-ask
- Seen by: P2, P4, P5, P7   Severity: 1   Effort: small
- Heuristic(s): Consistency
- What happens: "The Arch of Time" stays English in the Romanian modes page and on the photo; vocabulary varies ("Oriunde", "piese"); P7 saw a cedilla form in "Ţine apăsat ca să întrebi".
- Why it matters: Looks unfinished to P7 and P4.
- Suggested fix: Use "Arcul Timpului" in RO; check comma-below ș ț in the font.
- Needs a real test: no

### F26. Unexplained menu toggles and labels
- Screen(s): S20-menu, S37-city-menu, S10-adjust-move
- Seen by: P1, P2, P7   Severity: 1   Effort: small
- Heuristic(s): Help and documentation
- What happens: "Hidden by real objects", "Hidden by buildings", "Backdrop", "See-through"/"Transparent", "Hide base", "Editează" are not explained; P7 asks what the setting does in his room.
- Why it matters: Rarely used, but looks like jargon.
- Suggested fix: One-line description under each toggle.
- Needs a real test: no

### F27. Places page: empty top area, "Suggested for you" with a distance for someone far away, locked places without a hook
- Screen(s): S03-places
- Seen by: P3, P5, P7   Severity: 1   Effort: small
- Heuristic(s): Aesthetic and minimalist design; Match with the real world
- What happens: Empty top third (P3, P5); "Suggested for you" and a distance in km for P7 in Cluj; two greyed places ("In the works") with no description.
- Why it matters: Wasted first impression; no reason to wait for the other places.
- Suggested fix: A one-line teaser per locked place and hide the distance beyond 50 km.
- Needs a real test: no

### F28. Score logic is not explained
- Screen(s): S14-map, S21-progress
- Seen by: P5, P7   Severity: 1   Effort: small
- Heuristic(s): Visibility of system status
- What happens: "This place is worth 100 points", -10 per miss, "Score N of 400" Anywhere only; unclear what a good score is.
- Why it matters: Reduces the collecting motivation (P5 liked the scoring).
- Suggested fix: Show how points are earned on S21 and in In Iasi too.
- Needs a real test: no

### F29. Usage-data question: both buttons same weight, no default
- Screen(s): S02-consent
- Seen by: P5   Severity: 1   Effort: small
- Heuristic(s): Consistency (but also privacy-fair)
- What happens: P5 taps without reading.
- Why it matters: This is actually a fair design; only a child may choose at random.
- Suggested fix: Keep; shorten the text.
- Needs a real test: no

---

## Keep: what works and must not be lost

- **K1. Honest Sturdza** who says when the sources don't tell (S32): P4, P7 call it the best trust signal; keep the refusal, fix the dead end (F1).
- **K2. The Then & Now print** (S26): P1, P2, P5 call it beautiful and shareable; auto-saved to the gallery.
- **K3. The quiz feedback and the map hint ladder** (S17b, S14, S14d): instant explanation; fair 3-step hints; P1, P4, P5, P7.
- **K4. Warmer/colder guide with huge numerals** (S35d): P1, P6.
- **K5. Calm paper cards with one obvious button** (S11, S13, S16): P2, P6; the first line of the slip says what to do (P7).
- **K6. Spoken narration for every card** (P1 with earphones, P6, P2).
- **K7. Saved progress, one-tap language switch** (S04, S22): P3, P7.
- **K8. The finale 1845 / 1890 / 1963** (S24): P7's best moment; the arch rising and falling gives the quest an arc.
- **K9. Honest, concise privacy text** (S02, S04): P5, P7.
