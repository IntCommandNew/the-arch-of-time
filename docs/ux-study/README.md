# UX study: simulated users of The Arch of Time

A study of the app's interface and experience before more features are built, set up after a meeting with the
team of the larger UAIC app (heuristics, the end-to-end flow, an interface that scales for an educational and
entertaining app, UAIC's visual identity, a comparison with similar apps, a prompt written by AI).
Started 6 December 2026; public since 7 December 2026, so it is easy to share with the team.

The study is **simulated**: an AI (Claude) plays seven different users, working only from screenshots and
descriptions of the app. Its findings are hypotheses to check with real users, not results of a real test.

## Runs

Each run of the simulation keeps its own folder, so the history shows how the app changes from one run to the
next. The kit is rebuilt from the app before each run; the kit a run used is the one in the same commit as its
results.

| Run | Date | App version | Model | Simulated SUS (average of 7) | Results |
|---|---|---|---|---|---|
| run1 | 7 Dec 2026 | Week 10 (places page, settings, play menu, marble Sturdza, Then & Now photo) | Claude Sonnet 5.5 (Claude Code) | 63.6 | [summary](results/run1/summary.md), [findings](results/run1/findings.md), [fix plan](results/run1/fix-plan.md) |
| run2 | 14 Dec 2026 | Week 11 (run 1's fixes, About page, permission card, how-to cards, new Adjust slip, map help and clues, quiz retry, walking guide with a map app, In Iași answers) | Claude Sonnet 5.5 (Claude Code) | 57.5 | [summary](results/run2/summary.md), [findings](results/run2/findings.md), [compared with run 1](results/run2/vs-earlier-run.md), [fix plan](results/run2/fix-plan.md) |

## Files

| File | What it is | Status |
|---|---|---|
| [01_UAIC_Identity.md](01_UAIC_Identity.md) | UAIC's visual identity (name, emblem, colours, type, photos, mascot) from the university's own sources, and what it means for the app | Done |
| [02_SimilarApps.md](02_SimilarApps.md) | Immersive Oradea and other heritage AR apps: shared features, theirs only, ours only | Done (from public sources; Immersive Oradea still to be tried by hand) |
| [03_SimulationPrompt.md](03_SimulationPrompt.md) | The prompt that runs the simulated users (7 personas, 9 tasks, walkthrough + heuristics + synthesis) | Done |
| `kit/` | The test kit: what the simulated users "see" (start with `kit/README.md`) | Done (6 Dec 2026; rebuilt 14 Dec 2026 for run 2) |
| `results/run<N>/` | Each run's results: per-persona walkthroughs, findings, heuristics, journey, comparison, summary for the team, kit gaps | run1, run2 done |
| `tools/` | The scripts that rebuild the kit's screenshots from the app (for a new run after fixes) | Done |
| `sources/`, `screens_full/` | Kept on the author's computer only, not published: the university's own files (identity manual, logos; linked from `01_UAIC_Identity.md`) and the full-size screenshots (the kit's are half-size copies) | Local |

## The test kit

The simulated users can't run an AR app, so the kit shows them what a real user would see and hear, and nothing
about how the app is built:

- `kit/README.md`: what the kit contains and how to read it (screen IDs, languages).
- `kit/screens_en/`, `kit/screens_ro/`: a screenshot of every screen, card, sheet and dialog, one folder per
  language, at half the phone's size (540 px wide, to keep the study's cost down).
- `kit/flow.md`: the flow map: every screen with its ID, what it says, each button and where it leads, what
  happens when, and a Mermaid diagram of the whole journey (first launch to coming back the next day).
- `kit/ar-moments.md`: the moments that only exist in AR (scanning, placing, the academy appearing, walking around
  it, the pieces landing, the finale, the backdrop, Sturdza speaking), described in words with photos from the
  phone, and what the user hears (narration texts).
- `kit/texts/`: every text the app shows or speaks, in both languages (quest story, riddles, hints, quiz,
  secrets, finale).

## How to run a study

1. Rebuild the kit from the current app (`tools/README.md`) if the app changed since the last run.
2. Copy this folder **outside the project** (for example `C:\Main\UXStudy\`), so the session can't see the
   app's code.
3. Open a new Claude Code session in the copy, switch to Sonnet (`/model sonnet`), set the next run number on the
   prompt's "This run:" line, and paste the prompt from `03_SimulationPrompt.md`.
4. Copy the new `results/run<N>/` folder back here and add a row to the table above. Share its `summary.md`
   first, then `findings.md`.

The results are **simulated**: hypotheses to check with real users, not results of a real test.
