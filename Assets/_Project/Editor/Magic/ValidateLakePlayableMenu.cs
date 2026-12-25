using System.Collections.Generic;
using Project3DGP.Core.Cameras;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Player;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using Project3DGP.Game.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Read-only completeness and clear victory-walk checks for L3's assembled level.</summary>
    public static class ValidateLakePlayableMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Validate Playable Level", priority = MagicMenuUtil.LevelPriority + 38)]
        static void Validate()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene))
                return;
            var problems = Check(scene);
            if (problems.Count > 0)
                Debug.LogWarning("[Magic] Lake playable level: " + problems.Count + " issue(s). No scene data changed.\n- " + string.Join("\n- ", problems));
            else
                MagicMenuUtil.Log("Lake playable level: structural checks OK. Test the bank, both switches, cup and exit, " +
                                  "pause, failed ice collapse and Retry before accepting the level.");
        }

        internal static List<string> Check(Scene scene)
        {
            var problems = ValidateLevelSceneMenu.CollectProblems(scene);
            if (!scene.IsValid() || !scene.isLoaded)
                return problems;
            Physics.SyncTransforms();
            var rig = Unique<CameraRig>(scene, problems);
            var modes = Unique<PlayerModeController>(scene, problems);
            Unique<GameSession>(scene, problems);
            Unique<HudView>(scene, problems);
            Unique<LevelMenus>(scene, problems);
            CheckAudio(scene, problems);
            var ice = Unique<LakeIceDanger>(scene, problems);
            if (ice != null)
            {
                problems.AddRange(ValidateLakeIceDangerMenu.Check(scene));
                CheckBreakthrough(scene, ice, problems);
            }
            problems.AddRange(ValidateLakePlayerIceMotionMenu.Check(scene));
            problems.AddRange(ValidateLakeBallSnowLandingMenu.Check(scene));
            CheckIceParticles(scene, ice, problems);
            if (LakeCourseRouteChecks.Expansion(scene) != null) problems.AddRange(ValidateLakeCourseExpansionMenu.Check(scene));
            if (rig != null)
                CheckReferences(rig, scene, new[] { "targetCamera", "input", "ball", "shot", "player" }, problems);
            if (modes != null)
            {
                CheckReferences(modes, scene, new[] { "input", "shot", "ball", "avatar", "walker", "cameraRig", "exit" }, problems);
                var walker = new SerializedObject(modes).FindProperty("walker")?.objectReferenceValue as CharacterWalker;
                if (walker != null && walker.GetComponent<CharacterController>() == null)
                    problems.Add("The exploring avatar needs its CharacterController.");
            }

            foreach (var path in new[] { "Environment/Course/LakeLandscape", "Environment/Boundary/LakeLandscape", "Environment/Props/LakeLandscape" })
            {
                var group = LevelSkeleton.Find(scene, path);
                if (group == null || !group.activeInHierarchy || group.GetComponentsInChildren<Renderer>(true).Length == 0)
                    problems.Add(path + " needs its active authored landscape geometry.");
            }
            CheckWeather(scene, LakeAtmosphereMenu.SnowName, problems);
            CheckWeather(scene, LakeAtmosphereMenu.GustName, problems);

            var goalRoot = LevelSkeleton.Find(scene, "Gameplay/Goal");
            var cup = LevelSkeleton.Find(scene, "Gameplay/Goal/Cup")?.GetComponent<Cup>();
            var rescue = LevelSkeleton.Find(scene, LakeGreyboxMenu.SwitchPath)?.GetComponent<BallHitTarget>();
            if (goalRoot == null || rescue == null || !rescue.isActiveAndEnabled || !rescue.transform.IsChildOf(goalRoot.transform))
                problems.Add("The active RescueSwitch must be a BallHitTarget under Gameplay/Goal so LevelGoals keeps the cup last.");
            if (goalRoot != null)
            {
                var goals = goalRoot.GetComponentsInChildren<LevelGoal>(true);
                var cups = 0;
                foreach (var goal in goals)
                {
                    if (goal is Cup) cups++;
                    if (!goal.isActiveAndEnabled)
                        problems.Add("Inactive goal " + goal.name + " would prevent completion.");
                }
                if (goals.Length != 4 || cups != 1)
                    problems.Add("Lake needs two levers, the golem turn and one final Cup in LevelGoals.");
            }
            CheckSwitches(scene, rescue, cup, problems);

            var exits = LakePlayableSetupMenu.InScene<LevelExit>(scene);
            if (cup != null && exits.Count == 1)
            {
                CheckVictoryWalk(scene, cup, exits[0], problems);
                if (rescue != null)
                    CheckLandscapeRoutes(scene, rescue, cup, exits[0], problems);
            }
            foreach (var path in new[] { LakeGreyboxMenu.ScenePath, GameScenesMenu.ScenesFolder + "/Ending.unity" })
            {
                var found = false;
                foreach (var entry in EditorBuildSettings.scenes)
                    found |= entry.enabled && entry.path == path;
                if (!found)
                    problems.Add("Enable " + path + " in Build Settings so Retry/Ending can load.");
            }
            return problems;
        }

        static void CheckSwitches(Scene scene, BallHitTarget rescue, Cup cup, List<string> problems)
        {
            var puzzle = Unique<LakeRescuePuzzle>(scene, problems);
            var guardian = Unique<LakeIceGolem>(scene, problems);
            var east = LevelSkeleton.Find(scene, LakeEastSwitchMenu.SwitchPath)?.GetComponent<BallHitTarget>();
            if (east == null || puzzle == null || rescue == null || puzzle.gameObject != rescue.gameObject)
            {
                problems.Add("Check RescueSwitch and run Magic > Level > Lake: Add East Switch.");
                return;
            }
            var data = new SerializedObject(puzzle);
            if (data.FindProperty("eastSwitch").objectReferenceValue != east ||
                data.FindProperty("cup").objectReferenceValue != cup || guardian == null ||
                new SerializedObject(guardian).FindProperty("puzzle").objectReferenceValue != puzzle)
                problems.Add("Check the ice golem, RescueSwitch, EastSwitch and Cup links.");
            CheckReferences(puzzle, scene, new[] { "hints" }, problems);
            if (east.GetComponentInChildren<MinimapIcon>(true) == null ||
                !LakeCourseRouteChecks.Supported(scene, east.transform.position, 0.5f))
                problems.Add("EastSwitch needs a minimap marker and supported ice.");
            foreach (var lever in new[] { rescue, east })
                if (!lever.TryGetComponent<Collider>(out var collider) || !collider.enabled)
                    problems.Add(lever.name + " needs an enabled ball collider.");
        }

        static void CheckLandscapeRoutes(Scene scene, BallHitTarget rescue, Cup cup, LevelExit exit, List<string> problems)
        {
            var tee = LevelSkeleton.Find(scene, "Gameplay/BallSpawn");
            var bank = LevelSkeleton.Find(scene, LakeGreyboxMenu.BoundaryPath + "/BankAimMarker");
            if (tee == null || bank == null)
            {
                problems.Add("The tee and bank aim marker are needed to check landscape clearance along the shot route.");
                return;
            }
            var route = new List<Vector3> { tee.transform.position, bank.transform.position, rescue.transform.position,
                cup.transform.position, exit.WalkTarget.position };
            var expansion = LakeCourseRouteChecks.Expansion(scene);
            if (expansion != null)
            {
                route.Clear();
                foreach (var waypoint in expansion.ShotRoute)
                    if (waypoint != null) route.Add(waypoint.position);
                if (route.Count < 3) problems.Add("Expanded Lake needs its authored shot-route waypoints before clearance can be checked.");
            }
            var avatars = LakePlayableSetupMenu.InScene<GolferAvatar>(scene);
            var controller = avatars.Count == 1 ? avatars[0].GetComponent<CharacterController>() : null;
            var slopeLimit = controller != null ? controller.slopeLimit : 45f;
            var laneMinZ = Mathf.Min(rescue.transform.position.z, exit.WalkTarget.position.z);
            var laneMaxZ = Mathf.Max(rescue.transform.position.z, exit.WalkTarget.position.z);
            var returnLane = new Bounds(new Vector3(cup.transform.position.x, 0f, (laneMinZ + laneMaxZ) * 0.5f),
                new Vector3(4f, 2f, laneMaxZ - laneMinZ));
            foreach (var path in new[] { LakeLandscapeMenu.CoursePath, LakeLandscapeMenu.BoundaryPath, LakeLandscapeMenu.PropsPath })
            {
                var root = LevelSkeleton.Find(scene, path);
                if (root == null) continue;
                foreach (var solid in root.GetComponentsInChildren<Collider>())
                {
                    if (!solid.enabled || solid.isTrigger || LakeCourseRouteChecks.IsFloor(scene, solid)) continue;
                    var bounds = solid.bounds;
                    var flat = new Bounds(new Vector3(bounds.center.x, 0f, bounds.center.z), new Vector3(bounds.size.x, 2f, bounds.size.z));
                    var blocked = expansion == null && flat.Intersects(returnLane);
                    flat.Expand(new Vector3(0.5f, 0f, 0.5f));
                    for (var i = 0; !blocked && i + 1 < route.Count; i++)
                    {
                        var from = new Vector3(route[i].x, 0f, route[i].z);
                        var to = new Vector3(route[i + 1].x, 0f, route[i + 1].z);
                        blocked = flat.Contains(from) || flat.Contains(to) ||
                                  flat.IntersectRay(new Ray(from, (to - from).normalized), out var distance) && distance <= Vector3.Distance(from, to);
                    }
                    if (blocked)
                        problems.Add("Landscape collider " + solid.name + " obstructs a protected shot/return/exit corridor; review its placement.");
                }
                if (path != LakeLandscapeMenu.CoursePath) continue;
                foreach (var hill in root.GetComponentsInChildren<MeshCollider>())
                {
                    if (!hill.enabled || hill.sharedMesh == null) continue;
                    var vertices = hill.sharedMesh.vertices;
                    var triangles = hill.sharedMesh.triangles;
                    for (var i = 0; i < triangles.Length; i += 3)
                    {
                        var a = hill.transform.TransformPoint(vertices[triangles[i]]);
                        var b = hill.transform.TransformPoint(vertices[triangles[i + 1]]);
                        var c = hill.transform.TransformPoint(vertices[triangles[i + 2]]);
                        var normal = Vector3.Cross(b - a, c - a).normalized;
                        if (normal.y > 0.001f && Vector3.Angle(normal, Vector3.up) > slopeLimit + 0.01f)
                        {
                            problems.Add(hill.name + " has a face steeper than the avatar's " + slopeLimit + " degree walking limit.");
                            break;
                        }
                    }
                }
            }
        }

        static void CheckAudio(Scene scene, List<string> problems)
        {
            var music = Unique<MusicPlayer>(scene, problems);
            if (music != null) CheckReferences(music, scene, new[] { "music" }, problems);
            foreach (var canvas in LakePlayableSetupMenu.InScene<Canvas>(scene))
                if (canvas.isRootCanvas && canvas.GetComponent<UiSounds>() == null)
                    problems.Add(canvas.name + " needs UiSounds.");

            var manager = Unique<GameplaySounds>(scene, problems);
            if (manager == null) return;
            CheckReferences(manager, scene, new[] { "shot", "ball", "avatar", "sounds" }, problems);
            var voices = new SerializedObject(manager).FindProperty("voices");
            var pool = new HashSet<AudioSource>();
            for (var i = 0; i < voices.arraySize; i++)
                if (voices.GetArrayElementAtIndex(i).objectReferenceValue is AudioSource voice &&
                    voice.isActiveAndEnabled && voice.transform.IsChildOf(manager.transform))
                    pool.Add(voice);
            if (pool.Count == 0 || pool.Count != voices.arraySize)
                problems.Add("GameplaySounds needs distinct, active child voices.");
            if (manager.Sounds == null) return;
            foreach (var (key, _) in LakeAudioMenu.Cues)
            {
                var cue = manager.Sounds.Extra(key);
                if (cue == null || cue.IsEmpty || cue.Volume <= 0f || System.Array.Exists(cue.Clips, clip => clip == null))
                    problems.Add("Missing or silent Lake cue: " + key + ". Check Sounds_L3_Lake.");
            }
        }

        static T Unique<T>(Scene scene, List<string> problems) where T : Behaviour
        {
            var values = LakePlayableSetupMenu.InScene<T>(scene);
            if (values.Count != 1)
            {
                problems.Add("Expected one " + typeof(T).Name + " in L3; found " + values.Count + ".");
                return null;
            }
            if (!values[0].isActiveAndEnabled)
                problems.Add(typeof(T).Name + " is inactive or disabled.");
            return values[0];
        }

        static void CheckReferences(Object target, Scene scene, string[] fields, List<string> problems)
        {
            var serialized = new SerializedObject(target);
            foreach (var field in fields)
            {
                var property = serialized.FindProperty(field);
                if (property == null)
                {
                    problems.Add(target.GetType().Name + "." + field + " is not a serialized field; update the setup contract check.");
                    continue;
                }
                var value = property.objectReferenceValue;
                if (value == null)
                    problems.Add(target.GetType().Name + "." + field + " is empty; fill the authored reference.");
                else if (value is Component component && component.gameObject.scene != scene)
                    problems.Add(target.GetType().Name + "." + field + " points outside L3.");
            }
        }

        static void CheckBreakthrough(Scene scene, LakeIceDanger ice, List<string> problems)
        {
            var stage = new SerializedObject(ice).FindProperty("breakthrough").objectReferenceValue as LakeBreakthrough;
            if (stage == null || stage.gameObject.scene != scene || !stage.enabled || stage.gameObject.activeSelf ||
                stage.gameObject.layer != LayerMask.NameToLayer("Water"))
            {
                problems.Add("Lake time-out needs an inactive plunge on the Water layer. Run Lake: Add Time-Out Plunge.");
                return;
            }
            CheckReferences(stage, scene, new[] { "golfer", "hud", "water", "splash" }, problems);
            var data = new SerializedObject(stage);
            var slabs = data.FindProperty("slabs");
            var unique = new HashSet<Transform>();
            for (var i = 0; i < slabs.arraySize; i++)
                if (slabs.GetArrayElementAtIndex(i).objectReferenceValue is Transform slab &&
                    slab.parent == stage.transform && slab.GetComponent<MeshFilter>()?.sharedMesh != null)
                    unique.Add(slab);
            if (unique.Count == 0 || unique.Count != slabs.arraySize ||
                stage.GetComponentsInChildren<Collider>(true).Length != 0)
                problems.Add("The plunge needs distinct ice meshes with no gameplay colliders.");
        }

        static void CheckIceParticles(Scene scene, LakeIceDanger ice, List<string> problems)
        {
            var snow = LakePlayableSetupMenu.InScene<LakeBallSnow>(scene);
            if (snow.Count != 1 || ice == null) return;
            var ball = new SerializedObject(snow[0]);
            var surfaces = ball.FindProperty("iceSurfaces");
            var missing = LakePlayerIceMotionMenu.CollectIceSurfaces(scene);
            for (var i = 0; i < surfaces.arraySize; i++)
                if (!missing.Remove(surfaces.GetArrayElementAtIndex(i).objectReferenceValue as Collider))
                    problems.Add($"Review missing, duplicate or unexpected skid surface at index {i}.");
            if (missing.Count > 0) problems.Add("Missing skid surfaces. Run Lake: Add Ice Particles.");
            var skid = ball.FindProperty("skidTrail").objectReferenceValue as ParticleSystem;
            var chips = new SerializedObject(ice).FindProperty("crackChips").objectReferenceValue as ParticleSystem;
            var puff = ball.FindProperty("impactPuff").objectReferenceValue as ParticleSystem;
            if (skid == chips || skid == puff || chips == puff)
                problems.Add("The skid, chips and snow puff need separate particle systems.");
            foreach (var effect in new[] { skid, chips })
            {
                if (effect == null || effect.gameObject.scene != scene || !effect.gameObject.activeInHierarchy ||
                    effect.main.playOnAwake || effect.main.loop || effect.main.useUnscaledTime || effect.emission.enabled ||
                    effect.main.simulationSpace != ParticleSystemSimulationSpace.World ||
                    effect.main.stopAction != ParticleSystemStopAction.None ||
                    !effect.TryGetComponent<ParticleSystemRenderer>(out var renderer) || !renderer.enabled || renderer.sharedMaterial == null ||
                    renderer.renderMode == ParticleSystemRenderMode.None ||
                    renderer.renderMode == ParticleSystemRenderMode.Mesh && renderer.mesh == null)
                    problems.Add("Skid and chips need active, manual world-space emitters with materials and scaled time. Run Lake: Add Ice Particles.");
            }
        }

        static void CheckWeather(Scene scene, string name, List<string> problems)
        {
            var weather = LevelSkeleton.Find(scene, LakeAtmosphereMenu.WeatherPath + "/" + name);
            if (weather == null || !weather.activeInHierarchy || !weather.TryGetComponent<ParticleSystem>(out _))
                problems.Add("Missing active " + name + "; run Lake: Add Snow and Ice Wind.");
        }

        static void CheckVictoryWalk(Scene scene, Cup cup, LevelExit exit, List<string> problems)
        {
            if (LakePlayableSetupMenu.ExitNeedsPlacement(scene, exit))
                problems.Add("Existing exit is near the tee or far from the cup. Its placement was preserved: review Gameplay/Exit/Gate " +
                             "in the Inspector; current default finish Position " + LakePlayableSetupMenu.FinishForScene(scene) + ", Rotation (0, 0, 0).");
            var target = exit.WalkTarget.position;
            if (!LakeCourseRouteChecks.Supported(scene, target, 0.25f))
                problems.Add("Exit WalkTarget must stay inside the Lake's authored floor sections.");

            var start = cup.transform.position + Vector3.up * 0.4f;
            var finish = target + Vector3.up * 0.4f;
            var direction = finish - start;
            var distance = direction.magnitude;
            if (distance < 0.5f)
                problems.Add("Exit walk is shorter than 0.5 m; review the gate placement behind the final cup.");
            else
            {
                foreach (var collider in LakePlayableSetupMenu.InScene<Collider>(scene))
                {
                    if (!collider.enabled || collider.isTrigger || !collider.gameObject.activeInHierarchy || collider.GetComponentInParent<GolfBall>() != null ||
                        collider.GetComponentInParent<Cup>() == cup || collider.GetComponentInParent<GolferAvatar>() != null ||
                        HiddenWhenExitOpens(collider, exit))
                        continue;
                    if (collider.bounds.max.y <= Mathf.Min(start.y, finish.y) - 0.15f)
                        continue; // Ground below the walking capsule is support, not a wall.
                    if (!LakeCourseRouteChecks.ObstructsWalk(collider, start, finish, 0.15f)) continue;
                    problems.Add("Victory walk from cup to exit is blocked by " + collider.name + "; keep the direct corridor clear.");
                    break;
                }
            }
        }

        static bool HiddenWhenExitOpens(Collider collider, LevelExit exit)
        {
            var hidden = new SerializedObject(exit).FindProperty("hideWhenOpen");
            if (hidden == null || !hidden.isArray)
                return false;
            for (var i = 0; i < hidden.arraySize; i++)
            {
                var go = hidden.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
                if (go != null && (collider.transform == go.transform || collider.transform.IsChildOf(go.transform)))
                    return true;
            }
            return false; // Gate posts remain solid when open, so the victory path must clear them.
        }
    }
}
