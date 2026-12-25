# 2026-12-25 11 — Frozen Lake particle effects

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#41](https://github.com/hwupu/115A-535652-3DGP-Final/issues/41), [grading audit](https://github.com/hwupu/115A-535652-3DGP-Final/issues/41#issuecomment-7382349183), [ADR-0011](../decisions/0011-magic-menu-editor-tools.md), [ADR-0015](../decisions/0015-lake-ice-danger.md), [ADR-0018](../decisions/0018-lake-ball-snow-landing.md)

## Prompts (verbatim)

> Implement this ticket [https://github.com/hwupu/115A-535652-3DGP-Final/issues/41](https://github.com/hwupu/115A-535652-3DGP-Final/issues/41).

> Add a grounded ball skid trail and ice chips as cracks open

> Yes, apply and save through Unity, then test and capture

## Implementation

- Counted snowfall, low gusts and the existing snow catch once each. Pongpat selected a ball skid and fracture chips for effects four and five. The north weather copies extend coverage. The progressive crack lines remain separate from the particle count.
- Reused the nearest support check in LakeBallSnow for fast skids and the distance data in LakeCrackSpread for chips. LakeIceDanger clears chips on reset. No change to shared contracts, shot physics, sound or danger timing.
- Added Magic > Level > Lake: Add Ice Particles, included it in playable setup and extended the playable validator. Unity saved two child objects in L3_Lake. The emitters reuse ParticleSolid and the Lake SnowCap mesh. Reviewed captures and replaced the initial soft skid and square chips with narrow streaks and spinning shards.
- Updated the Lake danger guide, both asset registers, Forms A and B, the slide draft and report §10. Five report JPEGs use about 1.5 MiB via LFS. The video files stay outside the repository.

## Verification

- Unity 6000.3.26f1 on macOS. Ran the Magic command on an isolated copy, checked Undo and Redo and verified a repeat run left the scene clean. Compared all 2,653 prior scene records. Only the two controller references/settings and their two child lists changed. Kept Unity's empty-field formatting. Build order remains MainMenu, L1_Garden, L2_Desert, L3_Lake, Ending.
- Passed 165 Edit Mode tests in the checkout and 173 Play Mode tests in the copy. LakePlayableFlowTests covers a lofted shot, grounded skid, slow roll, rest, puff, moving fracture tip, pause and rearming after reset. Corrected the initial test to sample the opening vertex before growth carried the tip farther along the line.
- Recorded the real saved scene in a separate Metal Play Mode test with close-up cameras and controlled physics shots. Exported five silent clips, five snapshots and a labeled 16-second reel. Verified decoding at 1600 × 900 and 30 fps. Gusts and snow landing use one-third speed, skid uses half speed. The capture harness stayed in the temporary project.
- Compared the checkout's changed Unity files byte for byte with the tested project. Preserved the unrelated projected mesh, Crack.mat, recovery files and metadata. Windows, normal gameplay camera review and slide insertion remain open.
