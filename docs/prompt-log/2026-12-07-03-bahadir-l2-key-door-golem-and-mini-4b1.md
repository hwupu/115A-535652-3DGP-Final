# 2026-12-07 03 — L2: key and door, wind on the airborne ball, hot plate FX, sand golem; mini-exercise 4.B.1

- **Who:** Bahadir + Claude Opus 5.5
- **Related:** [#75](https://github.com/hwupu/115A-535652-3DGP-Final/issues/75), [#23](https://github.com/hwupu/115A-535652-3DGP-Final/issues/23), [#63](https://github.com/hwupu/115A-535652-3DGP-Final/issues/63), [#64](https://github.com/hwupu/115A-535652-3DGP-Final/issues/64)
- **Branch:** `feat/75-l2-desert-level`

## Prompts (verbatim, key steering prompts)
> Ok, now, we will do the 4b1 mini exercise today. [...] Main character will be just a capsule, nose, and 2 stick just like before [...] Controls will be based on clicks. [...] Step by step, let me know how can we achieve this

> There is a hot zone that jumps us to collect a key to open an automatic door which is not implemented yet. Lets implement that one now. [...] There is another issue with windy area that our golf ball doesnt stop at all, it keeps rolling with the wind.

> Yes, for the ball and wind issue, lets go with A as it avoids any changes in regular ball codes written by my groupmates.

> Ok, now I will make the golem on the scene that wanders around some region. In close proximity, it just goes towards the ball and hit the ball randomly (then goes into long cooldown duration).

> Let me choose 2 points on the map where golem will cycle with idle at A, walk A to B, idle at B, walk B to A and so on until it sees the golf ball in close proximity. [...] The kick by golem will not cost any hit limit or time.

## What the AI did
- 4.B.1: wrote `GridMap`, `AStarPathfinder` (own A*, binary heap, octile heuristic), `ClickToMove` (ray, string pulling, path spheres), `PathFollower`, `PathLegs`; Bahadir built the scene; README filled.
- L2 key and door: `Levels/Desert/DesertKey` (trigger, spin and bob, collected by the hamster, opens the door) and `DesertDoor` (the `gate` child of the Kenney wall-gate sinks into the ground, then the blocking collider turns off).
- Wind: option A (PO choice). New Core `Environment/AirborneEffectsOnly`; `EnvironmentZone` skips a marked body while it is grounded. Added to the L2 golf ball instance only, so a landed ball rolls and stops; bushes keep rolling. No change to `GolfBall`.
- Hot plate effects (embers, heat smoke, glowing disc, flickering light with Henry's Core `LightShimmer`): guided; built by Bahadir in the Editor.
- Golem: Tripo3D (H2.5 Legacy) from Henry's concept art; Claude filled the grey texture gaps (inpainting) and boosted colours; rig and clips from Adobe Mixamo (Bahadir). `Editor/Magic/GolemSetupMenu` (*Magic > Prefabs > Set Up Desert Golem*): Generic rig, clips, `Golem.mat`, `Golem.controller` (Idle/Walk by Speed, Kick trigger), `Prefabs/Desert/Golem.prefab` (2.2 m). `Levels/Desert/DesertGolem`: FSM Idle, Patrol (A <-> B on the NavMesh), Chase (resting ball within 8 m), Kick (random direction, speed and lift via `GolfBall.Hit`), Recover; 15 s cooldown.
- Registered the golem model (CC BY 4.0), the Mixamo animations and the new materials in `docs/assets.md` and `CREDITS.md`.

## Decisions / open questions
- The golem calls `GolfBall.Hit` directly (no change to the ball's code). Architecture says Hit is called by ShotController only: to be updated in the PR. A golem kick costs no stroke and no time (PO). No kick while the player is shooting, the ball moves, or the exit is open.
- L2 enemy is a sand golem instead of the proposal's scarabs: the report and slides need to follow (tell the team).
- Movement for the golem: Unity NavMesh (as in 4.B.2 and the L1 cat); the own A* of 4.B.1 stays in the mini-exercise.
- Mixamo animations are not CC licensed: royalty-free use in the project, credited.
