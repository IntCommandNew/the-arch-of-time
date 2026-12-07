# Tools that rebuild the kit's screenshots

Run from Git Bash with the project open in the Unity Editor (`unity status` ready, Play mode stopped):

    L=en bash docs/ux-study/tools/run.sh
    L=ro bash docs/ux-study/tools/run.sh

Each run (about 15 minutes) resets the Editor's quest progress, sets the language, starts Play mode and walks the
whole journey with `Assets/_Project/Editor/KitShots.cs`, writing `screens_full/<ID>_<lang>.png`; then `python shrink.py` writes the kit's 540 px copies
(`kit/screens_<lang>/<ID>.png`). It sends two
real questions to the Ask Sturdza server. Afterwards reset the progress (`GameProgress.ResetAll` for both modes).
`kit.sh` holds the helpers (`shot`, `press`, `gps`, ...), `print.cs` composes the Then & Now print from the
Editor's view (it needs an earlier `then-*.png` in the app's Photos folder under `Application.persistentDataPath`), `sheet.py` makes contact sheets for checking. If a screen changes, update `kit/flow.md` too.
