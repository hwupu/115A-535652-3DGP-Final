# 2026-11-29 04 — Surface physics presets (#17)

- **Who:** Pongpat (@empongpat; checkout identity Em Pongpat) + Codex
- **Related:** [#17](https://github.com/hwupu/115A-535652-3DGP-Final/issues/17), ADR-0011
- **Branch:** `feat/17-surface-physics-presets`

## Prompt (verbatim)

> Implement attached ticket.

Attachment: screenshot of “Surface physics materials and terrain presets #17”, assigned to @empongpat. Acceptance criteria: PhysicsMaterial presets under Assets/_Project; documented values/application; verified with a test ramp scene. Grass, sand, ice, wall and water named in the story. The screenshot supplied task requirements; its provisional-owner/sprint notes were context, not additional user commands.

Agent's product question (verbatim):

> For #17, may I use these starting presets (dynamic friction / static friction / bounce), tunable later in Unity: Grass 0.5/0.6/0.05, Sand 0.8/0.9/0, Ice 0.02/0.03/0.05, Wall 0.3/0.4/0.8, Water 0/0/0? Water will use the existing InvalidZone trigger behavior.

User's answer (verbatim):

> Use these starting values

Agent's ownership question (verbatim):

> The tests found an existing shared-ball bug: `Ball.physicsMaterial` uses an unsupported extension, so Unity imports it as a DefaultAsset instead of a PhysicsMaterial. May I include a fix to Henry’s ball setup tool and a Magic repair command that preserves the asset’s values and GUID? This needs an ownership exception under AGENTS.md.

User's answer (verbatim):

> Include the shared-ball fix

## What the AI did

- Read project/process/architecture, Magic safety rules, existing ball/terrain/Lake material setup, asset policy and grading rubric. Confirmed requesting member from issue assignment, checkout identity and path.
- Added create-only shared surface-preset generation, with path/type checks that preserve conflicting files and existing tuning. Combine modes account for the existing ball's Average settings; the ball and shared contracts stay unchanged.
- Added an Editor-authored diagnostic ramp tool and a runtime observer/launcher for existing probes. No runtime scene construction. No `.unity`, `.prefab`, `.asset` or `.meta` file was hand-edited.
- Documented values, combine behavior, collider/TerrainCollider assignment, water triggers, rolling limitations, test steps and manual adoption by level owners in `docs/surface-physics.md`. Registered original generated assets in `docs/assets.md` and `CREDITS.md` before generation.
- Delegated read-only physics audit, ramp tool and focused contact-physics/preservation tests to subagents; root reviewed and integrated changes.
- First integration run exposed Unity's unsupported `.physicsMaterial` extension (including the pre-existing Ball asset) and an EditMode-only scene API restriction. Corrected new asset extensions to `.physicMaterial`, moved simulation checks to PlayMode, and obtained explicit PO ownership authorization to fix Henry's ball setup. Added an explicit Magic import repair using `AssetDatabase.MoveAsset`, preserving GUIDs and serialized values. Production repair remains a human-click step; no production asset/meta was moved by the agent.

## Decisions / open questions

- PO approved the initial numbers above. Water follows the existing architecture's InvalidZone behavior. Existing Frozen Lake greybox materials keep their approved temporary tuning until explicitly replaced by the level owner.
- This implements #17 within ADR-0011 and existing contracts; no new major architectural decision or ADR is needed.
- The explicit ball import repair is a PO-authorized, narrowly scoped exception to create-only tooling and ownership. The PR must call out the repair and request Henry's review. Runtime public contracts and ball tuning remain unchanged.
- Generated assets and ramp scene must be created by a human clicking Magic, then visually checked. Per `AGENTS.md`, verify generated files and `Editor.log` after the human reports completion, before committing under Pongpat's identity with a Codex co-author trailer and opening the linked PR. Post the approved tuning decision to #17 with that handoff. Issue remains open pending human acceptance.

## Validation

- Unity 6000.3.26f1 batch compilation passed (exit 0, `/tmp/unity-ticket-17-compile.log`). Final source compilation during both test runs passed with no `error CS` entries. The initial sandboxed compile was blocked before compilation by Package Manager's local IPC socket; confirmed and terminated only that batch process, cleared its stale temporary lock after process verification, then retried with approved local IPC access. No human Editor was running.
- Final EditMode run: **5/5 passed**, exit 0; `/tmp/unity-ticket-17-edit-tests.xml` and `.log`. Covers preset tuning/GUID preservation, conflicting destination preservation, authored ramp reruns, native import repair preserving the original bytes/GUID/tuning, repair idempotence and destination conflict safety. Fixtures use scratch copies and preview scenes; the production Ball asset stayed byte-identical with its original GUID.
- Final focused PlayMode run: **4/4 passed**, exit 0; `/tmp/unity-ticket-17-play-focused-tests.xml` and `.log`. Local-physics friction and restitution checks, actual authored ramp geometry/material/water/Build Settings checks, and full harness launch/wall/water/no-spawning integration.
- Measurements after 1.5 s: authored Grass slider **1.827 m**, Sand **0.007 m**, Ice **6.191 m** downhill. Three-metre drop rebound speeds: Wall **6.043 m/s**, Grass **0.378 m/s**, Sand **0 m/s**. Complete harness launched all five balls, rebounded from the wall, and raised water out-of-bounds then rest once each, ending outside the trigger without spawning GameObjects.
- Existing `GolfBallTests`: **4/4 passed** in `/tmp/unity-ticket-17-play-tests.xml` (the same run initially failed two new harness checks because Editor-only scene-dirty marking ran in PlayMode). Restricted Undo/dirty marking to EditMode and reran all four new PlayMode checks successfully. Initial test fixture API/extension failures were corrected; the final new tests all pass.
- Unity generated only new source/folder `.meta` files through normal import. No existing tracked scene, prefab, asset or meta was edited, moved, deleted or regenerated. Production preset/ramp generation and the production Ball move remain pending human Magic clicks. New code folders are nonempty. `git diff --check` passed; temporary fixture folders were cleaned up. No binary/LFS assets were added (`git lfs ls-files -s` inspected).
- Pending human Magic generation, visible Play-mode/rerun checks, generated-file/log inspection, commit and PR. The diagnostic scene must remain out of Build Settings.

## Follow-up — human generation and verification (2026-11-29)

User's prompt (verbatim):

> I am done testing, you can inspect generated files and Editor.log before I commit and opening the PR.

- The human ran the Magic repair and generation tools and reported testing complete. This verification supersedes the earlier pending generation/inspection status; committing and opening the PR remain the human's next steps.
- Inspected all five generated `Materials/Physics/*.physicMaterial` files and metas. Dynamic/static friction, bounciness and both combine modes match the PO-approved defaults exactly. The test ramp's Sand colour and reused `Materials/LakeGreybox/Ice.mat` are original registered project materials; updated their register status.
- Compared `Prefabs/Shared/Ball.physicMaterial` and its `.meta` against the original `HEAD` files: **both are byte-identical**, with GUID `09e11a280d134429da08aed14fd335e3` preserved. Git currently shows the old filenames deleted and new filenames untracked; include both sides in the commit so Git can record the rename. The existing GolfBall prefab is unchanged and still references that GUID. Although the preserved meta text retains its historical importer label, `Editor.log` explicitly confirms both imports used **NativeFormatImporter** and the repair succeeded.
- Read-only serialized-scene audit: five GolfBall prefab instances, three frozen-rotation sliding probes, every runtime reference assigned, all local references and non-builtin external GUIDs resolving, correct presets on ramps/runouts/wall/water, and a Water InvalidZone trigger with no collider on the visible water mesh. No new GUID collisions, orphaned metas or asset files missing metas were found.
- `ProjectSettings/EditorBuildSettings.asset` is unchanged: MainMenu, L1_Garden, L2_Desert, L3_Lake, Ending. The diagnostic scene is excluded. No existing game scene/prefab was modified.
- Inspected `/Users/pongpatw/Library/Logs/Unity/Editor.log` from the human Editor session. It records the successful GUID-preserving repair, creation/skip messages, diagnostic-scene creation and **three Play runs**, each reporting Water reset outside its trigger and Wall contact. Each run measured Grass **3.32 m**, Sand **0.01 m**, Ice **9.42 m** downhill after two seconds. No `error CS`, exception, assertion-failure or diagnostic missing-reference/reset-error markers were found. The harmless `LogAssemblyErrors (0ms)` profiler labels are not errors.
- Unity remains open (`Temp/UnityLockfile` exists), so no batch Editor or additional tests were started. Prior validation remains **5 EditMode + 4 new PlayMode + 4 existing GolfBall tests passed**. No gameplay/Editor source changed during this verification.
- All generated content is small text data (presets plus diagnostic scene/metas approximately **91 KB**); the complete untracked set before this documentation update was approximately **178 KB**. No new binary/LFS content or Asset Store files. `git diff --check` passed.
- Verification found no blocking issues. Changes remain uncommitted on `feat/17-surface-physics-presets`. The human can commit the complete scoped set, including generated assets/metas and both sides of the Ball rename, then open the PR and request Henry's review for the approved shared-ball tool change. Windows checks and PR review are not claimed by this Mac verification.
