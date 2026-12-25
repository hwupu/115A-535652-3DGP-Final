# 0024 — Fewer strokes take priority on each course

Accepted by Pongpat on 2026-12-26 for [#43](https://github.com/hwupu/115A-535652-3DGP-Final/issues/43).

## Context

The proposal rewards finishing in as few strokes as possible before time runs out.
[Henry's scope update](https://github.com/hwupu/115A-535652-3DGP-Final/issues/43#issuecomment-6465152940)
keeps the gates after L1 and L2 and displays the scores together in Ending.

## Decision

Each completed level starts at 10,000 points. Subtract 300 per accepted shot, add one per whole
second left, then clamp the result to zero. [Architecture §4.6](../architecture.md#46-goal-and-score--pongpat)
defines the calculation in `ScoreKeeper.BuildResult`.

## Consequences

The current timers start at 150, 250 and 180 seconds and charge 10 seconds per shot. Even on the
longest course, a player can take at most 25 shots. The zero floor therefore never masks a stroke
difference in normal play. Recheck these bounds when rebalancing timers or shot costs.
Ending adds the per-level scores, so fractions of seconds never carry over between levels.
