# 2026-12-26 13 — Contribution ratio and work hours from commits

- **Who:** Henry + Claude Opus 5.6 (Claude Code)
- **Related:** #54, #160

## Prompt (verbatim; the first part is a separate task)
> yes, update all the showcase scenes, but this time, sort the effects by most interesting/attracting to least. and add new showcase scene for auto gameplay, so that I can record the gamepaly video for trailer slide.
>
> do quick update to Contribution ratio and work hours based on commits, first.

## What the AI did
- Read the non-merge commit times on `main` and in all PR refs (squash merges hide most of the history on `main`), per member. Bahadir's PR commits use a second git name ("Bahadir Emre Koksal"), merged with `bahadir-koksal`.
- Hours: gaps of up to 2 h between commits count, plus 2 h before each session's first commit. Ratio = share of the hours.
- Filled slide 34 and report §16.4: Henry 60 % / 78 h, Bahadir 18 % / 23 h, Pongpat 22 % / 28 h.

## Decisions / open questions
- Rough estimate only: work without commits is not counted. ☐ Each member checks their hours; the team agrees on the ratio.
