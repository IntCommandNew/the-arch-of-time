# P3 Sarah, 34, British tourist, In Iasi, bright sun, roaming data, battery 40% (simulated, run 2)

Kit used: README, flow, quest_en, ui_en, ar-moments, 21 screenshots (16 key + 5 extras), 0 extra screenshots, 0 AR/phone photos (text of ar-moments only). Anything about AR feel or walking is marked "needs a real test".

## Walkthrough

### Task 1. First launch (S01 to S05)
| Screen | Sees | Thinks | Does | Result | CW (1 effect / 2 notice / 3 connect / 4 progress) | Feeling |
|---|---|---|---|---|---|---|
| S01-language | Two flags, English chosen | Fine, English. | Continue | S03 | y/y/y/y | Calm |
| S02-consent | "Help improve the app?" | Roaming... "anonymous", I'll say "Don't send", just in case. | Don't send | S03 | y/y/y/y. Good: equal weight, no default | Wary |
| S03-places | Big empty gap at top, then a card with "Academia Mihăileană" and a blue bar. Two greyed places "In the works". University band is the first thing | Uni app, ok. Gap is odd; is something loading? Tap the one open place. | Tap academy | S05 (Android location dialog appears too, P01 described; I'd tap "While using the app", Precise) | y/y/y/y; but n on "what is this app?": blurb says "forerunner... Rebuild its arch" which is vague | Curious |
| S05-modes-new | Title, then two long modes with arch icons; "Ask Sturdza" greyed | "About 9 km on foot, 2 to 3 hours, uses mobile data". Weekend, 40% battery, roaming. Hmm. Anywhere is "at a table or in a room", not what I came for. I pick In Iasi but worry. | Tap In Iași | Permission card (location) then S34 | y/y/y/n: nothing says how much data or battery; can I do just part and come back? (the text under 4 pieces suggests so, S05b only after) | Torn |

### Task 2. In Iasi: guide to the academy (S34, S34b, S36 series)
| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S34-guide-far | Big "170 m", compass, needle top-left; small grey "Walk towards it" | I have Google Maps open anyway; "Open in a map app" is right there, good. Compass needs phone flat, which I won't do walking. The distance is clear though. | Tap Open in a map app, walk | Maps opens with a pin (P36 described); guide carries on when back | y/y/y/y. Keep: map-app button | Relieved |
| S34-guide-far, sun | Light paper, dark text: readable in sun. Grey small text ("Walk towards it", GPS precision) low contrast | Can't read the grey bits in sun, never mind. | - | - | (low-contrast small text; needs a real test) | Fine |
| S34b-guide-here | "Here", buzz (kit text only) | Is this the actual spot? Pocket phone buzz may be missed in a noisy street. | Open the camera | Camera locates "precisely" | y/n on 2: if I miss the buzz, "Open the camera" grey->active is the only cue | Hopeful |
| S36c-city-finding | Grey screen, tiny box at bottom, one line "Finding exactly where you are. Slowly look at the buildings around you" | Sun on the lens, 10 to 60 s of waving the phone at strangers' buildings. No progress bar; is it working? | Wave phone | Eventually the academy at full size, "The academy stood here. Walk around it" | y/y/y/n: no sign of progress during 10-60 s; battery/data burn unknown | Anxious |
| S36 academy (AR-moments, text only) | Full-size building over real street | Wow if it works. Whether it feels right: needs a real test. | Walk around | - | needs a real test | (Excited, if it works) |

### Task 3. The quest (S11 to S25)
| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S11-story-greeting-1 | Card "Welcome, new visitor", voice reads; text fills the lower third; building behind | Headphones tip is good. I've no headphones in the street; voice from the phone speaker, embarrassing. I'd keep reading. In Iasi the card version says "all over Iași" (kit text). | Continue | S11b | y/y/y/y | Pleased |
| S11c-seal-to-find | Slip "The arch, 0 of 4 pieces found", "The seal is ahead, slightly to the right (1.0 m)", greyed Collect | Seal? Wax seal, quaint. Why is this still "Anywhere"-style here: in In Iasi I don't know if a seal is also hunted (kit shows Anywhere). | Turn phone, Collect | S12 chapel secret | y/y/y/y (in Anywhere); In Iasi version: kit gap | Playful |
| S13-riddle-1 | Riddle "The left column": "A prince raised me in 1639... Where am I?" | Hm. I don't know Iasi; "Trei Ierarhi" means nothing to me. The In Iasi card (kit text) says there's a "Show the answer" button on the next page. Good. | Next | S35 guide | y/y/y/y. Anywhere's map-tap is not my mode | Puzzled |
| S35d-guide-warmer | Big red "Warmer", "to the north-east", "Show the answer" small grey button | Hot-and-cold is a nice touch. Colour only (red/blue) would be lost in glare, but the word is there too. Without answer button I'd never solve it, so I'd tap it at once. | Show answer | S35f: "The answer: Trei Ierarhi Monastery", no penalty; 730 m behind me | y/y/y/y. Keep: no-penalty answer in walking mode | Relieved |
| S35f-guide-answer-shown | Answer in bigger type; Open in a map app now present | Good. 730 m is 10 min, fine. | Walk | - | y/y/y/y | Fine |
| S16-knowledge-1 | "Trei Ierarhi Monastery", "The left column, piece 1 of 4", dense paragraph, "1 of 2" | Proper museum-guide stuff, I like it, though I'm standing at a monastery gate reading a long paragraph in sun. Voice reads it: OK. | Next | Page 2, Answer the questions | y/y/y/y. Keep: "You can lower the phone while you read" | Absorbed |
| S17b-quiz-answered | Green "Right answer: At the Trei Ierarhi Monastery", explanation | Fair, answers are in what I just read. Feels like school but gentle. | Answer 3, Next | S18c / S18 | y/y/y/y. Keep: instant explanation | Satisfied |
| S18-after-quiz | "2 of 3 right ... Try again" | If I slip once, I redo all three; second miss hides the seal for good (flow). Not stated on the card. | Try again | S18b | y/y/n/y: consequence of a second miss is not shown here | Mild annoyance |
| S20-menu / S37-city-menu | Progress, a switch "Hidden by buildings", Leave this mode | The switch is gobbledygook to me. Where's "pause/save and quit"? "Leave this mode" is it; S38 says progress is saved. | Open menu | - | y/n/y/y: "Hidden by buildings" unexplained benefit | Neutral |
| S21-progress | Arch icon, "1 of 4 pieces", "2 of 5 seals", score 60 of 400 (score is Anywhere only per flow) | Good overview, "Read again". Seals vs pieces vs score: three counters is a lot. | Back | - | y/y/y/y | Fine |
| Stops 2 to 4 | (kit: same cards; 9 km, 2 to 3 h total) | At 40% battery with GPS and camera, I would stop after stop 1 or 2. **Gave up here** (battery, time, wanted lunch). Continue from here as if I came back: I don't know what the next In Iasi stops show; kit only shows stop 1 screens. Kit gap. | - | - | - | Tired |
| S24-finale-1 | "The arch rises again", Next; years 1845, 1890, 1963 follow | Lovely idea. In Iasi it happens back at the academy site (flow): so I must walk back there at the end. | Next ... Finish | S25 | y/y/y/y; but walk-back is easy to miss | Moved |
| S25-explore-done | "The arch is rebuilt", button "Take a 'Then & Now' photo", pencil, menu | Tick. Slightly odd: the big button text wraps to two lines. | Tap photo | S26 (needs academy in view) | y/y/y/y | Proud |

### Task 4. Who was Sturdza (S05c, S16, S11)
I'd find "Who was Sturdza?" only because it's at the foot of S05, quite small (two outline buttons at the bottom, grey). Text (kit): dates 1795 to 1884, prince 1834 to 1849, fire brigade, "he is the marble bust ...". CW: 1 y, 2 partly (blends with "All places"), 3 y, 4 y. Brief and enough; the quest cards add the real story (monastery, arch 1845, demolished 1963). The question "why does it matter?" is answered only implicitly (ancestor of the university). Feeling: Interested.

### Task 5. Ask Sturdza (S28, S30, S32)
Ask Sturdza opens only after finishing a mode (S05). If I stopped at stop 2 (battery), I never get it: **I'd feel locked out**; I'd go on "as if helped" and finish. Then Ask requires placing a bust again (S27, scan, adjust, with "Anywhere" style steps) at a pavement: needs a real test.
| Screen | Sees | Thinks | Does | Result | CW | Feeling |
|---|---|---|---|---|---|---|
| S28-ask | Bust, three italic chips, big "Hold to ask", keyboard | I'm in a street: not speaking to my phone. I'd type: "Why did you found the academy?" | Keyboard | S30 | y/y/y/y. Keep: example chips | Amused |
| S32-ask-answer | "My records do not say why I founded the academy, but I can tell you when the academy's own building was opened. Shall I?" | Not answering my real question, then asks "Shall I?" and there is no yes button: I'd have to ask again by typing or tapping the chip. | Tap chip "When was the academy's own building inaugurated?" | Answer (not in kit, I don't know what it says) | y/y/n/y: "Shall I?" has no "Yes"; chip is wording-wise the way | Slightly let down |
Requires internet (roaming data): kit says an answer takes a few seconds; no-connection message exists (ask.noConnection).

### Task 6. Then & Now photo (S25, S26)
Tap photo, preview: engraving above, my photo below, "Rebuilt by you, 14 December 2026" (in Iasi: "Where it stood, <date>"), "Saved to your gallery", "Share the photo". I'd share it to WhatsApp. CW y/y/y/y. Caveat: the "Now" picture in S26 is a grey-blue 3D model on a plain background (editor, no camera); how it looks over a real street needs a real test. Also the AR model is photographed from above on a table in the kit, not at street level. Feeling: Delighted. Keep.

### Task 7. Change language, voice off/on (S04)
Gear top right on every screen; Settings: Language radio, Voice switch with the helpful "Remembered for next time". Voice off then on: fine. CW y/y/y/y. Small issue: the gear is the same light circle on every dark/grey camera screen and is the only route; fine. Keep. Not tested: does a language change midway restart the card? Kit: "switches the whole app at once". Feeling: Fine.

### Task 8. Leave and come back (flow)
I'd close the app mid-walk. Next day: opens on places page (S03), then modes page shows "Continue: stop 2 of 4" (kit, P25). Language, voice, progress saved; In Iasi "you carry on from the same place". I'd expect to be sent to the next stop; I get the modes page first, then the guide. Fine. Gap: kit does not say what happens if I come back at home in England (guide shows 2000 km? I don't know what happens now). Feeling: Reassured.

### Task 9. Larger app (S03)
Two greyed places, "In the works", no dates, no "notify me". I'd think nice, UAIC will add more; I wouldn't come back for them unless I'm in Iasi again; no way to be told. CW 1 n (nothing to do), 2 n. Feeling: Mildly interested.

## Findings

### P3-F1. Cost of In Iasi (time, data, battery) not shown before choosing
- Screen(s): S05-modes-new
- Persona: P3   Severity: 3   Effort guess: small
- Heuristic(s): Visibility of system status; Help users plan
- What happens: "About 9 km on foot... 2 to 3 hours. Uses the camera, GPS and mobile data." No MB estimate, no battery warning, no "you can do one stop at a time" hint.
- Why it matters: A roaming tourist on 40% battery can't judge; she'd pick it unsure, drop out at stop 1 or 2.
- Suggested fix: Add "Works in stops: do one, come back later", a rough data amount, and "keep your phone charged / a power bank helps".
- Needs a real test: yes

### P3-F2. Long wait at S36c with no progress
- Screen(s): S36c-city-finding, S36d
- Persona: P3   Severity: 3   Effort guess: medium
- Heuristic(s): Visibility of system status
- What happens: One line "Finding exactly where you are. Slowly look at the buildings around you" for 10 to 60 s, no bar or count; the tip only appears after 20 s.
- Why it matters: In sun, glare and traffic, a tourist doesn't know if it works; battery drains; she might give up.
- Suggested fix: Show a progress sign or "this can take up to a minute", say the first time how to hold the phone; offer "Skip, show a picture" fallback.
- Needs a real test: yes

### P3-F3. Locked out of Ask Sturdza and the finale by length
- Screen(s): S05-modes-new, S05c-who-sturdza
- Persona: P3   Severity: 3   Effort guess: medium
- Heuristic(s): Flexibility and efficiency; User control
- What happens: Ask Sturdza opens only "once you finish one of the two modes above"; In Iasi is 9 km, 2 to 3 h.
- Why it matters: A weekend visitor may never see the best feature (talk to the bust, photo of the finale) because the unlock is too far.
- Suggested fix: Unlock Ask Sturdza after the first stop, or give a short "Taster" route of 1 to 2 stops.
- Needs a real test: no

### P3-F4. "Shall I?" has no Yes
- Screen(s): S32-ask-answer
- Persona: P3   Severity: 2   Effort guess: small
- Heuristic(s): Match between system and real world; Consistency
- What happens: "My records do not say why I founded the academy, but I can tell you when the academy's own building was opened. Shall I?" The only ways on are chips, hold, keyboard.
- Why it matters: The natural reply "yes" isn't a button; the answer doesn't answer a basic question (why found it?). The tester feels the guide is evasive.
- Suggested fix: Add a "Yes, tell me" chip as the first chip after such an offer; add a short "why" answer to the museum material.
- Needs a real test: yes

### P3-F5. Riddle is unfair to a non-local, answer button hidden behind a page
- Screen(s): S13-riddle-1, S35d-guide-warmer, S35f
- Persona: P3   Severity: 2   Effort guess: small
- Heuristic(s): Recognition rather than recall
- What happens: The riddle needs Iasi knowledge. In Iasi mode the compass leads there anyway ("Can you work out the place... If not, the next page has a 'Show the answer' button"); "Show the answer" is a small grey button above the faint line "It's close. Follow the dial".
- Why it matters: I'd miss the small grey button at first; the riddle text appears, but it's a puzzle I can't solve; the compass itself works though.
- Suggested fix: Make "Show the answer" a clearer outlined button, or say "Not from Iasi? Tap Show the answer" at the first riddle.
- Needs a real test: no

### P3-F6. Compass needs phone held flat; no walking-friendly fallback
- Screen(s): S34-guide-far, S35d-guide-warmer
- Persona: P3   Severity: 2   Effort guess: medium
- Heuristic(s): Flexibility; Error prevention
- What happens: Kit: the needle works with the phone held flat, screen up; text only says "ahead, slightly to the left", plus Warmer/Colder near. A map app is offered, but I have one open anyway.
- Why it matters: Walking with the phone upright (my habit), the needle may mislead; I'd rely on Google Maps and the app becomes a text reader.
- Suggested fix: Tell the user once: "Hold flat to use the compass, or use Open in a map app".
- Needs a real test: yes

### P3-F7. Warmer / Colder uses red/blue plus words
- Screen(s): S35d-guide-warmer
- Persona: P3   Severity: 0   Effort guess: small
- Heuristic(s): Aesthetic and minimalist design
- What happens: Big "Warmer" word in red with direction "to the north-east", a buzz.
- Why it matters: Keep. Works in sun because of the big word, not just colour.
- Suggested fix: Keep.
- Needs a real test: no

### P3-F8. Small grey text and empty gaps outside
- Screen(s): S03-places, S34-guide-far, S05-modes-new
- Persona: P3   Severity: 1   Effort guess: small
- Heuristic(s): Aesthetic design; Visibility
- What happens: S03 and S05 show a big empty band between title and the content; hints like "Walk towards it", "Your position (GPS) is precise to 5 m" and "Who was Sturdza?" are small grey (the latter two outline buttons).
- Why it matters: In bright sun the grey hints fade; the gap makes the page look unfinished or still loading.
- Suggested fix: Raise contrast of hints; use the gap for the arch emblem or a one-line "what is this app".
- Needs a real test: yes

### P3-F9. Three counters: pieces, seals, score
- Screen(s): S21-progress, S11c
- Persona: P3   Severity: 1   Effort guess: small
- Heuristic(s): Match with the real world; Minimalism
- What happens: "1 of 4 pieces found", "2 of 5 seals", "Score 60 of 400". The score is for Anywhere only (flow), yet it shows here in my sample screen.
- Why it matters: I only needed "stop 2 of 4". Seals are explained only in the small italic footnote.
- Suggested fix: Lead with stops; explain seals in the first seal card; hide the score in In Iasi.
- Needs a real test: no

### P3-F10. Second wrong quiz round silently costs the seal
- Screen(s): S18-after-quiz, S18b
- Persona: P3   Severity: 2   Effort guess: small
- Heuristic(s): Visibility of system status
- What happens: S18 says "Try the questions once more: if they are all right, a seal will appear." Only flow tells that after a second miss the seal stays hidden.
- Why it matters: I'd be surprised to lose a secret with no warning; the secrets are the best story bits.
- Suggested fix: "This is your last try for this seal." on S18.
- Needs a real test: no

### P3-F11. No warning that Ask Sturdza needs data / voice in the street
- Screen(s): S28-ask, S05-modes-new
- Persona: P3   Severity: 2   Effort guess: small
- Heuristic(s): Help users recover; Status
- What happens: Hold to ask is the big button (speaking on a street); typing is a small keyboard icon beside it; answers need internet (roaming).
- Why it matters: Typing is my real mode and the data use is unknown.
- Suggested fix: Make the keyboard button labelled "Type"; note "needs internet" on the Ask entry.
- Needs a real test: no

### P3-F12. Places page offers no way to follow the other places
- Screen(s): S03-places
- Persona: P3   Severity: 1   Effort guess: small
- Heuristic(s): User control
- What happens: Two cards "In the works", no dates, nothing to tap.
- Why it matters: Interest gets no hook; I won't come back by myself.
- Suggested fix: "Tell me when ready" (needs an email, so offer a link to the university page) or a month.
- Needs a real test: no

### P3-F13. Praise (keep)
- Screen(s): S34, S35f, S16, S17b, S26, S04
- Persona: P3   Severity: 0   Effort guess: small
- Heuristic(s): -
- What happens: Open in a map app; no-penalty answer; museum-quality short pages with "You can lower the phone"; quiz explanations; the Then & Now print saved and shareable; Voice switch with "Remembered for next time"; "Don't send" and "Send" same weight.
- Why it matters: Fits a tourist: no account, no ads, English throughout.
- Suggested fix: Keep.
- Needs a real test: no

## Kit gaps (I don't know what happens now)
- In Iasi stops 2 to 4: no screens of how the piece/seal collection looks there; no distance/time between stops; whether a stop can be skipped.
- What the typed answer to the chip question says; what happens after "Shall I?".
- What happens when I come back in another country (guide with a huge distance).
- Battery warnings, data use, voice download ("voice.download" appears in the text list; I don't know when it appears).
- How the AR actually feels in sun: needs a real test.

## In my own voice
Best moment: choosing Open in a map app, and the red "Warmer" word; and the 1845/1890/1963 finale idea plus the Then & Now print. Worst: standing in glare waving the phone at buildings with "Finding exactly where you are", not knowing whether it works; and "Shall I?" with nowhere to say yes.
Learned: the academy was in Iasi from 1834 at Trei Ierarhi, moved to the Cazimir houses next to Tălpălari church in 1835; Sturdza was prince 1834 to 1849, also set up the fire brigade; the arch at Strada Arcu was torn down in 1890; building demolished 1963; it became the university in 1860.
Fun? The story, yes; the logistics (9 km, battery, data) no. I would not finish all four stops on a weekend; I'd do one or two, maybe a third on the way to Copou. I'd recommend it to history-minded visitors with time, a charged phone and a local SIM; not to a quick-sightseeing tourist.
Expected but missing: an audio-guide style short "tour" (like museum guides) with a map of all stops, offline download for roaming (Google Arts & Culture style), a clear time/data estimate, text size or zoom, and an easy "pause and resume here" statement on the first screen.

## SUS (simulated, as Sarah)
1 use frequently: 2; 2 unnecessarily complex: 2; 3 easy to use: 3; 4 need tech support: 2; 5 functions well integrated: 4; 6 too much inconsistency: 2; 7 most would learn quickly: 4; 8 cumbersome: 3; 9 confident: 3; 10 had to learn a lot first: 2.
Odd items (score-1): 1+2+3+3+2 = 11. Even items (5-score): 3+3+3+2+3 = 14. Sum 25 x 2.5 = 62.5. Simulated score, not from a real user.

**SUS (simulated): 62.5**
