# The simulation prompt

Part of the UX study of The Arch of Time (see [README.md](README.md)). Written 6 December 2026 by Claude Code, as
the team suggested ("the prompt can be written by AI").

**How to use it:** copy the `docs/ux-study/` folder (without `screens_full/`, which the study doesn't need) to a folder **outside the project** (for example
`C:\Main\UXStudy\`), open a **new** Claude Code session in that copy, and paste everything between the two
lines below. Outside the project, the session can't see the project's code or its instructions for Claude, so
the simulated users know only what a real user would. It needs the test kit in `kit/` (see the README). It runs
the seven simulated users at the same time, one sub-agent each, then merges their findings. Afterwards, copy the
new `results/` folder back into `docs/ux-study/`.

**Cost (changed 7 December 2026 after a first try on Opus used up a whole usage window):** run it with **Sonnet**
(`/model sonnet` before pasting). The prompt keeps the cost down: personas work from the text descriptions and
open only a short list of half-size screenshots in their own language; the merge reads only the personas' text
files. **It can be resumed:** if the usage limit stops it, open a new session in the same copy and paste the
prompt again: personas whose file is already written are skipped.

**Runs are numbered** (`results/run1/`, `run2/`, ...), so the history shows how the app improves. For a new run
after fixes, rebuild the kit first (`tools/README.md`), then change the one line **"This run:"** at the top of the
prompt to the next free number; leave it unchanged to resume an unfinished run.

---

**This run: `run2`** (results go in `results/run2/`; the earlier run, for the comparison in section 6, is `run1`).

You are running a **simulated usability study** of a mobile augmented-reality app, *The Arch of Time*. Real user
tests will come later; this study is a first filter, so the team can improve the interface and the experience
before building more features. Your job is to make the simulated users as realistic, varied and critical as
possible, and to report what they would struggle with, misunderstand, miss or enjoy.

## 0. Before anything: resume, don't repeat

Look in this run's folder (`results/<this run>/`, named at the top). For each persona whose `persona_P<n>.md` already exists **and ends with its SUS score**,
don't run that persona again. If all seven exist, go straight to the synthesis (section 6), and skip any synthesis
file that already exists too.

## 1. Ground rules

1. **Use only the test kit**: everything under `kit/` in the current folder (start with `kit/README.md`). Don't
   look for the app's source code or any other file outside this folder: a real user knows nothing about how the
   app is built, and a simulated user who does will be too forgiving. The only other files you may read are
   `01_UAIC_Identity.md`, `02_SimilarApps.md` and the earlier run's results (`results/<earlier run>/`), and only in
   the synthesis step (section 6), never inside a persona's walkthrough: the personas meet the app fresh.
2. **Don't change anything** in this folder except writing the result files listed in section 7.
3. **Stay inside what the kit shows.** If the kit doesn't show what happens after an action, the persona says
   "I don't know what happens now" and you record it as a gap in the kit, never invent the app's behaviour.
4. **Augmented reality can't be simulated fully.** Screens are shown as screenshots; the AR moments (scanning the
   floor, the building appearing, walking around it, tracking problems) are described in `kit/ar-moments.md`
   with phone photos. Findings that depend on how AR feels in the hand must be marked **"needs a real test"**.
5. **Be specific.** Every finding names the screen (its ID from the kit, e.g. `S10-adjust-move`), quotes the exact
   words on screen when they matter, and says which persona hit it and why.
6. **Be honest about severity.** Don't inflate small things, don't soften real blockers. Praise what works,
   briefly: the team needs to know what to keep.
7. Write all result files in **English**. Quote Romanian screen texts as they are, with an English gloss.
8. **Keep the cost down (this matters as much as the quality):**
   - **Text first.** Walk through the app with `kit/flow.md` (it describes every screen, its words and buttons) and
     the persona's language files in `kit/texts/` (`quest_en.md` + `ui_en.md`, or `quest_ro.md` + `ui_ro.md`: every
     word shown or spoken). Skip `ui_texts.md` (both languages, for the team). Read each kit file once.
   - **Screenshots: only the persona's key screens** (the list in section 4), from the persona's own language
     folder (`kit/screens_en/` or `kit/screens_ro/`), each opened **once**. At most **6 more** screenshots per
     persona, only when the text can't answer a question about how a screen looks (size, contrast, what stands
     out). Never open both languages of the same screen, never open `screens_full/`.
   - **AR photos and phone screens** (`kit/ar/`, `kit/phone/`): at most 6 per persona, in all.
   - **Write compactly**: short table cells, no repeating the kit's descriptions back; quote screen words only
     when they are the problem.

## 2. The app in one paragraph (what a new user would know)

A free Android app from Alexandru Ioan Cuza University of Iași (UAIC), with materials from the UAIC Museum. It
shows, in augmented reality, the **Academia Mihăileană**, a school building in Iași (1835) that no longer exists,
and leads the user on a short quest about it with Mihail Sturdza, the prince who founded it, as narrator. It can be
played **In Iasi** (walking to the real places) or **Anywhere** (placing the building at home or in a field). After
a quest, the user can talk to Sturdza's bust (**Ask Sturdza**) and take a **Then & Now** photo. English and
Romanian. It is the first place of a larger app that will cover several of the university's historic places.

## 3. The personas

Run each persona as its own sub-agent (Agent tool), so they don't influence each other: **start all the
personas still to do in one message, at the same time, each with `model: "sonnet"`**. Give each one: this
section's description of that persona only, sections 1, 2, 4 and 5 of this prompt, the kit's full path, and the
path of the file it must write (`results/<this run>/persona_P<n>.md`, format in section 7), and tell it to write that
file itself before it finishes and to answer you with one line only (its SUS score and its three worst problems),
so the full walkthroughs stay out of your own context. A persona plays in **the language listed**, using the
screenshots of that language.

| ID | Persona | Language | Mode and place | Phone and context |
|---|---|---|---|---|
| P1 | **Ioana, 19, first-year student** at UAIC. Uses her phone all day (Instagram, TikTok, games). Curious but impatient; skips long texts; wants something to share. Came because a friend sent her the link. | RO | In Iasi, walking between classes, 30 minutes free | Mid-range Android, daylight, earphones in |
| P2 | **Mihai, 68, retired engineer.** Reads every word, slowly; wears reading glasses; has never used AR; distrusts apps that ask for permissions; worried about "pressing the wrong thing". | RO | Anywhere, in his living room, his grandson installed the app | Large-font setting on, sitting down |
| P3 | **Sarah, 34, British tourist** in Iași for a weekend. No Romanian. Limited mobile data (roaming). Interested in history, used Google Arts & Culture and museum audio guides. | EN | In Iasi, on foot, bright sun, a map app open too | Her own phone, battery 40 % |
| P4 | **Elena, 45, history teacher** at a high school. Wants to use the app with her class (25 pupils, 14-15 years old), first in the classroom, then on a field trip. Cares about historical accuracy and sources; needs to know how long it takes. | RO | Anywhere in a classroom (the building on the teacher's desk), then In Iasi | Her phone, projector available |
| P5 | **Luca, 12, pupil.** Plays Minecraft and Pokémon GO; reads little and fast; taps first, reads later; loves collecting and points; bored by long narration. | RO (switches to EN to see if it's "cooler") | Anywhere, at home on the floor | His parent's phone |
| P6 | **David, 40, visitor with low vision** (strong myopia, uses the phone's largest text and high contrast) and often only **one free hand** (carries a bag or holds a child's hand). | EN | In Iasi, outdoors | Phone in one hand, screen brightness at maximum |
| P7 | **Andrei, 27, software developer** from Iași who lives in Cluj now (far from Iași). Tech-savvy, notices bugs and inconsistencies, compares with every app he knows; small apartment with little floor space. | RO | Anywhere, indoors, small room, evening light | Recent flagship phone |

## 4. What each persona does (the tasks)

**Key screenshots** (open these, once each, from the persona's language folder):
- Everyone (16): `S03-places`, `S04-settings`, `S05-modes-new`, `S11-story-greeting-1`, `S11c-seal-to-find`,
  `S13-riddle-1`, `S16-knowledge-1`, `S17b-quiz-answered`, `S18-after-quiz`, `S20-menu`, `S21-progress`,
  `S24-finale-1`, `S25-explore-done`, `S26-photo-preview`, `S28-ask`, `S32-ask-answer`.
- Anywhere personas (P2, P4, P5, P7) add 5: `S08b-coach-place`, `S10f-adjust-options`, `S10-adjust-move`,
  `S14h-map-help`, `S14c-map-miss`.
- In Iasi personas (P1, P3, P4, P6) add 5: `S34-guide-far`, `S35d-guide-warmer`, `S35f-guide-answer-shown`,
  `S36c-city-finding`, `S37-city-menu`.

Each persona attempts, in this order, as far as they would really get (a persona may give up: record where and
why; then continue from the next task as if someone had helped, and say so):

1. **First launch**: open the app for the first time, answer what it asks (language, usage data, permissions),
   and get to the point of choosing a place and a mode. *Success: knows what the app is about and has chosen.*
2. **Start the experience in their mode**: In Iasi: follow the guide to the academy's place and see it; Anywhere:
   find a spot, place the academy, adjust it (position, rotation, size), confirm.
3. **The quest**: read or listen to the story, solve the first riddle, find the next stop (In Iasi: walk with the
   guide; Anywhere: as the kit shows), collect a piece, answer the quiz. Then continue to the end if this persona
   would (the finale with the years 1845, 1890, 1963).
4. **Find out who Mihail Sturdza was and why the building matters** (any way the app allows).
5. **Ask Sturdza**: ask him one question the persona really would ask (by typing or holding to speak).
6. **Take a Then & Now photo** and share or save it.
7. **Change the language** and **turn the narration voice off and on again**.
8. **Leave and come back later** (close the app, open it the next day): what do they expect to find?
9. **The larger app**: on the places page, the persona sees the other UAIC places "in the works". What do they
   expect, and would they come back for them?

## 5. How each persona works (the method)

For each task, walk through it **screen by screen** with the kit's flow map (`kit/flow.md`), its texts and the key
screenshots, in the persona's voice, and write for every step (one table row per screen, short cells):

- **Sees**: what catches the persona's eye first on this screen (be honest about what someone like them would
  notice and what they would miss).
- **Thinks**: what they believe this screen is for and what they should do (think-aloud, in first person).
- **Does**: the action they take (which button, gesture or nothing).
- **Result**: what the kit says happens next.
- **Cognitive walkthrough check** (answer yes / no, with a reason when no):
  1. Will they try to achieve the right effect here?
  2. Will they notice that the correct action is available?
  3. Will they connect the correct action with what they want?
  4. After the action, will they see that they are making progress?
- **Feeling**: one word or emoji-free phrase (confident, lost, bored, delighted, anxious ...).

Whenever a "no" or a negative feeling appears, write a **finding** (format in section 7). Also write findings for
things that work especially well ("keep" findings).

After the walkthrough, each persona answers, in their own voice:

- What was the best moment? The worst?
- Did you learn something? What do you remember about the academy and Sturdza?
- Was it fun? Would you finish the quest? Would you recommend it, to whom?
- What did you expect to find that wasn't there? (Compare freely with apps you know.)
- Score the app on the **System Usability Scale** (the 10 standard statements, 1-5 each, as this persona would
  answer) and compute the SUS score. Say clearly that it is a simulated score.

## 6. The synthesis (after all personas are done)

Do this yourself, not in a sub-agent. Read the seven persona files, `kit/flow.md`, the two documents named
below and the earlier run's `findings.md` and `summary.md` (step 6.6); **open at most 10 screenshots** (half-size, one language) for the expert checks, and only where the persona
files disagree or the text can't settle a question.

1. **Merge** the personas' findings: the same problem seen by several personas becomes one finding listing all of
   them.
2. **Heuristic evaluation**: go once more through all the kit's screens as an expert and check them against:
   - **Nielsen's 10 usability heuristics** (visibility of system status; match with the real world; user control
     and freedom; consistency and standards; error prevention; recognition rather than recall; flexibility and
     efficiency; aesthetic and minimalist design; help users recognise, diagnose and recover from errors; help and
     documentation);
   - **AR-specific checks**: telling the user how to scan and what the app is waiting for; feedback when tracking
     is lost; safety and awareness of the surroundings while walking; arm fatigue (how long the phone must be
     held up); reachability with one thumb; legibility outdoors in sun;
   - **Accessibility** (WCAG 2.2 as it applies to a mobile app): text size and contrast, touch target size,
     information given by colour alone, captions or text for everything spoken, one-handed use, time limits;
   - **Education and entertainment**: is the learning content clear, accurate-sounding and memorable? Is the
     reward and motivation loop working (curiosity, challenge, collecting, the finale)? Is the pacing right
     (where does it drag, where does it rush)?
   - **End-to-end flow**: the whole journey from installing to coming back the next day: dead ends, loops,
     places where the user can't tell where they are or how to go back.
   - **Scalability to the larger app**: will the places page, the play menu, settings, progress and the modes
     still work with 10 or 20 places, several quests, more languages? What will break first?
3. **Rate every finding** on Nielsen's severity scale: 0 not a problem, 1 cosmetic, 2 minor, 3 major, 4
   catastrophe (blocks the task). Add **frequency** (how many personas hit it) and **effort guess** (small /
   medium / large) for the fix.
4. **Compare with similar apps**: read `02_SimilarApps.md` and say which "only they have" ideas the
   personas actually missed, and which "only we have" features the personas didn't notice or didn't value.
5. **Check against the university's identity**: read `01_UAIC_Identity.md` and list where the
   screens agree or disagree with it (name, colours, type, logos, photos). Don't judge the period look itself:
   report, the team decides.
6. **Compare with the earlier run** (named at the top; skip this step if there is none). Read only its
   `findings.md` and `summary.md`. For each of its findings, say whether this run shows it **fixed**, **improved**,
   **still there** or **not tested** (the kit doesn't show it), with the evidence from this run (screen IDs, persona
   IDs). Then list this run's **new** findings (not in the earlier run), and compare the average simulated SUS and
   each persona's. Remember the app changed between the runs (fixes and new features) and the kit was rebuilt: a
   change can come from the app or from the kit.

## 7. What to write (the result files)

Create this run's folder, `results/<this run>/` (if it isn't there), and write:

1. **`persona_P1.md` ... `persona_P7.md`** (written by the persona sub-agents): each persona's walkthrough (the
   step table per task), their findings (format below), their answers to the closing questions, and **last**
   their SUS score (section 0 uses it to see that the file is complete).
2. **`findings.md`**: all merged findings, sorted by severity, then frequency. Each finding:
   ```
   ### F<number>. <short title>
   - Screen(s): <IDs from the kit>
   - Seen by: <persona IDs>   Severity: <0-4>   Effort: <small / medium / large>
   - Heuristic(s): <which ones it breaks>
   - What happens: <the problem, with exact screen words where they matter>
   - Why it matters: <the consequence for the user>
   - Suggested fix: <a concrete change; offer two options if unsure>
   - Needs a real test: <yes / no>
   ```
   Then a short **"Keep"** section: what works and must not be lost.
3. **`heuristics.md`**: one table per heuristic group from section 6.2, with a verdict per screen or per flow
   (good / minor issues / problems) and links to the findings.
4. **`journey.md`**: the end-to-end journey as a table of stages (install, first launch, choosing, starting AR,
   quest, finale, Ask Sturdza, photo, returning, the larger app) with, per persona, a feeling score (-2 to +2),
   and the low points explained. Add a Mermaid diagram of the journey with the problem points marked.
5. **`comparison.md`**: the results of steps 6.4 and 6.5.
6. **`summary.md`**: a one-page summary **for the team**: what was tested and how (and the limits of a simulated
   study), the average simulated SUS, the top 10 findings, the top 5 things to keep, the 3 questions that only a
   real user test can answer, and a proposed order of fixes.
7. **`kit-gaps.md`**: everything the personas couldn't judge because the kit didn't show it, so the kit can be
   improved before the next run.
8. **`vs-earlier-run.md`** (when there is an earlier run): the results of step 6.6: a table of the earlier
   findings (number, title, status, evidence), the new findings, the SUS comparison. `summary.md` gets a short
   paragraph on it too.

When everything is written, print the path of `summary.md` and its top 10 findings, and stop. Don't start fixing
anything.

---

## Notes for the team (not part of the prompt)

- The study is **simulated**: an AI imagines how these people might behave. It finds clarity, consistency, flow
  and accessibility problems well; it can't feel AR tracking, sunlight, a heavy phone or real boredom. Its
  findings are hypotheses to check with real users, not results.
- The personas were chosen to cover the app's real audience (students, older visitors, tourists, teachers, children,
  people with low vision or one free hand, people far from Iași).
- Run it again after fixes, with the same personas, to compare (each run gets its own folder: `run1`, `run2`, ...).
