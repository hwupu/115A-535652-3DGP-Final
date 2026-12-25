# 2026-12-26 01 — Frozen Lake time-out plunge

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#33](https://github.com/hwupu/115A-535652-3DGP-Final/issues/33), [#41](https://github.com/hwupu/115A-535652-3DGP-Final/issues/41), [ADR-0015](../decisions/0015-lake-ice-danger.md), [ADR-0011](../decisions/0011-magic-menu-editor-tools.md)

## Prompts (verbatim)

> When the time ran out, I want it to be more dramatic that the ice lake broke down and the player drop to the lake.

> Follow the hamster as ice splits underfoot, slabs tip away and the hamster splashes into dark water

> Continue

## What changed

- Continued on `feat/41-lake-particles`. Replaced the bridge camera shot in LakeIceDanger with a three-second close-up under the actual golfer. The existing bridge drop, time budget, last-shot resolution and Retry remain in place.
- LakeBreakthrough isolates the close-up with the main camera's Water mask, brings the first-person avatar back into view, hides the HUD and animates a gravity-driven fall. The gameplay floor and shared controllers are unchanged. Reused the fracture cue, Garden pond sounds and splash prefab via Lake-only assignments.
- Added Magic > Level > Lake: Add Time-Out Plunge to playable setup and validation. It bakes the rim and eleven hinged slabs into BreakawayIce.asset and creates the dark water material using the new Meltwater shader. Updated ADR-0015, the Lake danger guide, Form A and both asset registers.

## Verification

- Ran the Magic command in a copy using Unity 6000.3.26f1. Verified scene Undo, Redo and a clean second run. Unity saved the scene. Compared to the particle pass, the only modified existing records are the IceDanger child list and controller. All 58 new records belong to the plunge. Retained Unity's whitespace on blank serialized fields.
- Reviewed Metal Play Mode captures. Corrected water coverage using the actual plane bounds, added spray and replaced the repeating ripple pattern with irregular foam. Exported a silent three-second preview at 30 fps outside the repo. The capture test steps the close-up clock for recording. The saved-scene tests exercise real time.
- Updated LakeTicket118FlowTests to check first-person visibility, the actual fall, splash, delayed time-up menu, scene-reload Retry and winning last shot. Compared the scene, scripts and assets with the tested copy byte for byte.
- Passed 165 Edit Mode tests in the checkout and 173 Play Mode tests in the isolated copy on macOS. Windows and human audio review remain open.
