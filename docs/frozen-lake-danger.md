# Frozen Lake ice danger (#33)

Owner: Pongpat. Scene: `Assets/_Project/Scenes/L3_Lake.unity`. Decision: [ADR-0015](decisions/0015-lake-ice-danger.md).

**The expanded scene is saved and ready to play.** Watch the ice just ahead and left of the tee after 10 seconds. If you shoot first, watch when the ball lands. To test later stages quickly in the Editor, focus the Game view with the ball at rest, press **F2**, wait three seconds, then **F3** and **F6**. Use **Retry** to start over. These development shortcuts move forward only.

For current full scene setup, use [Frozen Lake playable level](frozen-lake-playable.md) and **Lake: Build Playable Level**. The commands below remain individual repair/tuning tools.

`LakeIceDanger` follows this scene's `DangerManager`; `LevelManager` still handles failure, completion and Retry. The PO authorized a batch run of **Magic > Level > Lake: Set Up Ice Danger** and a Unity Editor save for this repair. Interactive setup still leaves saving to the level owner. Gameplay creates no objects or materials.

| Timer state | Authored behavior |
|---|---|
| Normal | Clear at spawn. After 10 seconds of budget use, a fissure starts near the tee. It branches and spreads north along the course. Grip and the walkway stay unchanged. |
| Warning | At 60 seconds remaining, existing lines stay in place and the cracks advance into the final approach. Flight, pause and completion suspend growth with the timer. |
| Critical | At 20 seconds remaining, fine branches keep growing and four amber boundaries identify the slippery side patches with `CriticalIce` (zero friction). Main Ground, bank, switch, cup and final-shot lane keep their collision. |
| Failed | The camera follows the hamster as the ice splits, eleven slabs tip away and the hamster falls into dark water. The bridge deck still drops off camera. The time-up dialog opens after three seconds. |
| Retry/reset | Retry reloads the saved scene. `ResetDanger` and disabling the component also restore its original visibility, materials, collider enabled flags and section positions. |

A shot cost that exhausts the budget still leaves danger at Critical during flight. The walkway cannot collapse until the timer actually emits Failed; a winning last shot pauses the timer before rest and keeps the route intact.

## Layout and tuning

Default marked patches are centred at `(-6, 0.025, 12)` and `(16, 0.025, 10)`, each 4 × 4 m and 0.05 m high. They are outside the tee/bank/switch route and the switch-to-cup return lane. Their normal friction is 0.2; Critical friction is 0, both with Minimum combine and no bounce. The ball's shared damping/rest behavior is unchanged. The expanded course adds two 4 × 5 m aprons at x = ±9.5 and z = 73. The 91 paths include 12 main fissures, the opening spokes, 16 long offshoots and nine links between the tee and the finish. The cracks and four outlines have no colliders. Find them under `Environment/Course/IceDanger/{Cracks,RouteFractures}`.

The optional rescue walkway beside the tower is centred at x = 6.5. Its deck top is y = 0.7, and the middle section at z = 18.4 drops on failure. The main lake floor at y = 0 remains below it. This creates a real break in the elevated walkway while preserving the existing course; it does not make a hole in the full Ground plane. The walkway adds no new goal or guardian behavior.

The Editor subdivides the paths with deterministic irregular edges and preserves their junctions. Each fork starts after the parent tip reaches its attachment. The shader reveals the ribbon along its length with a blue crevice, a lighter lip and a translucent frosted fringe. The per-renderer reveal value leaves completed sections fixed. `Crack Spread Seconds` limits how quickly the visuals catch up after jumps in time. Normal countdown growth spans the remaining budget. A shot costs 10 seconds and growth catches up after landing.

