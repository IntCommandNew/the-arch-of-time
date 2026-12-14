# The Arch of Time

**Academia Mihăileană in Augmented Reality**

An Android AR quest in which you are welcomed as a visitor to the lost Academia Mihăileană, the forerunner of the Alexandru Ioan Cuza University of Iași, and search the real streets of Iași for the pieces of its demolished arch, to see the academy rise again at full scale, on the exact spot where it once stood.

| App name | Theme | Device | Module |
|---|---|---|---|
| The Arch of Time | Location-Based AR Experience | Mobile (Android) | AR - Geospatial |

**Project documentation:**

[State of the Art](docs/StateOfTheArt.md) - description, similar products, main features, user journey diagram, moodboard and technologies.

[Main Modules](docs/MainModules.md) - user story map, quest route, journey maps, storyboard and asset creation plan.

[AI Usage Acknowledgement](docs/AIUsage.md) - how AI tools were used to create this project.

## About the project

The Academia Mihăileană was inaugurated in Iași in 1835 and is considered the forerunner of today's Alexandru Ioan Cuza University. Its buildings no longer exist: the stone arch that connected its two buildings was demolished in 1890, and the main building in 1963. Today there are streets and apartment buildings where the academy once stood.

The Arch of Time turns this lost history into a location-based AR quest. Welcomed as a new visitor, you see the academy as it was before the arch existed, then set off across Iași to find the pieces of the arch. When the arch is complete, you return to the academy, put it in place and watch history unfold, as time undoes all your work.

### How it works

1. **Welcome**: at the academy's original site, you are greeted as a new visitor and see the academy as it was in 1835, without the arch.
2. **The quest**: you receive a riddle that points to a real place in Iași linked to the academy's story.
3. **The search**: hints and a hot/cold indicator on your phone guide you to the destination.
4. **At each destination**: collect a piece of the arch in AR, unlock new knowledge, answer a few questions, view your progress, and receive the next riddle. Secrets can be unlocked along the way.
5. **The finale**: back at the academy, place the completed arch and watch history unfold: 1845 the ensemble is whole, 1890 the arch is demolished, 1963 the academy is demolished.
6. **After the journey**: take a "Then & Now" photo and ask the narrator your own questions.

### Planned features

- **"Rebuild the Arch" quest**: riddles, hints and a hot/cold indicator lead you to real places in Iași, where you collect the pieces of the arch.
- **Geospatial placement**: the academy and each quest scene appear at their real locations and real scale.
- **Free placement mode**: place, scale and rotate the scenes anywhere (table, park, classroom), so the whole quest can be played outside Iași or tested safely.
- **Unlockable knowledge and questions** at each destination, with hidden secrets along the way.
- **Progress view**: the collected pieces of the arch and the knowledge unlocked so far.
- **Time journey finale** through four moments:
  - **1835**: the academy is founded
  - **1845**: the arch connecting the two buildings is completed
  - **1890**: the arch is demolished
  - **1963**: the academy is demolished
- **AI narrator** _(done in week 9: the Ask Sturdza mode)_: guides the user through the story and answers questions only from a curated historical knowledge source, so answers stay historically accurate.
- **"Then & Now" photo** _(done in week 10)_: a photo of the academy today, printed under an engraving of it as it was, ready to share.
- **Languages**: English by default, with Romanian support. Other languages are planned to be supported.

**Status as of week 11:** all the planned content is in the app. The work now goes into improving it: this week the interface was reworked after the teacher's feedback (the back button, placing, the Adjust screen, the university's identity), an About page was added, the academy's look was refined, and a second usability study with simulated users measured the changes. Next come a better finale, text sizes that follow the phone's setting, better animations, support for other major languages, technical improvements and extensive testing with real users.

### Part of a larger project

The Arch of Time is one piece of a larger project: a mobile app for the Alexandru Ioan Cuza University of Iași (UAIC) that takes people on a journey through some of UAIC's historical places, such as the Academia Mihăileană. The app was requested by UAIC's Faculty of History, and the UAIC Museum contributed the materials for all of its planned places and experiences. It is made with students in mind, but designed to suit visitors of all ages and backgrounds. The larger app does not have a name yet.

