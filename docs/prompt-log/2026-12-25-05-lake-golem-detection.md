# 2026-12-25 05 — Ice golem detection range

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#26](https://github.com/hwupu/115A-535652-3DGP-Final/issues/26), [ADR-0020](../decisions/0020-lake-ice-golem.md)

## Prompt and tuning choice (verbatim)

> Can you make the Ice Golem notice the ball from farther away than the level 2 golem?

> 12 m (50% farther)

## Changes and verification

- Updated the LakeIceGolem default and saved L3_Lake through a one-time Magic action in the open Unity Editor. Only the detection radius changed in the scene. Level 2 stays at 8 m. The existing rule for giving up a chase uses 1.5 times the detection radius, now 18 m. Updated the FSM draft.
- Added a LakePlayableFlowTests check using two reachable positions. The old 8 m setting left the guardian idle at 11.75 m. At the new setting it remained idle at 12.25 m and chased at 11.75 m.
- The live Lake validator passed. All two Edit Mode and three Play Mode LakePlayable checks passed in a separate Unity copy. Kept the changes local and uncommitted.
