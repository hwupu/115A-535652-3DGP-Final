# Frozen Lake greybox (#11)

Owner: Pongpat. Scene: `Assets/_Project/Scenes/L3_Lake.unity`.

**Current setup:** use [Frozen Lake playable level](frozen-lake-playable.md) and **Magic > Level > Lake: Build Playable Level** for the assembled landscape, weather, UI and real level flow. This page documents the original temporary blockout and its preservation rules; it is not a claim that the blockout alone is the finished level.

The ticket's older `Level3_FrozenLake.unity` name maps to the existing `L3_Lake` scene. Keep that filename and its GUID. This blockout tests a bank shot into a side pocket followed by a return to the final cup. It uses project primitives and the existing lever prefab; no Asset Store content is required.

## Layout

All coordinates below are world metres in the original skeleton scene. The playable ground stays at y = 0. The tool preserves existing transforms, including the tee at `(0, 0.1, 0)` and cup at `(0, 0.01, 20)`.

| Element | Position / extent | Purpose |
|---|---|---|
| Tee | `(0, 0.1, 0)` | Keep the original start; shoot toward the bank wall on the right. |
| Rescue switch | `(8, 0, 8)` | Reuse `Course/Lever` under `Gameplay/Goal`; contact with the ball flips its handle and indicator. |
| Bank wall | Centre x = 12, z = 7.5; width 0.5, length 15 | Its inner face is x = 11.75. This is the intended ricochet surface. |
| Pocket back wall | Centre `(8.5, 1, 14)`; size `(7, 2, 0.5)` | Retains overshoots while leaving the direct switch-to-cup line clear of its west end. |
| Direct-shot blocker | Centre `(4, 0.8, 4)`; size `(2, 1.6, 1.5)` | Interrupt the straight tee-to-switch line while leaving the intended tee-to-bank line clear. |
| Return lane | Around x = 0, z = 8 through 20 | Open route from the side pocket to the cup. |
| Cup | `(0, 0.01, 20)` | Keep the skeleton trigger and original height; add missing flag visuals without replacing existing work. |
| Rescue tower | Near `(5, 0, 21)` | Primitive landmark beside the final green, clear of the return lane. |
| Guardian proxy | Near `(8, 0, 11)` | Neutral blockout reserving encounter space. Species and final behaviour remain undecided. |
| Course boundaries | x = ±24.5 and z = ±24.5 | Keep the ball within the existing 50 × 50 m ground. |
| Ice shelves | Outside the shot and return routes | Establish the frozen setting and reserve space for later art. |

For a ball with radius 0.1 m, the intended ball-centre contact with the bank wall is approximately `(11.65, 0.1, 6.09)`. In a top view, reflecting the switch across the ball-centre contact plane gives this one-bounce route from the tee. It is an aiming reference, not a guaranteed result: launch pitch, power, spread, ball drag, and the height of the lever still need Play Mode checks. No par or final difficulty is set by this blockout.

The guardian must remain distinct from the Garden cat and Desert scarabs (ADR-0010 / Form B). A generic proxy avoids choosing its species before the PO does. The blockout does not imply that the old proposal's clockwork cat is approved.

## Editor tools and preservation

- **Magic > Level > Lake: Place Temporary Layout** adds missing Lake objects to the active `L3_Lake` scene using the standard level skeleton.
- **Magic > Level > Lake: Validate Temporary Layout** reports the blockout's setup for review.
- Static surfaces and walls belong under `Environment/Course` and `Environment/Boundary`; tower/dressing belong under `Environment/Props`. The switch and cup belong under `Gameplay/Goal`, and the guardian proxy under `Gameplay/Hazards`.
- The tool only fills the Ground collider's physics material when that reference is null. An existing material and its settings remain intact. The ground and existing tee/cup heights do not move. A non-colliding ice visual sits 0.002 m above the original floor; it does not introduce a second floor collider.
- Generated assets live in `Assets/_Project/Materials/LakeGreybox/`: five colour materials, `IceSurface.physicMaterial` (friction 0.02, Minimum combine) and `BankWall.physicMaterial` (zero friction, restitution 1, Maximum bounce combine). These are temporary, editable defaults; the shared ball's damping still slows shots. Existing generated assets retain all manual tuning. The extension was corrected during #33 before either physics asset had been generated in this checkout; no existing files or GUIDs were moved or regenerated.
- Existing objects are identified by their hierarchy paths. Rerunning creates only missing objects and does not reset human placement or overwrite material settings. Scene changes support Undo; inspect and save them yourself.

