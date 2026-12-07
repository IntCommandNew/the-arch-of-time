# End-to-end journey

Feeling scores run from -2 (frustrated, would quit) to +2 (delighted). They are the synthesiser's reading of the feeling words and findings in each persona file; they are simulated, not measured. "-" means the persona did not reach that stage in the walkthrough.

| Stage | P1 Ioana | P2 Mihai | P3 Sarah | P4 Elena | P5 Luca | P6 David | P7 Andrei |
|---|---|---|---|---|---|---|---|
| Install / link | +1 | 0 (grandson) | 0 | 0 | 0 | 0 | 0 |
| First launch (S01 to S03) | 0 | -1 | 0 | 0 | 0 | 0 | 0 |
| Choosing place and mode (S03, S05) | 0 | 0 | -1 | -1 | 0 | -1 | 0 |
| Starting AR (permissions, scan, place or find exact place) | -1 | -2 | -2 | -1 | -1 | -1 | -1 |
| The quest (cards, riddle, map or guide, collect, quiz) | 0 | -1 | -1 | 0 | -1 | -1 | +1 |
| Finale (S24) | +1 | +1 | +1 | +1 | +1 | +1 | +2 |
| Ask Sturdza (S28 to S32) | -1 | -1 | -1 | 0 | -2 | -1 | -1 |
| Then & Now photo (S26) | +2 | +1 | +1 | 0 | +2 | 0 | +1 |
| Returning next day | -1 | -1 | - | -1 | -1 | -1 | -1 |
| The larger app (S03 places) | +1 | +1 | 0 | +2 | +1 | 0 | 0 |

The averages by stage (rounded): starting AR is the lowest (-1.3), then returning (-1), then Ask Sturdza (-1); the finale (+1.1) and the photo (+1) are the highs.

## Low points explained

1. **Starting AR (all personas):** Android permission walls (P2, P7, P4), the exact-place numbers "6 m and 14°" (P1, P3, P6) and the dense Adjust screen (P2, P5). F4, F5, F17.
2. **Quest (P2, P3, P5, P6):** riddles that need local knowledge, a disabled "Collect" that looks broken, long cards that the quiz depends on. F6, F10, F11, F15.
3. **Ask Sturdza (all):** locked until the end, then refuses "why did you found it". F1, F13.
4. **Returning (all but P3):** every launch opens the places page; the academy must be placed again; no "Continue". F14.
5. **In Iasi cost (P1, P3, P4, P6):** the route is several km and nothing says so before starting. F3.

## Diagram

```mermaid
flowchart TD
    A([Link or install]) --> S01[S01 Language]
    S01 --> S02[S02 Usage data]
    S02 --> S03[S03 Places]
    S03 --> S05[S05 Modes]
    S05 -->|In Iasi| G[S34 Guide: walk, km]
    S05 -->|Anywhere| P[Permission dialogs]
    S05 -.locked.-> LK[Ask Sturdza locked]
    P --> SC[S08 to S10 Scan, place, adjust]
    G --> W[S36 Finding your exact place]
    SC --> Q[Quest: cards, riddle, map, collect]
    W --> Q
    Q --> QZ[Quiz]
    QZ -->|wrong answer| NS[No seal, no retry]
    QZ --> FIN[S24 Finale 1845, 1890, 1963]
    NS --> FIN
    FIN --> PH[S26 Then and Now photo]
    PH --> ASK[S28 to S32 Ask Sturdza]
    ASK --> REF[Refusal: why founded]
    PH --> BACK[Return next day]
    BACK --> S03
    S03 --> NEW[Other places: In the works]

    classDef bad fill:#f8d0d0,stroke:#a00,color:#000
    classDef good fill:#d5ecd5,stroke:#070,color:#000
    class P,W,LK,NS,REF,BACK,G bad
    class FIN,PH good
```

Red: problem points (F5, F4, F13, F10, F1, F14, F3). Green: strongest moments.
