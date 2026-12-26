# 0027 — Frozen Lake time budget and finish

Pongpat approved the scope on 2026-12-26 for [#46](https://github.com/hwupu/115A-535652-3DGP-Final/issues/46). Henry's review is pending for the shared footstep selector.

## Decision

After about a dozen runs, Pongpat found the expanded course too difficult. Raise only Frozen Lake's starting time from 180 to 216 seconds. Preserve the 10-second shot cost, Warning at 60 and Critical at 20. New attempts gain 36 seconds for walking, lining up shots and recovering from mistakes. Continue preserves the saved time. The longest course still starts at 250 seconds, so [stroke priority](0024-level-scoring.md) holds.

Use the existing level completion event for the ball drop, confetti and icy chime. This protects the switch sequence and keeps the gate, score and rescue timing under LevelManager. Offer an optional footstep selector on the avatar so Frozen Lake can use its existing snow and ice colliders. GameplaySounds retains the cadence, voices and SFX setting.

## Verification

Record two independent human clears on each course in [the balance checklist](../danger-timer.md#balance-checks-for-46). Automated last-shot checks use controlled inputs and cannot establish difficulty.
