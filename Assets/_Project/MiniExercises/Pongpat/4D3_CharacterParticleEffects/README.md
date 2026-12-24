# 4.D.3 Character particle effects — Pongpat

Issue: #67 · Demo: Dec 14
Scene: `Scenes/4D3_CharacterParticleEffects.unity` · Guide: `docs/mini-exercises.md`

## Setup and controls

1. Open this project in Unity **6000.3.26f1**, stop Play mode, and let scripts compile.
2. Click **Magic > Mini-Exercises > Pongpat 4.D.3: Set Up Scene**. The save dialog concerns your currently open scenes; Cancel aborts setup. The tool opens the exercise scene, adds missing objects/materials, and saves it. Running it again preserves existing transforms, tuning and references, and repairs missing references.
3. Check the Console's `[Magic]` ready message, then press Play in this scene. Click the Game view to focus input.

| Control | Action |
|---|---|
| WASD / arrow keys | Move along the arena's X/Z axes |
| Shift while moving | Sprint; the shorter time between travelled steps produces faster footsteps |
| Space | Jump when grounded; airborne presses do not replay the effect |
| Touch a golden collectible | Hide it once and play a sparkle with a bell sound |
| R | Restore the character and collectibles; stop particles/audio and clear counters |

The on-screen counters show accepted paired events. Eight collectibles allow repeated demonstrations; reset to collect them again. The demo uses no game scene, session, prefab, tag or custom layer. It runs directly from its own scene; **do not add it to the five game scenes in Build Settings**.

## What's new (developed for this exercise)

- `Core/Effects/PairedEffect.cs`: reusable paired particle/audio emission at a world position, without spawning objects or clearing previous bursts.
- `Scripts/CharacterParticleEffectsDemo.cs`: distance-based footsteps, jump and proximity-collection event wiring, Input System controls, reset and evidence counters.
- `Editor/Magic/PongpatCharacterParticleEffectsSetupMenu.cs`: authors the arena, character, eight collectibles and three distinct particle systems in the Editor. Runtime code only operates these existing objects.
- Original dust, jump and collection particle settings and primitive materials, authored by this setup tool. No assignment scripts, models or particle presets were copied.

Existing `Core/Movement/CharacterWalker` supplies movement and gravity. This exercise does not add the optional `CharacterSurfaceMotion` component introduced for Frozen Lake, so it keeps the walker's direct movement response. Kenney's previously registered CC0 sounds supply the audio. These reused parts are **not claimed as new work**. This is an agent-assisted first version; Pongpat must refine it by hand and practise explaining and changing it before the TA demo (ADR-0010).

## Requirement checklist

Implementation is ready for Editor generation; boxes below stay open until the human completes the Play-mode checks.

- [ ] Controllable character: move, sprint, collide with boundaries and jump.
- [ ] **Three different particle systems and three different sounds**, with the following event mapping:

  | Event | Particle system | Sound (`Assets/ThirdParty/Kenney/ImpactSounds/`) |
  |---|---|---|
  | Grounded movement, each travelled step | Tan dust puff | `footstep_grass_000.ogg` |
  | Successful grounded jump | Cyan upward burst | `impactSoft_medium_000.ogg` |
  | Collecting a golden item | Gold sparkle spray | `impactBell_heavy_000.ogg` |

- [ ] Each event starts both effects. Stand idle, push against a wall, and press Space in the air: counters should not increase for those rejected actions. A hidden collectible cannot trigger again.
- [ ] `R` restores the starting pose and collectibles, clears counters and existing effects, and does not create a footstep from teleporting.
- [ ] Scene runs standalone in real time with no Console errors. Check both Mac and Windows before acceptance; stop Play mode and rerun setup to check that authored edits remain.
- [x] Generic technique in Core; demo assembly references Core and Unity packages, with no Game dependency.
- [x] Controls, new/reused work, references and TA modification points documented.
- [ ] Pongpat has refined the code by hand and can explain and modify it live.
- [ ] Export the exercise folder, new Core effect and existing Core movement dependencies with **Include dependencies**; inspect the package contents. Upload to E3 before **Dec 14**.

## Reusable code in Core

`Project3DGP.Core.Effects.PairedEffect` has serialized `particles`, `audioSource`, `clip`, `particleCount` and `volume` fields. `PlayAt(worldPosition)` returns false before starting either part if the setup is incomplete, inactive, or uses local particle simulation. `StopAndClear()` stops both parts and clears `PlayCount`. Repeated calls preserve earlier particles at their original world positions.

Author a dedicated ParticleSystem and AudioSource per effect. Set particle simulation to **World**, disable automatic emission and Play On Awake, and assign a sound clip. The demo controls event cadence; Core knows nothing about input, collectibles or golf. Global audio mute and volume settings still apply.

Reuse target: [#41 lake particles, FX and sound pairing](https://github.com/hwupu/115A-535652-3DGP-Final/issues/41). This exercise adds the technique; integrating it into the lake belongs to that story.

## TA modification points

- `CharacterWalker`: adjust `walkSpeed`, `sprintSpeed`, `jumpHeight` or `gravity` in the Inspector and explain `sqrt(2 * |gravity| * height)`.
- Demo: change `stepDistance` (metres per dust/footstep pair), `collectRadius`, or the effect offsets. Footsteps depend on measured movement and grounding, rather than held keys.
- Each effect: change `particleCount`, `volume` or `clip`. In its ParticleSystem, change lifetime, speed, size, color and shape. Inspector changes survive rerunning the setup menu.
- `LateUpdate`: explain why movement is observed after the walker; demonstrate that pressing against a wall produces no running effect.
- `TryJump`, `TryCollect`, `ResetDemo`: explain action validation, preventing repeat collection, and clearing effects without generating events during reset.

## Validation

**Window > General > Test Runner > PlayMode**: run `PongpatPairedEffectTests` and `PongpatCharacterParticleEffectsTests`. Tests exercise world-space bursts and reset, incomplete effect configurations, actual movement blocked by a wall, grounded/airborne jumps, and one-time proximity collection. Then perform the checklist above with visible particles and audible sound: automated counts alone do not verify their appearance or audibility.

After changes to the shared walker, rerun `PongpatCharacterParticleEffectsTests` and the manual move/sprint/jump/wall/reset checks in this standalone scene (project rule 13). The 2026-12-07 Lake ice-motion extension is optional and must not add sliding here. Unity passed all 3 character-particle and 5 paired-effect regression tests. The walking fixture sets/restores a 60 Hz captured frame duration so uncapped headless frames allow measurable gravity and movement; the audio fixture explicitly stops a newly added source before checking rejected playback. Visible/audible manual checks remain required.

## References

- Course spec: `docs/references/course/mini-exercises.md`, §4.D.3; project guide: `docs/mini-exercises.md`; ADR-0010 and ADR-0011.
- Unity APIs: [ParticleSystem.Emit](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/ParticleSystem.Emit.html), [AudioSource.PlayOneShot](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/AudioSource.PlayOneShot.html), [CharacterController.Move](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/CharacterController.Move.html).
- Audio: [Kenney Impact Sounds](https://kenney.nl/assets/impact-sounds), CC0, existing files and license in `Assets/ThirdParty/Kenney/ImpactSounds/`; registered in `docs/assets.md` and `CREDITS.md`.
- Third-party code: none. Existing project movement code is reused as described above.
