# 0021 — Frozen Lake chained switches

Accepted by Pongpat on 2026-12-26 for [#35](https://github.com/hwupu/115A-535652-3DGP-Final/issues/35). Amends the unlock condition in [ADR-0020](0020-lake-ice-golem.md).

## Context

The bank puzzle previously needed one player hit. The golem's turn supplied the other prerequisite automatically. Pongpat requested two separate ball hits and selected the area beyond the east dogleg for the second lever.

## Decision

Keep the bank shot to RescueSwitch at (8, 0, 8). Once the golem turns away, EastSwitch at (10, 0, 60) starts accepting ball hits and its minimap marker appears. Hits before the turn finishes do not count. The golem resumes patrol after eight seconds. The second lever stays available because the player still has to cross both doglegs. Hitting it unlocks the cup for the rest of the attempt. Retry resets the chain.

## Consequences

The Lake puzzle controls the second target's existing `Accepting` flag. Shared `LevelGoals` still requires every non-cup goal before the cup. The four goals are the bank lever, the completed turn, the east lever and the cup. The intended ricochet remains a way to reach the first lever. A wall collision is not a separate prerequisite.

The second lever reuses the existing prefab, chime, HUD and minimap assets. The timer and shot costs are unchanged. Check the full route and time budget in the [playthrough review](../scrum/level-puzzle-review.md).
