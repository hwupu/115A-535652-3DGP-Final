# 0019 — Larger Frozen Lake with a progressively harder finish

- Status: Accepted by L3 PO
- Date: 2026-12-13
- Deciders: Pongpat, Codex

## Context

The PO found the course too small and easy. The saved opening has a 50 × 50 m floor and a cup only 20 m north of the tee. Ticket [#118](https://github.com/hwupu/115A-535652-3DGP-Final/issues/118) also requests the shared player and exit loop. A read-only audit found that setup already saved: one complete player/shot/camera/flow/UI set, GameSession, gate and correct Ending build scene, with no TEMP drivers. The ticket's old G/TEMP step predates the real LevelManager and must not replace it.

## Decision

The PO approved an approximately 80 × 110 m footprint, the existing bank-shot/rescue-switch opening, two alternating doglegs, snow traps and a narrower final approach with a clear exit walk.

- Keep the original floor, tee, bank, switch, hills, scenery, timer tuning and shared player framework. Add an 80 × 60 m north basin at z25–85, joining the original floor without a raised seam. Playable floor area becomes about 7,300 m², versus 2,500 m² originally; the footprint is not a uniformly filled rectangle.
- A separate explicit **Lake: Expand Challenge Course** command performs the requested migration. It moves only recognized default north-rim, cup and gate poses: rim to z84.5, cup to z76 and gate to z78.3 facing +Z. Custom unrecognized poses abort before scene mutation. Ordinary repair/build commands retain their create-only behavior. Expansion reruns preserve hand-tuned named geometry and populated references.
- Preserve the original cliff opening and route around the pocket wall through staging points at (0,20), (0,26), (0,31). Alternating openings at z38, z54 and z68 narrow from 12 to 8 to 4 m. The final approach is offset; the cup-to-exit walk stays straight and unobstructed. No new mandatory goals or guardian behavior are added.
- Eight new snow surfaces use the existing catch/puff behavior; two side aprons use existing Critical friction and walking profiles. Supported ground remains available throughout, allowing Standard Club staging shots rather than requiring unlocked clubs or long airborne gaps. The approved 180 / 10 / 60 / 20 danger settings stay unchanged pending human balance review.
- A Lake-owned data component stores explicit floor, surface and route references. Validators follow those waypoints and both floor sections rather than assuming a straight switch-to-cup lane or original Ground bounds. Existing physics arrays receive only missing new references; existing settings and custom entries remain intact.
- Reuse registered ice/snow textures, faceted meshes and particle materials. Project render-only UVs for the new surfaces and the widened old rim. Add north-basin snowfall/gust emitters while preserving original emitters and later north-emitter edits. All geometry, particles and configuration are Editor-authored; no runtime scene construction.
- Add an independent **Lake: Validate Ticket 118** audit and test the normal shot/rest flow and actual victory-walk callback into Ending. Keep natural route/visual/balance acceptance explicit.

## Consequences

The larger course retains the existing playable framework and adds progressively tighter aiming without changing shared ball, input, camera or flow contracts. The explicit migration is authorized by the PO's expansion request; it is not a reset performed by ordinary setup. Undo/Redo, preserved tuning, floor continuity, route clearance and append-only physics wiring need automated verification. The human must run the Magic command, save the generated scene and play the expanded route, including failure/Retry and the final exit. Validation and human acceptance are recorded in the current prompt log.

Unity verification subsequently passed90 EditMode and42 PlayMode checks, including a disposable expanded preview of the real saved scene, real seam crossing, and ordinary shots followed by the actual victory-walk callback into Ending. The production scene is preserved for the human's explicit Magic application/save and natural-route/visual acceptance.
