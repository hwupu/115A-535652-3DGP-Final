# 2026-12-25 02 — Match the ice golem to the Desert golem

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#26](https://github.com/hwupu/115A-535652-3DGP-Final/issues/26) and [ADR-0020](../decisions/0020-lake-ice-golem.md)

## Prompts (verbatim)

> Can you make the Ice Golem bigger, it should be the same size with level 2 golem.

> Match head height at about 2 m, making the ice golem 53% bigger with its antlers above that.

## Changes

- Sampled the first idle frame of each scene's rig in an isolated Unity copy. The Desert head bone sits 1.9998 m above the root and the original Lake head sits 1.3037 m above it. Pongpat chose a 2 m head height. The new Lake scale is 1.5341, giving a height of 3.375 m with antlers.
- Updated LakeIceGolemMenu to apply this scale to the original unit-sized guardian, keeping its feet on the ice. The capsule scales with the root. The default kick reach scales from 0.8 to 1.227 m. MinimapIcon.Apply preserves marker size and lift. The route, detection radius, timers and Level 2 remain unchanged.
- Used Magic > Level > Lake: Set Up Ice Golem and Resize in the clean Unity Editor, saved L3_Lake and compared it with the previous scene. Only root scale, kick reach and minimap compensation changed. Kept local and uncommitted.
- Updated LakePlayableSceneTests to sample the saved scene and check head height, ground contact, collider fit and animation loops. Fixed a stale prefab variable in that test during the first compile.
- All four focused tests passed against the saved scene in an isolated Unity 6000.3.26f1 project, including two Edit Mode checks and two Play Mode checks for patrol, kick, switch, distraction and cup unlock.
