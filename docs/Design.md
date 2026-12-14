# The Arch of Time: design

The app's design system: what it looks like, why, and the rules for new screens. (The idea of one design file
for the whole app comes from the DESIGN.md format; this one is written for this app, not copied from a brand.)

## Who uses it, and where

- Visitors and students in Iași, walking between real places with the phone held up to the camera, often
  outdoors in daylight; or anyone at home, with the academy on a table or on the floor.
- One hand on the phone, the other often busy. The camera view is the main thing on screen; the interface
  sits at the bottom, in the thumb's reach, and steps aside when it isn't needed.
- The story is read and listened to (the narrator), in English or Romanian.

## The world: Iași's printed matter, 1835 to 1858

The academy lived in the years when Iași printed its first Romanian newspapers and its first stamps. The
interface borrows from what that city printed and sealed, not from today's apps:

- **Albina Românească** (Gheorghe Asachi's newspaper, printed in Iași from 1829): rag paper, black ink,
  modern (Didone) type, thick-and-thin rules over each article.
- **The 1858 Cap de bour stamps**, printed in Iași: blue ink on rose, green and blue paper. They give the
  palette its colours instead of a modern accent colour.
- **The prince's sealed charters**: red wax, used only for the seals and secrets of the quest.
- **Engraved city plans**: ink streets on paper, a north arrow and a scale bar: the quest map.

Light paper with dark ink also reads best in the sun, which a dark interface over the camera does not.

## Colours

| Name | Value | Used for |
|---|---|---|
| Paper | rgb(238, 235, 228) | sheets, panels, menu pages (a light rag paper; until 10 Dec 2026 the darker rgb(230, 223, 204), changed to suit the UAIC black) |
| Ink | rgb(55, 52, 53), UAIC black #373435 | text, rules, outlines, the drawings (the university's black; until 10 Dec 2026 an iron-gall brown-black) |
| Ultramarine | rgb(5, 65, 100), UAIC #054164 | the main action, collected pieces, "colder", water on the map; a thick bar down the left edge marks the suggested place and the current stop (the university's identity colour; until 10 Dec 2026 the stamps' Prussian blue) |
| Silver | rgb(230, 231, 232), UAIC #E6E7E8 | the identity band only (the university's other identity colour) |
| Rose | rgb(227, 180, 170) | a wrong answer, "Hold to ask" while it records (stamp paper) |
| Verdigris | rgb(169, 195, 160) | a right answer, parks on the map (stamp paper) |
| Wax | rgb(140, 32, 28) | seals and secrets only; "warmer" on the guide |

The base of the interface uses the university's colours (black, ultramarine, silver; see Identity below); the paper
and the coloured accents (rose, verdigris, wax) are the app's own, from the period's printed matter (the author's
decision, 10 Dec 2026). Secondary text is ink at 72 %. Nothing is grey.

## Identity: the university's pages

The app follows the UAIC visual identity manual (2012; summary in `docs/ux-study/01_UAIC_Identity.md`) where it
speaks as the university, and keeps its period look where it tells the academy's story (the author's decision,
10 Dec 2026):

