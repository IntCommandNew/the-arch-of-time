# P6 David: simulated usability study, The Arch of Time (EN, In Iasi, outdoors)

**Persona:** David, 40, visitor to Iasi, strong myopia (low vision). Phone set to the largest text and high contrast, brightness at maximum. Often holds a bag or a child's hand, so he uses the phone one-handed (thumb only, bottom half of the screen is reachable; the top corners are not). Outdoors, in daylight glare. English texts. Mode: In Iasi.

Method note: walkthrough from `flow.md`, `quest_en.md`, `ui_en.md`, 19 key screenshots (EN) and no AR photos. Anything that depends on the live camera, GPS, glare, or how the phone's large-text setting really interacts with the app is marked "needs a real test". The kit states that the interface text does not follow the phone's text-size setting, and I treat that as given.

---

## Task 1. First launch

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S01-language (text only, not a key screen) | Two language entries, app name | "Fine, English." | Taps English | S03 | yes | calm |
| S02-consent (text only) | A card with a long "Help improve the app?" paragraph, two equal buttons | I can't read all this at arm's length in sun. I'll pick "Don't send" because I'm unsure. | Taps "Don't send" | S03 | 1 yes, 2 yes, 3 partly: long grey-ish text is hard to read | wary |
| S03-places | Big serif title "Historic places". Rose block "Academia Mihăileană" is easy to spot. The grey descriptions and "Suggested for you" (small blue) are faint. The gear is at the top right. Huge empty gap at the top, content is pushed down (good for my thumb). | "I tap the pink one." The two greyed places look like background, I can barely read "In the works". | Taps the academy with the thumb | S05 | yes (rose block + low position is easy to hit); no for the grey texts (contrast) | OK, a bit squinting |
| S04-settings | Language and Usage data as a big two-segment switch; the inked side shows the current choice. Description text is pale grey. | Not needed now. The gear is up in the corner, hard to reach with one hand. | Does not open it | none | 2 no for one-hand reach, 3 yes | mild annoyance |
| S05-modes-new | Large title, three rows. "In Iași" and "Anywhere" with small arch emblems. The "0 of 4 arch pieces" line is small blue. "Ask Sturdza" looks the same as the others, and its locked state is only "soft ink". | "I'm in Iasi, so In Iași." I can't tell Ask Sturdza is locked unless I tap. | Taps "In Iași"; Android location dialog (Precise) follows | S34 | 1 yes, 2 yes, 3 yes, 4 n/a | confident |

Success: yes. He knows the app is about an academy's arch and has chosen.

### P6-F1. Secondary text is pale grey on cream, too faint outdoors for low vision
- Screen(s): S03-places, S05-modes-new, S04-settings, S16-knowledge-1 ("The left column, piece 1 of 4"), S17b ("Question 1 of 3"), S34, S35d (hint lines)
- Persona: P6   Severity: 3   Effort: small
- Heuristic(s): Visibility of system status, accessibility (contrast), error prevention
- What happens: descriptions, "In the works", "0 of 4 arch pieces", "Walk towards it", "It's close. Follow the dial", "Your position (GPS) is precise to 5 m" are light grey, small, on cream paper. The main titles and body texts are fine.
- Why it matters: David reads the headline and nothing else. Status lines like "Walk towards it" and counters carry real information. Max brightness plus sun glare makes grey disappear.
- Suggested fix: raise all secondary text to near-black ink, set a minimum size, and check contrast of at least 7:1 (AAA) for body and status text.
- Needs a real test: yes (glare)

