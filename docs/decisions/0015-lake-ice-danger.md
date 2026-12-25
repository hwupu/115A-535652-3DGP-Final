# 0015 — Authored Frozen Lake ice escalation
- Status: Accepted
- Date: 2026-12-07
- Deciders: Pongpat (L3 PO), Codex

## Context
Issue [#33](https://github.com/hwupu/115A-535652-3DGP-Final/issues/33) requires spreading Warning cracks, selected slippery/hazardous Critical regions that preserve the final shot, a Failed rescue-route collapse and Retry reset. The Lake greybox has a continuous Ground collider, so hiding a floor decoration would leave solid ground underneath. Runtime construction is prohibited (ADR-0011).

## Decision
- The PO approved gradual crack lines, slippery side patches with a solid final-shot lane, and a dropped authored rescue-route section restored by Retry.
- `Levels/Lake/LakeIceDanger` listens to the existing `DangerManager.StateChanged`. Warning reveals authored non-colliding crack renderers over running timer time. Critical switches only selected side-patch collider materials. Failed drops an elevated rescue-walkway section beside the tower and disables its collider. The original Ground, bank, goals and final-shot lane remain intact.
- Magic authors the geometry and materials in the Editor. The elevated walkway has real, separate collision; a dropped section leaves a break in that walkway above the lake floor. This is a terminal failure presentation, not a new fall-through hole in the main course or a new puzzle requirement.
- The PO approved initial seconds of **180 start / 10 per shot / 60 Warning / 20 Critical**. Setup initializes only the canonical L3 config when all four fields are still zero; existing tuning/custom configs remain intact.
- The existing timer and level flow retain authority over last-shot success, failure and scene-reload Retry. No shared contract changes. Disabling the effect or resetting danger restores its original authored material, visibility, collider flags and local positions.

## Consequences
The critical side patches start with friction 0.2 and switch to 0 (Minimum combine), leaving the rest of the ice untouched. These are editable initial surface values, not a completed balance pass (#46). Real shots, the final lane and scene-reload Retry still need human Play Mode verification. Crack particles/audio, the guardian and timed puzzle remain separate work (#41, #73, #26). This work contributes dynamically changing environment interaction to Form B; it does not claim another independent FSM or particle system.

## Amendment — ambient snow and icy wind (2026-12-07)
The PO requested falling snow and icy wind for immersion, and selected **gentle snowfall with occasional low ice gusts throughout**, rather than danger-dependent weather. A separate create-only Magic command authors two world-space looping particle systems under `Environment/Weather`, reusing the existing project soft-particle material. Scaled time lets the pause menu freeze the weather; scene-reload Retry restores its starting state. No new runtime component, gameplay-force contract or external assets are needed. These two effects contribute to #41; its other effects remain separate work.

## Amendment — visible escalation on the expanded lake (2026-12-13)

The PO approved visible cues at all three stages of #33 with the same timing and protected final lane. On the saved [expanded course](0019-lake-expanded-challenge-course.md), the old fractures were confined to the opening. Unity's baked ribbons also faced down and the unlit material culled their backs.

Magic now authors upward-facing fissures along the route and closed amber outlines at the top of the four slippery surfaces. They carry no collision. The existing Warning reveal and Critical friction change drive these renderers. Only after Failed, the Lake component frames the rescue deck with the main camera and animates its fall during the existing three-second menu delay. No new camera, gameplay input, timed goal or shared contract is required. Retry reloads the authored scene. The PO authorized a Unity Editor batch invocation and save specifically for this repair. Interactive commands still leave saving to the level owner.

## Amendment — early hairlines during Normal (2026-12-13)

The automatic countdown already reached Warning, but the opening two minutes looked static without shots. The PO approved a visual lead-in after 10 seconds of budget use. Twelve main lines grow from 70% size to their authored size by Warning. Shot costs count once, and growth follows the same budget during flight and pause. Early cracks have no collision and leave grip unchanged.

L3 reads the sampled time spent and time to Warning through internal properties on DangerManager. No public timer interface, thresholds, score, HUD state or failure rules change. The existing setup appends references to the main lines so runtime logic needs no scene searches or naming conventions.

## Amendment — travelling fractures (2026-12-13)

The PO requested gradual, realistic cracking and approved blue fissures with uneven frosted edges spreading from the tee toward the cup. This supersedes the simultaneous 12-line reveal and three-second Warning burst. The ten-second lead-in, timer thresholds, marked friction changes, safe lane, deck and Retry rules remain.

The Magic tools author irregular local paths in the Editor, keeping branch junctions intact. LakeCrackSpread measures their lengths and junctions once per activation. The lake's northward course determines the arrival order. The URP Fracture shader exposes only the length already reached, with a tapered tip and stationary frost. Time costs advance the target, and the display catches up after landing. Pause and completion freeze the effect. No gameplay collider, timer threshold or public contract changes.

## Amendment — time-out plunge (2026-12-26)

Pongpat selected a close-up of the hamster breaking through the ice. This replaces the bridge camera shot. The existing bridge still drops on Failed. The original three-second time-up delay, last-shot protection and Retry remain in force.

The Lake Magic tool authors an inactive ice patch with eleven hinged slabs, a fixed rim, dark water and a splash. Only on Failed does the camera isolate the patch and the real golfer on the Water layer. The patch aligns with the golfer's position and facing, so walls, raised snow and the bridge cannot obscure the fall. The presentation animates the golfer below the water without cutting holes in gameplay colliders. The stage restores the HUD, golfer, renderer layers, shadows and camera settings on disable. This is local to L3 and keeps the shared camera, avatar, timer and level flow contracts unchanged.
