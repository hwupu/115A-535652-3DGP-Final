# 2026-12-26 14 — Showcase scenes: all effects, animations and the autoplay trailer

- **Who:** Henry + Claude Opus 5.6 (Claude Code)
- **Related:** #54, #160

## Prompt (verbatim)
> yes, update all the showcase scenes, but this time, sort the effects by most interesting/attracting to least. and add new showcase scene for auto gameplay, so that I can record the gamepaly video for trailer slide.
>
> do quick update to Contribution ratio and work hours based on commits, first.

(The second part is log 13.)

## What the AI did
- `SC_Particles`: 6 → 18 effects (L1, L2, L3), `SC_Sounds`: 40 sounds acted out with their triggers. Both sorted from most to least interesting; unused planned sounds removed.
- New `SC_Animations` (30 clips, 5 characters) and `SC_Autoplay` (trailer in the real levels, 137 s).
- Magic tools for each scene (Magic > Showcase); an existing scene is rebuilt only after a dialog. The old `SC_Particles` and `SC_Sounds` were rebuilt from scratch.
- `GolfInput.ScriptedMove` (internal): lets the autoplay walk the hamster; the game never sets it.
- `ShowcaseSceneTests`: 5 play mode tests.

## Checks
- EditMode 184/184, `ShowcaseSceneTests` 5/5, other PlayMode tests 142/143.
- The failure, `CriticalLastMissFailsOnlyAfterRest("L2_Desert")`, is an Input System exception (`statePtr`). It depends on the test order and fails the same way with the code of `main`; it passes in a smaller set.
- Camera pictures of the scenes were reviewed. The HUD and the on-screen text are not in those pictures.

## Decisions / open questions
- The order is the AI's judgement. ☐ Henry checks it.
- Ice gusts, snowfall and wind streaks are faint in the levels too; the effects were not changed. The scene shows fireflies, snowfall and gusts at dusk.
- ☐ Fix the order-dependent test.
