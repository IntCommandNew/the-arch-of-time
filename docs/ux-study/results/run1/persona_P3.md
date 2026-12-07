# P3 Sarah, British tourist, In Iasi mode: simulated walkthrough

**Persona**: Sarah, 34, British, in Iasi for a weekend. No Romanian. Roaming data is limited. Likes history, uses Google Arts & Culture and museum audio guides. Own phone, battery 40%. Walking outdoors in bright sun with a map app open as well. Language EN. Mode In Iasi.
**Sources used**: flow.md, quest_en.md, ui_en.md, ar-moments.md, 19 key screenshots (S03, S04, S05, S11, S11c, S13, S16, S17b, S20, S21, S24-1, S25, S26, S28, S32, S34, S35d, S36, S37). The kit has no photos at the real places, so everything about GPS accuracy, glare and AR feel **needs a real test**.

## Task 1. First launch

| Screen | Sees | Thinks | Does | Result | CW check | Feeling |
|---|---|---|---|---|---|---|
| S01-language | Two languages (not screenshotted; read from flow) | "Fine, English." | Taps English | S03 | yes | Easy |
| S02-consent | "Help improve the app?"; "never sends your location" | "On roaming, will this use my data? It doesn't say how much." Declines to be safe | "Don't send" | S03 | yes | Slightly wary |
| (Android) | Camera / location dialogs, appear later | "Why does a history app want precise location?" Allows "While using the app" | Allows | continues | yes (the reason is shown only if she refuses, in S07) | Mild suspicion |
| S03-places | Pink card "Academia Mihăileană ... demolished in 1963. Rebuild its arch" with "Suggested for you"; two greyed places. Big empty band at the top | "A building that no longer exists, and I get to see it where it stood. Good." Greyed ones are "In the works" | Taps academy | S05 | yes | Intrigued |
| S05-modes-new | "In Iași" / "Anywhere" / "Ask Sturdza", each with "0 of 4 arch pieces" | "In Iași: walk to the real places. That's me." Does not know who Sturdza is. Ask Sturdza looks tappable here (not greyed in this screenshot) | Taps In Iași | location permission, S34 | yes for choice. No for "what do I need": no time estimate, no word on data use or battery | Keen, unsure about cost |

## Task 2. Start in In Iasi: guide to the academy

| Screen | Sees | Thinks | Does | Result | CW check | Feeling |
|---|---|---|---|---|---|---|
| S34-guide-far | "Where the academy stood", big "170 m", compass dial, arrow, "ahead, slightly to the left", "Your position (GPS) is precise to 5 m" | "Nice clean compass. But it's a straight line, and I'm in streets." Switches to the map app for the street route, the dial for direction | Walks; looks at dial in sun | Distance falls | 1 yes, 2 yes, 3 yes, 4 yes (distance counts down). Dial needs the phone held flat, awkward while walking and checking a map | Pleased, a bit juggling |
| S34b-guide-here (text) | "Here", "Open the camera to see the academy" | "OK, camera." | Open the camera | Camera finds place (10-60 s) | yes | Expectant |
| S36-city-camera-piece | Text only: "Finding your exact place: 6 m and 14° (needs 3 m and 5°). Keep looking around" | "What does 14° mean? I just swing the phone around the buildings." Keeps panning in glare | Pans | Eventually "The academy stood here. Walk around it" | 1 yes, 2 yes. 3 no: figures in metres and degrees mean nothing to her. 4 yes if it works | Impatient, battery watching |
| (AR A08) | The academy at full size over a street | "I'm looking at a building from 1835. This is the best bit." | Walks around | | yes | Delighted |

## Task 3. The quest