The Arch of Time was adapted from that larger project so that it could be developed and presented for a university course. It is a demo of how one of those places, and the experience around it, can play out.

What this means for this repository:

- **For now, both projects continue here, together.** The next step is to smooth out the experience built so far, and that work is needed by both projects, so they are not separated yet.
- **This project is gradually moving towards the larger app's model.**
- **Later, the work moves to a separate repository** made for the larger app. Some of what was built here may not make it into the larger app, but it remains part of The Arch of Time, and this repository remains its record.

## Weekly progress

Each week we add what is new, a video of the new features, and screenshots where applicable.

<!-- Copy this block for each new week, newest week on top -->

### Week 11: The teacher's feedback, a new Adjust screen and a second study with simulated users

**What's new**

- **After the teacher's feedback**, worked through step by step:
  - The phone's back button now works everywhere: it closes the open card or menu, or goes back one page. Leaving a mode still asks first.
  - You can tap the target ring to place the academy or the bust. The first time, a "How to place" card shows how with a moving drawing, and tips appear when the camera can't find the floor.
  - The university's identity: its colours (ultramarine, black and silver) and a band with the university's emblem on the places and settings pages.
  - Everything you can tap now looks like it: framed menu entries, Ask Sturdza's example questions as framed slips, one settings gear in the top corner of every screen, and drawn icons for the small actions.
  - A new, smaller Adjust screen. A short tutorial shows the finger gestures. One page holds the options (show the base or pedestal, see-through while adjusting); the other holds fine controls drawn as the instruments of an old engraved plan: a compass rose to move, a compass ring to turn (with "Face south"), a scale bar for the size and a ruler for the height (with "On the ground"). The screen folds away to free the view.
  - Mihail Sturdza's head moves more: livelier animations, and he turns towards you and with his glances.
- **An "About the app" page** in the settings: the larger project and the University Museum, how AI is used, what data the app sends and never sends, Google's notices about augmented reality, sources and licences. The language choice became a list with flags, and every on / off choice a switch.
- **More fixes from the study with simulated users**:
  - The score is explained on the progress page, and a "How the map works" card shows the map's marks the first time it opens.
  - Fairer riddles. In Iași, the riddle's card says the compass leads you there, and a "Show the answer" button names the place. In Anywhere, the academy is marked on the map, the first wrong try brings a written clue, and the map has zoom buttons.
  - Safer walking in Iași: open the place in the phone's own map app, a reminder to look up at crossings, and a vibration near the place and at it.
  - Names are consistent in each language: "Arcul timpului" on the Romanian screens, English place names on the English ones.
  - Pieces and seals no longer appear inside walls, and the cards suggest lowering the phone and taking a break.
- **The academy looks less artificial**: a brown roof, olive grass, worn stone paving and textures that catch the light, on the longer base that holds the arch and the bust.
- **A second run of the study with simulated users** ([docs/ux-study](docs/ux-study/README.md), run 2): the test kit was rebuilt for this week's app and the same seven simulated users went through it, with a comparison with the first run, and a [fix plan](docs/ux-study/results/run2/fix-plan.md) for next week. Of the first run's 29 findings, 5 are fixed and 9 improved; a few remain, such as text that doesn't follow the phone's text size, pale secondary text, the length of the In Iași walk, and Ask Sturdza opening only after a whole mode. The simulated score went from 63.6 to 57.5; the study points to its richer test kit as a likely reason, and only a test with real people can tell.

**Video**

https://github.com/user-attachments/assets/38e2a2cf-9815-4218-9ac2-cbaf2807b39f

https://github.com/user-attachments/assets/05442558-401f-4b27-be6d-899cfb47b7e6

https://github.com/user-attachments/assets/f610c57b-088d-4e36-822b-772036fefeb0

The first video shows the start of the app and the Anywhere mode with this week's new screens (no sound). The second one shows Ask Sturdza with the new Adjust screen and his livelier head, with sound. The third one shows the In Iași guide opening the place in a map app (no sound). The first two were recorded at home and the third at the university's Faculty of Computer Science, not at the academy's site in Iași.

**Screenshots**

_No screenshots this week._

