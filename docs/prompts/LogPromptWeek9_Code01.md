# Prompt log: Week 9, Claude Code conversation 01

| | |
|---|---|
| Week | 9 |
| Tool | Claude Code (command-line interface) |
| Conversation | Code 01 |
| Topic | How the Anywhere mode's map is made and why it credits OpenStreetMap, and moving the course presentation to Google Slides with its videos and recordings |
| Date | 2026-11-22 to 2026-11-28 |
| Prompts | 6 |

## Summary

The same Claude Code session as Week 8's conversation 04 went on after the Week 8 push; from here on its prompts go in the week 9 log. The user asked how the Anywhere mode's map is built and why it carries a copyright symbol. Claude Code explained that the map is OpenStreetMap data downloaded once and stored in the app, drawn by the app's own code, and that the credit is required by OpenStreetMap's licence. The user then asked how to move the course presentation to Google Slides so that its videos and voice recordings still play. Claude Code explained the import and how to put the media back from Google Drive, and added the sharing step to the presentation's guide. The user had written "Google Sheets" in that prompt; Claude Code checked that no file other than the log carries the slip.

## Prompts

### Prompt 1

**Prompt:**

> regarding the map we use in the free place mode, I have a question: how is it exactly build and why does it have a copyright symbol atached to it?

**Attachments:** None

**What was done:**

- Explained how the map is made: a script downloaded central Iași's streets (1,120, in three classes), parks, water, the Bahlui and 91 names (streets and landmarks, the quest's four places among them) from OpenStreetMap once, turned them into metres and saved them in the app (`IasiMap.json`, no internet needed); the app draws them in its own engraved style, with names that stay readable while zooming, and the quest checks a tap against the real place (within 150 m).
- Explained the credit: OpenStreetMap's data is under the Open Database License (ODbL), which requires "© OpenStreetMap contributors" wherever a map made from it is shown. The © belongs to the people who mapped the city, not to the app's drawing, and the credit must stay.

**Files created or changed:** None

### Prompt 2

**Prompt:**

> I would now like to put the presentation on Google Sheets. how can I do that and how must I treat the videos and recordings so that they work? put this prompt and the last one in the week 9 prompt log. you can update the handoff file about this new prompt log file.

**Attachments:** None

**What was done:**

- Explained the steps for Google Slides (the presentation tool; Google Sheets is for spreadsheets): upload the .pptx to Google Drive and open it with Google Slides; the text, layout, pictures and fonts come through, but the embedded videos and voices are dropped, so they are uploaded to Drive and inserted again, slide by slide, set to play on click, and shared so that everyone who sees the presentation can play them.
- Added the sharing step and the note about fonts and internet to the presentation's guide.
- Started this week 9 log with this prompt and the previous one, and updated the local handoff file.

**Files created or changed:** docs/prompts/LogPromptWeek9_Code01.md (new), docs/presentation/README.md

### Prompt 3

**Prompt:**

> my bad. it's Slides, not Sheets. I think I made this mistake in some of my last prompts. check if I did and, if yes, make sure that no files, except the log files, are affected by this mistake.

**Attachments:** None

**What was done:**

- Searched every prompt of the session and the project's files: "Google Sheets" appears only in the previous prompt, which the log quotes word for word (as prompt logs must). The presentation guide and every other file say Google Slides; the other uses of "sheet" are unrelated (the app's paper story sheets, contact sheets of photos). Nothing needed changing.

**Files created or changed:** docs/prompts/LogPromptWeek9_Code01.md

### Prompt 4

**Prompt:**

> if you still have the prompt I gave you (the atached text that described how to create the presentation from the PPTX file template), can you give it to me?

**Attachments:** None

**What was done:**

- Found the presentation brief in the session's transcript (prompt 31 of LogPromptWeek8_Code04, where it is logged as a pasted block of about 120 lines) and gave it back to the user word for word, also saved as a Markdown file in the session's temporary folder.

**Files created or changed:** None

### Prompt 5

**Prompt:**

> I added the slides to the big presentation. I got the confirmation that it works.

**Attachments:** None

**What was done:**

- Recorded that the team's slides are now in the shared course presentation and work there (in the project's local notes and handoff).

**Files created or changed:** None

### Prompt 6

**Prompt:**

> update the handoff file so I can move to another conversation to work on the week 9 features.

**Attachments:** None

**What was done:**

- Rewrote the local handoff file for the next conversation (where the project stands after the demo and the presentation, what is not committed yet, the next prompt log name, the candidate week 9 features to ask the user about) and brought the project's local instructions up to date.

**Files created or changed:** None in the repository (local Claude files only)

## Outputs used in the project

| Output | Made in prompt | Notes |
|---|---|---|
| docs/prompts/LogPromptWeek9_Code01.md | 2 | This file |
| docs/presentation/README.md | 2 | The Google Slides guide: sharing the media files |
