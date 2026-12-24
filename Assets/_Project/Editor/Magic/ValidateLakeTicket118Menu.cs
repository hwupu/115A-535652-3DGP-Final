using System.Collections.Generic;
using System.Linq;
using Project3DGP.Core.Cameras;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Controls;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Player;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using Project3DGP.Game.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Read-only #118 shared player/exit audit, independent of the Lake's landscape version and optional effects.</summary>
    public static class ValidateLakeTicket118Menu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Validate Ticket 118", priority = MagicMenuUtil.LevelPriority + 52)]
        static void Validate()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            var problems = Check(scene);
            if (problems.Count == 0)
                MagicMenuUtil.Log("Lake ticket #118: shared player/exit authoring checks OK. Play a normal shot, walk to the resting ball, " +
                                  "complete the rescue/cup goals and verify the automatic gate walk loads Ending. " +
                                  "LevelManager replaces the ticket's obsolete temporary G-key wiring.");
            else
                Debug.LogWarning("[Magic] Lake ticket #118: " + problems.Count + " issue(s); no data changed.\n- " + string.Join("\n- ", problems));
        }

        internal static List<string> Check(Scene scene)
        {
            // Includes the skeleton's Ground-or-Terrain alternative, authored manager slots, timer/config,
            // enabled Cup trigger, manager references and this scene's Build Settings entry.
            var problems = ValidateLevelSceneMenu.CollectProblems(scene);
            if (!scene.IsValid() || !scene.isLoaded) return problems;
            if (scene.path != LakeGreyboxMenu.ScenePath)
                problems.Add("Ticket #118 checks the authored L3_Lake scene; open it before validating.");

            var ball = One<GolfBall>(scene, problems);
            var shot = One<ShotController>(scene, problems);
            var avatar = One<GolferAvatar>(scene, problems);
            var manager = One<LevelManager>(scene, problems);
            var exit = One<LevelExit>(scene, problems);
            var camera = One<CameraRig>(scene, problems);
            var modes = One<PlayerModeController>(scene, problems);
            var cone = One<AimCone>(scene, problems);
            var meter = One<PowerMeterView>(scene, problems);
            var hud = One<HudView>(scene, problems);
            var menus = One<LevelMenus>(scene, problems);
            One<GameSession>(scene, problems); // Prefab instances count normally; another loaded scene cannot satisfy this.

            var input = shot == null ? null : new SerializedObject(shot).FindProperty("input").objectReferenceValue as GolfInput;
            if (ball != null)
            {
                var sphere = ball.GetComponent<SphereCollider>();
                if (ball.GetComponent<Rigidbody>() == null || sphere == null || !sphere.enabled || sphere.isTrigger || sphere.radius <= 0f)
                    problems.Add("GolfBall needs its Rigidbody and enabled, solid SphereCollider.");
            }
            if (shot != null)
            {
                Reference(shot, "ball", ball, scene, problems);
                Reference(shot, "input", input, scene, problems);
                var clubs = new SerializedObject(shot).FindProperty("clubs");
                if (clubs == null || clubs.arraySize == 0)
                    problems.Add("ShotController.clubs needs at least one authored club profile for standalone scene play.");
                else
                    for (var i = 0; i < clubs.arraySize; i++)
                        if (clubs.GetArrayElementAtIndex(i).objectReferenceValue is not ClubProfile)
                            problems.Add("ShotController.clubs[" + i + "] is missing its ClubProfile.");
            }
            if (manager != null)
                Reference(manager, "input", input, scene, problems);
            if (camera != null)
            {
                Reference(camera, "ball", ball, scene, problems);
                Reference(camera, "shot", shot, scene, problems);
                Reference(camera, "player", avatar != null ? avatar.transform : null, scene, problems);
                Reference(camera, "input", input, scene, problems);
                Reference(camera, "targetCamera", null, scene, problems);
            }
            if (modes != null)
            {
                Reference(modes, "ball", ball, scene, problems);
                Reference(modes, "shot", shot, scene, problems);
                Reference(modes, "avatar", avatar, scene, problems);
                Reference(modes, "walker", avatar != null ? avatar.GetComponent<CharacterWalker>() : null, scene, problems);
                Reference(modes, "cameraRig", camera, scene, problems);
                Reference(modes, "exit", exit, scene, problems);
                Reference(modes, "input", input, scene, problems);
                if (avatar != null && (avatar.GetComponent<CharacterWalker>() == null || avatar.GetComponent<CharacterController>() == null))
                    problems.Add("The exploring avatar needs CharacterWalker and CharacterController; they may start disabled until PlayerModes starts.");
            }
            if (cone != null)
            {
                Reference(cone, "ball", ball, scene, problems);
                Reference(cone, "shot", shot, scene, problems);
            }
            if (meter != null)
            {
                Reference(meter, "shot", shot, scene, problems);
                Reference(meter, "bar", null, scene, problems);
            }
            if (hud != null)
            {
                OptionalFlow(hud, manager, scene, problems);
                foreach (var field in new[] { "timerGroup", "timeBar", "stageIcon", "strokesLabel" })
                    Reference(hud, field, null, scene, problems);
            }
            if (menus != null)
            {
                OptionalFlow(menus, manager, scene, problems);
                foreach (var field in new[] { "pausePanel", "confirmPanel", "timeUpPanel", "settingsPanel" })
                    Reference(menus, field, null, scene, problems);
            }

            if (All<OrbitFollowCamera>(scene).Any())
                problems.Add("Remove the TEMP OrbitFollowCamera now that CameraRig owns the scene camera; do not run two camera drivers.");
            foreach (var root in scene.GetRootGameObjects())
                foreach (var part in root.GetComponentsInChildren<Transform>(true))
                    if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(part.gameObject) > 0)
                        problems.Add("Missing script on " + part.name + ". Restore the script/reference before Play.");

            var cups = All<Cup>(scene).ToArray();
            var goalGroups = All<LevelGoals>(scene).ToArray();
            var goals = goalGroups.Length == 1 ? goalGroups[0] : null;
            if (cups.Length != 1 || goals == null || !cups[0].transform.IsChildOf(goals.transform))
                problems.Add("Keep exactly one final Cup under the level's Gameplay/Goal group.");
            else
            {
                var members = goals.GetComponentsInChildren<LevelGoal>(true);
                if (!members.Any(goal => goal is not Cup))
                    problems.Add("L3 needs its non-cup rescue goal before the final Cup; LevelGoals then enforces cup-last acceptance.");
                foreach (var goal in members)
                    if (!goal.isActiveAndEnabled) problems.Add("Inactive level goal " + goal.name + " would prevent opening the exit.");
                if (exit != null) CheckWalk(scene, cups[0], exit, problems);
            }

            var endingPath = GameScenesMenu.ScenesFolder + "/" + GameScenes.Ending + ".unity";
            if (!EditorBuildSettings.scenes.Any(entry => entry.enabled && entry.path == endingPath))
                problems.Add("Enable Ending in Build Settings; LevelManager.LoadNext routes L3_Lake there after the gate walk.");
            return problems;
        }

        static IEnumerable<T> All<T>(Scene scene) where T : Component =>
            scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true));

        static T One<T>(Scene scene, List<string> problems) where T : Behaviour
        {
            var values = All<T>(scene).ToArray();
            if (values.Length != 1)
            {
                problems.Add("Ticket #118 needs exactly one " + typeof(T).Name + " in L3; found " + values.Length + ".");
                return null;
            }
            if (!values[0].isActiveAndEnabled) problems.Add(typeof(T).Name + " is inactive or disabled.");
            return values[0];
        }

        static void Reference(Object target, string field, Object expected, Scene scene, List<string> problems)
        {
            var property = new SerializedObject(target).FindProperty(field);
            if (property == null)
            {
                problems.Add(target.GetType().Name + "." + field + " is no longer a serialized field; update this contract check.");
                return;
            }
            var value = property.objectReferenceValue;
            var label = target.GetType().Name + "." + field;
            if (value == null) problems.Add(label + " is missing.");
            else if (value is Component component && component.gameObject.scene != scene ||
                     value is GameObject go && go.scene != scene)
                problems.Add(label + " points outside this scene.");
            else if (expected != null && value != expected)
                problems.Add(label + " does not match this level's shared component/input.");
        }

        static void OptionalFlow(Object view, LevelManager manager, Scene scene, List<string> problems)
        {
            // The UI contract explicitly permits null: its Start finds the one authored LevelManager.
            if (new SerializedObject(view).FindProperty("flow").objectReferenceValue != null)
                Reference(view, "flow", manager, scene, problems);
        }

        static void CheckWalk(Scene scene, Cup cup, LevelExit exit, List<string> problems)
        {
            var target = exit.WalkTarget;
            if (Vector3.Dot(target.position - exit.transform.position, exit.transform.forward) < 0.1f)
                problems.Add("LevelExit.WalkTarget must be beyond the gate in its local +Z direction.");
            if (Vector3.Dot(exit.transform.position - cup.transform.position, exit.transform.forward) < 0.1f)
                problems.Add("Place the exit after the final Cup, facing through the gate toward WalkTarget.");
            Physics.SyncTransforms();
            var supportRay = new Ray(target.position + Vector3.up * 2f, Vector3.down);
            var supported = All<Collider>(scene).Any(solid => solid.enabled && !solid.isTrigger && solid.gameObject.activeInHierarchy &&
                solid.GetComponentInParent<GolfBall>() == null && solid.GetComponentInParent<GolferAvatar>() == null &&
                solid.Raycast(supportRay, out var hit, 4f) && hit.normal.y >= 0.65f &&
                hit.point.y <= target.position.y + 0.15f && hit.point.y >= target.position.y - 0.5f);
            if (!supported)
                problems.Add("Exit WalkTarget must stay over an enabled solid walking surface; include any authored expansion floor.");
            var start = cup.transform.position + Vector3.up * 0.4f;
            var direction = target.position + Vector3.up * 0.4f - start;
            if (direction.magnitude < 0.5f)
            {
                problems.Add("Keep a visible victory walk of at least 0.5 m from Cup to WalkTarget.");
                return;
            }
            Physics.SyncTransforms();
            foreach (var solid in All<Collider>(scene))
            {
                if (!solid.enabled || solid.isTrigger || !solid.gameObject.activeInHierarchy || solid.GetComponentInParent<GolfBall>() != null ||
                    solid.GetComponentInParent<GolferAvatar>() != null || solid.GetComponentInParent<Cup>() == cup ||
                    solid.bounds.max.y <= Mathf.Min(start.y, target.position.y + 0.4f) - 0.15f || HiddenOnOpen(solid, exit)) continue;
                if (!LakeCourseRouteChecks.ObstructsWalk(solid, start, target.position + Vector3.up * 0.4f, 0.15f)) continue;
                problems.Add("The automatic Cup-to-exit walk is blocked by " + solid.name + ". Keep its direct path clear.");
                break;
            }
        }

        static bool HiddenOnOpen(Collider solid, LevelExit exit)
        {
            var hidden = new SerializedObject(exit).FindProperty("hideWhenOpen");
            for (var i = 0; i < hidden.arraySize; i++)
                if (hidden.GetArrayElementAtIndex(i).objectReferenceValue is GameObject go &&
                    (solid.transform == go.transform || solid.transform.IsChildOf(go.transform))) return true;
            return false;
        }
    }
}
