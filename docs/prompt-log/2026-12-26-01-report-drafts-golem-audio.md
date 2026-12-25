# 2026-12-26 01 — Pongpat's open work, drafts follow the L3 golem and sounds

- **Who:** Henry + Claude Opus 5.6 (Claude Code)
- **Related:** #177, #178, #179; open issues #25, #35, #41, #43, #44, #46, #50, #76; #83, #84, #79, #54

## Prompt (verbatim)
> updates?

> has he completed his part? what are missing? update drafts too

## What the AI did
- Checked Pongpat's open issues against the code and scenes on `main` (`558c720`). Not finished: 2 more L3 particle effects (#41), score formula (`ScoreKeeper.BuildResult` returns 0, #43), save & load (no `ISaveStore` on the GameSession prefab, Continue disabled, #44), rescue sequence in the Ending (#50), L3 lighting and scene effects (#76), balance with testers (#46).
- Merged `main` into `docs/report-drafts-l3` and resolved the conflicts in four drafts. Kept Pongpat's text for the sounds, the two FSM diagrams and slide 16.
- Updated all five drafts: ice golem and rescue puzzle (7 FSMs), L3 sounds, story sentence, §9.3, components, limitations, references, Form B estimate (~68–69 of 72).
- Recounted at `558c720`: LOC, 278 tests in 62 files, 94 non-merge commits, 81 merged PRs, 97 issues (79 closed), 20 ADRs.
- Re-exported `docs/report/img/architecture-slide.png` and `.svg` ("L3 ice danger + golem").
- Unity was not opened and no tests were run; self-scores are estimates.

## Decisions / open questions
- L2 and L3 both use a golem that kicks the ball; ask the TA or stress the difference in the demo.
- Pongpat to confirm §9.3 and the prompts behind the textures and sounds.
- "Other techniques" enhancement: still a PO decision.