- **The base is the university's**: its black for all text and lines, its ultramarine (#054164) as the main colour
  (buttons, collected pieces, the map's water), its silver for the band. The emblem's own colours (azure, purple,
  yellow) are never used for the interface; the paper and the coloured accents stay the app's own.
- **The university's pages** (places, settings, about) open with its **identity band**, as on its letterhead: an
  ultramarine block across the top (reaching into the notch strip; the gear's roundel sits on it), over a
  silver band carrying the **UAIC logo** (the English or Romanian file, following the language), with the manual's
  clear zone around it (40 % of the emblem's width). The logo is only ever the university's own file: never redrawn,
  recoloured or stretched. On the places page it replaces the subtitle that repeated the university's name.
- The logo files are kept off the public repository; without them the band shows the university's full name in
  text. Their public use needs the university's approval (promovare@uaic.ro), to be asked before a public release.
- The academy's own pages (modes, the camera screens, the story) stay paper and ink.

## Type

- **Bodoni Moda** (Didone, the type of the period's printing; OFL), two static cuts: *Display* (optical size
  28, weight 500) for titles and place names, *Poster* (optical size 96) for the large figures: the app's
  name, the finale's years, the distance on the guide, the stop numbers.
- **EB Garamond** for everything read or narrated: the story, riddles, questions and answers.
- Unity's sans for controls and short status lines read on the move.
- Sentence case everywhere; no capitals-only labels, no small labels above headings.

## Names in two languages

Translate as much as possible; a name keeps its original form when it has no good translation (the author's
decision, 14 Dec 2026, UX study F25). The app's title is "The Arch of Time" in English and "Arcul timpului" in
Romanian (the phone's launcher keeps the English one). In English: the Palace of Culture, Union Square, Copou Park,
Exhibition Park, the National College, the Old University, and the map's other landmarks in English (IasiMap.json
`e`); kept as they are: Tălpălari, Trei Ierarhi, Golia, Dosoftei, Luceafărul, Academia Mihăileană, La Balenă, family
names (Cazimir, Voinescu), every street (Strada Arcu, Bd. Carol I) and the Liceul Național of the 1890s. In Romanian,
Google's product is "Servicii Google Play pentru AR" and AR is "realitatea augmentată" in sentences.

## Layout

- **Places page** (the first page at every launch): a title page of the university's historic places, one entry
  each, in a fixed order. A place in the works is in soft ink and can't be chosen (its status line says "In the
  works"). The suggested place, the nearest open one you haven't completed, is marked by a thick ultramarine bar
  down its left edge (a recommendation, in the main colour; rose read as "blocked"), and its status line
  says why ("Suggested for you, 1.2 km away"; the distance only within 50 km, else just "Suggested for you", F27); while your position is being found, a line at the page's foot says
  so. The page asks for location (after the usage-data question, never at the same time), because the
  suggestion is its point. The modes page leads back with "All places".
- **Language list** (user, 13 Dec 2026; the first page and Settings, one look): one ink box (the options' edge and
  corners) with a ruled row per language, built from one table in code (AppUI.Language) so a new language is one
  line: its flag (FlagGlyph, drawn in the flag's own colours in a thin ink frame, 72 x 48; English = the United
  Kingdom's), its name in Bodoni in its own language, and a round mark at the right, a dot inked in for the
  language in use. Pressed, a row darkens. On the first page a line "Choose a language" stands over it and
  Continue under it: a tap chooses (the page's words follow at once, the phone's language is marked to begin
  with), Continue goes on to the places.
- **Title page** (language, places, modes, settings): set like an 1835 title page, centred: the name, a
  thick-and-thin rule, the subtitle, then the choices as entries of a contents page (left-aligned text inside).
- **The gear** (user, 11 Dec 2026): one gear for the whole app, at the top right of every screen but the language
  page, over the camera view as over the pages, always in the same place. A paper roundel with an ink edge (88 px,
  the touch target) holding the gear printed solid in ink like a type ornament (eight square teeth, a round hole,
  52 px), so it reads on the camera image, on paper and on the identity band alike; pressed, the roundel is inked
  in. The settings page and the cards cover it. Icons without words are welcome where the icon alone is clear to
  everyone (the gear first); see "Icons" in the rules.
- **Settings page**: a full paper page over the screen it was opened from (not a step of its own: "Back" returns
  to that screen as it was). A title page titled "Settings", then each setting as an entry: its name in Bodoni,
  one Garamond line on what it is about. Language: the language list (below); a tap switches at once and the
  page's texts come in again in the new language. Voice and Usage data are on / off, so each is a **switch** at the
  right of its name (user, 13 Dec 2026): an ink-edged track (112 x 64 in an 88 px touch target) with a round knob;
  off, paper track and ink knob at the left; on, ultramarine track and paper knob at the right. It slides (150 ms)
  only right after a tap; a screen that opens shows its state at once, never plays it.
  Usage data's line says what is sent and what never is; it is off until the answer is yes. The back arrow at its top left. Last, set under a rule, a row button "About the app" (chevron).
- **About page** ("About the app", 13 Dec 2026): a full paper page over the settings page, set like a book's last
  page. The identity band stays; under it the page scrolls: the title, the thick-and-thin rule, the app's name and
  its version (Garamond, soft ink), then four ruled entries like the settings: The project (the university's larger
  project, requested by its Faculty of History; the University Museum's materials and texts, its logo as a plate: its
  own file on its own white ground, framed by a thin rule, never redrawn, gone without the file), How AI is used (a
  row button "Read it all online" opens the public AIUsage page), Your data (the usage-data words, plus Ask
  Sturdza's questions), Augmented reality (Google's required ARCore disclosure, word for word, with its links as row
  buttons: Google Play Services for AR, Google Privacy Policy, How Google handles this data), Sources and licences.
  The same rules require Google's Geospatial notice ("To power this session, Google will process sensor data (e.g.,
  camera and location)." + Learn more) when AR starts: it is on the permission card ("Before Android asks"), and the
  first time the camera view starts that card shows even when Android has nothing to ask (titled "Before the camera
  opens"), once. It ends with a colophon, centred in Garamond italic under a
  thin-and-thick rule (the head's rule turned over): the type it is set in. The back arrow returns to Settings.
- **The slip** (every camera screen): one paper slip at the bottom with an ink edge. Its first line is what
  to do now; then one row of buttons: the main button, growing to fill it, and the smaller actions as square
  icon buttons to its right (since 11 Dec 2026; before, a second row of worded buttons). Nothing floats over the
  camera but the gear. The icons are few: the pencil (Edit) where the academy (or the bust) can be moved, the
  keyboard (type a question) in Ask Sturdza, and always the menu's three lines; everything else is in the menu. In Ask Sturdza the example
  questions sit above the main button as paper slips with an ultramarine edge, each question in Garamond italic in
  ultramarine (as if already asked); pressed, the slip is filled with ultramarine.
- **The Adjust slip** (step 6a, 11 Dec 2026; reshaped 12 Dec 2026 after the phone test): the gestures already move,
  turn and resize the model, so the slip is small. Across its top a **fold strip**: a quiet button the slip's width
  with a wide, flat chevron (down folds the controls away, up brings them back; the back button unfolds first). Only
  Place again (Cancel after Edit), Done (1 : 2) and the **?** (how to move it) stay when folded. Under the strip
  **two pages**, two words in Bodoni like the fine controls' four, a size larger, the current one underlined with the
  thick-and-thin rule (user, 12 Dec 2026: tabs, not buttons), one shown at a time and remembered apart for the academy
  and the bust:
  - **Options**: the options gestures can't set (the gestures themselves are taught by the how-to-move card, not
    drawn on the slip), each its name in Garamond over all its options in one ink box (as on the settings page):
    Base (or Pedestal: Shown, Hidden), See-through (Off, On).
  - **Fine controls**: a caption in Garamond that says only what is known ("Twice its usual size, front towards the
    south, street level on the ground."), four words in Bodoni like a contents page's entries (the current one
    underlined with the thick-and-thin rule), and the instrument of that word, drawn in ink like the plan's north
    arrow and scale bar, the current value in ultramarine (AdjustInstrument): Move, four framed arrow buttons in a
    cross (away, closer, left, right as seen from the camera; hold to repeat) around a dial (270 px); Turn, a compass
    ring with curved arrows either side (1 degree a step), an arc for the heading's uncertainty and the letters, with
    "Face south" under the ring, clear of the arc (without a heading, a line on where north is found instead); Size,
    a scale bar of its sizes with minus and plus at its ends, a pointer on the current size, a press or drag along
    it, and the usual and largest sizes as marks to tap under it; Height, an upright ruler beside a section of the
    model drawn in elevation, always the same size: the ground hatched; the academy's base hatched with the street
    level on it as an ultramarine line and the academy's front on the street (the scan tutorial's drawing), or the
    bust standing on his pedestal, the pedestal meeting the ground (it has no platform of its own). What is hidden
    is drawn dashed, as hidden edges are in a plan. The model stands at its lowest part in sight, where the ruler's
    pointer is, and moves less the higher or lower it goes (true near the ground, then like a logarithmic scale)
    instead of the drawing changing size; the ruler, true to the drawing's size, scrolls behind it to make up the
    rest, so the mark under the pointer is always the model's height and the ground line slides away as it rises
    (user, 13 Dec 2026). Every fifth mark carries its height in small Garamond italic, in cm under a metre, else in m
    ("5 cm", "1 m"), between the ruler and the drawing. Hiding
    the base (the pedestal) lowers the model so the street level (the bust) takes its place; showing it lifts the
    model back. Up and down beside it, and
    under them one On the ground button for both models (user, 13 Dec 2026), so every height action is in one
    place: it sets the lowest part in sight on the ground, the base (the pedestal) while it shows, else the street
    level of the arch and the academy, or the bust himself, so nothing is left floating.
  - **The front's arrow**: in the dial and the ring, the model is shown only by where its front faces, as a plan's
    north arrow (a slim kite, its head solid in ultramarine, its tail paper outlined in ink; the same mark on the
    block in the how-to-move drawings); a plan of the model
    seen from above was hard to read (user, 12 Dec 2026).
- **The play menu**: a sheet that rises from the slip's "Menu" (like the story cards), headed by the mode's name with
  the place under it. Row buttons in Bodoni: Progress, the display switches
  (Settings is the gear, not a row); then "Leave this mode" set apart under the list, just above the main button. Rows that don't apply
  there are left out (no progress while scanning, no switches without the camera). A switch is its name, a line on
  what it does (or that this phone can't do it), then all its options side by side (Off, On) with the current one
  inked in, as on the settings page. No main button: a cross at the right of its head takes you back to the camera
  (or the guide) (user, 12 Dec 2026). The menu stays open until that cross (or leaving the mode): Progress,
  Settings and the leave question open over it, and closing them comes back to the menu; a story card or the quiz
  that comes up rises in its place, and the menu is back after it. Leaving always asks first, in both modes.
  On the In Iasi guide the compass stays in sight above the menu (user, 13 Dec 2026): no tint, the guide's buttons
  hidden, the dial moved up into the room left.
- **The sheet** (story, secrets, knowledge, finale): a taller slip with the thick-and-thin rule at its head,
  the title in Bodoni, the text in Garamond, the page count, then the voice switch (a speaker icon) beside the main button at its foot.
- **The quiz**: the question in Bodoni, the answers as ruled entries lettered a, b, c.
- **The register** (progress): a ledger page, one ruled row per stop in route order with its number, the
  place (hidden until found), what was done there and the points; under the closing rule a footnote in italic
  Garamond (ink-soft, 32 px) says how points are earned (Anywhere: 100 at the first try, -10 per miss, at most 60 / 30
  / 10 after the hints) or that In Iasi has none, then how seals are earned (UX study F28); the current stop has the
  ultramarine bar down its left edge, like the suggested place; the five seals: each found one is the
  academy's wax seal itself (the same seal as in the scene), the others broken ink circles. It closes by a cross
  roundel at its top left (the gear keeps the top right), back to where it was opened from.
- **The plan** (map): an engraved plan of central Iași in a ruled frame, with a north arrow and a scale bar. Lettered like a plan: street names in Garamond along their streets, landmarks in Bodoni beside a small
  ring, each name on a patch of cleared paper; more street names appear as you zoom in, and names never
  overlap. The quest's places are landmarks like any other, with the same ring, type and plain name, among
  look-alikes: the map helps to find a place, but never says which places are the answers. The academy itself is
  marked apart (user, 13 Dec 2026): its plan as a small solid ink block (two wings and the octagonal bay), the way
  such plans print a notable building, always named, because the second riddle starts from it. After the first wrong
  try a written clue stands under the riddle, above the map (Garamond italic in ultramarine, 38 px); it names places
  as the map does. "Clue" is the written one, "circle" the marked area: never "hint" for either.
  Plus over minus stand in the plan's bottom right corner (user, 13 Dec 2026): 88 px roundels like the gear's, so the
  map can be zoomed with one hand; one step (x 1.5) around the middle of the view, held they repeat; at the closest
  view or the whole map the one that can do no more fades its sign. Names keep clear of them.
- **The riddle In Iasi** (UX study F15, 13 Dec 2026): the compass leads to the place anyway, so the riddle is something
  to work out on the way. Its card says so in a quieter line under the text (Garamond italic, ink-soft, 36 px, not
  read aloud: the sheet's aside, for what to do rather than the story). On the guide, "Show the answer" (a quiet
  button that fits its words) stands under the riddle; pressed, the place's name takes its room in Bodoni (44 px)
  and stays until the piece is found. Hidden while the menu is open over the guide.
- **Resting the arm** (UX study F20, 14 Dec 2026): the cards between stops are the rests, so no screens of their own.
  The visitor's very first greeting says, in its quiet foot line, that the phone can be lowered to read or listen (once,
  in any mode). The result of a stop's quiz carries the sheet's aside (Garamond italic, ink-soft) "A good moment for a
  break": Anywhere, lower the phone, the progress is saved; In Iasi, the progress is saved and the walk can go on
  later. Not before a retry, nor after the last stop (the finale comes next). Pieces and seals keep clear of walls.
- **Walking In Iasi** (UX study F16, 14 Dec 2026): the dial gives a straight line, so "Open in a map app" (a quiet
  button that fits its words, in the place of "Show the answer") opens the place in the phone's own map app for the
  streets; never while the riddle's answer is still hidden, and gone at the place. Far from the place, two short
  lines in ink over the position's precision say to look up at crossings and that the phone buzzes. It buzzes once
  near the place and once at it, never with the camera open, and the screen stays on while the guide shows. The needle
  stays for a flat phone only: at steeper angles it swings and points wrong (the author's tests).

## The one memorable thing

**The arch, engraved.** The arch emblem is drawn like an architect's engraving: a piece still missing is
hatched in ink, as a part not yet built; a collected piece is printed solid in ultramarine. It appears on
the title page (one per mode), on the slip while exploring, and large in the register. Everything around it
stays quiet.

## Motion

One moment per action: the sheet rises from the bottom (280 ms), the answers slide in one by one, the
finale's year fades down into place. No other animation in the interface, except the guide's needle, which
turns smoothly as the phone turns, like a real compass needle (it follows the phone; it never moves by itself).
The one exception: the two tutorial cards' drawings, because the gestures they teach are themselves movements; they
run only while their card is open, from the start each time it opens: "how to place" (its three steps in turn: an
engraved phone sweeping slowly over a ruled floor, what its camera sees as a faint wedge from the lens to the floor,
the ring appearing, then a fingertip tapping the ring; the phone steps aside and the model stands where the ring
was: the academy's front as seen from the street, wings and the domed octagonal bay, or the bust on his pedestal) and "how to move it" (a phone's screen with the model as a block marked by
the front's arrow, and fingertips that drag it, twist it round, spread it larger and pinch it back, slowly, over
and over).
On the In Iasi guide, far from the target the dial is a compass while the phone lies flat, screen up: the
cardinal points in Bodoni just outside the ring, and an ink needle towards the target. Held any other way, the
dial says how to hold it. Close to the target it shows warmer / colder instead.

In the scene, the arch never pops in or out. A missing piece stands by the academy as a see-through ghost; a
collected piece lifts off and lands solid (1.4 s). In the finale the pieces rise one after another (1845),
crumble from the top down (1890), the academy dissolves (1963), and both come back for the legacy. Mihail
Sturdza's bust stands in front of the academy, his back to it, and is part of it: it never moves from its place and
dissolves and comes back with the academy. Only his head and face come alive, with a living head (the teacher's
feedback, 14 Dec 2026): it turns towards you when he looks at you (the eyes first, the head following), turns part
of the way with his glances and now and then looks around; he nods as he starts
speaking, his mouth follows his voice, he blinks and looks towards you; in Ask Sturdza he listens while you ask and
thinks while the answer comes.

In Iasi the academy can stand inside a backdrop (a switch at the academy, off at every launch): a box of grey
pavement and clear sky around it that hides today's street and buildings. Only a circle of 5 m around the user
fades out, so the real street stays under the user's feet and the box shows everywhere else. Seen from outside,
the box fades in from its edges on the user's side, and the wall between the user and the academy stays clear; the walls fade into the real sky at their top. It can't be switched during the finale, which keeps it as it was.

## Rules for new screens

- **One look everywhere** (user, 12 Dec 2026): the same thing looks, sits and behaves the same on every screen:
  behaviours (a cross closes, a back arrow goes back, hold repeats, the back button does what the screen's own way
  out does), colours (the palette above, nothing else), sizes (icon buttons 120 px on slips, 88 px as roundels and
  crosses; touch targets at least 88 px) and placements (gear top right, back top left, a card's cross top right,
  icon buttons right of the main button). Before adding something, find where the app already does the same and
  copy it; if a new screen needs a new pattern, it is written here and the old screens follow it. **Break it only
  where breaking it serves the person better than following it** (user, 12 Dec 2026): a worded button fits its words
  (the size marks x1, x5, Life size; On the ground) instead of taking the square icon buttons' size.

- **What can be tapped has an edge and a pressed state; text that only informs has neither.** A row in a list
  that does something is a row button: an ink box (2 px, the options' corners), its name in Bodoni to the left;
  pressed, it is inked in (paper text on ink), like a chosen option. A row that opens a page or a card carries a
  small engraved chevron at its right; a row that acts (Leave this mode) has none. Settings entries that open a
  page (About) use the same row button.
- The phone's back button does what the screen's own back does: the top-most open card, page or menu closes
  first (by its own back button), else the screen goes back one step (modes -> places; scanning -> modes; a first
  placement -> place again; an edit -> cancelled). In a mode with something placed or a walk going it asks "Leave
  this mode?". A question that needs an answer and a story card ignore it. On the first page the app goes to the
  background, as it is.
- **Tutorials** (user, 12 Dec 2026): each shows by itself the first time, and comes back from a **?** icon button
  on the slip of the screen it explains, only there (never on every screen, never in Settings). The first time
  scanning starts, a card shows how to place: the drawing, three numbered steps (a real sequence), "Start scanning";
  the ? on the scan slip. The first time the academy (or the bust) is adjusted, a card shows how to move it: each
  gesture drawn moving beside its line (drag, twist, spread or pinch), a quieter line on Fine controls, a cross at
  its top right; the ? on the Adjust slip. The first time the map opens (Anywhere), a card shows how the map works
  as the map's key (user, 13 Dec 2026): a line on moving the map, then each mark drawn exactly as on the map (MapKeyGlyph, the map's own code: the
  academy's block, the pin, a miss's cross, the big and the small hint circle, the place shown) beside its line (how to guess; -10 per
  miss, and the clue the first one brings; at most 60 / 30 after the circles; 10 when shown; the numbers from the score's rule), a cross at its top
  right; the ? on the map's slip, right of "Is it here?". After 10 s with no ground, the
  slip's line gives one tip at a time (light, plain or shiny floors, stepping back).
- While placing, the target ring on the ground is itself a button: a tap on it places the model there, like
  "Place here" (which stays, for one-handed use). A tap beside it places nothing and says to tap the ring.
- Touch targets at least 88 px tall at the 1080 px reference (about 48 dp on the phone).
- The phone's interface is about 974 px wide, not 1080: check every screen at 1080 x 2340, in Romanian
  (about 30 % longer than English). Labels wrap; they never run out of a button.
- At most one main action per screen, and at most four choices at once.
- Two buttons in a row get fixed shares (about 1 : 2); a count or a page number never shares their row (it goes on its own line above).
- A worded button says what a tap does ("Share the photo"), never what state something is in. The one
  exception is the voice switch's icon: a speaker with sound waves while the voice is on, struck through while it
  is off, as the phone's own sound icons show (user's direction, 11 Dec 2026); when the phone's voice must be
  downloaded first, it says so in words.
- **Icons** (user, 11 Dec 2026): a button is an icon alone wherever the icon is clear to everyone without a word,
  to free the screen: the gear (settings), the menu's three lines, the pencil (edit), the keyboard (type), the
  speaker (voice), the back arrow, the close cross. Main actions, choices and questions keep their words; a few main
  buttons carry an icon before their words (the microphone on "Hold to ask", the camera on "Open the camera", the
  share mark on "Share the photo"). Icons are drawn like the gear (IconGlyph: ink strokes of one weight, round
  ends), never taken from a font. An icon button is square (120 px on a slip, 88 px as a roundel in a page's corner
  or a cross on a card), framed like a quiet button, inked in when pressed. Back sits at a page's top left (the
  settings page) or before the main button (the map). Where a worded "Back" only closed something, a cross takes its
  place, in a corner, to save room (user, 12 Dec 2026): a card or the menu sheet closes by an unframed cross at its
  top right. **A way out on the left is always the back arrow, never a cross** (user, 12 Dec 2026): the settings page
  and the register have the back arrow roundel at their top left. The fine controls' square icon buttons are the
  slips' icon-button size (120 px: arrows, turns, minus and plus, up and down); their worded buttons fit their words.
- A choice between a few options shows all of them, with the current one marked; never one button that
  silently flips to the other option. A setting that is simply on or off is a switch, which shows its state, on every
  screen (user, 13 Dec 2026): Settings (Voice, Usage data), the play menu (hidden by real things / buildings, the
  backdrop; a switch that can't be used now is faded and off) and the Adjust slip's Base / Pedestal (on while it
  shows) and See-through, each under its name.
- **A page that scrolls fades at its edges** (user, 13 Dec 2026): a band of paper fading out (260 px) at the top
  and / or bottom of the scrolling area while there is more to see that way, with the fold strip's flat chevron (72 px,
  ink) at that edge pointing that way, so text is never just cut by the edge (AppUI.ScrollFade; the About page,
  the register). **Scrolling stays the answer (user, 13 Dec 2026)** for a screen with a lot of content, or to free
  room for the camera view: let it scroll with the fades rather than shrinking the text or cutting content.
- Option names on the Adjust slip say what the switch does: "Show the base" / "Show the pedestal", "See-through
  while adjusting".
- The About page's developer entry (testing only) is hidden until the version line is tapped 7 times, as Android's
  own developer options; then it stays: Complete both modes (both quests done perfectly, so Ask Sturdza opens).
  Actions that change the progress work only from the places and the modes pages (user, 13 Dec 2026): in a mode they
  are faded, with a line saying why. The line saying what was done is gone when the page is opened again.
- Turning the voice off pauses it where it is; turning it on carries on from there.
- Text tells what is about to happen before it happens: a seal "will appear" when you go on, never "has appeared" before it has.
- Backgrounds of full-screen overlays reach the screen's edges (the notch strip included).
- A consent question (usage data) has no main action: both answers are plain buttons of the same weight, it says
  what is sent and what never is, and where to change the answer (Settings, the gear). It is asked once, over the
  places page.
