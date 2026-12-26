# 2026-12-26 18 — Pictures for the final report

- **Who:** Henry + Claude Opus 5.6 (Claude Code)
- **Related:** #83, #54

## Prompt (verbatim)
> previously, we made video and picture for slide under '.../Final/recording'. I see we need to attach pictures to final-report-draft.md. can you update the report? info should be align then slides-draft.md. you can use ffmpeg to take frame from video.

## What the AI did
- Took frames from the slide recordings with ffmpeg and made labelled composites (states, clubs, camera views, animations). Reused the FSM diagrams and the GitHub chart from the `Final/assets` folder and exported the other four FSM diagrams from `fsm-draft.md`. All in `docs/report/img/`.
- Added 53 numbered figures plus a snapshot for each of the 18 particle effects to the report.
- Aligned the text with `slides-draft.md`: technical section (the four slide techniques first), FSM section written out, full sound list, character animation, Ending, lessons learned, AI tools in the acknowledgement.
- Corrected in the report: commits and PRs (109 / 96 at `3ffe659`), ADRs (27), two wind zones in L2, explore mode is in all levels, the golem's 15 s are a cooldown.
- Fixed the player mode diagram in `fsm-draft.md` (a semicolon broke it).

## Decisions / open questions
- `slides-draft.md` slide 37 says "test with real players". ADR-0027 and the #46 prompt only show Pongpat's own repeated play, so the report says that. ☐ PO: adjust the slide?
- ☐ Still missing: project board screenshot (§15), issues-closed chart (§17), demo laptop, work hours, one personal sentence each.
- The desert wind picture comes from an older recording (`extra/old_L2-desert_wind-shot.mp4`).
