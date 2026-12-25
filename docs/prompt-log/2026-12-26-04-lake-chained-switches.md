# 2026-12-26 04 — Frozen Lake chained switches

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#35](https://github.com/hwupu/115A-535652-3DGP-Final/issues/35), [ADR-0021](../decisions/0021-lake-chained-switches.md), [review checklist](../scrum/level-puzzle-review.md)

## Prompts (verbatim)

> Verify we have chained switches on level 3.

> Implement chained switches on Level 3 to satisfy #35. Keep the existing ricochet and ice golem mechanics, and add a second switch that must be activated before the cup unlocks.

> Just beyond the east dogleg, beside the route to the final approach

> Generate and verify the scene in an isolated Unity copy, then bring it into this branch if the saved scene is unchanged

> Commit and push the verified scene and code to the same #35 branch, then refresh the PR text

> Continue

## Changes

- Confirmed the old Lake had one physical lever and an automatic turn goal. Pongpat chose a second hit beyond the east dogleg. The bank lever distracts the golem for eight seconds. Its completed turn arms EastSwitch at (10, 0, 60) for the rest of the attempt. An accepted east hit opens the cup.
- Added the East Switch Magic command, included it in expanded Lake setup, and extended validation. Reused the lever, minimap, dialog and chime. Updated LakeRescuePuzzle, L3_Lake, tests, architecture, level guides, report drafts and review checklist. Shared gameplay code and other levels are unchanged.
- Ran Unity 6000.3.26f1 in isolated copies. Verified Undo, Redo, validation, save and an unchanged second command run. Compared the original scene with the checkout before transferring Unity's saved scene. All 184 added lines belong to the lever, minimap marker, child list and puzzle links. Unity emitted two blank name fields with trailing spaces, preserved as generated.

## Verification and remaining review

- Tested an early collision, the bank shot, both sides of the turn, the end of the distraction, marker and hint updates, an actual Standard shot through the east gap, resets and the automatic walk into Ending.
- The additional Metal run exposed cached UI device bindings after another scene test. Bound the UI actions to the campaign fixture's simulated devices and restored the previous device filter on cleanup.
- Unity 6000.3.26f1 on macOS passed all 167 Edit Mode and 175 Play Mode tests. Both Lake switch tests and the campaign passed together on Metal at 960 × 540 and 1280 × 720. All changed Unity files matched both tested copies byte for byte.
- Continuous play, Windows verification and each team member's sign-off remain open. Pongpat will open the PR.
