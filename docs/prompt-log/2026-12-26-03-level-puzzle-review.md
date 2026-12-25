# 2026-12-26 03 — Level puzzle integration

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#35](https://github.com/hwupu/115A-535652-3DGP-Final/issues/35), [ADR-0020](../decisions/0020-lake-ice-golem.md), [level review](../scrum/level-puzzle-review.md)

## Prompts (verbatim)

> Implement this ticket [https://github.com/hwupu/115A-535652-3DGP-Final/issues/35](https://github.com/hwupu/115A-535652-3DGP-Final/issues/35).

> Continue implementing #35 on a new branch from the latest origin/main.

> Verify the merged routes with integration tests and a three-person review checklist

> Commit and push the branch, then prepare PR text for me

## Work

- Created `feat/35-level-puzzle-integration` from `origin/main` at `b77da85`. Pongpat confirmed the merged interpretation of the older issue wording. The Garden splash awards an optional club bonus, the Desert hot plate leads to a key that opens the arena gate, and the Lake lever and guardian turn unlock the cup.
- Added `LevelPuzzleFlowTests` and its Unity-generated metadata. The Play Mode test uses the authored scenes and shared session, simulated input and physical shots. It checks the puzzle reactions, cup triggers, victory walks and ordered results in Ending. It controls shot timing and spread, moves the golfer into position and sets up shots at the gate and cups.
- Linked the three-person playthrough checklist from the sprint roadmap. No scenes, prefabs, production scripts or shared contracts changed. The PR text uses `Refs #35` so the ticket stays open for human review.

## Verification and open work

- Ran Unity 6000.3.26f1 on macOS in isolated copies because the project was open. The first full run exposed a missed simulated click after earlier tests. The fixture now resolves a fresh copy of the authored input actions for its test devices and restores the original on teardown.
- A low gate shot was unreliable in a Metal run. Increased test power to clear the steps, seeded the random state and repeated the rendered campaign twice successfully. Compared the test, metadata, four scene files and Build Settings with the checkout.
- Final macOS suites passed with 165/165 Edit Mode tests and 174/174 Play Mode tests.
- Henry, Bahadir and Pongpat still need to play the continuous routes and sign their own rows. Windows verification is pending.
