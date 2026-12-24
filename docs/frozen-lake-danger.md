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
| Failed | The middle deck collider switches off immediately. The camera cuts to the bridge for 0.4 seconds, then the deck falls 2 metres over 0.7 seconds. The time-up dialog follows. |
| Retry/reset | Retry reloads the saved scene. `ResetDanger` and disabling the component also restore its original visibility, materials, collider enabled flags and section positions. |

A shot cost that exhausts the budget still leaves danger at Critical during flight. The walkway cannot collapse until the timer actually emits Failed; a winning last shot pauses the timer before rest and keeps the route intact.

## Layout and tuning

Default marked patches are centred at `(-6, 0.025, 12)` and `(16, 0.025, 10)`, each 4 × 4 m and 0.05 m high. They are outside the tee/bank/switch route and the switch-to-cup return lane. Their normal friction is 0.2; Critical friction is 0, both with Minimum combine and no bounce. The ball's shared damping/rest behavior is unchanged. The expanded course adds two 4 × 5 m aprons at x = ±9.5 and z = 73. The 91 paths include 12 main fissures, the opening spokes, 16 long offshoots and nine links between the tee and the finish. The cracks and four outlines have no colliders. Find them under `Environment/Course/IceDanger/{Cracks,RouteFractures}`.

The optional rescue walkway beside the tower is centred at x = 6.5. Its deck top is y = 0.7, and the middle section at z = 18.4 drops on failure. The main lake floor at y = 0 remains below it. This creates a real break in the elevated walkway while preserving the existing course; it does not make a hole in the full Ground plane. The walkway adds no new goal or guardian behavior.

The Editor subdivides the paths with deterministic irregular edges and preserves their junctions. Each fork starts after the parent tip reaches its attachment. The shader reveals the ribbon along its length with a blue crevice, a lighter lip and a translucent frosted fringe. The per-renderer reveal value leaves completed sections fixed. `Crack Spread Seconds` limits how quickly the visuals catch up after jumps in time. Normal countdown growth spans the remaining budget. A shot costs 10 seconds and growth catches up after landing.

The PO approved `StartSeconds = 180`, `ShotCostSeconds = 10`, `WarningBelowSeconds = 60`, `CriticalBelowSeconds = 20`. Setup fills these only when the canonical `Settings/Danger/L3_Lake.asset` still has all four values zero. Existing tuning is kept. For a custom config, enter the values manually. Tune the `LakeIceDanger` fields and generated materials in the Inspector; rerunning the tool preserves existing transforms, arrays, references and material settings. Assign only geometry owned by this effect.

Generated materials live in `Assets/_Project/Materials/LakeIceDanger/`: `MarkedIce.mat`, `Fracture.mat` and its URP `Fracture.shader`, `CriticalEdge.mat`, `RescueRoute.mat`, `MarkedIce.physicMaterial`, `CriticalIce.physicMaterial`. The original shader, colours and physics settings are registered in `docs/assets.md` and `CREDITS.md`. Scene edits support Undo; created material assets persist through scene Undo. Setup fills empty base arrays and appends missing route fracture and outline references without replacing existing entries. A removed object still referenced by an array needs manual reassignment after recreating it.

## Snow and icy wind atmosphere

PO follow-up (2026-12-07): gentle snowfall with occasional low ice gusts throughout. **Magic > Level > Lake: Add Snow and Ice Wind** authors two particle systems under `Environment/Weather`; **Lake: Validate Atmosphere** checks their setup without changing it. This is ambient visual weather, independent of danger state. No runtime setup script, force on the ball, collision, sound, extra lights or new texture is added.

- `FX_LakeSnowfall`: prewarmed soft flakes over a 50 × 50 m box, centred 8 m above the lake. Gentle downward velocity, small sideways drift/noise, faded alpha, 100 particles/second and a 1200-particle cap.
- `FX_LakeIceGusts`: low pale-blue streaks enter from the west at x = -22, y = 0.5. Two small bursts form a passing gust every 12 seconds; the system caps at 192 particles and fades each streak out.
- Both use world-space simulation and scaled time, so the pause menu freezes them. They automatically restart from the authored scene on Retry. Existing `Materials/FX/ParticleSoft.mat` is reused read-only; no external asset/license changes.
- The tool preserves existing named objects, transforms and particle settings. It adds a missing ParticleSystem to an existing empty effect host without resetting that host's transform. One scene Undo step removes this setup; Redo restores it. Rerunning does not reset manual tuning. No dialogs appear; read Console `[Magic]` messages and save the scene yourself.

Keep the ball, switch, cup and crack lines visible from gameplay cameras. The validator checks modules, material blending and particle caps; density, coverage, direction, gust spacing, pause and performance require a Play Mode preview of at least 15 seconds. Scene weather adds two effects toward #41; it does not complete that ticket's remaining skid/puff/crack-particle scope or five-effects rubric target.

## In Unity

1. Open **L3_Lake**. Run **Magic > Level > Lake: Validate Ice Danger** outside Play Mode. Check the Console for the structural checks result. **Lake: Set Up Ice Danger** is only needed to repair missing content. It has no confirmation dialog. Review and save any repairs before testing Retry.
2. Check the hierarchy under `Gameplay/Hazards/IceDanger` and `Environment/Course/IceDanger`. The controller references the main camera. All lines start hidden. Confirm L3_Lake and Ending are enabled in Build Profiles.
3. In Play Mode, leave the ball at rest. Look ahead of the tee after 10 seconds. With no shots or pauses, Warning begins two minutes into the round, with one third of the time bar left. The fissures continue growing into the finish through Critical. **F2** skips directly to Warning. Check that the lines spread, freeze on pause or during ball flight, and remain visible on the approach.
4. Use **F3**. Look for amber outlines around the blue side patches. After the rescue switch is met, try the shot from (−9, 64) through the narrowing toward the cup. The marked ice is slippery and the direct lane stays solid. A winning shot can finish after its cost exhausts the timer.
5. On an unfinished attempt, use **F6**. Watch the middle section drop beside the tower, then select **Retry**. Check that the starting timer, grip, clear ice, ordinary camera and intact walkway return.