**AI prompt logs**

Every prompt given to an AI tool this week and what was done after it (see [AI usage](docs/AIUsage.md)):

- [Claude Code 01](docs/prompts/LogPromptWeek11_Code01.md): the teacher's feedback: a plan, the back button, tapping the ring, a scan tutorial, the university's colours
- [Claude Code 02](docs/prompts/LogPromptWeek11_Code02.md): tappable buttons, one settings gear, icon buttons
- [Claude Code 03](docs/prompts/LogPromptWeek11_Code03.md): a smaller Adjust screen and its engraved instruments
- [Claude Code 04](docs/prompts/LogPromptWeek11_Code04.md): tutorials for placing and moving, a foldable Adjust screen
- [Claude Code 05](docs/prompts/LogPromptWeek11_Code05.md): the Adjust screen's height controls
- [Claude Code 06](docs/prompts/LogPromptWeek11_Code06.md): the About page, the language list and the switches
- [Claude Code 07](docs/prompts/LogPromptWeek11_Code07.md): the score explained, the map's help card, fixes after a phone test
- [Claude Code 08](docs/prompts/LogPromptWeek11_Code08.md): fairer riddles, zoom buttons on the map
- [Claude Code 09](docs/prompts/LogPromptWeek11_Code09.md): the walking guide, names in both languages, pieces clear of walls, the academy's textures, Sturdza's head
- [Claude Code 10](docs/prompts/LogPromptWeek11_Code10.md): the base's seams, a see-through switch for each model
- [Claude Code 11](docs/prompts/LogPromptWeek11_Code11.md): preparing the second study run, this week's videos and the push
- [Claude Code 12](docs/prompts/LogPromptWeek11_Code12.md): the usability study, run 2

### Week 10: The Then & Now photo, a marble Sturdza and a study with simulated users

**What's new**

- **The "Then & Now" photo**, the last piece of the planned content. Once a quest mode is complete, take a photo with the academy in the camera view:
  - The app prints it as one page in its printed style: above, the academy as it was (1845 to 1890), drawn from its 3D model as an engraving in ink; below, your photo of today, with the date.
  - The print is saved to the phone's gallery and can be shared. The app checks that the academy is in view before it takes the photo.
- **Mihail Sturdza remade as a living marble statue**, after the feedback that the coloured bust looked a bit unsettling:
  - The 3D model was made by the author with Meshy from a reference image made with ChatGPT, then reworked in Blender (eyes, an opening mouth with teeth, face shapes, a rig and animations).
  - His mouth now follows the sounds of his voice in both languages, and he blinks and glances around, meeting your eyes from time to time.
