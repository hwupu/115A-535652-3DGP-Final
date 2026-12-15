# 2026-12-12 01 — Dec 14 run sheet for Henry's mini-exercises 3–4

- **Who:** Henry (@hwupu) + Claude Code (Opus 5.5)
- **Related:** mini-exercises #59 (4.A.1), #60 (4.A.3); previous sheets: `2026-11-14-01-henry-mini-cheatsheets.md`

## Prompt (verbatim)
> please prepare my cheatsheets for the last 2 mini exercises to be demo.

## What the AI did
- Checked that 4.A.1 and 4.A.3 (exercise folders, the Core classes they use, their Magic setup menus) haven't changed since the Nov 20 sheets, and that the scene values (keys 1/2/T, swing angles and times, C 8° at 1.2 Hz, cooldown 1 s, burst 40) match the script defaults.
- Compile-checked the sheet 6 live-edit snippets for these two exercises (B-A2…B-A5, B-P2…B-P7): applied them together, ran a batch-mode compile (Editor closed), 0 errors (one expected CS0414 warning in the SineMotion slide version), then reverted with `git restore` and removed the temporary `PortalCoin.cs`. Not play-tested.
- Added `docs/cheatsheets/henry/07-dec14-demo-cheatsheet.md`: pre-flight, requirement → proof → code, 3-minute demo scripts, the key method, numbers to quote (impact ≈ 0.14 s into the downswing, flight ≈ 8 m / 13 m, teleport timeline), live changes fastest first, tricky questions, "what's new", troubleshooting.
- Updated the README index and the sheet 6 note about which snippets are compile-checked.

## Decisions / open questions
- For Henry: in 4.A.1, show the handout SLIDE version of C (along B's y-axis) during the demo, or only the TURN? The sheet recommends showing the turn, then flipping to the slide (B-A2) in 30 s.
- E3 upload of 4.A.1 and 4.A.3 is on the pre-flight list; the sheet doesn't know whether it is done.
