# 2026-11-29 05 — Cup, strokes and goal completion (#18)

- **Who:** Pongpat (@empongpat; checkout identity Em Pongpat) + Codex
- **Related:** [#18](https://github.com/hwupu/115A-535652-3DGP-Final/issues/18), [#27](https://github.com/hwupu/115A-535652-3DGP-Final/issues/27), [#43](https://github.com/hwupu/115A-535652-3DGP-Final/issues/43), ADR-0011
- **Branch:** `feat/18-cup-strokes-goals`

## Prompt (verbatim)

> Implement attached ticket.

Attachment: screenshot of “Cup/hole detection, stroke counter, level complete event #18”. Read the full
public issue and its two comments through GitHub's API to include the latest generic-goal and setup scope.

## What the AI did

- Read project rules, process, ownership, architecture, course Form B, existing goal/ball/shot/HUD code,
  temporary level flow, Editor conventions, and scene/prefab structures. Confirmed Pongpat's checkout identity.
- Added `Cup`, `LevelGoals` and `ScoreKeeper` using the approved APIs. Kept the existing `LevelGoal` and
  `LevelResult` contracts unchanged. Cup detection uses the attached Rigidbody, gates on acceptance and
  relies on the base goal's once-per-attempt event. Group aggregation keeps cups last, publishes progress
  and completion, and supports retries and enable/disable without duplicate completion.
- Added create-only Magic prefab and active-level setup tools; no scene/prefab/meta files hand-edited.
  Registered generated project prefab assets in the asset register and credits. Added setup and #27 handoff docs.
- Delegated independent tests, Editor tooling and read-only integration/runtime review; root implemented
  runtime components and reviewed the integration. No other member's runtime code changed.

## Decisions / open questions

- The latest [ready-to-start clarification](https://github.com/hwupu/115A-535652-3DGP-Final/issues/18#issuecomment-6465151372)
  asks for the three scoring components, Cup prefab and placement tool. `LevelGoal.Reached` and
  `LevelGoals.AllMet` are the approved replacements for the original “OnHoleComplete” wording.
- The score formula remains #43; `LevelResult.Score` is explicitly zero until that work. `LevelManager`
  owns shot subscriptions, ILevelFlow HUD exposure and completion/exit/session handling in #27. This
  follows the existing timer implementation's handoff pattern and requires no new ADR or contract change.
- Existing primitive or prefab cup geometry and triggers must stay intact. Existing authored goals are
  aggregated; no speculative extra goals, art or gameplay choices added.
- Human must click Magic tools, coordinate saving all three level scenes with their owners, and report
  setup done. Per AGENTS.md, verify generated files and Editor.log before committing under Pongpat's
  identity with a Codex co-author trailer and opening a linked PR. Commit/PR pending those required steps.

## Validation

- Unity 6000.3.26f1 batch compilation passed (exit 0); no `error CS` entries in
  `/tmp/unity-ticket-18-compile.log`. Editor was closed and the compile used approved local Package Manager
  IPC access. Unity generated the new scripts' `.meta` files; none were hand-edited or regenerated.
- Focused PlayMode tests passed **27/27**, exit 0: all 11 new `ScoringTests`, plus existing
  `BallHitTargetTests`, `ShotControllerTests` and `GameUiTests`. Evidence:
  `/tmp/unity-ticket-18-playmode.xml` and `/tmp/unity-ticket-18-playmode.log`. Covers real Cup trigger
  contacts (including child-only compound colliders), non-ball rejection, repeated entry, cup-last and
  cup-only groups, retry, empty groups, disable/enable reconciliation, callback reset reentrancy,
  accepted vs rejected scripted shots, result snapshots, UI counter events and scene-local results.
- Focused EditMode setup tests passed **7/7**, exit 0: `/tmp/unity-ticket-18-editmode.xml` and
  `/tmp/unity-ticket-18-editmode.log`. Tests load each real greybox as an unsaved preview, verify preservation
  of every original transform/collider and rerun idempotence, exercise one-step Undo for existing/missing
  slots, use shared prefab instances for missing slots, preserve the active scene and other previews, and
  report a disabled trigger without overwriting it. Production scene/prefab/meta bytes are checked unchanged.
- The first two Editor fixture attempts failed before running scene setup: Editor additive scene creation
  refuses the runner's unsaved untitled scene, and runtime `SceneManager.CreateScene` is unavailable in
  EditMode. Fixed the fixtures to use supported preview-scene APIs; Undo isolation begins before setup.
  Failed attempts are preserved in `/tmp/unity-ticket-18-editmode-initial.*` and
  `/tmp/unity-ticket-18-editmode-2.*`. No production scenes or assets changed in those attempts.
- Final compilation during tests has no `error CS` entries. `git diff --check` passed; no tracked scene,
  prefab, asset or meta changed, no scratch test assets remain, and no Core/mini-exercise code was changed.
  `git lfs ls-files -s` checked; no new binary/LFS assets or large additions in this change.

## Follow-up — opening the intended level

Prompt (verbatim):

> Encountering this when doing step 2.

Attachment: Console screenshot showing the generic “Open a level scene and run Magic > Level > Create
Level Scene Skeleton first” message.

- Read the live Editor log and scene setup: prefab creation succeeded, while the skeleton command then
  reported an empty scene path. The Editor is on an unsaved scene; the saved level files already have
  `Systems` and `Gameplay`. No saved level opening was recorded. A read-only subagent independently
  confirmed that diagnosis.
- Split the scoring menu's guard into specific guidance for Prefab Mode, an unsaved scene, and missing
  roots in a named saved scene. Clarified double-clicking the existing scene file in the setup guide.
- Editor is open, so no batch Unity process launched. Scene setup and commit/PR remain pending human
  completion. No scene, prefab or meta files hand-edited.
- Verified step 1's generated prefabs: the existing Cup diff only adds its script component, preserving
  geometry/colliders; the new shared ScoreKeeper references the correct source GUID. Existing metas
  are unchanged. Source/docs whitespace checks pass; Unity's generated blank `m_Name: ` whitespace
  remains untouched in serialized prefab output. Updated the asset-register generation status.

## Human testing and generated-file verification

Prompt (verbatim):

> I am done testing, you can inspect generated files and Editor.log before I commit and opening the PR.

- Inspected the three saved level scene diffs, both scoring prefabs, metadata references, Build Settings
  and the live Editor log. A read-only subagent independently reviewed preservation and component counts.
- L1 adds one `LevelGoals` and one `ScoreKeeper`; its existing shared Cup instance inherits the prefab's
  new `Cup` component. L2 and L3 each add one of all three scoring components, plus the documented
  Add Ball, Shot and Avatar prerequisites (ball/avatar prefabs, aim cone, power meter and temporary wiring).
- No original serialized scene objects were removed. Original transforms, collider geometry/settings
  and material assignments are unchanged. Added local file references resolve; scoring script GUIDs
  match their metadata with no duplicates. Cup art/colliders and existing prefab/scene metas are preserved.
- Build Settings are unchanged in the approved MainMenu, L1_Garden, L2_Desert, L3_Lake, Ending order.
  Editor.log contains no C# errors, exceptions, assertions or missing-reference/script messages. Unity
  remains open, so no batch process or additional test run was started; prior 27 PlayMode + 7 EditMode
  checks passed. Latest guard changes compiled during the human Editor session with no reported errors.
- One unrelated material diff remains: `Hole.mat` `_Color` changed from `0.079999976` to `0.07999996`
  through Unity serialization. Harmless rounding only; recommend the human omit it from the commit.
  Did not alter or revert human-generated files. Unity-generated blank-name whitespace is also preserved.
- Updated asset-register verification status. Human will commit under Pongpat's identity with the Codex
  co-author trailer and open the #18 PR; notify Henry and Bahadir that their scenes receive shared scoring
  and L2's player prerequisites. #27 wiring and #43 formula remain the agreed follow-up scope.
- Updated the real-greybox setup test to accept its first call already being a no-op now that generated
  scoring components are saved. Its component-count, preservation and second-run no-op assertions remain
  intact. This prevents a false failure after committing the authored setup. Source/doc whitespace checks
  pass; this test-only adjustment was statically reviewed, not rerun while the human Editor is open.