The switch uses the existing `BallHitTarget` behaviour. Cup acceptance/completion and goal aggregation are follow-up #18; level win/retry/transition orchestration is #27. The timed puzzle, guardian AI, ice escalation, final textures, and lighting are outside #11. The cup marker alone does not complete the level.

## Object budget for art pass #76

The greybox intentionally remains below 100 visible objects. The following plan reserves room for at least 100 substantive visible objects in the finished scene. These are planned objects or meaningful visible assembly parts, not a claim about the current scene count.

| Area | Planned visible objects | Placement / role |
|---|---:|---|
| Ice course and shelves | 12 | Main surface, distinct shelf formations, and approach edges outside the shot lane. |
| Boundary and bank formations | 16 | Perimeter sections and ricochet formations defining playable space. |
| Tower assembly | 12 | Structural tower pieces and rescue landmark details beside the final green. |
| Switch mechanisms | 8 | Visible bases, handles, indicators, and supports around the side pocket. |
| Distinct guardian assembly | 8 | Meaningful visible pieces after the PO chooses the guardian; proxy groups do not count. |
| Snowy trees | 24 | Perimeter clusters that frame the course and preserve sightlines. |
| Snow/ice rocks | 20 | Shoreline and shelf formations outside the bank and return routes. |
| Wayfinding and rescue markers | 8 | Readable landmarks at the tee, pocket, return lane, and tower. |
| **Total planned** | **108** | Verify the final count and rubric interpretation during #76. |

Do not count empty grouping objects, managers, colliders without visible geometry, or unnecessary duplicate pieces. Final dressing must preserve the bank corridor, the return lane, the switch's visibility, and space for a guardian distinct from the other levels. Texture mapping, lighting, and scene effects remain part of #76.

## In Unity

1. Open `L3_Lake` and leave Play Mode. Let compilation finish. Run **Magic > Level > Create Level Scene Skeleton** if any standard slots are missing; run **Magic > Prefabs > Create Placeholder Prefabs** if the placement tool reports a missing lever prefab.
2. Run **Magic > Level > Lake: Place Temporary Layout**. Read the Console's `[Magic]` messages for objects created or skipped. If the tool reports the wrong scene or a missing prerequisite, fix that condition and run it again.
3. Check the Hierarchy: shelves/course, boundaries, tower, neutral guardian, rescue switch, and cup should appear in their documented groups. Confirm the ground is still y = 0, the tee is `(0, 0.1, 0)`, and the cup is `(0, 0.01, 20)`. Inspect the ground's physics material; an existing assignment should have been preserved.
4. Run **Magic > Level > Lake: Validate Temporary Layout**, then **Magic > Level > Validate Level Scene**. Check every reported warning. Confirm `L3_Lake` remains in Build Settings/Build Profiles in the established order: MainMenu, L1_Garden, L2_Desert, L3_Lake, Ending. Use **Magic > Scenes > Sync Build Settings** if the scene list is missing.
5. If the scene still has empty player slots, run **Magic > Level > Add Ball, Shot and Avatar**. For the existing walking controls, then run **Magic > Level > Add Camera Rig and Explore Mode**. Enter Play Mode and test the tee-to-bank-to-switch approach and the return to the cup. Check that a low direct diagonal shot meets the blocker, the bank wall produces a bounce, and striking the switch changes its indicator/handle. Lofted shots may clear the temporary blocker; enforced puzzle routing is later work. Cup completion is not expected until #18/#27 are implemented.
6. Leave Play Mode. Move one new shelf temporarily, rerun **Lake: Place Temporary Layout**, and confirm its edited position stays intact and there are no duplicate objects. Undo the temporary move if desired. Also check Undo/Redo of initial layout placement, including the metre-sized cup flag. Material assets persist through scene Undo. Review the scene, save it, and report that the setup is done so the generated scene/assets, git status, and Editor log can be verified before committing.
