# 2026-11-29 01 — Pongpat character particle effects (#67)

- **Who:** Pongpat (@empongpat) + Codex
- **Related:** [#67](https://github.com/hwupu/115A-535652-3DGP-Final/issues/67), reuse target [#41](https://github.com/hwupu/115A-535652-3DGP-Final/issues/41), ADR-0010, ADR-0011
- **Branch:** `feat/67-mini-4d3-character-particle-effects`

## Prompt (verbatim)

> Implement attached ticket.

Attached screenshot: “Mini-ex (Pongpat) 4.D.3 Character particle effects - standalone demo scene (Dec 14) #67”, showing the course requirements and acceptance criteria. Read the full public GitHub issue to include manual refinement and E3 acceptance criteria below the screenshot crop.

User's answer to the event-selection question (verbatim):

> Running dust, jump burst, and collectible sparkle (Recommended)

## What the AI did

- Read the mini-exercise/course rules, architecture, Magic tool ADR and existing Pongpat patterns; confirmed checkout identity is Pongpat and created the issue branch.
- Added generic Core `Effects/PairedEffect` to emit existing world-space particles and a sound together; repeated bursts preserve old particles. No game types or runtime scene construction.
- Added Pongpat-only demo controls/event timing, proximity collection, reset and counters. Reused `CharacterWalker` unchanged; no existing game or exercise behavior was modified.
- Added a create-only Magic menu tool for the existing standalone scene: arena boundaries, character, eight collectibles, three distinct particle systems and existing credited Kenney sounds. Existing transforms/tuning are preserved; only missing references are repaired.
- Added focused PlayMode tests for paired emission and movement/jump/collect/reset behavior. Updated the exercise README with setup, controls, new/reused work, requirements, reuse target and TA modification points.
- Added material credit/register rows before Editor generation. No new third-party assets or binary downloads.

## Decisions / open questions

- PO selected running dust + grass footstep, jump burst + soft thump, and collectible sparkle + bell. This is exercise configuration; no existing shared contract changed, so no new ADR is needed.
- Unity lockfile is present: do not launch another Editor or batch-mode process. Static compile uses the installed Unity 6000.3.26f1 compiler/references, with outputs only in `/tmp`; runtime tests and visual/audio QA require the human's Editor.
- Scene/material/prefab/meta files are not hand-edited. The human must click the Magic tool, run tests and Play-mode checks, then report completion. Verify generated files and `Editor.log` before committing under Pongpat's identity, with a Codex co-author trailer, and opening the linked PR. No commit or PR yet because that verification is pending (AGENTS.md).
- Pongpat's manual refinement, explaining/modifying code live, and E3 upload remain human acceptance steps; do not mark #67 done before those are complete.

## Validation

- Static compilation passed for all current sources in `Project3DGP.Core`, `Project3DGP.MiniEx.Pongpat`, `Assembly-CSharp-Editor` and `Project3DGP.MiniEx.Pongpat.PlayModeTests`, including the new Magic menu and all eight new test cases. Used Unity's bundled Roslyn compiler with cached Unity 6000.3.26f1 reference/define response files and outputs under `/tmp/unity-ticket-67-compile/`. No Editor process was launched; this is compilation, not runtime test execution.
- `git diff --check` passed. Reviewed event order, actual travelled-distance cadence, airborne rejection, world-space emission, one-time collection, reset, and create-only scene/reference handling. Existing credited clips are present as real audio files and their local Kenney license confirms CC0.
- No tracked `.unity`, `.prefab`, `.asset` or `.meta` files changed. New source folders contain code, so they need no `.gitkeep`. No binary assets were added; existing LFS usage was inspected with `git lfs ls-files -s`.
- Pending human Editor generation, all eight PlayMode tests, visible/audible Mac/Windows demo checks, setup rerun/Undo check, generated `.meta`/material/scene verification, and current `Editor.log` error review. Commit and PR remain pending those required human steps.