| Screen | Sees | Thinks | Does | Result | CW check | Feeling |
|---|---|---|---|---|---|---|
| S11-story-greeting-1 | "Welcome, new visitor", Sturdza text; "Turn the voice off" next to a big "Continue" | The voice starts aloud on the street. "No headphones, people will stare." Reads the text, mutes | Taps "Turn the voice off", Continue | Next card | yes | Like the text, embarrassed by sound |
| S11b (text) | "Answer every question at a stop correctly, and a seal appears" | "Collectibles with a catch. OK." | "Find the seal" | S11c | yes | Fine |
| S11c-seal-to-find | Red wax seal top-right; "Aim the centre of the screen at the seal (1.8 m away)"; "Collect" greyed | "Where? Oh, red seal." Greyed button explains itself | Turns, taps Collect | S12 secret (chapel) | yes | Playful |
| S13-riddle-1 | "The left column", riddle "A prince raised me in 1639... Where am I?" | "I'm a tourist. I have no idea. But it says Open the map." | Taps "Open the map" | **Map is Anywhere only; In Iasi uses S35 guide** (kit shows "Start walking" key but no In Iasi riddle screenshot) | 3 no: button text unknown for In Iasi; I can't tell from the kit. Gap | Unsure |
| S35-guide-piece-far / S35d-guide-warmer | Riddle shown at top as the instruction; compass arrow; at close range a huge red "Warmer" "to the north-east" | "The guide points anyway, so I don't need to solve the riddle." Follows the arrow to the stop, which is km away; also Googles "Trei Ierarhi". "Warmer/Colder" is fun and clear | Walks | "Here" -> camera | 1 yes. 2 yes. 3 partly: riddle is decoration if the arrow already leads. 4 yes | Amused, then tired by distance |
| S36-city-camera-piece | Piece 5 m away, "Collect" greyed. (S36 at a stop is not drawn in the screenshot; this is the stand-in) | "Another stone column. Cute." | Aims, Collect | Piece, then S16 | yes | OK |
| S16-knowledge-1 | "Trei Ierarhi Monastery", "The left column, piece 1 of 4", about 6 lines, "1 of 2" | "Good, I'm standing at the real monastery. Short and readable." Wants a photo of the real building and a plain 'what is this place' | Taps Next | Page 2 | yes | Interested |
| S17b-quiz-answered | Answers a/b/c; wrong red, right green; "Not quite. The course opened at Trei Ierarhi..." | "I just read this, I'll get it." Plausible she gets Q1 right; fun, not punishing | Taps answer, Next question | Result, seal if 3/3 | yes. Colour is the only right/wrong cue besides "Not quite", fine in sun? **needs a real test** | Satisfied |
| S18 / S19 | Seal or "stays hidden this time", next riddle | | | | | |
| S20-menu | "Progress", "Hidden by buildings" Off/On, "Settings", "Leave this mode" | "Don't need it." Opens only to find Settings | Backs out | | yes | Neutral |
| S21-progress | Arch with 1 piece blue, "1 of 4 pieces found", "1 of 5 seals", "Score 60 of 400", stop list with "Read again" | "Lovely summary. A history log I can reread." Score is Anywhere only so won't appear | Reads, Back | | yes | Pleased |

She would **do stops 1-2, maybe 3**, given a weekend and stops spread over "several kilometres" (ar-moments). Stops are in different parts of the city (Parcul Expoziției, Copou). She would likely complete 2-3 and give up the walk to the 4th unless it is on her sightseeing route (the UAIC main building is a sight she would visit anyway). After that she continues "as if" she finished, to see the finale.

| Screen | Sees | Thinks | Does | Result | CW check | Feeling |
|---|---|---|---|---|---|---|
| S24-finale-1 | "The arch rises again ... Back where the academy stood". Years 1845, 1890, 1963 follow | "I have to walk back to the academy site to see it." (guide.returnText) | Returns | Years pass; "a street and an apartment block" | 1-4 yes, though return trip is a cost | Moved by 1963, "ah, so that is what's there now" |
| S25-explore-done | "4 of 4 pieces found", big "Take a "Then & Now" photo" | "Yes!" | Taps | S26 | yes | Pleased |

