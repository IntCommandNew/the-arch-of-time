# Implementation plan: the teacher's feedback (week 11)

Written 10 December 2026 by Claude Code. The teacher used the app and flagged six problems. This plan fixes them
in an order where each step can be tested on its own, phone-tested and backed up before the next one starts. After
it, the open UX study fixes (run 1) are built on top of it (see the last section).

**Status (user, 13 Dec 2026): the teacher's suggested fixes are DONE (steps 1 to 6).** Step 7 (the settings page's
About section) and every fix after it are the author's own suggestions or come from the UX study (run 1), not from
the teacher.

## What the teacher flagged, and what the app does today

| # | Feedback | Today |
|---|---|---|
| T1 | The phone's back button doesn't go back to the logical previous page | Nothing in the app listens for it (no Escape / back handling in any script) |
| T2 | No tutorial on how to scan when placing a model | Only one line on the slip: "Move your phone slowly over the ground" (S08) |
| T3 | You should be able to tap the target disc to place the model there | Only the "Place here" button places it; the ring is not tappable |
| T4 | The Adjust screen looks like a debug menu and covers most of the screen | One slip with readouts, 4 tabs, a row of 4 arrow buttons and 3 buttons (S10), always shown, although drag / twist / pinch already do most of it |
| T5 | The play menu's buttons and the Ask Sturdza suggested questions don't look clickable | Menu rows are Bodoni text between rules (S20); the chips are `btn--quiet` text with no clear edge |
| T6 | Follow the UAIC identity manual; add the missing things to the settings page | Our own period palette and three typefaces; Settings has Language, Voice, Usage data only |

## Decisions (user, 10 December 2026)

1. **Identity: option A.** The university's ultramarine `#054164` replaces Prussian; the institutional pages (places,
   settings, About) get the identity layout (a silver `#E6E7E8` band under an ultramarine block, like the university's
   letterhead); paper, ink and the period typefaces stay for the story. (Not chosen: B, two typefaces only; C, the
   full manual.)
2. **The logos go in**: the UAIC logo (EN / RO files) and the University Museum's logo, on the About page (and the
   UAIC logo on the places page's identity band). Used only as the university's downloaded files, never redrawn,
   with the manual's clear zone (40 % of the emblem's width) and never recoloured or stretched. **The logo files stay
   off GitHub** (the project's rule: never publish the manual or the logo files): they live in
   `Assets/_Project/UI/Images/Identity/`, listed in `.git/info/exclude`; the APK carries them, the public repository
   does not, and a clone without them shows the names in text instead (no missing-texture errors). The university's
   approval (promovare@uaic.ro, as the manual asks) is the user's to get before a public release.
3. **The scan tutorial shows the first time only**, and can be opened again (menu while scanning, Settings).
4. **The Adjust screen: the arrows and the readouts go behind a "Fine controls" switch, AND the whole screen gets a
   new look**, so that nothing of the debug-panel feel is left (no segmented tab bar, no grid of boxed arrow keys, no
   columns of numbers). See step 6.

## Order of work

| Step | What | Why in this order |
|---|---|---|
| 1 | T1 back button | Logic only, touches no layout; every later screen then gets its back route as it is built |
| 2 | T3 tap the ring | Small, in PlacementController; the tutorial (step 3) then teaches the tap |
| 3 | T2 scan tutorial | Builds on step 2 |
| 4 | T6a identity: colours (and type, if option B) | Changes the tokens every later redesign uses, so steps 5 and 6 are built once, in the final colours |
| 5 | T5 what is tappable looks tappable (menu, chips, settings entries) | A rule for the whole app, used by step 6 |
| 6 | T4 the Adjust screen | The biggest change; uses steps 4 and 5 |
| 7 | T6b settings: About and the rest | Last; uses the logos and the identity band from step 4 |

Each step: build, Play-mode check (EN + RO, 1080 x 2340), the user's phone test, a `backup/<date>-<what>` branch,
the notes and Design.md updated, AIUsage.md change log. Commit only when the user asks.

## Step 1: the back button (T1)

**How**: Android's back button / back gesture reaches Unity as the Escape key. A new `BackNavigator` (or a method
in AppController) checks `Keyboard.current.escapeKey.wasPressedThisFrame` in Update and does ONE thing: the
top-most layer closes first, then the state goes back. It presses the same handlers as the on-screen buttons, so
back and the visible "Back" always do the same thing.