The [#46 update](decisions/0027-lake-balance.md) sets `StartSeconds = 216`, `ShotCostSeconds = 10`, `WarningBelowSeconds = 60`, `CriticalBelowSeconds = 20`. Setup fills these only when the canonical `Settings/Danger/L3_Lake.asset` still has all four values zero. Existing tuning is kept. For a custom config, enter the values manually. Tune the `LakeIceDanger` fields and generated materials in the Inspector; rerunning the tool preserves existing transforms, arrays, references and material settings. Assign only geometry owned by this effect.

Generated materials live in `Assets/_Project/Materials/LakeIceDanger/`: `MarkedIce.mat`, `Fracture.mat` and its URP `Fracture.shader`, `CriticalEdge.mat`, `RescueRoute.mat`, `MarkedIce.physicMaterial`, `CriticalIce.physicMaterial`. The original shader, colours and physics settings are registered in `docs/assets.md` and `CREDITS.md`. Scene edits support Undo; created material assets persist through scene Undo. Setup fills empty base arrays and appends missing route fracture and outline references without replacing existing entries. A removed object still referenced by an array needs manual reassignment after recreating it.

## Snow and icy wind atmosphere

PO follow-up (2026-12-07): gentle snowfall with occasional low ice gusts throughout. **Magic > Level > Lake: Add Snow and Ice Wind** authors two particle systems under `Environment/Weather`; **Lake: Validate Atmosphere** checks their setup without changing it. This is ambient visual weather, independent of danger state. No runtime setup script, force on the ball, collision, sound, extra lights or new texture is added.

- `FX_LakeSnowfall`: prewarmed soft flakes over a 50 × 50 m box, centred 8 m above the lake. Gentle downward velocity, small sideways drift/noise, faded alpha, 100 particles/second and a 1200-particle cap.
- `FX_LakeIceGusts`: low pale-blue streaks enter from the west at x = -22, y = 0.5. Two small bursts form a passing gust every 12 seconds; the system caps at 192 particles and fades each streak out.
- Both use world-space simulation and scaled time, so the pause menu freezes them. They automatically restart from the authored scene on Retry. Existing `Materials/FX/ParticleSoft.mat` is reused read-only; no external asset/license changes.
- The tool preserves existing named objects, transforms and particle settings. It adds a missing ParticleSystem to an existing empty effect host without resetting that host's transform. One scene Undo step removes this setup; Redo restores it. Rerunning does not reset manual tuning. No dialogs appear; read Console `[Magic]` messages and save the scene yourself.

Keep the ball, switch, cup and crack lines visible from gameplay cameras. The validator checks modules, material blending and particle caps; density, coverage, direction, gust spacing, pause and performance require a Play Mode preview of at least 15 seconds. The two north emitters extend coverage. Each weather effect counts once.

## Ball and fracture particles ([#41](https://github.com/hwupu/115A-535652-3DGP-Final/issues/41))

The saved scene has five distinct effects. [Report §10](report/final-report-draft.md#10-particle-systems) shows the five captures. The progressive fracture ribbons remain a separate visual layer.

- `Gameplay/Hazards/SnowLanding/FX_SnowImpact` bursts once when physical snow catches the ball. A new shot can leave that support.
- `Gameplay/Hazards/SnowLanding/FX_IceSkid` leaves paired blue-white streaks above ice. `LakeBallSnow` reuses the nearest support check and the ice collider list from player movement. The default minimum speed along the surface is 1.2 m/s. Airborne shots, scripted flights, slow rolls and rest leave no new streaks. The last streaks shrink away within 0.4 seconds. The cap is 64.
- `Gameplay/Hazards/IceDanger/FX_CrackChips` throws spinning shards up from opening fissures, including branches. Each ribbon follows the same distance calculation as the shader. Bursts are spaced at least 0.85 m apart along the path. A time jump skips missed vertices. One world-space emitter holds up to 144 chips. The danger reset clears both the chips and the reveal cursors.

**Magic > Level > Lake: Add Ice Particles** repairs missing skid and chip emitters and appends missing ice bindings. **Build Playable Level** runs it too. Both emitters use scaled time and the existing solid particle material. The chips reuse the Lake snow-cap mesh. No new colliders, forces, sounds or runtime scene objects are involved. The command supports Undo, preserves assigned references and tuning, and displays no dialog. Check the Console and run **Lake: Validate Playable Level** before saving any repairs.

## Time-out close-up

The saved scene contains an inactive `Gameplay/Hazards/IceDanger/LakeBreakthrough`. On failure, the close-up starts at the golfer's feet, even if the player was using first person. The main camera shows just the golfer and the breakaway ice. The HUD hides while the separate menu canvas stays available. The fracture cue accompanies the break. About 1.32 seconds in, the splash and expanding ripples mark the fall into the water. The shot uses the shared Garden splash effect and sound, counted once in the project inventory.

**Magic > Level > Lake: Add Time-Out Plunge** creates missing setup or reconnects an existing stage. It runs as part of **Build Playable Level** after the HUD is available. The command has no dialog. Scene setup supports Undo. The generated mesh asset and water material persist. Use **Lake: Validate Playable Level** to check the stage before saving repairs.

## In Unity

1. Open **L3_Lake**. Run **Magic > Level > Lake: Validate Ice Danger** outside Play Mode. Check the Console for the structural checks result. **Lake: Set Up Ice Danger** is only needed to repair missing content. It has no confirmation dialog. Review and save any repairs before testing Retry.
2. Check the hierarchy under `Gameplay/Hazards/IceDanger` and `Environment/Course/IceDanger`. The controller references the main camera. All lines start hidden. Confirm L3_Lake and Ending are enabled in Build Profiles.
3. In Play Mode, leave the ball at rest. Look ahead of the tee after 10 seconds. With no shots or pauses, Warning begins two minutes into the round, with one third of the time bar left. The fissures continue growing into the finish through Critical. **F2** skips directly to Warning. Check that the lines spread, freeze on pause or during ball flight, and remain visible on the approach.
4. Use **F3**. Look for amber outlines around the blue side patches. After both switches are met, try the shot from (−9, 64) through the narrowing toward the cup. The marked ice is slippery and the direct lane stays solid. A winning shot can finish after its cost exhausts the timer.
5. On an unfinished attempt, use **F6**. Watch the ice split under the hamster and the camera follow the plunge. Check for spray and ripples before the time-up dialog. Select **Retry** and confirm the HUD, ordinary camera, player, timer, grip, clear ice and intact walkway return.
