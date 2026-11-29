# Surface physics presets (#17)

Issue: [#17](https://github.com/hwupu/115A-535652-3DGP-Final/issues/17). Pongpat approved these starting values on 2026-11-29. They are editable balancing values, not real-world measurements.

## Create and tune

Run **Magic > Game > Create Surface Physics Presets**. Unity creates missing `Grass`, `Sand`, `Ice`, `Wall` and `Water` `.physicMaterial` assets under `Assets/_Project/Materials/Physics/`. Select an asset in the Project window to tune it. Every collider referencing it uses the same settings.

For this checkout, first run **Magic > Game > Repair Ball Physics Material Import**. The old `Prefabs/Shared/Ball.physicsMaterial` has an unsupported extension and imports as a generic file. The explicit repair moves it through Unity's AssetDatabase to `Ball.physicMaterial`, preserving its GUID and serialized tuning so existing prefab references resolve. It logs `[Magic] Repaired ...`; rerunning logs that it is already repaired. If both filenames exist, it stops and preserves both for manual inspection. This move is not undoable through scene Undo. Pongpat authorized this shared-ball fix on 2026-11-29; Henry should review the PR.

| Preset | Dynamic friction | Static friction | Bounciness | Friction combine | Bounce combine | Use |
|---|---:|---:|---:|---|---|---|
| Grass | 0.5 | 0.6 | 0.05 | Maximum | Minimum | Garden ground / fairway |
| Sand | 0.8 | 0.9 | 0 | Maximum | Minimum | High-grip desert ground |
| Ice | 0.02 | 0.03 | 0.05 | Minimum | Minimum | Slippery lake surfaces |
| Wall | 0.3 | 0.4 | 0.8 | Maximum | Maximum | Bank-shot walls |
| Water | 0 | 0 | 0 | Minimum | Minimum | InvalidZone trigger; values do not affect trigger contacts |

Friction and bounciness are dimensionless. Bounciness concerns collision velocity, not rebound height. Dynamic friction applies while sliding; static friction resists the start of sliding.

The command logs `[Magic] Created ...` or `[Magic] Skipped (exists; kept tuning) ...`. Rerunning preserves tuned values and GUIDs. A conflicting file of another type is preserved and reported as an error; resolve that file manually before retrying. Changing the code's initial values does not retune existing assets.

## Apply to a level

1. Select the actual collision object. Drag the preset onto **Collider > Material** (`sharedMaterial`), including **Terrain Collider > Material** for a Unity Terrain. A Mesh Renderer material controls appearance separately.
2. Check each child collider when a surface has multiple collision objects. Assign the surface material to the ground or wall; keep the shared golf ball's own material on its Sphere Collider.
3. For water, use a volume with **Is Trigger** enabled and the existing `InvalidZone` component. Assign Water to that trigger for consistency. Its visible water mesh must have no solid surface collider. The existing golf ball resets outside the zone; this preset does not simulate fluid resistance.
4. Save your scene or prefab and test shots. Each owner applies presets in their own level. Existing levels, prefabs and the Frozen Lake greybox's temporary `IceSurface` / `BankWall` assets retain their current assignments until their owner replaces them explicitly.

A Terrain Collider has one physics material for its whole terrain. Painting a Grass/Sand/Snow Terrain Layer only changes appearance. Use separately authored collision surfaces when distinct patches need distinct friction; these tools do not map painted textures to physics.

## How the presets interact with the ball

After import repair, `Prefabs/Shared/Ball.physicMaterial` uses its original dynamic/static friction **0.4/0.5**, bounciness **0.45**, and **Average** for both combines. When combine modes differ, Unity uses the higher-priority mode: Average < Minimum < Multiply < Maximum ([Unity API](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/PhysicsMaterialCombine.html)).

Against that ball, Grass/Sand keep their higher friction, Ice keeps its low friction, and the soft surfaces keep their low bounce. Wall's effective friction is **0.4/0.5** (Maximum with the ball) and its bounce is **0.8**. A different partner material with a higher-priority mode can change these results. The test ramp uses the real Ball material on its sliding probes too.

Contact friction creates ball spin; it is not rolling resistance. `GolfBall` still applies its existing linear/angular damping (**0.5/2**) and rest detection. Sand does not guarantee a particular rolling distance. Compare sliding probes to isolate friction, then use the golf balls to assess practical feel. The project's bounce threshold is **2 m/s**, so very slow contacts may not bounce even on Wall.

## In Unity: test ramp

1. Run **Magic > Game > Repair Ball Physics Material Import**, then **Create Surface Physics Presets**, then **Create Surface Physics Test Ramp** in the same submenu. Save any open modified scenes when prompted, or cancel to stop. This creates missing presets and the diagnostic scene at `Assets/_Project/Scenes/Tests/SurfacePhysicsRamp.unity`. It is excluded from Build Settings; the game's five-scene order stays intact.
2. Press Play. Compare the matched 35-degree Grass/Sand/Ice ramps: Ice's sliding block should travel fastest, Grass should move more slowly, and Sand should hold its block near the start. The blocks use frozen sphere colliders to isolate single-contact sliding friction. The golf balls show rolling behavior with their existing damping. Watch the wall rebound and the water lane's out-of-bounds reset. Check the Console for `[Surface Physics Ramp]` observations and errors.
3. Stop Play to restore all probes, then replay to repeat. Inspect the ramp's serialized objects and collider assignments in the Hierarchy. The runtime demo only launches and observes existing balls; all geometry, colliders, labels and probes are Editor-authored.
4. Tune a preset and move a scene object in Edit Mode. Save, rerun both Magic commands, and confirm values, placement and GUIDs remain unchanged. An existing ramp is skipped and selected in the Project window; open it manually. Remove any temporary tuning yourself afterward.
5. Save and report that generation/testing is done. Per `AGENTS.md`, the agent then checks generated assets/metas, scene contents, git status and `Editor.log` before committing and opening a linked PR. Visible Play-mode acceptance remains pending until that check.

The focused PlayMode tests simulate contact physics and exercise the actual diagnostic harness. EditMode tests verify safe asset creation and GUID-preserving import repair. Tests use isolated copies of the ball's serialized values when the production import repair is still pending; they do not generate or repair production presets, scenes or assets. This supports the proposal's environment-dependent physics; PhysicsMaterial assets do not satisfy the separate visual texture-mapping rubric by themselves.
