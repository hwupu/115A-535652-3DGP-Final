# 2026-11-29 03 — Pongpat save and load (#68)

- **Who:** Pongpat (@empongpat; checkout identity Em Pongpat) + Codex
- **Related:** [#68](https://github.com/hwupu/115A-535652-3DGP-Final/issues/68), reuse target [#44](https://github.com/hwupu/115A-535652-3DGP-Final/issues/44), ADR-0010, ADR-0011
- **Branch:** `feat/68-mini-4e1-save-load`

## Prompt (verbatim)

> Implement attached ticket.

Attachment: screenshot of “Mini-ex (Pongpat) 4.E.1 Save & Load - standalone demo scene (Dec 14) #68”. Read the full public issue through GitHub's API to include the manual refinement and E3 acceptance criteria below the crop.

User's answer to the presentation question (verbatim):

> Simple colored figures, with player walking and creatures patrolling or resting (Recommended)

## What the AI did

- Read project/process/architecture, mini-exercise rules, existing Pongpat setup and test patterns; confirmed identity and created the issue branch. Left the pre-existing untracked particle-effects submission prompt log untouched.
- Added generic Core `Persistence/JsonFileStore` for JSON file persistence with temporary sibling writes, atomic replacement and error results. No game integration or existing shared contracts changed.
- Added Pongpat-only actor snapshot DTOs, planar player/patrol/rest behavior, full snapshot validation by stable IDs, reset, inspection pause, save/load buttons and Input System keys. All required actor fields plus patrol continuation are saved.
- Added a create-only Magic setup tool for the existing standalone scaffold, three original colored figures, arena and overview camera. No scene/meta/material files were hand-edited. Added original-material register/credits rows before generation.
- Added focused storage and actor/demo tests; README documents setup, controls, method, what's new/reused, requirements, TA modification points, #44 reuse and export dependencies.
- Used subagents for requirements review, Core storage/tests, Editor setup/credits and demo tests; root reviewed and integrated their work.

## Decisions / open questions

- PO selected simple colored figures with walking, patrol and rest actions. This is exercise configuration within ADR-0010/0011; no new major architecture decision or contract change requires an ADR.
- One exercise-specific file under `Application.persistentDataPath/Pongpat4E1/save.json`, separate from the game's #44 slot. Inspection pause is local; load preserves pause for exact visual verification. Live player input resumes controlling its action on the next simulation frame.
- Human must click the Magic tool and verify the generated scene/materials, then report completion. Per AGENTS.md, inspect generated files and `Editor.log` before committing under Pongpat's identity with a Codex co-author trailer and opening a linked PR. Commit/PR pending those steps.
- Pongpat's manual refinement, live TA explanation/modification and E3 upload remain human acceptance steps; do not mark #68 complete yet.

## Validation

- Unity 6000.3.26f1 batch compilation passed (exit 0), with no `error CS` entries in `/tmp/unity-ticket-68-compile.log`. The first sandboxed attempt failed before compilation because Package Manager could not open its local IPC socket; process inspection confirmed it exited, its stale temporary lock was removed, and the approved retry succeeded. No human Editor was running.
- Final focused PlayMode run: **28/28 passed**, exit 0; `/tmp/unity-ticket-68-focused-tests.xml` and `/tmp/unity-ticket-68-focused-tests.log`. Covers actual three-actor movement/turning, bounds/rest behavior, restoration before Awake, disk round trips, overwrite/error preservation, all snapshot fields, stable-ID ordering, patrol/rest continuation, invalid-file rejection without partial changes, paused load, and reset preserving the file.
- Broader Pongpat run before adding the final two tests: **50 tests, 45 passed, 5 failed**; `/tmp/unity-ticket-68-tests.xml`. All 26 save/load cases in that run passed. The failures were existing `PongpatCharacterParticleEffectsTests` (three grounding/air-travel tests) and `PongpatPairedEffectTests.LocalSimulationIsRejectedBeforePlayback` / `.MissingClipDoesNotEmitPartialEffect`.
- Verified those five failures against unmodified `HEAD` in an isolated `/tmp/unity-ticket-68-baseline.uLozEt` project created with `git archive`: **8 particle-related tests, 3 passed, the same 5 failed**. Evidence: `/tmp/unity-ticket-68-baseline-tests.xml` and `.log`. Existing particle source/tests were not changed in this ticket.
- Reviewed snapshot validation, lifecycle order, actual movement, action continuation, and create-only setup/reference repair. Runtime sources have no `Project3DGP.Game` reference. `git diff --check` passed.
- Unity generated new source/folder `.meta` files during import; none were hand-edited, removed or regenerated. No existing tracked scene, prefab, asset or meta changed. The existing 4.E.1 scene is still the scaffold until the human clicks the Magic menu. New code folders are nonempty and need no `.gitkeep`.
- Inspected `git lfs ls-files -s`; no new binary assets or LFS objects were added. Original material rows are in the asset register and credits before human generation.
- Pending: human Magic generation, visible Play-mode checks and setup rerun/Undo checks, generated-file and `Editor.log` verification, commit/PR with TA modification points, posting the PO presentation decision/reuse note to #68, manual refinement and E3 upload. Leave the issue open until its human acceptance criteria are met.
