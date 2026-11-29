# 4.E.1 Save & Load — Pongpat

Issue: #68 · Demo: Dec 14
Scene: `Scenes/4E1_SaveLoad.unity` · Guide: `docs/mini-exercises.md`

## Set up in Unity

1. Let scripts compile, then click **Magic > Mini-Exercises > Pongpat 4.E.1: Set Up Scene** outside Play mode. A save-current-scenes dialog protects work in any open scene; Cancel makes no changes. The command opens this exercise's existing scene, creates only missing content, wires missing actor references, and saves it.
2. Check Console for `[Magic] Pongpat 4.E.1 ready`, and Hierarchy for **Pongpat Save Load**, its **Player**, **Creature A**, **Creature B**, **Arena**, and **Save Load Overview Camera**. The three actors must be assigned to `SaveLoadDemo`. The player is blue; creatures are amber and violet. Each nose shows its forward direction.
3. Press Play. Walk the player while both creatures patrol and rest at their waypoints. The HUD shows each actor's action, walking speed, position and yaw. Use a 16:9 Game view; scroll the HUD at smaller sizes. The overview camera renders over the preserved scaffold camera; there is only one AudioListener.
4. Run the command again outside Play mode to confirm it skips existing objects and preserves manual poses, routes, speeds and materials. Undo groups scene additions; materials already created in the Project remain. After Undo, save the scene or rerun setup as needed.

The standalone scene runs directly from the Project window. Leave the game's **Build Settings / Build Profiles Scene List** unchanged; do not add this demo to the five-scene game flow.

## Controls

| Control | Effect |
|---|---|
| WASD / arrow keys | Move the player on the ground plane, facing the direction of travel |
| 1 / 2 / 3 | Select the actor whose speed/rest action the controls change |
| `[` / `]` | Decrease/increase selected actor's walking speed by 0.5 m/s (0.25–8 m/s) |
| Space | Toggle selected actor's rest action; a creature resumes automatically after its rest timer |
| F5 / **Save** button | Write/overwrite the exercise's single save slot |
| F9 / **Load** button | Restore every actor from the file |
| P / **Pause** button | Freeze simulation to inspect an exact snapshot; save/load still work |
| R / **Reset** button | Restore the authored starting state, preserving the file and inspection pause |

On Mac, use Fn with function keys if macOS reserves them, or click the buttons. Select the Game view for keyboard input. Selecting a creature changes its speed/rest controls; WASD always moves the player.

## What's new (developed for this exercise)

- **Core `Persistence/JsonFileStore`:** serializes plain C# data with `JsonUtility`, writes a sibling temporary file, then moves it into a new slot or atomically replaces an existing slot. Failed writes preserve the prior save and clean up the temporary file where possible. Missing/unreadable/malformed files return an error for the HUD.
- **`SaveLoadState` / `ActorState`:** versioned records containing stable IDs, world positions, full quaternion orientations, walking speeds, idle/walk/rest actions, movement directions, next patrol waypoint indexes and remaining rest times. No scene references or Unity instance IDs are serialized.
- **`SaveLoadActor`:** simple planar movement and a waypoint/rest state machine. Patrol progress is restored along with the visible pose, so a creature continues its saved action rather than restarting its route. This demo uses bounded transform movement, without gravity, jumps, collision response or navigation.
- **`SaveLoadDemo`:** file commands available during movement, rest and inspection pause. Validates version, actor count, unique IDs, finite values and valid actions/waypoint indexes for **all** actors before applying any record. Records match by ID, independent of array order. Input/simulation do not advance on the frame of a keyboard load. On the next simulation frame, live player input controls the player's action again.
- **Magic setup and focused tests:** create-only authored scene setup, disk persistence/overwrite/failure checks, full state restoration and patrol continuation tests.

Reused: the existing scene scaffold, member assembly definition and project Magic helper. No assignment scripts/models, third-party implementation, external character assets or runtime scene construction are used. Original primitive materials are registered in `docs/assets.md` and `CREDITS.md`.

## Save file and method

The slot is `Application.persistentDataPath/Pongpat4E1/save.json`; the full platform-specific path appears in the HUD. This is a separate exercise file and does not write the game's save slot or PlayerPrefs. It survives leaving Play mode and reopening the project. Save again to overwrite it; delete this file outside Play mode to test the no-save case.

