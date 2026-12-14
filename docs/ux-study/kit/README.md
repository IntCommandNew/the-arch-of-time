# The test kit

What the simulated users of the UX study "see" of The Arch of Time. Made on 6 December 2026 from the app's
version of week 10 (run 1), rebuilt on 14 December 2026 from the version of week 11 (run 2).

## Contents

| Path | What it is |
|---|---|
| `flow.md` | **Start here.** Every screen with its ID, what it shows, each action and where it leads; a diagram of the whole journey; what happens when (the back button, the voice, lost tracking, coming back); what the app doesn't have. |
| `screens_en/`, `screens_ro/` | A screenshot of every screen, card and dialog, 87 per language (540 × 1170, half the phone's 1080 × 2340), in **English** (`screens_en/<ID>.png`) and **Romanian** (`screens_ro/<ID>.png`). Taken in the Unity Editor from the real app: the camera image is replaced by a plain grey background, and the 3D model is lit but without a real room behind it. |
| `ar-moments.md` + `ar/` | The moments that exist only in augmented reality, as photos from the team's phone tests at test locations, not at the real places in Iași (older interface, cropped), and what the user hears. |
| `phone/` | Frames from screen recordings of the **current** version on a phone at home (English, 14 Dec 2026): the interface over the real camera image (described in `ar-moments.md`). |
| `texts/quest_en.md`, `texts/quest_ro.md` | Every story card, riddle, history page, quiz question and secret, in order, as the narrator reads them. |
| `texts/ui_en.md`, `texts/ui_ro.md` | Every interface text, one file per language. |
| `texts/ui_texts.md` | The same, both languages side by side (for the team). |

## How to read a screenshot

- The paper slip at the bottom is the app's main control: its first line says what to do now, the big button does
  it, the small square icon buttons beside it are Edit (a pencil), Menu (three lines) and help (?). The gear at the
  top right opens Settings.
- Grey areas = the live camera image on the phone.
- A greyed button is disabled until a condition is met (the flow map says which).
- The phone's status bar (clock, battery) and Android's own dialogs (permissions, keyboard, share sheet) are not
  in the screenshots; `flow.md` describes them (the location question is in `phone/P01`, the map app in `phone/P36`).

## Known limits of the kit

- Only screenshots and descriptions: no timing, motion, sound or touch. The voice, the animations (cards rising,
  the finale) and walking around the building must be imagined from the descriptions.
- The Ask Sturdza answers in the screenshots are real answers from the app's server, asked during the capture.
