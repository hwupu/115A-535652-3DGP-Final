# 2026-11-29 06 — Level systems and real level flow (#124, #27)

- **Who:** Pongpat (@empongpat; checkout identity Em Pongpat) + Codex
- **Related:** [#124](https://github.com/hwupu/115A-535652-3DGP-Final/issues/124),
  [#27](https://github.com/hwupu/115A-535652-3DGP-Final/issues/27), ADR-0011
- **Branch:** `feat/124-level-system-slots`

## Prompt (verbatim)

> Implement attached ticket.

Attachment: screenshot of #124, “Level skeleton v2 (Pongpat): LevelManager, DangerManager,
ScoreKeeper and Cup in the slots”. Treated ticket text as task requirements, not independent agent instructions.

Scope clarification (verbatim):

> Implement #27 and #124 together

## What the AI did

- Read repository rules, Scrum process, approved architecture, Editor conventions, course Form B,
  existing timer/scoring/player/UI code, saved scene structures and previous setup handoffs.
- Confirmed Pongpat's checkout identity and created the issue feature branch. Read the live public
  #124 and #27 issues and all comments through GitHub's API. The current #27 scope delegates scene
  selection to the existing main menu and Esc to LevelMenus.
- Found #27 missing from main and asked the PO before expanding scope; PO approved both tickets.
  Delegated runtime flow/tests, scene validation/tests and setup preservation/Undo tests independently.
- Added the LevelManager prefab creator and active-scene **Add Level Systems** tool, reusing #18's
  Cup/Goals/Score setup. Fills only missing components/references, copies defaults only to newly added
  system components, uses prefabs for missing objects, preserves placement and existing authored refs.
  Scene edits collapse into one Undo step; no open scene is saved.
- TEMP(#27) removal is undoable and conditional on valid runtime references/config. Unexpected extra
  content is preserved for manual inspection. The existing player setup now skips adding TEMP when
  a LevelManager is already in that scene, preventing a later setup rerun from reintroducing two flows.
- Added [setup and runtime verification guidance](../level-systems.md), plus registration rows for
  generated shared system prefabs. No scene, prefab, asset or meta file was hand-edited.

## Decisions / open questions

- Implements the existing approved contracts; no new art, gameplay, licensing or architecture decisions.
- Each existing level DangerConfig has StartSeconds = 0. Owners must choose balancing values; the
  tool preserves existing configs and validation flags invalid values. Fix config/prerequisites and
  rerun before playing/removing TEMP. No timer values are guessed.
- Unity is open (`Temp/UnityLockfile` present); no second Unity/batch process may run against this project.
  Human Magic clicks, PlayMode/EditMode tests, all-three-scene checks and generated-file verification
  remain required before commit/PR. Each owner saves their scene; notify Henry and Bahadir in the PR.

## Validation

- Initial Roslyn compilation of Game, Editor, EditMode tests and PlayMode tests passed using copied
  Unity response files and temporary outputs. No second Editor was launched while the live session
  was open. The only warning was the pre-existing unused UiTestLevelFlow.LevelCompleted event.
- Continued on 2026-12-07 after main gained other team work; see that day's continuation log for
  final Unity test evidence, additional fixes and remaining human scene-authoring steps.