### P6-F2. The interface does not follow the phone's largest-text setting
- Screen(s): all (kit's "Things the app does not have")
- Persona: P6   Severity: 3   Effort: medium
- Heuristic(s): Flexibility and efficiency, accessibility
- What happens: David's phone is on the biggest text, but the kit says the app's text does not grow. He sets this up so that he does not have to pinch and squint, and the app ignores it. The "Turn the voice off" buttons, the "Edit"/"Menu" row and the one-line explanations stay small.
- Why it matters: the setting he relies on everywhere else silently does nothing, and the app has no setting of its own to compensate.
- Suggested fix: honour the system font scale, or offer a "Larger text" switch on S04 with at least a 1.5x step. Check that cards still fit.
- Needs a real test: yes (kit says "to be confirmed")

---

## Task 2. Start the experience (In Iasi: guide to the academy's place)

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S34-guide-far | Giant "170 m" in the dial, the compass needle (thick, dark), the big blue "Open the camera" at the bottom. | Excellent, this I can read. "Ahead, slightly to the left" is small grey, but the needle tells me. I need to hold the phone flat, which with a bag in the other hand means putting it flat like a plate. | Walks, glancing at the number | The distance shrinks | 1 yes, 2 yes, 3 yes, 4 yes (number changes) | pleased |
| S34b-guide-here (text only) | "Here", "Open the camera to see the academy" | I arrive. | Taps "Open the camera" (one-thumb reachable) | Camera locates, academy appears at full size | 1 yes, 2 yes | expectant |
| S36-city-camera-piece (text only for the finding messages) | Camera image behind a slip: "Finding your exact place: 6 m and 14° (needs 3 m and 5°). Keep looking around". | What are "6 m and 14°"? I can't see the long sentence well, and I'm holding the phone with one hand while trying to pan around. If it fails, "Couldn't place it here (...)". I don't know what happens now when it never reaches 3 m (gap). | Pans the phone slowly; one hand makes steady panning awkward | Eventually "Placing the academy..." then "The academy stood here. Walk around it" | 1 yes, 2 partly, 3 no (numbers are jargon), 4 partly (numbers do shrink) | impatient, unsure |

### P6-F3. "Finding your exact place: 6 m and 14°" is jargon in small type
- Screen(s): S36-city-camera-piece (text only)
- Persona: P6   Severity: 2   Effort: small
- Heuristic(s): Match with the real world, visibility of status
- What happens: the progress message uses metres and degrees plus a target "(needs 3 m and 5°)". There is no bar, colour or big word.
- Why it matters: a low-vision user cannot read a long sentence on a live camera image. He cannot tell if he is making progress or should walk elsewhere.
- Suggested fix: large word status ("Looking... Almost... Ready") plus a bar. Keep the numbers as small print.
- Needs a real test: yes

### P6-F4. Compass dial needs the phone held flat, which clashes with one-handed carrying
- Screen(s): S34-guide-far
- Persona: P6   Severity: 2   Effort: medium
- Heuristic(s): Flexibility, error prevention
- What happens: the dial works "with the phone held flat, screen up; held otherwise, the dial says how to hold it" (`guide.holdFlat`). David also has a bag or a child's hand.
- Why it matters: he must stop walking to point the phone. But the large distance number still works on its own, so it degrades OK.
- Suggested fix: keep the distance and the "ahead, slightly to the left" line big and readable even when the dial cannot work; consider also a voice read-out of direction.
- Needs a real test: yes

### P6-F5 (keep). Guide screens have huge numerals and one obvious button
- Screen(s): S34-guide-far, S35d-guide-warmer
- Persona: P6   Severity: 0   Effort: n/a
- What happens: "170 m" and "Warmer" in red are huge and in the middle; the "Open the camera" button is at the bottom, full width. Warmer/Colder are worded and coloured, so colour is not the only cue. This is the best screen for him.
- Suggested fix: use this scale elsewhere.
- Needs a real test: no

---

## Task 3. The quest

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S11-story-greeting-1 | Bottom paper card with serif body text of about 9 lines, big blue "Continue". "Turn the voice off" (small, wraps to 2 lines). | The voice reads it, so I don't need to squint. Good. Continue is easy to hit. | Listens, taps Continue | S11b | yes | pleasant |
| S11b-story-greeting-2 (text only) | "The academy's seals", "Find the seal" | Seals? Fine. | Taps | S11c | yes | OK |
| S11c-seal-to-find | A red seal at the top-right, a hint line "Aim the centre of the screen at the seal (1.8 m away)". "Collect" is a faint grey disabled button. "Edit"/"Menu" are small. | The seal is cropped at the top corner. The disabled Collect is barely visible grey on grey. I turn around but can't see the hint changes in the sun. | Aims at the seal, taps Collect when it lights | S12 | 1 yes, 2 partly (disabled vs enabled difference is subtle), 3 yes, 4 partly | slight frustration |
| S12-secret-1 (text only) | Card "The academy's chapel" | Fine, listens. | Continue | S13 | yes | fine |
| S13-riddle-1 | Riddle card in big serif text, "Open the map" button. | The riddle is long and literary: "A prince raised me in 1639..." In Iasi mode the guide carries the riddle, so I must work out the place myself. I don't know Iasi. | Taps "Open the map"? In Iasi mode the kit shows the guide (S35) instead; I follow the "Warmer" dial | S35 | 1 partly, 2 yes, 3 no (a tourist cannot answer "Where am I?" without knowing Iasi; the guide points anyway), 4 yes | puzzled, then relieved |
| S35d-guide-warmer | Giant red "Warmer", "to the north-east", the riddle text again above. | Fun, like hot and cold. | Walks, thumb on the button only at the end | Arrive "Here" | yes | pleased |
| S15 / camera at a piece (S36 text) | "Aim the centre of the screen at the piece (5 m away)", the stone piece low at the bottom edge, Collect greyed. | The piece is tiny at the bottom. | Pans, taps Collect | S16 | 1 yes, 2 partly, 3 yes, 4 yes | OK |
| S16-knowledge-1 | Serif body at about 7 lines, "1 of 2" tiny grey, big blue "Next". | The voice reads it: a big plus. I'd not read it, I'd listen. | Next | page 2, then "Answer the questions" | yes | fine |
| S17b-quiz-answered | Question in large serif; three answer rows a/b/c. Wrong row pinkish red, right row green, unchosen row greyed almost invisible. "Not quite. The course opened at ..." | I can see red and green but they are pastel and close in lightness. The words "Not quite." help. The answer c disappears (greyed). The question is read aloud. | Taps the answer with the thumb (rows are tall, easy) | Explanation, "Next question" | 1 yes, 2 yes, 3 yes, 4 yes | engaged |
| S20-menu | Big rows "Progress", "Hidden by buildings" (Off/On), "Settings", "Leave this mode"; "Back to the camera" at the bottom. | Easy, large, one-thumb. | Taps Progress | S21 | yes | good |
| S21-progress | Arch emblem with a blue piece; "1 of 4 pieces found" in small grey, "Score 60 of 400"; stops 1-4; stop 2 on rose paper. "Back" big. | Clear which one I'm on thanks to the rose highlight. Score: in In Iasi mode the flow says score is Anywhere only (kit inconsistency: the screenshot shows a score from the Anywhere mode). | Back | camera | yes | informed |
| S24-finale-1 | "The arch rises again", "Next". Years 1845, 1890, 1963 follow, with big numerals over the camera (S24-2..6 not opened; I rely on the text). | Cinematic, I'd enjoy listening. | Next x5 | S25 | yes | moved |

I would continue to the end: yes, if the walk between four places is acceptable with a child (it is a real walk across Iasi, see F7).

### P6-F6. Disabled and enabled "Collect" look too alike; hint text is small
- Screen(s): S11c-seal-to-find, S36-city-camera-piece
- Persona: P6   Severity: 3   Effort: small
- Heuristic(s): Visibility of system status, recognition
- What happens: disabled "Collect" is a pale grey button with whitish text; the enabled state is `In sight: tap "Collect"` (text change, presumably a blue button). The aiming hint "Aim the centre of the screen at the seal (1.8 m away)" is the only guide.
- Why it matters: with low vision and glare, David cannot tell whether he has aimed correctly and taps a dead button repeatedly, or waits.
- Suggested fix: when aimed, make a large centre reticle turn gold, add a haptic buzz, and make the button strongly blue with text "Collect now". Add a voice cue ("Now, tap collect").
- Needs a real test: yes

### P6-F7. Small controls on cards: "Turn the voice off", "Edit", "Menu", "Type a question"
- Screen(s): S11, S13, S16, S17b, S25, S28
- Persona: P6   Severity: 2   Effort: small
- Heuristic(s): Accessibility, error prevention
- What happens: the voice toggle is a small, two-line button next to the huge Continue/Next; "Edit"/"Menu" are thin outline buttons in light ink.
- Why it matters: for a one-handed thumb, an accidental tap on "Turn the voice off" silences the narration that David depends on instead of reading. It is also next to the main button. Low-contrast outline makes it hard to find the Menu.
- Suggested fix: bigger and clearer voice toggle with a speaker icon (on/off state visible), keep it away from the primary button, and make Menu a full-height bar.
- Needs a real test: yes

### P6-F8 (keep). Voice reads every card, bottom-weighted card layout
- Screen(s): S11, S16, S17b
- Persona: P6   Severity: 0   Effort: n/a
- What happens: the narrator reads the card, and the main button is always the large blue one at the bottom. This is the best match to a low-vision, one-handed user. Praise.
- Needs a real test: no (audio quality not testable)

### P6-F9. Quiz feedback relies on pale red and green plus a greyed third option
- Screen(s): S17b-quiz-answered
- Persona: P6   Severity: 2   Effort: small
- Heuristic(s): Accessibility (colour use)
- What happens: right/wrong are pastel green and rose; the other option fades to nearly invisible. "Not quite." / "Right." text exists, but there is no tick or cross icon on the rows.
- Why it matters: with low vision plus glare, pastel fills are weak, and if the voice is off he may not know which row was right.
- Suggested fix: add a tick and a cross symbol and a bold border to the chosen rows; do not fade the other option so far.
- Needs a real test: yes

### P6-F10. The long riddle relies on local knowledge in In Iasi mode
- Screen(s): S13-riddle-1, S35d-guide-warmer
- Persona: P6   Severity: 2   Effort: medium
- Heuristic(s): Match with the real world, help
- What happens: the riddle text sits above the dial; the guide points to the place anyway, so the visitor never needs to solve it. The kit does not say whether the riddle text is still the "instruction".
- Why it matters: the visitor may think he must solve it first and stall, or realise he can ignore it, which makes the riddle decorative.
- Suggested fix: one sentence under the riddle, "The dial already knows. Follow it, or solve the riddle first if you like."
- Needs a real test: yes

---

## Task 4. Who was Sturdza and why does the building matter

Through the cards: Sturdza is the prince of Moldavia who opened the academy in 1835 in Cazimir's houses next to the Tălpălari church, and the arch joined it to a second house across the street. The finale gives the rest: the arch was torn down in 1890 and the academy demolished in 1963 for an apartment block and a street. It became the University of Iasi in 1860. I remember this clearly because the voice told it. The kit shows no separate "about" page (gap: no way to review the story outside the quest except "Read again" in S21 and asking Sturdza).

## Task 5. Ask Sturdza

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S05 / S28-ask | Ask Sturdza is unlocked after a mode is done. Bust is big and clear. Slip: "Hold to ask" huge blue button, "Type a question", "Edit", "Menu" smaller. | Holding the button with my thumb while speaking suits me, one-handed. Typing with a tiny keyboard is hard for me. | Holds and says "Why did you found the academy?" | S29 then answer | 1 yes, 2 yes, 3 yes, 4 yes | excited |
| S32-ask-answer | His question in pale italic grey; answer in good serif text; "Turn the voice off"; "My records do not tell what moved me to found the academy..." | He does not answer why. That is a bit disappointing, but honest. The voice says it, so I need not read. | Listens, taps "Ask him another question" area | back to hold-to-ask | 1 yes, 2 partly (the "Ask him another question" line is plain text, not a button look), 3 yes, 4 yes | amused, a little let down |

### P6-F11. The question David would most want to ask gets "my records do not tell"
- Screen(s): S32-ask-answer
- Persona: P6   Severity: 2   Effort: medium
- Heuristic(s): Help users, match with the real world
- What happens: asked "Why did you found the academy?", Sturdza refuses to guess. It is honest, but it ends the exchange and a suggested follow-up is only in general terms ("Ask me about the academy, its people or its places").
- Why it matters: first-time questions are usually "why" questions. A dead end early reduces trust.
- Suggested fix: after a "no records" reply, show 2 or 3 big tappable suggested questions that the app can answer.
- Needs a real test: yes

### P6-F12. "Ask him another question" looks like plain text, and the question echo is pale italic
- Screen(s): S32-ask-answer
- Persona: P6   Severity: 1   Effort: small
- What happens: it is unclear that the line "Ask him another question" is a label rather than a control; the actual control is "Hold to ask" below. The asked question is in light grey italic.
- Suggested fix: make the question echo dark and drop the label, or make it a button.
- Needs a real test: no

## Task 6. Then & Now photo

| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S25-explore-done | "The arch is rebuilt", a large blue button "Take a "Then & Now" photo" | Easy, big. | Taps, points at the academy | S26 | yes | pleased |
| S26-photo-preview | A printed page: engraving above, my photo below, "2026", small caption "Rebuilt by you, 6 December 2026". "Saved to your gallery", big "Share the photo", "Close". | Beautiful. The captions are tiny, but the image is the point. With In Iasi the caption is "Where it stood, <date>". | Taps Share, uses the share sheet | Android share | yes | proud |

### P6-F13. Photo-taking needs aiming at the academy, one-handed and unseen
- Screen(s): S25-explore-done
- Persona: P6   Severity: 2   Effort: small
- Heuristic(s): Visibility, error recovery
- What happens: if the academy is not in view, a hint asks to turn to it (`photo.turnToAcademy`). It is a small message.
- Why it matters: David may tap repeatedly and not read the hint.
- Suggested fix: speak the hint and show it in large letters.
- Needs a real test: yes

## Task 7. Change language, voice off and on

Settings via Menu then "Settings" (S20/S37, big row, easy) or via the gear on S03/S05 (top corner, hard one-handed). The language switch is a big two-way segment; the current side is inked, good. The voice is toggled per card with "Turn the voice off"/"Turn the voice on". Gap: the kit does not say if the voice setting is remembered across cards (the button is on every card). He would expect one global switch. Not a blocker.

### P6-F14. Gear icon at the top right is out of thumb reach and small
- Screen(s): S03-places, S05-modes-new
- Persona: P6   Severity: 2   Effort: small
- Heuristic(s): Flexibility, accessibility
- What happens: the only way to Settings before a quest is a small gear in the top corner while all other controls sit at the bottom.
- Why it matters: one-handed with a bag, it needs a grip change or a second hand.
- Suggested fix: add a "Settings" row at the bottom next to "All places" (as the Menu already does in-game).
- Needs a real test: no

## Task 8. Leave and come back

Expects: opening the app takes him to the places page (S03), and all progress is saved (kit). I would expect to be asked "Continue where you left off?". The kit says "N of 4 arch pieces" shows on the modes page, which is enough, but the user must tap two screens to resume (Places, then In Iași). In In Iasi he carries on "from the same place next time", but he needs to walk back to the stop. No reminder is shown (gap: no notifications). Fine.

## Task 9. The larger app

S03 shows La Balenă and "The university's first home", grey, "In the works". I'd expect other buildings to be offered in the same way, and I would return if I were in Iasi again with a child. They are in faint grey and hard to read (see F1). I would like to see when they come ("Coming spring 2027").

---

## Further findings

### P6-F15. Walking across Iasi to four stops with a child and a bag; no way to pause or share the route
- Screen(s): S34, S35 flow, S38-leave-city
- Persona: P6   Severity: 2   Effort: medium
- Heuristic(s): Flexibility, help
- What happens: the quest is a real walk ("Walk to the real places"). There is no total distance, time, or accessibility note (stairs, pavement), and no way to see all four stops at once before walking.
- Why it matters: a person carrying a bag or holding a child's hand wants to know how long it takes. The kit shows only that progress is saved ("you carry on from the same place next time").
- Suggested fix: on S05 or S21 show "about 3 km, about 2 hours, in 4 stops" and let the user stop and resume.
- Needs a real test: yes

### P6-F16. Large-screen camera hint and outdoor glare
- Screen(s): S11c, S36
- Persona: P6   Severity: 2   Effort: medium
- What happens: the camera slip is cream paper with dark text, which works outdoors, but the live image behind it and a floating seal in a corner can disappear in glare (photos not opened; the kit states real phone tests were done at test places, not in Iasi).
- Needs a real test: yes

---

## Closing answers (David)

- **Best moment:** walking with "170 m" and the dial, then "Warmer". Big, clear, like a game. Also the voice reading everything so I did not have to read.
- **Worst:** trying to read the grey small texts in the sun and tapping a greyed-out "Collect" without knowing why. Also the fiddly "Finding your exact place: 6 m and 14°" message.
- **What I learned:** Sturdza, a prince of Moldavia, opened the academy in 1835 next to the Tălpălari church; an arch (1845) joined two houses across the street; the arch went in 1890 and the whole academy in 1963 for an apartment block; the academy became the University of Iasi in 1860. I remember the years because of the finale.
- **Fun?** Yes, the hot/cold walk and the finale. The quiz is fine because it is read aloud.
- **Finish the quest?** Probably yes, if the weather is good and the child is patient. Four walks is a lot with a child. I might finish two stops and return another day.
- **Recommend?** To tourists and families who like history and can walk; with a note that it is hard to read for people with weak eyesight.
- **Expected but missing:** a large-text option, a high-contrast mode, a single global voice switch, more audio guidance (spoken directions while walking, like Google Maps), a visible "how long is this walk" summary, a list of all four stops on a map up front, and a simple help page.

## SUS (simulated)

| # | Statement | David |
|---|---|---|
| 1 | I think I would like to use this system frequently | 2 |
| 2 | I found the system unnecessarily complex | 2 |
| 3 | I thought the system was easy to use | 3 |
| 4 | I would need the support of a technical person | 2 |
| 5 | The functions were well integrated | 4 |
| 6 | Too much inconsistency | 2 |
| 7 | Most people would learn this quickly | 3 |
| 8 | Very cumbersome to use | 2 |
| 9 | I felt very confident using it | 3 |
| 10 | I needed to learn a lot before I could get going | 2 |

Odd items (score-1): 1+2+3+2+2 = 10. Even items (5-score): 3+3+3+3+3 = 15. Sum 25 x 2.5 = 62.5. This is a simulated score from a persona, not a measurement from real users.

SUS score: 62.5 (simulated)