## Task 4. Who was Sturdza, why does it matter

No bio screen. Sarah would learn it piecemeal from narrator cards: prince from 1834, opened the academy 1835, fire brigade (seal 2 secret), then 1860 university under Cuza. She would not know whether he was a good prince, what "Moldavia" was, or why the academy was demolished (only "public utility"). She would Google him. Ask Sturdza is the obvious route but locked until a mode is complete.

## Task 5. Ask Sturdza

| Screen | Sees | Thinks | Does | Result | CW check | Feeling |
|---|---|---|---|---|---|---|
| S05b (after completion) | Ask Sturdza now open | "Oh, I can talk to him." | Taps | S06/S27 place the bust: scan, adjust | 2 yes. 1 partly: needs a scan of ground and an Adjust screen to place a bust in the street | OK |
| S28-ask | Marble bust; "Hold to ask", "Type a question", "Edit", "Menu" | "On a pavement I'd rather type than talk to my phone." | Taps "Type a question" | S30 | yes | Charmed by the bust |
| S32-ask-answer | Question "Why did you found the academy?"; answer "My records do not tell what moved me to found the academy, so I will not guess at my own reasons." | "That is the one thing I wanted! Honest, but a dead end." Next asks "Who were you?" (no screenshot: unknown) | Reads | Answer + voice (needs internet) | 4 partly: answer ok, but no suggested questions | Disappointed, then respects the honesty |

## Task 6. Then & Now photo

| Screen | Sees | Thinks | Does | Result | CW check | Feeling |
|---|---|---|---|---|---|---|
| S26-photo-preview | Printed page: 1845-1890 engraving above, her photo below, "2026", "Rebuilt by you, 6 December 2026" (in city: "Where it stood, {date}"), "Saved to your gallery", "Share the photo" | "This is a keepsake, I'd post it." Not shown with real street behind, so cannot judge | Share | Android share sheet | yes | Delighted |

## Task 7. Language and voice

Gear on S03/S05 or Menu > Settings (S20/S04) shows "English | Română" side by side; switches at once. Easy. Voice: "Turn the voice off" is on every card; the kit doesn't say whether the choice stays for the next cards, so she may have to press it again. Gap. Narration was auto-played in public; she wants it off by default or a one-time headphones prompt.

## Task 8. Come back next day

Opens on S03; modes page shows "N of 4 arch pieces"; progress saved, In Iasi "carry on from the same place next time". Good. She expects to see "Continue" and the next riddle and hears nothing about it on S03. No reminder of where she was. Minor.

## Task 9. The larger app

She sees "La Balenă" and "The university's first home" "In the works". She'd expect more walkable places like this, with a push of "new place open" (but the app has no accounts). As a tourist she leaves Monday; she wouldn't return unless she returned to Iasi. Would recommend to others only if the app is on Play Store. "La Balenă" is a bit opaque to a non-local ("a landmark of the student campus").

## Findings

### P3-F1. Heavy cost, unannounced: data, battery, and time
- Screen(s): S05-modes-new, S34-guide-far
- Persona: P3   Severity: 3   Effort: small
- Heuristic(s): visibility of system status; user control
- What happens: In Iasi "needs mobile data and GPS" and the camera search "can take 10 to 60 seconds", the quest is "several kilometres on foot". None of this is on S05. Ask Sturdza needs internet.
- Why it matters: Sarah has limited roaming and 40% battery. Running AR camera and GPS for km may drain her phone and she'd find out mid-walk.
- Suggested fix: Add one line on S05 under In Iași: "About 2 hours on foot, uses GPS and mobile data, drains battery". Also say what is downloaded and whether offline use is possible.
- Needs a real test: yes

