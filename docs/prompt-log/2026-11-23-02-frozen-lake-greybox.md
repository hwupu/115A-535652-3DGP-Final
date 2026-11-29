# 2026-11-23 02 — Frozen Lake greybox (#11)

- **Who:** Pongpat (@empongpat) + Codex
- **Related:** [#11](https://github.com/hwupu/115A-535652-3DGP-Final/issues/11), #18, #27, #76, ADR-0010, ADR-0011
- **Branch:** `feat/11-frozen-lake-greybox` (from `origin/main`, including merged danger timer #146)

## Prompt (verbatim)
> Implement attached ticket.

Attached screenshot: **Greybox Level 3 - Frozen Lake scene #11**. Acceptance: a skeleton-based scene,
bank-shot walls, switch and cup; no Asset Store content; layout plan for ≥100 objects and distinct monsters,
with final dressing in #76. The screenshot uses the historical name `Level3_FrozenLake.unity`.

The human chose (verbatim):
> Keep the current tee and cup positions; add a side bank-shot pocket with a rescue switch, ice shelves and tower (Recommended)

The question also stated that the existing `L3_Lake` scene would be used and guardian species/final art left undecided.

## What the AI did
- Read the project process, ownership, architecture, skeleton and existing shared tools. Confirmed Pongpat's
  git identity. Created a dedicated #11 branch from the merged upstream main; no shared runtime API changes.
- Added **Magic > Level > Lake: Place Temporary Layout**. It requires the existing scene skeleton and Lever
  prefab, keeps tee/cup transforms, creates only missing primitives/groups, and instantiates the shared
  `BallHitTarget` lever as RescueSwitch. Ice shelves, ricochet walls, outer rim, tower, cup flag and neutral
  guardian proxy are authored in the Editor, with one scene Undo operation and explicit create/skip logs.
- Added original plain-colour materials and low-friction ice / elastic wall physics-material generation.
  Existing assets and manual scene edits remain intact. Only a null Ground physics-material reference is filled.
- Added a read-only **Lake: Validate Temporary Layout** command for skeleton slots, colliders, physics-material
  references, switch component, cup trigger and enabled Build Settings entry.
- Added `docs/frozen-lake-greybox.md`: positions, play-test instructions, scope boundaries and a 108-object
  dressing budget for #76. Registered the generated asset family in `docs/assets.md` and `CREDITS.md`.

## Verification / follow-up
- Compiled all **65 Editor source files** with Unity 6000.3.26f1's bundled Roslyn compiler and cached project
  references: exit 0, no diagnostics. Output: `/var/folders/xc/265lchdn1h50fs0jqmlc6rnc0000gn/T/lake-greybox-compile-bh665vai/`.
- Two independent reviews checked preservation/Undo and bank geometry. Fixed flag-scale registration for
  Undo/Redo and shortened the back wall so it does not clip the final switch-to-cup line. An offline
  radius-expanded box sweep confirms the tee-to-bank, bank-to-switch and switch-to-cup ground paths clear
  the blocker, shelves, guardian and tower; the straight tee-to-switch path hits the blocker. This checks
  geometry only, not PhysX launch/power/spread. Verified the art budget totals 108 and `git diff --check` passes.
- Unity is open (`Temp/UnityLockfile` exists), so no batch Editor process is started. The human must click
  the Magic tools, inspect/Play, and save. After the human reports completion, verify generated scene/assets,
  metadata and Editor.log before committing or opening the PR, per AGENTS.md.
- Scene, prefab, asset and metadata files have not been hand-edited. No third-party content added.
- Cup completion/goal ordering (#18), LevelManager (#27), timed puzzle, guardian AI, ice escalation and art
  remain separate work. Guardian species is still the PO's choice; no Garden cat reused.
