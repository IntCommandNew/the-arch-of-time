# Tools that rebuild the kit's screenshots

Run from Git Bash with the project open in the Unity Editor (`unity status` ready, Play mode stopped):

    L=en bash docs/ux-study/tools/run.sh
    L=ro bash docs/ux-study/tools/run.sh

Each run (about 15 minutes) resets the Editor's quest progress, sets the language, starts Play mode and walks the
whole journey with `Assets/_Project/Editor/KitShots.cs`, writing `screens_full/<ID>_<lang>.png`; then `python shrink.py` writes the kit's 540 px copies
(`kit/screens_<lang>/<ID>.png`). It sends two
real questions to the Ask Sturdza server. Afterwards reset the progress (`GameProgress.ResetAll` for both modes). Each run also clears the "seen" flags of the first-time cards (Google's notice, how to place, how to
move, how the map works), so they are captured too, and answers the quiz by where the shuffle put the right answer
(right, wrong, right; then the retry, all right), so every run takes the same path. In the Editor Android asks for no
permission, so the card before Android's questions is filled in by the script, as the phone shows it the first time.
`kit.sh` holds the helpers (`shot`, `press`, `gps`, ...), `print.cs` composes the Then & Now print from the
Editor's view (it needs an earlier `then-*.png` in the app's Photos folder under `Application.persistentDataPath`), `sheet.py` makes contact sheets for checking. `python texts.py` rewrites `kit/texts/` from the app's `UiText.json` and `QuestContent.json`. If a screen changes, update `kit/flow.md` too.