### P3-F2. Guide is a straight-line compass, not a route
- Screen(s): S34-guide-far, S35
- Persona: P3   Severity: 2   Effort: medium
- Heuristic(s): flexibility; match with real world
- What happens: "170 m", "ahead, slightly to the left". The dial works with the phone flat. She has to run a map app too.
- Why it matters: Juggling two apps in sun, with one hand. The dial can point through buildings. The stops are km apart.
- Suggested fix: Add "Open in Maps" for each stop (the coordinates exist), or a small walking-route map.
- Needs a real test: yes

### P3-F3. Riddles assume local knowledge, and in In Iasi the guide makes them moot
- Screen(s): S13-riddle-1, S35d-guide-warmer
- Persona: P3   Severity: 2   Effort: medium
- Heuristic(s): match with real world; consistency
- What happens: S35d shows the riddle ("Where am I?") but the guide arrow already points to the answer. A tourist cannot solve "Colegiul Național" by riddle anyway. The kit does not show an In Iasi version of S13 ("Open the map" is Anywhere only).
- Why it matters: Is the riddle a puzzle or just flavour? Sarah follows the arrow and ignores it; the puzzle part is lost. Or she's unsure whether she must solve it first.
- Suggested fix: In Iasi, tell her up front: "Follow the dial, the riddle tells you what you'll find." Or offer the answer name as a tap-to-reveal after the walk.
- Needs a real test: no

### P3-F4. "Finding your exact place: 6 m and 14° (needs 3 m and 5°)" is meaningless
- Screen(s): S36-city-camera-piece (text only)
- Persona: P3   Severity: 3   Effort: small
- Heuristic(s): help users recognize and recover from errors; match with real world
- What happens: Numbers and degrees, no picture of what to do. 10-60 s of pointing at buildings in bright sun.
- Why it matters: She will think the app is broken and give up at the first place, or burn battery. Cannot say if glare makes it fail.
- Suggested fix: A progress bar and plain words ("Pan slowly across the building fronts, not the sky or ground"), plus a short animation. Show elapsed time.
- Needs a real test: yes

### P3-F5. Voice starts automatically in public, no headphones prompt
- Screen(s): S11-story-greeting-1 and every card
- Persona: P3   Severity: 2   Effort: small
- Heuristic(s): user control; flexibility
- What happens: "Turn the voice off" is per card. Narrator voice plays aloud as each card opens. Kit doesn't say if the choice is remembered.
- Why it matters: A museum-audio-guide user expects headphones; here she's on a street. Embarrassing; she must hit the button on the first card, and perhaps every card.
- Suggested fix: First card: "Plug in headphones or the voice plays aloud" with Voice on/off; remember the choice; add a global switch in Settings.
- Needs a real test: yes (persistence)

### P3-F6. Ask Sturdza is locked behind a full mode, and a tourist cannot get "who was he"
- Screen(s): S05-modes-new, S05b, S28, S32
- Persona: P3   Severity: 3   Effort: medium
- Heuristic(s): flexibility; help and documentation
- What happens: "Opens once you finish one of the two modes above". S05-modes-new in the kit does not show that lock on the Ask row, so the lock is not visible there. No page that says who Sturdza was. The one answer in S32 ("My records do not tell what moved me...") is honest but unhelpful.
- Why it matters: The most natural first question from a visitor ("Who are you?") can't be asked until she's walked km. Tourists with a weekend may never reach it.
- Suggested fix: Unlock Ask Sturdza from the start (or a short "Who was Mihail Sturdza?" card on S05); show suggested questions on S28.
- Needs a real test: no

### P3-F7. Quiz, history and place names are for people who know Iasi
- Screen(s): S16-knowledge-1, quest_en stops 1-4
- Persona: P3   Severity: 2   Effort: small
- Heuristic(s): match with real world
- What happens: Tălpălari, Strada Arcu, Voinescu, Colegiul Național, Calimachi, Asachi, "Moldavia", all untranslated and without pronunciation or a one-line gloss. Quiz answers lean on remembering these names.
- Why it matters: She'd read them but not remember; "Strada Arcu" appears on S34 as a plain street name and she can't say it to ask for directions.
- Suggested fix: Short glosses on first use ("Colegiul Național, a high school"), and a map pin. Show a photo of today's building on each knowledge page.
- Needs a real test: no

