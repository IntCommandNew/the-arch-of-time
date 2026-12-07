# Similar apps: what we share, what only they have, what only we have

Part of the UX study of The Arch of Time (see [README.md](README.md)). Written 6 December 2026 by Claude Code; two errors corrected 7 December 2026 (4 stops, not 5; the placement is not remembered), found by the first simulation attempt.
Starting points: the app the team named (Immersive Oradea) and the list in `docs/StateOfTheArt.md`.

**How reliable this is:** everything about the other apps comes from their store pages, their makers' pages and
press articles (sources at the end), **not from using them**. A "?" means the sources don't say. Before sharing
conclusions, someone should install Immersive Oradea (free, Android) and fill in the "?" cells by hand.

## The apps

| App | Who / where | What it is |
|---|---|---|
| **Immersive Oradea** (named by the team) | Ventivo Group for Visit Oradea; Piața Unirii, Oradea; EU-funded; Android, 500+ downloads, rated Everyone, updated 28 Jul 2026; declares no data collected | AR in one square: the architectural evolution of Piața Unirii since the 18th century overlaid on today's buildings, with a guide character, the Black Eagle, "the city's oldest resident", who has seen the square change since 1720. QR panels at the Black Eagle Palace, the City Hall and the Moon Church lead to the download. Content gathered with local historians. |
| **MauAR: Berlin Wall** | Berlin | The demolished Berlin Wall in AR, at real scale, at its original place, with stories. |
| **HistoPad** (Histovery) | Several monuments, e.g. the Citadel of Dinant | A tablet given on site: "time travel" through the periods of a monument, rooms rebuilt as they were, treasure-hunt elements. |
| **Chemnitz zeitweise** (NEEEU + smac museum) | Chemnitz | GPS-triggered AR guide: lost buildings at their former places, at scale (St Paul's Church rebuilt; a pavilion you can demolish with a button); recorded memories of residents; a home screen of colour-coded tiles loaded from a content system; prepared by the museum's archaeologists. |
| **Google Arts & Culture** | Worldwide | Curated content from institutions, 3D models and AR views of objects, storytelling. |
| **Pokémon GO** (mechanics only) | Worldwide | Walking to real places, collecting at points of interest, proximity cues. |

## Feature by feature

Legend: ✔ yes · ✘ no · ? the sources don't say · ~ partly.

| Feature | The Arch of Time | Immersive Oradea | MauAR | HistoPad | Chemnitz zeitweise |
|---|---|---|---|---|---|
| Lost building rebuilt at its real place | ✔ (In Iasi, geospatial) | ✔ (overlay on today's square) | ✔ | ~ (rooms of a standing monument) | ✔ |
| Works away from the site (home, a field) | ✔ (Anywhere mode) | ? | ? | ✘ (a device given on site) | ? |
| Several historical periods | ✔ (1835, 1845, 1890, 1963 in the finale) | ✔ (since the 18th century) | ? | ✔ | ✔ |
| A guide character | ✔ (Mihail Sturdza's animated bust) | ✔ (the Black Eagle) | ? | ? | ✘ (real residents' voices) |
| Spoken narration | ✔ (EN + RO, recorded voice) | ? | ? | ? | ✔ (residents' stories) |
| Ask the guide questions (AI) | ✔ (Ask Sturdza, answers only from the museum's texts) | ✘ (not mentioned) | ✘ | ✘ | ✘ |
| A game: quest, riddles, collecting | ✔ (4 stops, riddles, hints, arch pieces, 5 seals, quiz, points) | ? | ? | ✔ (treasure hunt) | ✘ |
| Guidance to the next place | ✔ (compass needle, warmer / colder, engraved map) | ~ (one square, QR panels) | ? | n/a (indoors) | ✔ (GPS prompts) |
| Occlusion by real buildings | ✔ (In Iasi) | ? | ? | n/a | ? |
| Hide today's street around the building | ✔ (backdrop switch) | ? | ? | n/a | ? |
| Place / scale / rotate it yourself | ✔ | ? | ? | ✘ | ? |
| Placement remembered across launches | ✘ (the quest's progress is saved; the academy is placed again at each visit) | ? | ? | n/a | ? |
| Photo to keep and share | ✔ (Then & Now print with engraving) | ? | ? | ? | ? |
| Several places in one app | ~ (places page: 1 open, 2 in the works) | ~ (several buildings, one square) | ✘ | one monument per device | ✔ (many sites, tile home screen) |
| Content from historians / a museum | ✔ (UAIC Museum) | ✔ (local historians) | ? | ✔ | ✔ (museum archaeologists) |
| Languages | EN + RO | ? | ? | many | ? |
| Physical signs on site that lead to the app | ✘ | ✔ (QR panels) | ? | ✔ (handed out at the desk) | ? |
| Usage analytics | ✔ (anonymous, opt-in) | ✘ (declares no data collected) | ? | ? | ? |
| Needs an account | ✘ | ? | ? | ✘ | ? |

## Shared with them (the expected baseline)

- A lost building shown in AR at its real place, from historical sources.
- Historical periods to move through.
- A guide character or voices that tell the story (Oradea's Black Eagle; our Sturdza).
- Content from historians or a museum.

## Only they have (ideas to consider, not decisions)

- **Signs on the real site** that lead to the app (Oradea's QR panels, HistoPad at the entrance). For the larger
  app: a QR panel or a sticker at each UAIC place, which opens the app on that place's page.
- **A home screen of many places / categories** loaded from a content system (Chemnitz): the model for the larger
  app's places page once there are many places.
- **Real people's memories** as audio (Chemnitz): e.g. alumni or museum staff about a place.
- **An interactive "what happened"** moment you trigger yourself (Chemnitz: demolish the pavilion with a button);
  our finale plays the demolition by itself.
- **A device lent on site** (HistoPad): not for us, but a reminder that some visitors won't have an ARCore phone.

## Only we have (our strengths, to keep and to show)

- **Two ways to play**: at the real place, or anywhere (home, class, a field), with the same quest.
- **A full quest** through the city: riddles, hints, a compass and warmer / colder, an engraved map, pieces,
  seals, a quiz and points.
- **Ask Sturdza**: questions answered by voice, only from the museum's texts, in the question's language.
- **An animated marble bust** that speaks with lip sync and looks at you.
- **The Then & Now print** with its engraving, saved and shared.
- **The backdrop** that hides today's street and **occlusion** by real buildings.
- **A single, consistent period design** (Iași's printed matter of 1835-1858) instead of a generic app look.

## What this means for the simulated users

The simulation prompt ([03_SimulationPrompt.md](03_SimulationPrompt.md)) asks each simulated user, at the end,
what they would expect from an app like this, so the report can say which "only they have" ideas real visitors
would miss, and which of our "only we have" features they don't notice (a feature nobody finds is not a strength).

## Sources

- [Immersive Oradea, Google Play](https://play.google.com/store/apps/details?id=com.colorfulcoding.oradeaar&hl=ro)
- [EVZ, 24 Feb 2023: Oradea, the city where you can travel 300 years back in time](https://evz.ro/oradea-orasul-din-romania-unde-poti-calatori-cu-300-de-ani-inapoi-in-timp-proiectul-a-fost-finantat-cu-fonduri-europene.html)
- [Playtech, 2023: the same project](https://playtech.ro/2023/orasul-unde-poti-calatori-in-timp-se-afla-in-romania-cum-este-posibil/)
- [NEEEU: Chemnitz zeitweise](https://neu.io/projects/chemnitzzeitweise-rediscovering-long-lost-architecture-in-augmented-reality)
- [MauAR, App Store](https://apps.apple.com/app/id1439084007), [HistoPad at the Citadel of Dinant](https://www.citadellededinant.be/en/histopad), [Google Arts & Culture](https://artsandculture.google.com), [Pokémon GO](https://pokemongolive.com) (as listed in `docs/StateOfTheArt.md`)
