# Summary for the team: The Arch of Time, simulated study run 1

## What was tested, and the limits
Seven simulated personas (Ioana 19, Mihai 68, Sarah 34, Elena 45, Luca 12, David 40, Andrei 27) each walked the app screen by screen from the kit (flow map, texts, up to 21 screenshots, up to 4 AR photos each) and wrote findings. Four played in Romanian, two in English; four Anywhere, four In Iasi (Elena both). **Limits:** it is a simulation. No real AR was used, so everything about scanning time, tracking, glare, arm fatigue, the speaking bust and the feel of walking is "needs a real test". Personas are model-written and probably more articulate and more patient than real users. SUS scores are simulated and good only for comparing personas and spotting trends, not for benchmarks.

## Simulated SUS
| P1 | P2 | P3 | P4 | P5 | P6 | P7 | Average |
|---|---|---|---|---|---|---|---|
| 72.5 | 42.5 | 65 | 65 | 67.5 | 62.5 | 70 | **63.6** |

63.6 is below the usual benchmark of 68 ("average"). The low outlier is Mihai (42.5: older, large font, distrust of permissions); the best (Ioana) is only 72.5. The personas generally liked the content and the finale; usability of starting AR, Ask Sturdza and accessibility drag the score.

## Top 10 findings
1. **F1** Ask Sturdza refuses the most natural first question ("why did you found it?"); all 7 personas, severity 3.
2. **F2** No place to learn who Sturdza was; 5 personas, severity 3.
3. **F3** In Iasi: no time, distance, data or battery estimate before starting; 4 personas, severity 3.
4. **F4** "Finding your exact place: 6 m and 14° (needs 3 m and 5°)" is meaningless; 4 personas, severity 3.
5. **F5** Camera and precise location asked cold, explained only after refusal; 3 personas, severity 3.
6. **F6** "Collect" disabled and enabled look alike; hint text small; 3 personas, severity 3.
7. **F7** Pale grey text and colour-only quiz states, weak outdoors; 4 personas, severity 3.
8. **F8** Interface ignores the phone's large-text setting; 2 personas, severity 3.
9. **F9** No support for a class or group; 1 persona (teacher, a key multiplier), severity 3.
10. **F14** Placement not saved and no "Continue" on return; 6 personas, severity 2.

(Next in line: F10 no quiz retry, F12 voice per card, F13 Ask locked without a reason, F15 riddles vs guide.)

## Top 5 to keep
1. The honest Sturdza who says when his sources are silent (K1): fix the dead end, not the honesty.
2. The Then & Now print, saved and shareable (K2).
3. Quiz feedback and the map hint ladder (K3).
4. The warmer/colder guide with large numerals (K4) and the cards' one-line "what to do now" with one big button (K5).
5. The finale 1845, 1890, 1963 (K8): the best moment of the quest for several personas.

## 3 questions only a real user test can answer
1. How long do "Finding your exact place" and the Anywhere scan really take outdoors, in sun, on mid-range phones, and where do people give up? (F4, F3)
2. Can a first-time, older or low-vision user complete the first seal collect and the first quiz without help, with the real fonts, contrast and glare? (F6, F7, F8)
3. What do people actually ask Sturdza, and how many questions reach a refusal? Do they come back for it? (F1, F13)

## Proposed order of fixes
1. **Quick wins (small effort):** F4 reword the wait; F3 add length and cost lines on S05; F6 stronger Collect state; F7 contrast and words on quiz states; F13 explain the lock; F12 one global voice switch; F22/F23 texts; F25 RO title.
2. **Next (medium):** F1 starter questions; F2 a Sturdza page; F5 pre-permission card; F10 quiz retry; F14 "Continue" button; F15 In Iasi riddle wording; F11 shorter cards and Skip; F18 Anywhere wording; F17 simpler Adjust.
3. **Larger:** F8 text-size support; F9 teacher page and group use; F16/F20 safety, route and rest points after real tests; scalable places page before the second place goes live.

Full detail: `findings.md`, `heuristics.md`, `journey.md`, `comparison.md`, `kit-gaps.md`, `persona_P1.md` to `persona_P7.md`.