### P3-F8. Walk-back to the academy for the finale
- Screen(s): S24-finale-1, guide.returnText
- Persona: P3   Severity: 2   Effort: small
- Heuristic(s): user control and freedom
- What happens: "Go back to where the academy stood to raise the arch." The piece at stop 4 is on Copou, far from Strada Arcu.
- Why it matters: A tourist who has just walked to the last stop faces another long walk before the best part, the finale.
- Suggested fix: Offer the finale on the spot (an optional "Watch here" version) or order the stops so the last is near the academy.
- Needs a real test: no

### P3-F9. Empty top third on text pages, glare unknown
- Screen(s): S03-places, S05-modes-new, S04-settings
- Persona: P3   Severity: 1   Effort: small
- Heuristic(s): aesthetic and minimalist design
- What happens: A big empty band between the title and the content; light-grey body text (e.g. "Alexandru Ioan Cuza University of Iași", descriptions).
- Why it matters: In bright sun, pale grey on cream reads poorly; the AR slip is only at the bottom of the screen so her thumb is fine.
- Suggested fix: Darker body text; use the empty band for a picture of the academy.
- Needs a real test: yes

### P3-F10. Keep: what works
- Screen(s): S35d, S11c, S17b, S21, S26, S34
- Persona: P3   Severity: 0   Effort: -
- What happens: "Warmer/Colder" is an instant hit; greyed "Collect" with an aim hint explains itself; quiz feedback is gentle ("Not quite") and explains; Progress with "Read again" suits a history fan; Then & Now print is a keepsake; the pink "Suggested for you" card is clear; the quest text is short enough to read while standing; EN/RO toggle is one tap.

## Closing answers (Sarah)

- **Best moment**: seeing the academy at its real size where it stood, then "Warmer" on the way. Also the 1963 card: "Where it stood, there is now a street and an apartment block."
- **Worst**: the "Finding your exact place: 6 m and 14°" wait under glare with the battery dropping, and the Sturdza answer that gave me nothing.
- **Learned / remember**: the academy opened in 1835 next to a church, grew across the street, had a stone arch joining two houses, was knocked down in 1963; Sturdza was the prince who founded it; Cuza turned it into the university in 1860. Of Sturdza himself, little beyond "prince".
- **Fun?** Yes, the first two stops. The guide is clever. Distance is the enemy.
- **Finish?** Probably stops 1-3 and the finale if the route fits; the 4th only if it's on my route to the University Palace.
- **Recommend?** To history-minded friends who like walking and have a charger; not to someone who just wants a quick look.
- **Expected but missing**: a single map showing all the stops, a short "about Sturdza" page, a download-for-offline option (Google Arts & Culture lets me save), a time/battery estimate, photos of the real sites, a "skip the walk, see the finale here" option, and an audio guide that works with headphones by default. No help page.

## SUS (simulated, Sarah)

| # | Statement | Score |
|---|---|---|
| 1 | I would use this frequently | 3 |
| 2 | Unnecessarily complex | 2 |
| 3 | Easy to use | 3 |
| 4 | Need technical support | 2 |
| 5 | Functions well integrated | 4 |
| 6 | Too much inconsistency | 2 |
| 7 | Most people learn quickly | 4 |
| 8 | Cumbersome | 3 |
| 9 | Felt confident | 3 |
| 10 | Needed to learn a lot first | 2 |

Odd items: (3-1)+(3-1)+(4-1)+(4-1)+(3-1) = 2+2+3+3+2 = 12. Even items: (5-2)+(5-2)+(5-2)+(5-3)+(5-2) = 3+3+3+2+3 = 14. Sum 26 x 2.5 = 65. This is a simulated score, not from a real user.

SUS score: 65 (simulated)
