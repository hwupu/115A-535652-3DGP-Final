# 2026-12-25 06 — Ice golem kick cooldown

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#26](https://github.com/hwupu/115A-535652-3DGP-Final/issues/26), [ADR-0020](../decisions/0020-lake-ice-golem.md)

## Prompt and tuning choice (verbatim)

> Can you make the Ice Golem have a shorter cooldown between kicks than the level 2 golem?

> 4 seconds (one-third shorter than Level 2)

## Changes and verification

- The saved Desert scene uses 6 seconds even though its script default is 15. Left Level 2 unchanged. Updated LakeIceGolem and the Lake FSM draft. The new 4-second timer starts at impact and includes the 2-second recovery.
- The open Unity Editor disabled Refresh and Magic after reporting a license error. Used a one-time Magic action in an isolated Unity copy of the same scene. Compared Unity's saved output against the original and confirmed only cooldownSeconds changed, from 15 to 4.
- Added a LakePlayableFlowTests check that puts the resting ball back in reach immediately after the first kick. With the original cooldown the golem was still idle after 5 seconds.
- With the new setting the chase resumed at 4.00 seconds and the next impact came at 4.32 seconds. The patrol test initially missed its kick because interpolation briefly moved its test target. Disabled interpolation only for test teleports of the resting ball. All four Play Mode and two Edit Mode LakePlayable checks then passed.
- The live Editor closed during the license check. Copied the verified Unity-generated scene into the unchanged project, reopened L3_Lake and ran the Magic validator successfully. Confirmed the live scene and scripts match the tested copy. Everything remains local and uncommitted.
