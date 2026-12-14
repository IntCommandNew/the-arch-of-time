# End-to-end journey, run 2

Feeling scores run from -2 (frustrated, quits) to +2 (delighted). They are my synthesis of each persona's walkthrough feelings and findings (I did not re-read every table cell), so treat them as indicative, not measured. "Install" is not shown in the kit: scored from the persona's context only (n/a where nothing was said).

| Stage | P1 Ioana | P2 Mihai | P3 Sarah | P4 Elena | P5 Luca | P6 David | P7 Andrei |
|---|---|---|---|---|---|---|---|
| Install / link | n/a | n/a | n/a | n/a | n/a | n/a | n/a |
| First launch (language, consent) | 0 | -1 | 0 | 0 | -1 | 0 | 0 |
| Choosing a place and mode | -1 | 0 | -1 | 0 | 0 | -1 | 0 |
| Starting AR (permissions, scan, adjust) | n/a (In Iași: 0) | -2 | n/a (-1 at the wait) | 0 / -1 | -1 | -1 | -1 |
| The quest (story, riddle, map, quiz) | +1 | -1 | +1 | +1 | 0 | 0 | +1 |
| Finale | +1 | +1 | +1 | +2 | 0 | +1 | +1 |
| Ask Sturdza | -1 | 0 | -1 | 0 | -1 | -1 | -1 |
| Then & Now photo | +2 | +1 | +1 | +1 | +1 | +1 | +1 |
| Coming back | -1 | -1 | 0 | 0 | -1 | 0 | -1 |
| The larger app | 0 | 0 | 0 | 0 | 0 | 0 | 0 |

Simulated SUS: P1 60, P2 32.5, P3 62.5, P4 60, P5 60, P6 55, P7 72.5; average 57.5.

## Low points
1. **Choosing** (S05): In Iași reads as "2 to 3 hours" with no short way to start (F3); Ask Sturdza greyed (F4).
2. **Starting AR**: permissions are required, the scan gives no feedback (F24), Adjust looks like settings and the slip hides the model (F13); for P2 the whole step is a chore (F23, F5).
3. **The wait at S36c** (F9): grey screen for 10-60 s in sun.
4. **Ask Sturdza** (F1): the first natural question gets a different answer and a "Shall I?" with no yes.
5. **Coming back** (F14, F7): placement lost, nothing to hook the user for the other places.
6. **Throughout** for P2, P6: text size and pale grey (F5, F2).

```mermaid
flowchart TD
    A([Link / install]) --> B[S01 Language]
    B --> C[S02 Usage data]
    C --> D[S03 Places]
    D --> E[S05 Modes]
    E -->|In Iasi| F[S34 Guide, walk]
    E -->|Anywhere| G[S06b Permissions]
    G --> H[S08 Scan]
    H --> I[S10 Adjust]
    F --> J[S36c Finding where you are]
    I --> K[S11-S19 Quest]
    J --> K
    K --> L[S24 Finale]
    L --> M[S26 Then and Now photo]
    L --> N[S28 Ask Sturdza]
    M --> O([Return next day])
    N --> O
    O --> D

    E:::bad
    G:::bad
    H:::bad
    I:::bad
    J:::bad
    N:::bad
    O:::bad
    classDef bad fill:#f8d7da,stroke:#c0392b
```

Red = problem points: **E** F3/F4, **G** F17, **H** F24, **I** F13, **J** F9, **N** F1/F14, **O** F14/F7.