**Layers first (the top-most open one closes):**

| Open | Back does |
|---|---|
| Leave question | "No, stay" |
| Settings (and later About) | Close it (About -> Settings -> the screen under it) |
| Progress, the map, the photo preview, "Who was Sturdza?" | Close it (back to the menu if it was opened from there) |
| Typing a question (Ask Sturdza) | Cancel the input |
| Play menu | "Back to the camera" |
| Permission card | Its back choice (to the modes page) |
| Story card / quiz | Nothing (the story must be read; the voice keeps going). Alternative: open the menu |
| Usage-data question | Nothing (it needs an answer) |

**Then the state:**

| State | Back does |
|---|---|
| Language (first launch), Places | Put the app in the background (`moveTaskToBack`, Android's normal behaviour on a first page; it never quits) |
| Modes | Places ("All places") |
| Starting, Blocked | Modes |
| Scanning, Placing | Modes, without a question (nothing is placed yet) |
| Adjusting, first placement | "Place again" (back to scanning) |
| Adjusting, editing (Edit) | Cancel the edit (put the model back as it was) |
| Exploring, Asking, Guiding, CityCamera | The leave question ("Leave this mode?"), so one stray back never loses the walk |
| SessionEnded | Nothing ("Close app" is the only way) |

**Files**: AppController.cs (or a new BackNavigator.cs), AppUI.cs (an `IsOverlayOpen` / top-layer query), maybe a
usage event `back_pressed {from}`. **Check on the phone**: the gesture navigation (swipe from the edge) and the
3-button bar both arrive as Escape on Android 17; Android's predictive back must not close the activity itself.

## Step 2: tap the ring to place (T3)

- While **Placing** (ground under the ring), a tap on the camera view that lands on the ring places the model,
  exactly like "Place here". The tap's ray meets the ring's plane; inside the ring's radius plus a margin
  (about 1.3 x, the ring is 0.8 m across) counts. A tap elsewhere on the camera view: the slip's line pulses
  once and says "Tap the ring, or Place here" (no placing somewhere unexpected).
- Taps that start on the UI are ignored (same test AdjustController uses).
- Slip text in Placing: "Tap the ring to put the academy there" (the bust in Ask Sturdza); "Place here" stays as the
  main button for one-handed use.
- **Files**: PlacementController.cs (a `TryTapPlace(Vector2 screenPos)`), AppController.cs (routes the tap like
  PlaceClicked), UiText.json (EN + RO). Not used In Iasi (the academy stands at its real place).

## Step 3: a scan tutorial (T2)

- **A coach card** over the camera when scanning starts (first time in each mode that places something: Anywhere
  and Ask Sturdza), on the slip's paper: a small drawing that moves, and three numbered steps (they are a
  sequence, so numbers are right here):
  1. Point the camera at the floor or a table, a step or two ahead.
  2. Move the phone slowly from side to side until the ring appears.
  3. Tap the ring (or Place here).
  One button: "Start scanning". The drawing: an ink phone over a ruled floor line, sliding left and right
  (Painter2D, like the gear; about 2 s a sweep). This is the one animation the interface adds, so Design.md's
  Motion section gets it as an exception, with the reason.
- **Tips while it takes long**: no ground after 10 s -> the slip's line changes to a tip, one at a time: "More
  light helps", "Plain, shiny floors are hard to see: try a rug or a table with a pattern", "Step back a little".
- **After placing, the first time**: the Adjust slip's first line shows the three gestures as small drawings
  (drag, twist, pinch) instead of the long sentence (ties into step 6).
- **"How to place"** in the play menu while scanning, and in Settings (step 7), opens the card again.
- **Files**: a new `ScanCoach` element (UxmlElement + Painter2D) or AppUI.Coach.cs partial, MainUI.uxml / .uss,
  GameProgress or PlayerPrefs flag `coach.scan.seen`, AppController (Scanning entry, the 10 s timer, tips),
  UiText.json. Usage events `coach_shown`, `coach_closed`.

## Step 4: identity, the tokens (T6a)

