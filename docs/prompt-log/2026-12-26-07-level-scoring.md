# 2026-12-26 07 — Level scoring

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#43](https://github.com/hwupu/115A-535652-3DGP-Final/issues/43), [ADR-0024](../decisions/0024-level-scoring.md)

## Prompt (verbatim)

> Implement this ticket [https://github.com/hwupu/115A-535652-3DGP-Final/issues/43](https://github.com/hwupu/115A-535652-3DGP-Final/issues/43).

> 10,000 − 300 per stroke + 1 per whole second left, minimum 0. Fewer strokes always win on the current courses.

## Changes and decisions

- Followed [Henry's clarification](https://github.com/hwupu/115A-535652-3DGP-Final/issues/43#issuecomment-6465152940). The hamster still walks through the first two gates and Ending shows the run totals after L3.
- Implemented Pongpat's rule in `ScoreKeeper.BuildResult`. Kept fractional time in the result for tie breaks. XP, scene assets and public APIs are unchanged.
- Documented the rule in architecture §4.6 and §6, updated the scoring and setup guides and corrected the three report drafts.
- Added Play Mode checks for whole seconds, stroke priority, the zero floor, accepted shots, a zero-time win and all three results through Ending. For a scored demo use a cup finish or F5. Henry's F7 shortcut still records zero for an unfinished level.

## Verification

- The checkout was open in Unity. Ran Unity 6000.3.26f1 headless on a separate macOS project copy and compared the four tested C# files with the checkout. All 170 Edit Mode and 181 Play Mode tests passed across separate runs (127 game, 52 mini-exercises, 2 Input System). The campaign test repositions the ball between challenges. Windows and a manual playthrough remain unverified.
