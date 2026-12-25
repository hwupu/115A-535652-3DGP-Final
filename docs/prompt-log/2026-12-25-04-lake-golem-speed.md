# 2026-12-25 04 — Ice golem movement and launch speeds

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#26](https://github.com/hwupu/115A-535652-3DGP-Final/issues/26), [ADR-0020](../decisions/0020-lake-ice-golem.md)

## Prompt and tuning choice (verbatim)

> Can you make the Ice Golem walk and kick the ball at faster speed than the level 2 golem?

> 2.6 m/s walk and chase, 21–25 m/s kicks

## Changes and verification

- Compared the Desert golem's 1.6 m/s movement and 13–18 m/s launch range. Updated LakeIceGolem, LakeIceGolemMenu and the FSM draft. Applied the chosen values to L3_Lake through a one-time Magic action in the open Unity Editor and saved the clean scene. Left Level 2 unchanged.
- Updated LakeIceGolemAssets and IceGolem.controller so Walk follows measured movement speed. Kept the 0.32 s kick impact, sound cues, cooldown and eight-second distraction.
- Extended LakePlayableFlowTests to measure movement and sample the ball at launch. The live Magic validator passed, as did two Edit Mode and two Play Mode checks in an isolated copy. Unity measured 2.60 m/s on patrol, 2.61 m/s at peak chase and 22.87 m/s on the sampled kick.
- Kept the changes local and uncommitted for review.