`SaveTo` captures value records → validates them → writes JSON. `LoadFrom` reads JSON → validates the entire snapshot → matches authored IDs → restores every actor. An unsupported schema, missing/duplicate/unknown ID or invalid record fails without changing any actor. The inspection pause is deliberately local to the demo, so loading while paused leaves the snapshot frozen. Keep `actorId` unique and stable when editing the scene. Routes are authored in world coordinates inside the actor's arena bounds.

## Requirement checklist

Implemented in code/setup; confirm these in the generated scene before accepting #68:

- [ ] One controllable character plus two independently moving creatures, in real time
- [ ] Save and load to a file while walking, while creatures rest, and while inspection is paused
- [ ] State covers positions, walking speeds, orientations and actions of all three actors
- [ ] Loading restores all fields, including patrol destination/rest timer continuation
- [ ] Standalone Play mode has no Console errors on Mac/Windows as available
- [ ] Pongpat refines the code by hand, can explain the method and modify it live
- [ ] Export verified and uploaded to E3 before Dec 14

## Verify the demo

1. Walk/turn the player; select each actor and change its speed. Make one creature rest. Pause with P and save with F5. Record the three HUD rows or take a screenshot.
2. Resume, move elsewhere, let patrols progress, change speeds/rest actions, then pause again. Load with F9. Positions, noses/yaw, speeds and actions should match the saved snapshot exactly. Resume to see the patrol/rest actions continue. Repeat save/load without pausing while holding a movement key.
3. Stop Play mode, re-enter it, then load: the same disk snapshot must return. Reset changes the live scene but leaves that file available. Temporarily rename the save file or replace a backed-up copy with invalid JSON: Load should report failure and leave all actors unchanged.
4. Run **Window > General > Test Runner > PlayMode**, filtering `PongpatJsonFileStoreTests` and `PongpatSaveLoadTests`. Tests use unique temporary directories and never touch the human save. The full Pongpat test assembly also checks existing exercises.

## Reusable code in Core

`Assets/_Project/Scripts/Core/Persistence/JsonFileStore.cs` exposes `TrySave<T>(path, data, out error)` and `TryLoad<T>(path, out data, out error)` for serializable reference types. Callers own payload/schema validation. It contains no golf types. Reuse target: [#44 save and load](https://github.com/hwupu/115A-535652-3DGP-Final/issues/44), whose existing `ISaveStore`/session payload remains a separate integration task. This exercise changes no shared contract or existing movement helper.

## TA modification points

- **Inspector:** actor `walkSpeed`, `restDuration`, `patrolPoints`, `arenaMin`/`arenaMax`; keep world-space route points inside the bounds.
- **`SaveLoadActor.Tick`:** change patrol/rest timing, arrival behavior or player movement.
- **`ActorState` + capture/validate/restore:** add a new saved value; bump `SaveVersion` when changing the schema incompatibly.
- **`SaveLoadDemo`:** change controls, speed increments or the slot path; add another actor with a unique ID to its array.
- **`JsonFileStore`:** explain why writing a temporary sibling before replacing the destination protects the previous save.

## Export for E3

After scene generation and verification, select this exercise folder **plus** `Assets/_Project/MiniExercises/Pongpat/Project3DGP.MiniEx.Pongpat.asmdef` and `Assets/_Project/Scripts/Core/`, then **Assets > Export Package** with **Include dependencies**. Inspect the export list, include generated materials and their `.meta` files, and exclude other members' exercises and Asset Store content. In a clean Unity **6000.3.26f1 URP** project, install the packages referenced by the asmdefs (Input System, Unity UI, TextMeshPro and AI Navigation), import, open `Scenes/4E1_SaveLoad.unity`, and repeat the demo checks. The Editor setup script is unnecessary once the authored scene is exported. Exporting the folder alone omits the parent asmdef and reusable Core code.

## References

- Course spec: `docs/references/course/mini-exercises.md`; project rules: `docs/mini-exercises.md`, ADR-0010, ADR-0011.
- [Unity 6000.3 JsonUtility](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/JsonUtility.html) and [persistentDataPath](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Application-persistentDataPath.html).
- Third-party implementation code: none. The extra three-feature/20-object rule for copied code does not apply.