- **Ask Sturdza** is now ready when you are: opening the mode wakes up the server, so the first answer comes as fast as the next ones (the delay explained under the week 9 video). You can also tap one of the example questions, and when his records are silent he suggests what he can tell you instead.
- **First steps towards the larger app** (see [Part of a larger project](#part-of-a-larger-project)):
  - A new first page with the university's historic places. Only the Academia Mihăileană is open for now, and the app suggests the open place nearest to you that you have not completed yet.
  - A settings page, opened by a gear, for the language, the voice and the usage statistics.
  - One "Menu" button on every play screen, with the progress, the display switches, the settings and leaving the mode, so fewer buttons cover the camera view.
- **A usability study with simulated users** ([docs/ux-study](docs/ux-study/README.md)): AI played seven different users of the app (a student, a retired engineer, a foreign tourist, a teacher, a 12-year-old, a visitor with low vision and a developer), walking through every screen in English and Romanian, and wrote down where they got stuck. It is a simulation, not a test with real people, but it pointed to real problems, and the app was improved after it:
  - Clearer texts: how long each mode takes and how far you walk, plain steps instead of numbers while the camera finds where you are in Iași, a "Continue" line when you come back, and the Anywhere mode's own greeting and finale.
  - A short "Who was Mihail Sturdza?" card, and a card that explains the camera and location permissions before Android asks for them.
  - Larger small texts, words as well as colours on the quiz answers, one retry of the missed questions, and a short vibration when a piece or a seal is in the aim.
  - One voice switch in the settings and a one-time suggestion to use headphones.

**Video**

https://github.com/user-attachments/assets/23a85b1e-81ee-4f30-8b25-37992d176778

https://github.com/user-attachments/assets/81fe8adb-5a04-462b-ad89-3c5d16fdeb0d

Both videos have sound. The first one shows the whole app from start to end, with this week's new screens and features. The second one shows the Ask Sturdza mode with the new marble Sturdza. Both show the changes made after the usability study.

**Screenshots**

A Then & Now photo, made at home after completing a quest mode:

<img src="docs/screenshots/week10_then_and_now_photo.jpg" width="360">

_This is not a screenshot: it is a capture made with the app's own systems. After a quest mode is completed, the app takes a photo of the academy in the camera view and prints it under an engraving of the academy as it was (1845 to 1890), then saves it to the phone's gallery or shares it._

**AI prompt logs**

Every prompt given to an AI tool this week and what was done after it (see [AI usage](docs/AIUsage.md)):

- [Claude Code 01](docs/prompts/LogPromptWeek10_Code01.md): waking the Ask Sturdza server when the mode opens
- [Claude Code 02](docs/prompts/LogPromptWeek10_Code02.md): the Then & Now photo
- [Claude Code 03](docs/prompts/LogPromptWeek10_Code03.md): the Then & Now photo, saving and sharing
- [Claude Code 04](docs/prompts/LogPromptWeek10_Code04.md): the Then & Now photo, usage statistics
- [Claude Code 05](docs/prompts/LogPromptWeek10_Code05.md): the larger project, the places page
- [Claude Code 06](docs/prompts/LogPromptWeek10_Code06.md): the settings page and the play menu
- [Claude Code 07](docs/prompts/LogPromptWeek10_Code07.md): Sturdza remade as a marble statue: clean-up, eyes, head and mouth
- [Claude Code 08](docs/prompts/LogPromptWeek10_Code08.md): the marble Sturdza's lips, teeth and face shapes
- [Claude Code 09](docs/prompts/LogPromptWeek10_Code09.md): the marble Sturdza's rig, animations, lip sync and glances in the app
- [Claude Code 10](docs/prompts/LogPromptWeek10_Code10.md): planning the usability study with simulated users
- [Claude Code 11](docs/prompts/LogPromptWeek10_Code11.md): a first attempt at the study (stopped by the usage limit)
- [Claude Code 12](docs/prompts/LogPromptWeek10_Code12.md): the usability study, run 1
- [Claude Code 13](docs/prompts/LogPromptWeek10_Code13.md): the fixes after the study
- [Claude Code 14](docs/prompts/LogPromptWeek10_Code14.md): this week's videos and photo, the push

### Week 9: Ask Sturdza, his animated bust and a backdrop for the academy

**What's new**

- **Ask Sturdza**, a third mode, which opens once one of the two quest modes is complete:
  - Place Prince Mihail Sturdza's bust anywhere, then type a question or hold a button and ask it aloud.
  - He answers as himself, only from the project's historical sources, in the language of the question, and his answer is read aloud in his own voice (the same AI voice as his recorded lines).
  - The answers are made by Claude (Anthropic) on a small server of the project on Google Cloud, so no key is stored in the app.
- **Mihail Sturdza's bust**, a new 3D model: a coloured bust on a marble museum pedestal, made after his portraits from the 1840s.
  - It comes alive when he speaks: he nods as he begins, his mouth follows his voice, he blinks and looks towards you. In Ask Sturdza he also listens while you ask and thinks while the answer comes.
  - It stands in front of the academy in both quest modes, with its back to the academy, and fades away with the academy in the finale.
- **In Iași** mode:
  - A backdrop for the academy: a switch at the academy shows a box of pavement and clear sky around it that hides today's street and buildings. Only a circle of 5 m around you stays clear, so you can still see where you walk.
  - The compass is back on the guide when the place is far away: lay the phone flat and a needle points to the place, with the cardinal points around the dial.
  - The academy and the right column were moved to better match their real places.
- You are now welcomed to the academy as a new visitor instead of a new student, and the prince's letter was recorded again for it.
- Anonymous usage statistics (PostHog), sent only if you agree when the app first starts (you can change your answer on the modes page), to see where users get stuck. They never include your location, your questions to Sturdza or the camera image.

**Video**

https://github.com/user-attachments/assets/68ec40ff-a45d-40be-ab4f-c64092daef85

https://github.com/user-attachments/assets/b8108d3e-feac-42dd-8e40-c8e09ff8546d

https://github.com/user-attachments/assets/f4709d26-0052-4612-8d68-90f4a54cbf95

The first two videos have sound, with Mihail Sturdza's voice. The third one shows the new compass and has no sound.

_About the first video:_ the first answer takes longer than the next ones (about 7 s instead of 1 to 5 s). The server that makes the answers runs on Google Cloud Run and, to cost nothing while nobody uses it, it stops after a while without questions; the first question then has to wait for it to start again (a "cold start"). This could be solved by keeping one copy of the server always running (a small monthly cost), or for free by having the app wake the server up as soon as the Ask Sturdza mode opens, so it is ready by the time the first question is asked.

**Screenshots**

The anonymous usage events from the app, as they arrive in PostHog:

<img src="docs/screenshots/week9_posthog_activity.png" width="720">

**AI prompt logs**

Every prompt given to an AI tool this week and what was done after it (see [AI usage](docs/AIUsage.md)):

- [Claude web 01](docs/prompts/LogPromptWeek9_Web01.md): Mihail Sturdza's bust on its pedestal, then its rig, face shapes and animations
- [Claude Code 01](docs/prompts/LogPromptWeek9_Code01.md): how the Anywhere map is made, moving the course presentation to Google Slides
- [Claude Code 02](docs/prompts/LogPromptWeek9_Code02.md): the compass needle, the Ask Sturdza mode, its server, spoken questions and his voice
- [Claude Code 03](docs/prompts/LogPromptWeek9_Code03.md): Mihail Sturdza's bust in Ask Sturdza and beside the academy
- [Claude Code 04](docs/prompts/LogPromptWeek9_Code04.md): the backdrop for the academy in the In Iași mode
- [Claude Code 05](docs/prompts/LogPromptWeek9_Code05.md): the anonymous usage statistics
- [Claude Code 06](docs/prompts/LogPromptWeek9_Code06.md): the bust brought to life, the user welcomed as a visitor
- [Claude Code 07](docs/prompts/LogPromptWeek9_Code07.md): the In Iași targets, this week's videos and screenshot, the push

### Week 8: The whole quest, recorded voices and a more realistic academy

**What's new**

- The whole quest is now in the app, in English and Romanian, written from trusted historical sources:
  - Prince Mihail Sturdza greets you at the academy, then a riddle leads you to each of the four places of the academy's story.
  - At each place: collect the arch piece, read what the place remembers and answer three questions. With every answer right, a wax seal appears near you and opens a secret.
  - The finale: back at the academy, the arch rises (1845), is demolished (1890), then the academy is demolished too (1963). With all five seals found, the prince sends you a letter.
  - A progress screen with the pieces, the seals and the score for each place.
- Recorded voices: the prince and a narrator read every card, in both languages, made with AI voices (ElevenLabs). The voice can be paused and resumed.
- A new design for the whole interface, inspired by what Iași printed between 1835 and 1858: rag paper and ink, the colours of the first Moldavian stamps and red wax seals.
- New 3D models: the fourth iteration of the academy (bevelled edges, new colours), the academy's arch, split into the four pieces you collect, and the wax seal. The arch stands by the academy and fills in as you collect its pieces.
- A more realistic look:
  - A softer, more even light that follows the real light only a little, with a counter-light and neutral reflections.
  - A dark contact shadow where the academy and the arch meet the ground, and a stronger shadow on the real ground.
  - The base now reaches under the arch, and hiding the base lowers the academy onto the ground.
- **Anywhere** mode: choose the next place on a map of Iași with its main streets and landmarks.
- **In Iași** mode:
  - The places are visited in the order of the story, instead of being picked from a list.
  - Real buildings can now hide the academy, the arch and the pieces, using the building shapes Google makes from Street View ("Hidden by buildings" switch).
  - Close to a place, the dial says "Warmer" or "Colder" and in which direction to go.
- The map used in the Unity Editor to place the In Iași targets is now Cesium ion's, because Google's 3D map is no longer available to accounts in the European Economic Area.

**Video**

https://github.com/user-attachments/assets/0fc632a4-ae9c-44ab-8c85-18ba8bb0dd68

https://github.com/user-attachments/assets/245804ef-4488-4d49-8f30-3912feaf0764

https://github.com/user-attachments/assets/715840b1-cc40-4358-b911-73265b9976e6

The videos have no sound. To hear the app's voices, Prince Mihail Sturdza and the narrator in English and Romanian, see the [sound samples](docs/SoundSamples.md).

**Screenshots**

The end of the quest with every answer right and all five seals found:

| The finale's last card | The prince's letter | Progress with a perfect score |
|:---:|:---:|:---:|
| <img src="docs/screenshots/week8_finale_score_en.png" width="240"> | <img src="docs/screenshots/week8_secret_letter_en.png" width="240"> | <img src="docs/screenshots/week8_progress_perfect_en.png" width="240"> |

The In Iași guide on the way to the first piece:

| Far away | Getting closer | Walking away | Arrived |
|:---:|:---:|:---:|:---:|
| <img src="docs/screenshots/week8_compass_1_far_en.png" width="180"> | <img src="docs/screenshots/week8_compass_2_warmer_en.png" width="180"> | <img src="docs/screenshots/week8_compass_3_colder_en.png" width="180"> | <img src="docs/screenshots/week8_compass_4_arrived_en.png" width="180"> |

In the Anywhere mode, the map of Iași where you choose the next place:

| The map, before you choose |
|:---:|
| <img src="docs/screenshots/week8_anywhere_map_en.png" width="240"> |

The same screens in Romanian are in [docs/screenshots](docs/screenshots) (the files ending in `_ro`).

**AI prompt logs**

Every prompt given to an AI tool this week and what was done after it (see [AI usage](docs/AIUsage.md)):

- [Claude web 01](docs/prompts/LogPromptWeek8_Web01.md): the fourth iteration of the academy model, the arch model and its four pieces
- [Claude web 02](docs/prompts/LogPromptWeek8_Web02.md): the wax seal model
- [Claude Code 01](docs/prompts/LogPromptWeek8_Code01.md): the Cesium ion map in the Editor, the whole quest's content, the new design
- [Claude Code 02](docs/prompts/LogPromptWeek8_Code02.md): the recorded voices, the language choice, the map names, the new models and the arch by the academy
- [Claude Code 03](docs/prompts/LogPromptWeek8_Code03.md): the new lighting of the academy and the arch
- [Claude Code 04](docs/prompts/LogPromptWeek8_Code04.md): the contact shadow and the longer base, occlusion by real buildings, the report material

### Week 7

**What's new**

_No work was done this week._

**Video**

_No video this week._

**Screenshots**

_No screenshots this week._

**AI prompt logs**

_No prompt logs this week._

### Week 6: Two ways to play and the In Iași mode

**What's new**

- The app now starts with a choice of two ways to play, each with its own saved progress:
  - **In Iași**: walk to the real places of the academy's story.
  - **Anywhere**: place the academy on a floor or a table and collect the arch pieces around you.
- Redesigned the whole interface: new colours, a classic title font and an arch emblem that fills in as you collect the pieces, drawn after the arch replica in Parcul Expoziției.
- Third iteration of the academy model: the grass and gravel are separate from the base, and the building sits directly on it.
- **In Iași** mode:
  - The academy and the four arch pieces are placed on Google's 3D map of the city, in the Unity Editor (Geospatial Creator).
  - Pick a target from the list. A found piece can't be picked again until the whole arch is complete.
  - With the camera off, the app shows how far the target is and in which direction. Close to it, a dial points the way and says "Warmer" or "Colder".
  - At the spot, open the camera and look around. Once the phone knows exactly where it is (using Street View images), the academy or the piece appears at its place. Pieces are collected; the academy is there to walk around.
  - The camera closes by itself when you walk away from the target.
- **Anywhere** mode: scan, place and adjust the academy (move, turn, resize up to 5 times its size, raise or lower), then find and collect the four arch pieces that appear around you, one at a time.
- The academy stays solid up close, so you can look at its details from very near.
- Removed saving and restoring the placement: the academy is placed again each time, and only the collected pieces are kept.

**Video**

https://github.com/user-attachments/assets/a7d9f125-6053-492c-b6fe-b72ccc457fe4

**Screenshots**

_No screenshots this week._

**AI prompt logs**

Every prompt given to an AI tool this week and what was done after it (see [AI usage](docs/AIUsage.md)):

- [Claude web 01](docs/prompts/LogPromptWeek6_Web01.md): the third iteration of the academy model
- [Claude Code 01](docs/prompts/LogPromptWeek6_Code01.md): the two modes and the new interface, the In Iași mode, fixes after the phone tests

### Week 5: Main modules, the academy model and the first AR prototype

**What's new**

- Planned the app in detail in [Main Modules](docs/MainModules.md): user story map, quest route with the four stops and the hidden seals, journey maps, storyboard and the asset creation plan.
- Created the 3D model of the Academia Mihăileană, built with AI from scans and photos of the academy's replica in a museum, then improved in a second iteration.
- Built the first AR prototype for Android, a proof of concept of the basic functions:
  - **Place**: the app finds the ground and places the academy where you point, with its front facing you.
  - **Adjust**: move, turn, resize (from tabletop size up to real size, scale 1:50) and raise or lower the academy, with touch gestures or buttons. While adjusting, the building turns see-through and its footprint is drawn on the ground; Cancel undoes an edit.
  - **Explore**: walk around the academy. It fades out near the camera, so you can step through its walls, and it can optionally be hidden by real objects in front of it.
  - **Save and restore**: the placement is saved as a cloud anchor and returns on the next launch when the camera recognises the spot. Your location guides you back to it (for example "about 25 m ahead, slightly to the right").
  - **Realistic look**: the light is estimated from the camera image, and the academy casts a shadow on the real ground.
  - **Arch pieces (test mode)**: a placeholder piece appears somewhere around you; find it, aim at it and collect it. Five pieces, with progress kept between launches.
- Added the [AI Usage Acknowledgement](docs/AIUsage.md), which states how AI tools were used in the project.

**Video**

https://github.com/user-attachments/assets/437a331a-e47b-4795-af9e-9d01c37481bf

**Screenshots**

The panel at the top is a developer overlay with the location and tracking status.

| Exploring the academy at tabletop size | Collecting an arch piece (test mode) |
|:---:|:---:|
| <img src="docs/screenshots/week5_explore.png" width="300"> | <img src="docs/screenshots/week5_arch_pieces.png" width="300"> |

**AI prompt logs**

Every prompt given to an AI tool this week and what was done after it (see [AI usage](docs/AIUsage.md)):

- [Claude web 01](docs/prompts/LogPromptWeek5_Web01.md): Unity AR project setup, AR startup and permissions, UI Toolkit
- [Claude web 02](docs/prompts/LogPromptWeek5_Web02.md): building the 3D academy model and importing it into Unity
- [Claude web 03](docs/prompts/LogPromptWeek5_Web03.md): facade description and material colours for the model
- [Claude web 04](docs/prompts/LogPromptWeek5_Web04.md): the Main Modules document, storyboard and quest route
- [Claude Code 01](docs/prompts/LogPromptWeek5_Code01.md): the AR prototype in Unity, model iteration 2, documentation and code clean-up

### Week 4: Project definition

**What's new**

- Defined the project idea, theme, device and module.
- Completed the [State of the Art](docs/StateOfTheArt.md) document, including the user journey diagram and the moodboard.
- Created the Unity project and the GitHub repository.

**Video**

_No video this week._

**Screenshots**

_No screenshots this week._

**AI prompt logs**

Every prompt given to an AI tool this week and what was done after it (see [AI usage](docs/AIUsage.md)):

- [Claude web 01](docs/prompts/LogPromptWeek4_Web01.md): the earlier course assignments, defining The Arch of Time, the README and the State of the Art document

## Team

- Iacob David-Gabriel
