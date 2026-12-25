# 2026-12-25 07 — Wider Ice Golem patrol

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#26](https://github.com/hwupu/115A-535652-3DGP-Final/issues/26), [ADR-0020](../decisions/0020-lake-ice-golem.md)

## Prompt and tuning choice (verbatim)

> Can you make the Ice Golem patrol a wider area than the level 2 golem?

> 26 m past the snow shelves for broader coverage

## Changes and verification

- Measured 18.55 m between the saved Desert waypoints and 5 m between the original Lake waypoints. Kept the Lake switch end at (8, 11) and moved the west stop to (−18, 11). Updated LakeIceGolemMenu, ADR-0020 and the Lake FSM draft.
- Baked the 32 m × 14 m navigation surface in a separate Unity copy. Kept the IceGolemNavMesh asset GUID, the original north and south boundaries and the tee exclusion. The only scene changes were PointB and the surface size and center.
- Added a full round trip to LakePlayableFlowTests. The golem stopped at x = −17.70 and returned to x = 7.70 without chasing the ball on the tee. All five LakePlayable Play Mode checks and both Edit Mode checks passed. Copied the verified Unity outputs into the closed project and ran its Unity compile check successfully. Kept changes local and uncommitted.
