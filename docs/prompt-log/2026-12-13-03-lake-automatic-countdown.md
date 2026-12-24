# 2026-12-13 03 — Frozen Lake automatic countdown

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#33](https://github.com/hwupu/115A-535652-3DGP-Final/issues/33), [ADR-0015](../decisions/0015-lake-ice-danger.md)

## Prompt (verbatim)

> When the time is running, I don't see the cracks appearing. Need to manually press F2. Recheck whether everything works correctly.

## Verification

- Checked the saved scene and L3 config, the HUD connection, and the most recent interactive Unity Editor log. The first F2 press skipped 118 seconds to Warning. The approved timer starts at 180 seconds and enters Warning at 60 seconds remaining.
- Added a Play Mode regression to `LakeTicket118FlowTests` that loads the saved scene and lets the regular Unity update loop consume the entire budget in 0.1-second game frames. It uses no function keys, shots, forced state changes or direct timer ticks.
- Ran the test headless and with Metal. Both recorded zero cracks at 61 seconds remaining, 24 at 59 seconds, all 66 at 56 seconds, four Critical outlines at 19 seconds, and failure with deck collision disabled at zero. Compared the actual gameplay camera renders at 61 and 56 seconds. Removed the temporary capture code. Reports are `/private/tmp/lake33-natural.xml` and `/private/tmp/lake33-naturalMetal.xml`.

## Follow-up decision (verbatim)

Asked whether to show early hairline cracks after 10 seconds of budget use while keeping Warning at 60 seconds left and Critical at 20.

> Yes, show early cracks and keep the thresholds

- Updated [ADR-0015](../decisions/0015-lake-ice-danger.md) and the [danger guide](../frozen-lake-danger.md). Added two internal budget readings to DangerManager. LakeIceDanger grows 12 authored lines with budget use and restores their sizes on reset. LakeDangerVisuals and ValidateLakeIceDangerMenu assign and check these references. No new visual assets or changes to timing, grip or input.
- Used the approved Unity Editor Magic and save workflow for this visibility fix. Compared the scene with the pre-update copy. The only difference is the earlyCracks array with references to 12 existing lines. A second authoring pass made no changes.
- Updated the countdown regression and added Edit Mode coverage of one shot, flight, resumed growth, pause and reset within Normal. In the final Metal test, the L3 camera showed a hairline ahead of the tee at 169 seconds remaining. The network reached 66 segments at 56 seconds, the four outlines were active at 19 seconds and the deck collider turned off at zero. Report in `/private/tmp/lake33-earlyFinalMetal.xml`.
- Final checks passed 92 Edit Mode and 45 Play Mode tests. Reports in `/private/tmp/lake33-earlyEdit.xml` and `/private/tmp/lake33-earlyPlay.xml`. No shortcuts were used in the automatic countdown test.
