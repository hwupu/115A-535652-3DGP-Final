# 2026-12-13 04 — Travelling ice fractures

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#33](https://github.com/hwupu/115A-535652-3DGP-Final/issues/33) and [ADR-0015](../decisions/0015-lake-ice-danger.md)

## Prompts (verbatim)

> Make the ice cracks look more realistic and spread gradually across the lake as the timer runs down, instead of appearing all at once.

Asked about blue fissures with uneven frosted edges, starting near the tee after 10 seconds and branching toward the cup through Warning and Critical. Proposed retaining the timer, grip and safe lane and saving through Unity.

> Yes, use that direction

## Changes and verification

- Updated LakeIceDanger and added LakeCrackSpread. Replaced simultaneous growth on the saved course with a travelling reveal tied to the sampled budget. Removed the unused internal countdown-to-Warning reading. The shared timer's public contract and behavior are unchanged.
- Extended Magic setup and validation. Added LakeFractureArt and the original URP Fracture shader and material. Subdivided 66 lines while preserving original junctions and added 16 offshoots and nine connectors. Used the authorized Unity Editor batch setup and save. Repeated setup reported zero changes. Compared the saved scene with its backup and confirmed all previous objects and colliders remained. Updated the danger guide and both asset registers.
- Updated LakeIceDangerTests, LakeExpandedScenePreviewTests and LakeTicket118FlowTests for growth, branch timing, pause, flight, reset, renderer settings and the natural countdown. Verified 92 Edit Mode and 45 Play Mode tests. Local reports are `/private/tmp/lake33-fractureEdit.xml` and `/private/tmp/lake33-fracturePlay.xml`.
- Checked gameplay and overhead camera captures with Metal. Corrected a temporary preview camera target release and reran successfully (`/private/tmp/lake33-fractureMetal3.xml`). Created an 18-second silent 10× Unity Editor review clip with overhead views outside the repository. Removed temporary capture and batch helpers. Natural playthrough feedback remains with the PO.