Option A (chosen): in MainUI.uss / PhotoPrint.uss the `--prussian` variable becomes `#054164` (rename to
`--ultramarine`), contrast checked on paper (it is darker, so better); Palette.cs and the arch emblem's solid pieces
follow; the map's water too. The institutional pages (places, settings, About) get the identity layout: an
ultramarine block at the top edge and a silver band with the title. On the places page the band carries the UAIC logo (the EN or RO file), in its clear zone; the logo files are
added here, kept off GitHub (decision 2). The quest's screens keep paper. Design.md:
the Colours table and a new "Identity" section that cites the manual (2012, p. 17) and says what follows it and
what doesn't, and why.

## Step 5: what is tappable looks tappable (T5)

A rule for the whole app, written into Design.md's "Rules for new screens": **anything you can tap has an edge and
a press state; text that only informs has neither.**

- **Play menu rows** (Progress, Settings, Leave this mode, How to place): each row becomes a bordered paper button
  (ink border all round, not only a rule above), the name in Bodoni, and a small ink chevron at the right for rows
  that open a page; pressed = inked in (paper text on ink), like the options. "Leave this mode" stands apart at the
  bottom, above "Back to the camera". The switches stay as they are (they already read as controls) and get their
  one-line explanation (F26, from the UX study, done here at the same time).
- **Ask Sturdza chips**: each suggested question becomes a paper slip with an ultramarine border, the question in
  Garamond italic in ultramarine, a leading "Ask:" in the sans; pressed = filled. A short line above them: "Or tap
  a question".
- **Settings entries and the About row** use the same row button.
- **Files**: MainUI.uss (`.menu__item`, `.ask__chip`, a new `.row-button` and `.chevron`), MainUI.uxml (the
  chevron element), AppUI.Menu.cs (the explanation lines), UiText.json.
- **Built (11 Dec 2026, Code02)**: as above, with two changes after the Play-mode shots: no "Ask:" in the chips
  and no line above them (the slip's first line already says to ask him, and the ultramarine edge reads as a button;
  every line costs camera view); the menu's rows lost their rules (the boxes separate them). Then (user, same day):
  Settings left the menu for ONE gear at the top right of every screen but the language page (a paper roundel).
  And icons (user's choice of all four groups): the slip's Menu / Edit / Type a question as icon buttons in the main
  button's row; the voice switch as a speaker (on / struck through); Back / Close as an arrow or a cross (settings
  top left, map before its main button, the Who card's top right, the photo's slip); a microphone, a camera and a
  share mark before Hold to ask, Open the camera and Share the photo. IconGlyph draws them. PHONE-TESTED 11 Dec 2026
  (user: "the test was good", log clean). Settings has no
  entry that opens a page yet: the row button is ready for step 7. Phone test pending.

## Step 6: the Adjust screen (T4)

The gestures already move, turn and resize the model, so the default screen is small and the precise controls are
one switch away. **And it stops looking like a debug panel** (user, 10 Dec 2026): the fine controls are drawn as the
instruments of an engraved plan, the same world as the quest map (its north arrow and scale bar), not as a keypad.

**What goes, and what replaces it**

