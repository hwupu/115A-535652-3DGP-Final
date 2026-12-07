using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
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
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Validation inspects in-memory scenes and must never repair or save them.</summary>
    public class LevelSceneValidationTests
    {
        readonly List<Scene> _scenes = new();
        readonly List<Object> _assets = new();
        MethodInfo _collect;
        Scene _previousActive;

        [SetUp]
        public void SetUp()
        {
            _previousActive = SceneManager.GetActiveScene();
            var type = EditorType("ValidateLevelSceneMenu");
            _collect = type?.GetMethod("CollectProblems", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.That(_collect, Is.Not.Null, "The scene validator must compile before these tests run.");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var scene in _scenes)
                if (scene.IsValid() && scene.isLoaded)
                    EditorSceneManager.ClosePreviewScene(scene);
            _scenes.Clear();
            foreach (var asset in _assets)
                Object.DestroyImmediate(asset);
            _assets.Clear();
            Assert.That(SceneManager.GetActiveScene(), Is.EqualTo(_previousActive));
        }

        static Type EditorType(string name) => AppDomain.CurrentDomain.GetAssemblies()
            .Select(assembly => assembly.GetType("Project3DGP.EditorTools." + name)).FirstOrDefault(type => type != null);

        Scene NewScene()
        {
            var scene = EditorSceneManager.NewPreviewScene();
            _scenes.Add(scene);
            return scene;
        }

        static GameObject At(Scene scene, string path)
        {
            Transform parent = null;
            GameObject current = null;
            foreach (var part in path.Split('/'))
            {
                current = parent == null
                    ? scene.GetRootGameObjects().FirstOrDefault(root => root.name == part)
                    : parent.Find(part)?.gameObject;
                if (current == null)
                {
                    current = new GameObject(part);
                    SceneManager.MoveGameObjectToScene(current, scene);
                    current.transform.SetParent(parent, false);
                }
                parent = current.transform;
            }
            return current;
        }

        static void Set(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        T Asset<T>() where T : ScriptableObject
        {
            var asset = ScriptableObject.CreateInstance<T>();
            _assets.Add(asset);
            return asset;
        }

        List<string> Problems(Scene scene) => (List<string>)_collect.Invoke(null, new object[] { scene });

        static void Skeleton(Scene scene)
        {
            var slots = (IEnumerable)EditorType("LevelSkeleton").GetField("Slots").GetValue(null);
            foreach (var slot in slots)
                At(scene, (string)slot.GetType().GetField("Path").GetValue(slot));
        }

        LevelManager CompleteFixture(Scene scene)
        {
            Skeleton(scene);
            var manager = At(scene, "Systems/LevelManager").AddComponent<LevelManager>();
            var danger = At(scene, "Systems/DangerManager").AddComponent<DangerManager>();
            var config = Asset<DangerConfig>();
            config.StartSeconds = 120f;
            config.ShotCostSeconds = 10f;
            config.WarningBelowSeconds = 50f;
            config.CriticalBelowSeconds = 20f;
            Set(danger, "config", config);
            var input = Asset<GolfInput>();
            var shot = At(scene, "Systems/ShotController").AddComponent<ShotController>();
            var ball = At(scene, "Gameplay/Player/Ball").AddComponent<GolfBall>();
            Set(shot, "input", input);
            Set(shot, "ball", ball);
            var cup = At(scene, "Gameplay/Goal/Cup");
            cup.AddComponent<BoxCollider>().isTrigger = true;
            cup.AddComponent<Cup>();
            Set(manager, "input", input);
            Set(manager, "shot", shot);
            Set(manager, "ball", ball);
            Set(manager, "avatar", At(scene, "Gameplay/Player/Avatar").AddComponent<GolferAvatar>());
            Set(manager, "danger", danger);
            Set(manager, "score", At(scene, "Systems/ScoreKeeper").AddComponent<ScoreKeeper>());
            Set(manager, "goals", At(scene, "Gameplay/Goal").AddComponent<LevelGoals>());
            Set(manager, "exit", At(scene, "Gameplay/Exit/Gate").AddComponent<LevelExit>());
            At(scene, "Cameras/Main Camera").AddComponent<Camera>();
            At(scene, "Environment/Lighting/Light").AddComponent<Light>();
            return manager;
        }

        [Test]
        public void HierarchyNamesAlone_ReportMissingRuntimeComponents()
        {
            var scene = NewScene();
            Skeleton(scene);

            var problems = Problems(scene);

            foreach (var component in new[] { "LevelManager", "DangerManager", "ScoreKeeper", "Cup", "LevelGoals" })
                Assert.That(problems.Any(problem => problem.Contains("needs a " + component + " component")), Is.True, component);
        }

        [Test]
        public void FullyWiredClassicLevel_OnlyNeedsItsUnsavedSceneEnabledInBuildSettings_AndValidationDoesNotMutate()
        {
            var scene = NewScene();
            CompleteFixture(scene);
            var originals = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Component>(true))
                .Select(component => (Component: component, Json: EditorJsonUtility.ToJson(component))).ToArray();
            var dirty = scene.isDirty;

            var problems = Problems(scene);

            Assert.That(problems.Count, Is.EqualTo(1), string.Join("\n", problems));
            Assert.That(problems.Single(), Does.Contain("not enabled in Build Settings"));
            Assert.That(scene.isDirty, Is.EqualTo(dirty));
            foreach (var original in originals)
                Assert.That(EditorJsonUtility.ToJson(original.Component), Is.EqualTo(original.Json));
        }

        [Test]
        public void MissingReferences_InvalidConfig_AndDisabledTriggerAreReported()
        {
            var scene = NewScene();
            var manager = CompleteFixture(scene);
            Set(manager, "ball", null);
            var danger = At(scene, "Systems/DangerManager").GetComponent<DangerManager>();
            var config = (DangerConfig)new SerializedObject(danger).FindProperty("config").objectReferenceValue;
            config.StartSeconds = float.NaN;
            At(scene, "Gameplay/Goal/Cup").GetComponent<BoxCollider>().enabled = false;

            var problems = Problems(scene);

            Assert.That(problems, Has.Some.Contains("LevelManager.ball is missing"));
            Assert.That(problems, Has.Some.Contains("invalid DangerConfig"));
            Assert.That(problems, Has.Some.Contains("enabled trigger Collider"));
            Set(danger, "config", null);
            Assert.That(Problems(scene), Has.Some.Contains("needs this level's DangerConfig"));
        }

        [Test]
        public void ComponentsInOtherPreview_DoNotSatisfyTarget_AndInactiveDuplicatesAreReported()
        {
            var target = NewScene();
            Skeleton(target);
            var other = NewScene();
            CompleteFixture(other);
            var duplicate = At(other, "OtherScoreKeeper");
            duplicate.SetActive(false);
            duplicate.AddComponent<ScoreKeeper>();

            var targetProblems = Problems(target);

            Assert.That(targetProblems, Has.Some.Contains("Systems/ScoreKeeper needs a ScoreKeeper"));
            Assert.That(targetProblems, Has.Some.Contains("No active camera in this scene"));
            Assert.That(targetProblems.Any(problem => problem.Contains("More than one ScoreKeeper")), Is.False);
            Assert.That(Problems(other), Has.Some.Contains("More than one ScoreKeeper"));
        }

        [Test]
        public void StaleTemporaryFlow_AndWrongSameSceneReferenceAreReported()
        {
            var scene = NewScene();
            var manager = CompleteFixture(scene);
            At(scene, "Systems/AvatarWiring_TEMP");
            var alternate = At(scene, "OtherScoreKeeper").AddComponent<ScoreKeeper>();
            Set(manager, "score", alternate);

            var problems = Problems(scene);

            Assert.That(problems, Has.Some.Contains("Remove Systems/AvatarWiring_TEMP"));
            Assert.That(problems, Has.Some.Contains("LevelManager.score does not point to"));
        }

        [Test]
        public void CrossSceneReference_IsReportedWithoutSearchingOtherScenesForReplacements()
        {
            var target = NewScene();
            var manager = CompleteFixture(target);
            var other = NewScene();
            CompleteFixture(other);
            var previous = EditorSceneManager.preventCrossSceneReferences;
            try
            {
                EditorSceneManager.preventCrossSceneReferences = false;
                Set(manager, "danger", At(other, "Systems/DangerManager").GetComponent<DangerManager>());

                Assert.That(Problems(target), Has.Some.Contains("LevelManager.danger points outside this scene"));
            }
            finally
            {
                EditorSceneManager.preventCrossSceneReferences = previous;
            }
        }
    }
}
