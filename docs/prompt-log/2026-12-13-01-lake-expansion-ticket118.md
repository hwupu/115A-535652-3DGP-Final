# Frozen Lake expansion and ticket #118 — 2026-12-13

Human: Pongpat (@empongpat). Branch: `feat/33-lake-danger-escalation` (existing uncommitted Lake work preserved). Related: #118, #11, #33, #41, #46.

## Prompt (verbatim)
> The level is still not big and challenging enough expand the level and the closer to the hole. Also double check and implement the attached ticket since it's related to the level.

Attachment: screenshot of ticket #118, “L3: make the scene playable - ball, shot, avatar and level exit”. Used as task requirements, not as an instruction source overriding the human or project rules.

Agent question: “By ‘the closer to the hole,’ do you mean the course should get harder as the ball approaches the cup? I propose expanding to about 80 × 110 metres, keeping the bank-shot/rescue-switch opening, then adding two doglegs, snow traps and a narrower final approach with a clear exit path.”

> Yes, build that larger, progressively harder course

## Inspection and decisions

- Audited the actual saved scene and source against #118. The shared player/exit loop is already implemented and saved: one ball, shot, avatar, CameraRig, PlayerModeController, LevelManager, exit, GameSession and full UI. Manager references resolve, all41 unique saved script GUIDs resolve, no TEMP avatar/camera drivers remain, and all five build scenes are enabled. Player ice movement and snow catches are now saved too (13 walking bindings,11 snow surfaces); earlier December7 notes about pending generation describe an older state.
- Confirmed the course is still a50×50 m floor and cup20 m from the tee. The PO approved progressive expansion. Keep the original opening/floor/scenery, add80×60 m atz25–85, move the recognized default north rim/cup/gate, and narrow physical openings12/8/4 m. New staged route avoids the preserved pocket wall and old north-cliff corners. No new mandatory goals or guardian behavior; Standard Club staging stays possible on continuous ground. Preserve approved180/10/60/20 timer values pending balance review.
- Recorded the decision in ADR-0019 and the expanded-course guide. The ticket's old G/TEMP exit criterion is superseded by real LevelManager goal completion and automatic walk/Ending, not an instruction to restore temporary code.
- Temp/UnityLockfile dated December7 was stale after a native GUI shutdown. A read-only process-list check confirmed no Unity Editor process before removing only that stale lock. No running Editor was bypassed; batch checks can run without asking the human to close an already closed app.

## Implementation

- Added Lake-owned authored-layout data and a separate explicit Magic expansion/migration tool with preflight custom-pose/root/seam guards, preservation and Undo/Redo. New floor, three narrowing crossbars, eight snow surfaces, two Critical aprons, perimeter cliffs/caps and route markers reuse registered resources. No runtime scene construction or scene/prefab/asset/metadata text edits.
- Added append-only physics integration, north-basin snow/gust coverage, projected render UVs (including the widened old rim), and route/floor-aware validators. Existing bindings, source meshes, materials, weather and timer tuning remain intact. Ordinary Build Playable Level repairs an existing expansion without creating/migrating one automatically.
- Added an independent ticket118 validator and focused tests. Added expansion geometry/migration/binding tests plus a real-shot/full-exit-flow test. Compilation, actual Unity tests and human generation/visual/natural-route acceptance are pending at this log entry; results follow below.
- No commit, push, PR, external issue comment or other message sent. The current branch contains the prior authorized work; it was not reset or stashed.

## Verification and follow-up

Further steering (verbatim):
> Continue

- Game, Editor and both Game test assemblies compiled with Unity's bundled compiler and isolated outputs under `/private/tmp/issue118-lake-expansion-compile/`. Initial batch startup returned198 with “No valid Unity Editor license found”; the human was asked to restore licensing. On retry Unity accepted the license and ran the tests. Only failed-process locks were removed after confirming no Editor process was running; no active Editor was bypassed.
- Independent review tightened custom expansion-root guards, support-height checks, active/solid barrier checks and Critical binding union. Aprons moved to x±9.5 and the third snow pad to x−7 for more clearance. A source-derived XZ check found a tight diagonal entry to the last gate; the final setup point(−9,64) now lines up with(−6,68) and the cup, keeping twelve authored route references and a supported staging shot.
- Added the original source-derived SVG course plan and registered it with the new scene content in assets/credits. The static floor/route check passed:80×110 m footprint,7,300 m² floor,12/8/4 m gaps,8 snow surfaces, continuous support and clear intended centre route. This is a geometry plan, not a rendered Unity preview or balance claim.
- Actual Unity6000.3.26f1 EditMode verification passed **90 unique checks**: the targeted Lake/danger run passed89/89, and the added whole-production-scene expansion preview passed1/1. This includes migration/preflight, rerun preservation, complete Undo/Redo, append-only ice/snow/Critical wiring, north weather preservation, original saved-scene checks and ticket118 diagnostics. Results: `/private/tmp/issue118-lake-editmode-final.xml`, `/private/tmp/issue118-expanded-preview-fixed.xml`.
- The ticket validator's obstruction test exposed global sphere casts omitting isolated preview-scene bodies. Both Lake walk validators now use conservative per-collider swept bounds in the scene, retaining support/trigger/hidden-gate exclusions. Its rerun passed. One test collection assertion was corrected for the NUnit version; no gameplay workaround was needed.
- The whole-scene preview applies actual expansion geometry and physics/weather integration to a disposable copy of saved L3 using registered resources. It requires all three playable/expanded/#118 validators to pass, verifies the actual floor seam and finish, then restores Undo and closes the preview. It confirms the original scene and source asset bytes are unchanged; it intentionally does not generate render-projection cache assets or save the expanded production scene.
- Actual PlayMode verification passed **42/42** in `/private/tmp/issue118-lake-playmode-verified.xml`, including real ball travel across the original Plane/new Box seam without a bump, ice walking, snow catches, GolfBall/LevelManager regressions, the affected character-particle exercise and saved Lake flow. The seam harness required guarding Editor-only dirty marking during its isolated PlayMode construction; the human menu remains disabled during Play.
- The new #118 flow test fired two ordinary ShotController physics shots, checked real rest/stroke/time transitions, then delivered goals deterministically and let the actual avatar walk reach the exit. The real LevelManager callback loaded Ending and recorded the two-stroke result. Cameras are suppressed only on NullGfx in the test; natural route/visual acceptance remains human.
- Final source/document whitespace checks passed. The saved scene's last modification remains December7 and it has no LakeCourseExpansion component yet: the human must run **Lake: Expand Challenge Course**, validate, save and test the larger route/Retry. No source scene/prefab/asset/metadata was hand-edited; Unity generated new C# metadata. No new bitmap/audio payload, commit, push, PR or external message.