| Today (debug feel) | New |
|---|---|
| Three columns of numbers with grey labels ("x1.0 / Size", "no heading yet / Front faces", "0.00 m / Height") | One Garamond sentence that reads like a caption: "Twice its size, front towards the south, 20 cm above the ground." Only what is known is said (no "no heading yet") |
| A segmented tab bar in a box (Move, Turn, Size, Height) | Four plain words in Bodoni, the current one underlined with the thick-and-thin rule, like the entries of a contents page |
| A grid of four boxed arrow keys | One instrument per tab, engraved in ink (Painter2D, like the gear): **Move** = a compass rose with four tappable arrow points and the model's front marked; **Turn** = a ring with an arc and two curved arrows, "Face south" as the ring's south point; **Size** = a scale bar (like the map's) with minus and plus at its ends and the current size marked on it, default and max as marks you can tap; **Height** = an upright ruler with up and down marks and "street level" drawn as a line on it |
| Three equal boxed buttons (Place again, See-through, Done) | Done as the one main button; Place again a quiet word; See-through, base and street level as the special options (below) |
| A long instruction sentence | The three gestures drawn small (one finger drags, two twist, two pinch), each with one word |

Each instrument is at least 88 px per tappable mark, holds a press to repeat (as the arrows do today), and stays in
ink on paper: no new colours, no shadows.

**Wireframes** (the slip at the bottom of the camera view):

```
Default (touch)                         Fine controls on (Size shown)
+--------------------------------+      +--------------------------------+
| (drag) Move (twist) Turn       |      | Twice its size, front towards  |
| (pinch) Resize          Hide   |      | the south, at street level.    |
|                                |      | Move   Turn   _Size_   Height  |
| Street level  Base  See-through|      |  -  |----|----|----|----|  +  |
| [         Done (main)        ] |      |     x0.25   x1   x10   x35    |
| Place again     Fine controls  |      | Street level  Base  See-through|
+--------------------------------+      | [         Done (main)        ] |
                                        | Place again     Fine controls  |
Hidden                                  +--------------------------------+
            ( Show controls )  [Done]
```

- **Default**: the gesture line, one row of the special options (Street level / Base on the ground, Hide base,
  See-through: what gestures can't do, each a two-state option with the current one marked, as in Settings), Done,
  and a quiet row: Place again, Fine controls. About a third of today's height.
- **Fine controls** (a switch, remembered between sessions): adds the caption, the four words and the instrument
  above the special options.
- **Hide**: the slip folds into a small paper tab with "Show controls" and Done, so the whole model can be seen and
  handled by touch. The back button (step 1) unfolds it first.
- In Ask Sturdza the same screen, with the bust's options only.
- This also answers the UX study's F17 (the Adjust screen is dense and full of jargon).
- **Files**: MainUI.uxml (`screen-adjust` restructured), MainUI.uss, AppUI.cs (or a new AppUI.Adjust.cs partial:
  tab / fine / hidden state), new UxmlElements for the instruments (`AdjustRose`, `AdjustRing`, `ScaleBar`,
  `HeightRuler`, Painter2D), AdjustController.cs (no change to the gestures; a readout for the caption),
  UiText.json, Design.md ("The Adjust slip"), usage events `adjust_fine_switched`, `adjust_hidden`.
- Built in two parts, each phone-tested: 6a the default / hidden slip and the switch (with today's controls
  restyled); 6b the instruments.
- **6a built 11 Dec 2026 (Week11_Code03), Play-mode tested EN + RO, academy and bust; PHONE-TESTED 12 Dec 2026 ("it looks good", log clean).** With 6b (user): the Fine controls switch is remembered separately for Ask Sturdza and for the academy.
- **6b built 12 Dec 2026 (Week11_Code03), Play-mode tested EN + RO, academy and bust; PHONE-TESTED 12 Dec 2026 ("in general it looks good"; the user has changes, next session).**
  AdjustInstrument (rose, ring, scale bar, ruler) with buttons laid over or beside it; Turn steps 1 degree only (the
  10-degree buttons went: the twist gesture does large turns); size plus / minus 2 % per step; Fine controls kept
  apart for the bust (PlayerPrefs AdjustFineBust). The user
  chose option boxes for the options (as on the settings page): On the ground (Street, Base), Base / Pedestal (Shown,
  Hidden), See-through (Off, On), Fine controls (Off, On), two to a line. The readout's three columns became the
  caption already in 6a; the bust's way back to the ground is an "On the ground" button in the Height tools.

- **6b changes (user, 12 Dec 2026, after the phone test; Week11_Code04)**: a how-to-move tutorial (the three
  gestures drawn moving), shown the first time and again from a **?** on the Adjust slip; the scan tutorial's ? on
  the scan slip (tutorials never in Settings; the menu's "How to place" row is gone); the controls fold under an
  arrow strip across the slip's top (Place again, Done, ? stay); Options and Fine controls as two pages, one at a
  time; Move as four framed arrow buttons around a small dial; the model shown by an arrow of its front, not its
  plan; Face south under the ring, clear of the heading's arc. Play-mode tested EN + RO; phone test pending.

## Step 7: settings, the missing entries (the author's own and the UX study's F21; not the teacher's)

**Built 13 Dec 2026 (Code06), Play-mode checked in EN + RO at 1080 x 2340**: the "About the app" row on the
settings page and the About page (AppUI.About.cs). Not yet: photo sources (none in the app today); Text size (F8).
The ring's compass (step 6b) was tested outdoors by the user and works (13 Dec 2026).

New entries on the settings page (each a row button, step 5):

- ~~How to place~~: dropped (user, 12 Dec 2026): the tutorials come back from a ? on their own screens, not Settings.
- **About** (a page of its own, opened from Settings; F21 from the UX study):
  - the app's name and version (`Application.version`, today 0.1.0);
  - "Part of a larger project of Alexandru Ioan Cuza University of Iasi" (EN) / "Universitatea „Alexandru Ioan Cuza”
    din Iasi" (RO), with the full name as the manual requires; requested by the Faculty of History, materials
    contributed by the UAIC Museum; the texts' source: the UAIC Museum;
  - how AI is used: the voices are synthesised (ElevenLabs), Ask Sturdza's answers are written by an AI (Claude)
    only from the museum's texts, some 3D models were made with AI help; a link to the public AIUsage page;
  - privacy in one paragraph: what usage data is sent and what never is (the same words as the usage-data entry);
  - credits and licences: fonts (OFL), Cesium, the photo and map sources;
  - the UAIC logo (the EN or RO file, following the app's language) and the University Museum's logo (decision 2),
    each in its clear zone, never redrawn; text in their place if the files are missing (a clone of the repository).
- Later, after a phone test: **Text size** (the UX study's F8).

**Files**: MainUI.uxml (an `about` page like `settings`), AppUI.Settings.cs (or AppUI.About.cs), UiText.json,
Design.md (the Settings page section).

## After this: the UX study fixes, on top of it

| Finding | Where it lands |
|---|---|
| F17 Adjust screen | Done in step 6 |
| F26 menu toggles explained | Done in step 5 |
| F21 About / version | Done in step 7 (13 Dec 2026) |
| F27 places page (empty top, distance, locked places) | Done 13 Dec 2026 (Code06): the identity band fills the top (step 4), each place in the works has its one-line description, no distance beyond 50 km |
| F28 score explained | Done 13 Dec 2026 (Code07, Play-mode checked EN + RO): PHONE-TESTED; a footnote under the register's closing rule: how points are earned (Anywhere) or that In Iasi has none, then how seals are earned; the register's list scrolls with fades when long |
| F28 follow-up (user, 13 Dec 2026) | A "How the map works" card (the map's key: how to guess, what misses and hints cost), the first time the map opens and from a ? on the map's slip; PHONE-TESTED |
| "What you'll do there" teaser for La Balena / the university's first home | Not for now (user, 13 Dec 2026) |
| F29 consent text | Dropped (user, 13 Dec 2026): the text is not too long; the finding itself said to keep the two equal buttons with no default |
| F8 text size | Later (user, 13 Dec 2026). Confirmed: the panel scales with the screen, so Android's text size has no effect. Proposed: the phone's setting as the starting value + a Settings choice (Normal / Large / Extra large), by grouping the 78 font sizes into text roles |
| F15 riddles | Done 13 Dec 2026 (Code08), PHONE-TESTED: In Iasi, a line on the riddle card + "Show the answer" on the guide; Anywhere, the academy marked on the map + a written clue after the first miss; map card, misses' texts and the points footnote updated; zoom buttons on the map |
| F16 walking guide | Built 14 Dec 2026 (Code09), Play-mode checked EN + RO, release build on the phone (the map app opens and the guide carries on after coming back; the vibration and the screen staying on still to be tested on a walk): "Open in a map app", the line on looking up at crossings, a buzz near the place and at it (the screen stays on). A compass at steeper angles: dropped (user: it swings and points wrong) |
| F20 arms and small rooms | Built 14 Dec 2026 (Code09), Play-mode checked EN + RO, release build on the phone (log clean; the wall check not yet seen blocking a direction, test again close to a wall): pieces and seals keep clear of walls (detected walls and depth), a line on lowering the phone on the first greeting, "A good moment for a break" on each stop's quiz result. No separate rest screens |
| F9 teachers and groups | Dropped (user, 13 Dec 2026) |
| F25 Romanian title | Done 14 Dec 2026 (Code09, Play-mode checked EN + RO): the user's rule, translate as much as possible and keep names without a good translation; "Arcul timpului" in Romanian, English names on the map and in the English texts, 8 English lines recorded again, the Ask Sturdza server redeployed (ask-sturdza-00012-mj5) |

## Risks and checks

- Back on the first page must never kill the app mid-session; `moveTaskToBack` keeps it as it was.
- The ring tap must not fire from a tap meant for a button (UI-first check) or from the second finger of a pinch.
- The colour change touches the photo print and the arch emblem: check the Then & Now print and the register.
- Romanian is about 30 % longer: every new row and chip checked in RO at 1080 x 2340.
- Rebuild the UX study kit screens only for run 2, never over run 1.
