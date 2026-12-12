using System.Collections.Generic;
using System.Linq;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Controls;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Player;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Checks the active level's hierarchy, runtime components and wiring (#8, #124). Changes nothing.
    /// </summary>
    public static class ValidateLevelSceneMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Validate Level Scene", priority = MagicMenuUtil.LevelPriority + 1)]
        static void Validate()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var problems = CollectProblems(scene);

            if (problems.Count == 0)
            {
                MagicMenuUtil.Log($"Validate {scene.name}: OK, hierarchy, components, wiring and Build Settings checked.");
                return;
            }

            Debug.LogWarning($"[Magic] Validate {scene.name}: {problems.Count} problem(s)\n- " +
                             string.Join("\n- ", problems));
        }

        internal static List<string> CollectProblems(Scene scene)
        {
            var problems = new List<string>();
            if (!scene.IsValid() || !scene.isLoaded)
            {
                problems.Add("Open a loaded level scene before validating.");
                return problems;
            }

            foreach (var slot in LevelSkeleton.Slots)
                if (!LevelSkeleton.Exists(scene, slot))
                    problems.Add($"Missing {slot.Path}: {slot.Purpose}");

            var manager = RequireAt<LevelManager>(scene, "Systems/LevelManager", problems);
            var danger = RequireAt<DangerManager>(scene, "Systems/DangerManager", problems);
            var score = RequireAt<ScoreKeeper>(scene, "Systems/ScoreKeeper", problems);
            var shot = RequireAt<ShotController>(scene, "Systems/ShotController", problems);
            var goals = RequireAt<LevelGoals>(scene, "Gameplay/Goal", problems);
            var cup = RequireAt<Cup>(scene, "Gameplay/Goal/Cup", problems);
            var ball = RequireAt<GolfBall>(scene, "Gameplay/Player", problems, children: true);
            var avatar = RequireAt<GolferAvatar>(scene, "Gameplay/Player", problems, children: true);
            var exit = RequireAt<LevelExit>(scene, "Gameplay/Exit", problems, children: true);
            var rigs = All<CameraRig>(scene).ToArray();
            if (rigs.Length > 1)
                problems.Add("More than one CameraRig in this scene; choose the level's rig explicitly.");

            if (cup != null && !CupPrefabMenu.HasTrigger(cup.gameObject))
                problems.Add("Gameplay/Goal/Cup needs an enabled trigger Collider on the Cup object.");
            if (danger != null)
            {
                var config = new SerializedObject(danger).FindProperty("config").objectReferenceValue as DangerConfig;
                if (config == null)
                    problems.Add("Systems/DangerManager needs this level's DangerConfig.");
                else if (!ValidConfig(config))
                    problems.Add("Systems/DangerManager has an invalid DangerConfig: require finite values, " +
                                 "StartSeconds > 0, ShotCostSeconds >= 0 and 0 <= Critical <= Warning <= Start.");
            }

            if (manager != null)
            {
                var serialized = new SerializedObject(manager);
                CheckReference(serialized, "ball", ball, scene, problems);
                CheckReference(serialized, "shot", shot, scene, problems);
                CheckReference(serialized, "avatar", avatar, scene, problems);
                CheckReference(serialized, "danger", danger, scene, problems);
                CheckReference(serialized, "score", score, scene, problems);
                CheckReference(serialized, "goals", goals, scene, problems);
                CheckReference(serialized, "exit", exit, scene, problems);
                CheckReference(serialized, "cameraRig", rigs.FirstOrDefault(), scene, problems, optional: rigs.Length == 0);
                var input = serialized.FindProperty("input")?.objectReferenceValue as GolfInput;
                if (input == null)
                    problems.Add("LevelManager.input is missing (use the shared GolfInput asset).");
                else if (shot != null && new SerializedObject(shot).FindProperty("input").objectReferenceValue != input)
                    problems.Add("LevelManager.input must match ShotController.input.");
            }

            if (All<GolferAvatarTestWiring>(scene).Any() || LevelSkeleton.Find(scene, "Systems/AvatarWiring_TEMP") != null)
                problems.Add("Remove Systems/AvatarWiring_TEMP / GolferAvatarTestWiring after LevelManager is wired; two flows would run.");
            if (!All<Camera>(scene).Any(camera => camera.isActiveAndEnabled))
                problems.Add("No active camera in this scene.");
            if (!All<Light>(scene).Any(light => light.isActiveAndEnabled))
                problems.Add("No active light in this scene.");
            if (string.IsNullOrEmpty(scene.path) || !EditorBuildSettings.scenes.Any(s => s.path == scene.path && s.enabled))
                problems.Add("Scene is not enabled in Build Settings (Magic > Scenes > Sync Build Settings; enable its checkbox).");
            return problems;
        }

        static T RequireAt<T>(Scene scene, string path, List<string> problems, bool children = false) where T : Component
        {
            var slot = LevelSkeleton.Find(scene, path);
            var component = slot == null ? null : children ? slot.GetComponentInChildren<T>(true) : slot.GetComponent<T>();
            if (component == null)
                problems.Add($"{path} needs a {typeof(T).Name} component.");
            else if (!component.gameObject.activeInHierarchy || component is Behaviour behaviour && !behaviour.enabled)
                problems.Add($"{path}: {typeof(T).Name} is inactive or disabled.");
            var count = All<T>(scene).Count();
            if (count > 1)
                problems.Add($"More than one {typeof(T).Name} in this scene ({count}); keep one level component.");
            return component;
        }

        static IEnumerable<T> All<T>(Scene scene) where T : Component =>
            scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true));

        static void CheckReference(SerializedObject serialized, string field, Component expected, Scene scene,
            List<string> problems, bool optional = false)
        {
            var reference = serialized.FindProperty(field)?.objectReferenceValue as Component;
            if (reference == null)
            {
                if (!optional)
                    problems.Add($"LevelManager.{field} is missing.");
                return;
            }
            if (reference.gameObject.scene != scene)
                problems.Add($"LevelManager.{field} points outside this scene.");
            else if (expected != null && reference != expected)
                problems.Add($"LevelManager.{field} does not point to the component in its level slot.");
        }

        static bool ValidConfig(DangerConfig config)
        {
            static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
            return Finite(config.StartSeconds) && Finite(config.ShotCostSeconds) &&
                   Finite(config.WarningBelowSeconds) && Finite(config.CriticalBelowSeconds) &&
                   config.StartSeconds > 0f && config.ShotCostSeconds >= 0f &&
                   config.CriticalBelowSeconds >= 0f && config.WarningBelowSeconds >= config.CriticalBelowSeconds &&
                   config.StartSeconds >= config.WarningBelowSeconds;
        }
    }
}
