using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Core.Cameras;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using Project3DGP.Game.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Audit disposable previews of the real shared setup. No production scene/prefab/asset is saved.</summary>
    public class LakeTicket118Tests
    {
        const string Path = "Assets/_Project/Scenes/L3_Lake.unity";
        readonly List<Scene> _previews = new();
        Scene _scene;
        MethodInfo _check;
        byte[] _savedScene;

        [SetUp]
        public void SetUp()
        {
            _savedScene = File.ReadAllBytes(Path);
            _scene = Open();
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("Project3DGP.EditorTools.ValidateLakeTicket118Menu"))
                .FirstOrDefault(value => value != null);
            Assert.That(type, Is.Not.Null);
            _check = type.GetMethod("Check", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.That(_check, Is.Not.Null);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var preview in _previews)
                if (preview.IsValid() && preview.isLoaded) EditorSceneManager.ClosePreviewScene(preview);
            _previews.Clear();
            CollectionAssert.AreEqual(_savedScene, File.ReadAllBytes(Path), "Ticket validation must never save the human's scene.");
        }

        Scene Open()
        {
            var preview = EditorSceneManager.OpenPreviewScene(Path);
            _previews.Add(preview);
            return preview;
        }

        T One<T>(Scene scene) where T : Component => scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>(true)).Single();

        List<string> Problems() => (List<string>)_check.Invoke(null, new object[] { _scene });

        static void Set(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        GameObject Add(string name)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, _scene);
            return go;
        }

        [Test]
        public void SavedSharedLoop_PassesIndependentOfOptionalLakeFeatures_WithoutMutatingThePreview()
        {
            var originals = _scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Component>(true))
                .Where(component => component != null).Select(component => (component, json: EditorJsonUtility.ToJson(component))).ToArray();
            var dirty = _scene.isDirty;

            var problems = Problems();

            Assert.That(problems, Is.Empty, string.Join("\n", problems));
            Assert.That(_scene.isDirty, Is.EqualTo(dirty));
            foreach (var original in originals)
                Assert.That(EditorJsonUtility.ToJson(original.component), Is.EqualTo(original.json), original.component.name);
        }

        [Test]
        public void MissingAndCrossSceneReferences_AndMissingClubs_AreReportedWithoutRepair()
        {
            var manager = One<LevelManager>(_scene);
            var cone = One<AimCone>(_scene);
            var meter = One<PowerMeterView>(_scene);
            Set(manager, "exit", null);
            Set(cone, "ball", null);
            Set(meter, "bar", null);
            var clubs = new SerializedObject(One<ShotController>(_scene));
            clubs.FindProperty("clubs").arraySize = 0;
            clubs.ApplyModifiedPropertiesWithoutUndo();
            var other = Open();
            var previous = EditorSceneManager.preventCrossSceneReferences;
            try
            {
                EditorSceneManager.preventCrossSceneReferences = false;
                Set(One<CameraRig>(_scene), "ball", One<GolfBall>(other));
                var problems = Problems();
                Assert.That(problems, Has.Some.Contains("LevelManager.exit is missing"));
                Assert.That(problems, Has.Some.Contains("AimCone.ball is missing"));
                Assert.That(problems, Has.Some.Contains("PowerMeterView.bar is missing"));
                Assert.That(problems, Has.Some.Contains("ShotController.clubs needs"));
                Assert.That(problems, Has.Some.Contains("CameraRig.ball points outside this scene"));
                Assert.That(manager.Exit, Is.Null, "Validation must report, not repair, a missing reference.");
            }
            finally { EditorSceneManager.preventCrossSceneReferences = previous; }
        }

        [Test]
        public void InactiveDuplicatesAndTemporaryDrivers_AreReportedWithoutChoosingAnArbitraryFlow()
        {
            var duplicate = Add("Inactive duplicate systems");
            duplicate.SetActive(false);
            duplicate.AddComponent<ShotController>();
            duplicate.AddComponent<GameSession>();
            duplicate.AddComponent<LevelGoals>();
            var temporary = Add("AvatarWiring_TEMP");
            temporary.transform.SetParent(_scene.GetRootGameObjects().Single(root => root.name == "Systems").transform, false);
            temporary.AddComponent<OrbitFollowCamera>();

            var problems = Problems();

            Assert.That(problems, Has.Some.Contains("exactly one ShotController"));
            Assert.That(problems, Has.Some.Contains("exactly one GameSession"));
            Assert.That(problems, Has.Some.Contains("More than one LevelGoals"));
            Assert.That(problems, Has.Some.Contains("AvatarWiring_TEMP"));
            Assert.That(problems, Has.Some.Contains("TEMP OrbitFollowCamera"));
        }

        [Test]
        public void GoalMembership_BackwardWalkTarget_AndAnObstructedVictoryWalkAreReported()
        {
            var cup = One<Cup>(_scene);
            var originalParent = cup.transform.parent;
            cup.transform.SetParent(_scene.GetRootGameObjects().Single(root => root.name == "Environment").transform, true);
            Assert.That(Problems(), Has.Some.Contains("final Cup under"));
            cup.transform.SetParent(originalParent, true);
            var exit = One<LevelExit>(_scene);
            var target = exit.WalkTarget;
            var originalTarget = target.position;
            target.position = exit.transform.position - exit.transform.forward;
            Assert.That(Problems(), Has.Some.Contains("local +Z direction"));
            target.position = originalTarget;
            var blocker = Add("Ticket118 victory-walk obstruction");
            blocker.transform.position = (cup.transform.position + target.position) * 0.5f + Vector3.up * 0.5f;
            blocker.AddComponent<BoxCollider>().size = new Vector3(1f, 1f, 0.4f);
            Assert.That(Problems(), Has.Some.Contains("walk is blocked by Ticket118 victory-walk obstruction"));
        }
    }
}
