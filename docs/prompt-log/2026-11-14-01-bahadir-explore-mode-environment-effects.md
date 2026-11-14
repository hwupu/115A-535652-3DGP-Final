# 2026-11-14 01 — Environment effects in the game's explore mode (L2 wind / hot plate, L3 ice later)

- **Who:** Bahadir + Claude Sonnet 5.5
- **Related:** [#45](https://github.com/hwupu/115A-535652-3DGP-Final/issues/45), [#23](https://github.com/hwupu/115A-535652-3DGP-Final/issues/23), `docs/mini-exercises.md` rule 13
- **Branch:** `feat/10-l2-desert-greybox` (code change only; scene objects are added by Bahadir in the Editor)

## Prompt (verbatim, key steering prompts)
> Ok, lets start making that camera rig and explore mode able to handle environmental effects. Please do the necessary changes/additions on the code files and tell me what I need to do on the Unity screen. If you need to change any significant amount of section from the codes written by my friends, let me know first

(Earlier in the session: effects must not apply in the shooting, free-fly or ball-rolling states; the zone scripts will also be used by Pongpat for ice.)

## What the AI did
- Moved the generic zone scripts (`EnvironmentZone`, `IceZone`, `SandWindZone`, `HotPlateZone`) with their `.meta` files from `MiniExercises/Bahadir/4D1_EnvironmentEffects/Scripts/` to `Scripts/Core/Environment/` (namespace `Project3DGP.Core.Environment`), so GUIDs and scene references stay valid.
- Added `IEnvironmentTarget` (Core/Environment): `IsGrounded`, `ApplySpeedFactor`, `ApplyGripFactor`, `ApplyWindVelocity`, `Launch`, `AddVelocityChange`. Zones now talk to this interface, not to a concrete controller.
- `MomentumController` (4D1 mini-exercise) implements `IEnvironmentTarget`, so the mini-exercise keeps working (rule 13).
- `CharacterWalker` (Core/Movement) implements `IEnvironmentTarget`: the walking velocity now accelerates towards `input * speed` (`groundAcceleration` 60, `airAcceleration` 40, so the default feel is almost unchanged), plus wind, speed factor, grip factor, launch and push. New `EffectsEnabled` switch.
- `PlayerModeController`: one added line, `walker.EffectsEnabled = canWalk;`, so effects act only while the player really walks (not in shooting, free-fly or ball-in-flight views).
- Updated the 4D1 README "Reusable code in Core" line.

## Decisions / open questions
- Free-fly and ball views are views inside the Walking mode, so the walker stays enabled there; `EffectsEnabled` is the clean way to ignore zones in them.
- Zone effects are latched per physics step (pending -> active in `FixedUpdate`), because `CharacterWalker` moves in `Update`.
- `SandWindZone` also pushes loose Rigidbodies, including the golf ball in flight (relates to #23).
- Not done yet: airborne leg pose, magma as a trigger for the CharacterController, L2 zone objects in the scene.
- Not compiled or run by the AI (Unity was not available): needs a Console check and a re-test of the 4D1 scene and the L1 explore mode before merging.
