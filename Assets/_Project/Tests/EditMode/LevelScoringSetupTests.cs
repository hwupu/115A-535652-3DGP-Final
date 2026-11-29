using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Verify the Magic scene-edit step using disposable prefabs and in-memory previews of real levels.</summary>
    public class LevelScoringSetupTests
    {
        readonly List<Scene> _scenes = new();
        readonly Dictionary<string, byte[]> _productionFiles = new();
        string _folder;
        GameObject _cupPrefab, _scorePrefab;
        Scene _previousActive;
        MethodInfo _addToScene;
        int _undoStart = -1;

        [SetUp]
        public void SetUp()
        {
            Undo.IncrementCurrentGroup();
            _undoStart = Undo.GetCurrentGroup();
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("Project3DGP.EditorTools.LevelScoringMenu"))
                .FirstOrDefault(found => found != null);
            _addToScene = type?.GetMethod("AddToScene", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.That(_addToScene, Is.Not.Null, "The Magic tool must compile before its scene setup is tested.");
            _previousActive = SceneManager.GetActiveScene();
            _folder = "Assets/__LevelScoringSetupTests_" + Guid.NewGuid().ToString("N");
            Assert.That(AssetDatabase.CreateFolder("Assets", _folder.Substring("Assets/".Length)), Is.Not.Empty);
            foreach (var path in new[]
                     {
                         "Assets/_Project/Scenes/L1_Garden.unity", "Assets/_Project/Scenes/L2_Desert.unity",
                         "Assets/_Project/Scenes/L3_Lake.unity", "Assets/_Project/Prefabs/Course/Cup.prefab",
                         "Assets/_Project/Prefabs/Shared/ScoreKeeper.prefab",
                     })
            {
                RememberProductionFile(path);
                RememberProductionFile(path + ".meta");
            }

            var fixtureScene = NewScratchScene();
            var cup = AddObject(fixtureScene, "Cup");
            cup.AddComponent<BoxCollider>().isTrigger = true;
            cup.AddComponent<Cup>();
            _cupPrefab = PrefabUtility.SaveAsPrefabAsset(cup, _folder + "/Cup.prefab");
            Object.DestroyImmediate(cup);
            var score = AddObject(fixtureScene, "ScoreKeeper");
            score.AddComponent<ScoreKeeper>();
            _scorePrefab = PrefabUtility.SaveAsPrefabAsset(score, _folder + "/ScoreKeeper.prefab");
            Object.DestroyImmediate(score);
        }

        [TearDown]
        public void TearDown()
        {
            if (_undoStart >= 0)
                Undo.RevertAllDownToGroup(_undoStart);
            if (_previousActive.IsValid() && _previousActive.isLoaded)
                SceneManager.SetActiveScene(_previousActive);
            foreach (var scene in _scenes)
            {
                if (!scene.IsValid() || !scene.isLoaded)
                    continue;
                if (EditorSceneManager.IsPreviewScene(scene))
                    EditorSceneManager.ClosePreviewScene(scene);
                else
                    EditorSceneManager.CloseScene(scene, true);
            }
            _scenes.Clear();
            if (!string.IsNullOrEmpty(_folder) && AssetDatabase.IsValidFolder(_folder))
                AssetDatabase.DeleteAsset(_folder);
            foreach (var (path, expected) in _productionFiles)
            {
                Assert.That(File.Exists(path), Is.EqualTo(expected != null), "Production file existence changed: " + path);
                if (expected != null)
                    CollectionAssert.AreEqual(expected, File.ReadAllBytes(path), "Production file changed: " + path);
            }
            _productionFiles.Clear();
        }

        void RememberProductionFile(string path) =>
            _productionFiles[path] = File.Exists(path) ? File.ReadAllBytes(path) : null;

        Scene NewScratchScene()
        {
            // Preview scenes leave the runner's unsaved scene and the user's active scene untouched.
            var scene = EditorSceneManager.NewPreviewScene();
            _scenes.Add(scene);
            return scene;
        }

        static GameObject AddObject(Scene scene, string name, Transform parent = null)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.SetParent(parent, false);
            return go;
        }

        static GameObject Find(Scene scene, string path)
        {
            var parts = path.Split('/');
            var root = scene.GetRootGameObjects().FirstOrDefault(go => go.name == parts[0]);
            if (root == null || parts.Length == 1)
                return root;
            return root.transform.Find(string.Join("/", parts.Skip(1)))?.gameObject;
        }

        static T[] Components<T>(Scene scene) where T : Component => scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();

        static void AddSkeleton(Scene scene, bool withSlots)
        {
            var systems = AddObject(scene, "Systems");
            var gameplay = AddObject(scene, "Gameplay");
            if (!withSlots)
                return;
            AddObject(scene, "ScoreKeeper", systems.transform);
            var goal = AddObject(scene, "Goal", gameplay.transform);
            var cup = AddObject(scene, "Cup", goal.transform);
            cup.transform.localPosition = new Vector3(3f, 0.01f, 17f);
            cup.transform.localScale = new Vector3(0.5f, 0.01f, 0.5f);
            var trigger = cup.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(1f, 20f, 1f);
        }

        int AddScoring(Scene scene) => (int)_addToScene.Invoke(null, new object[] { scene, _cupPrefab, _scorePrefab });

        [TestCase("L1_Garden")]
        [TestCase("L2_Desert")]
        [TestCase("L3_Lake")]
        public void RealGreyboxPreview_SetupPreservesContent_AndRerunAddsNothing(string level)
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/" + level + ".unity");
            _scenes.Add(scene);
            var transforms = Components<Transform>(scene).Select(t =>
                (Transform: t, Parent: t.parent, Position: t.localPosition, Rotation: t.localRotation, Scale: t.localScale)).ToArray();
            var colliders = Components<Collider>(scene).Select(c =>
                (Collider: c, Json: EditorJsonUtility.ToJson(c))).ToArray();

            // Committed levels may already contain the setup. Verify both an initial fill and a no-op
            // against the same preservation assertions, rather than requiring missing components.
            AddScoring(scene);
            Assert.That(Find(scene, "Gameplay/Goal").GetComponent<LevelGoals>(), Is.Not.Null);
            Assert.That(Components<Cup>(scene).Length, Is.EqualTo(1));
            Assert.That(Components<ScoreKeeper>(scene).Length, Is.EqualTo(1));
            foreach (var original in transforms)
            {
                Assert.That(original.Transform, Is.Not.Null);
                Assert.That(original.Transform.parent, Is.EqualTo(original.Parent));
                Assert.That(original.Transform.localPosition, Is.EqualTo(original.Position));
                Assert.That(original.Transform.localRotation, Is.EqualTo(original.Rotation));
                Assert.That(original.Transform.localScale, Is.EqualTo(original.Scale));
            }
            foreach (var original in colliders)
                Assert.That(EditorJsonUtility.ToJson(original.Collider), Is.EqualTo(original.Json));

            Assert.That(AddScoring(scene), Is.Zero);
            Assert.That(Components<Cup>(scene).Length, Is.EqualTo(1));
            Assert.That(Components<LevelGoals>(scene).Length, Is.EqualTo(1));
            Assert.That(Components<ScoreKeeper>(scene).Length, Is.EqualTo(1));
        }

        [Test]
        public void ExistingSlots_OneUndoRemovesComponents_AndPreservesAuthoredCup()
        {
            var scene = NewScratchScene();
            AddSkeleton(scene, withSlots: true);
            var cup = Find(scene, "Gameplay/Goal/Cup");
            var trigger = cup.GetComponent<BoxCollider>();
            var originalPosition = cup.transform.localPosition;
            var originalScale = cup.transform.localScale;
            var originalCollider = EditorJsonUtility.ToJson(trigger);
            Assert.That(AddScoring(scene), Is.EqualTo(3));
            Undo.FlushUndoRecordObjects();

            Undo.PerformUndo();

            Assert.That(cup, Is.Not.Null);
            Assert.That(cup.GetComponent<Cup>(), Is.Null);
            Assert.That(Find(scene, "Gameplay/Goal").GetComponent<LevelGoals>(), Is.Null);
            Assert.That(Find(scene, "Systems/ScoreKeeper").GetComponent<ScoreKeeper>(), Is.Null);
            Assert.That(cup.transform.localPosition, Is.EqualTo(originalPosition));
            Assert.That(cup.transform.localScale, Is.EqualTo(originalScale));
            Assert.That(EditorJsonUtility.ToJson(trigger), Is.EqualTo(originalCollider));
        }

        [Test]
        public void MissingSlots_UsesSharedPrefabs_AndUndoKeepsPreexistingRoots()
        {
            var scene = NewScratchScene();
            AddSkeleton(scene, withSlots: false);
            Assert.That(AddScoring(scene), Is.EqualTo(4));
            Assert.That(PrefabUtility.IsPartOfPrefabInstance(Find(scene, "Gameplay/Goal/Cup")), Is.True);
            Assert.That(PrefabUtility.IsPartOfPrefabInstance(Find(scene, "Systems/ScoreKeeper")), Is.True);
            Undo.FlushUndoRecordObjects();

            Undo.PerformUndo();

            Assert.That(Find(scene, "Gameplay/Goal"), Is.Null);
            Assert.That(Find(scene, "Systems/ScoreKeeper"), Is.Null);
            Assert.That(Find(scene, "Gameplay"), Is.Not.Null);
            Assert.That(Find(scene, "Systems"), Is.Not.Null);
        }

        [Test]
        public void PreviewScenes_ScoringInOtherSceneDoesNotSatisfyTargetSlots_AndActiveSceneIsUnchanged()
        {
            var activeBefore = SceneManager.GetActiveScene();
            var target = NewScratchScene();
            AddSkeleton(target, withSlots: true);
            var other = NewScratchScene();
            AddSkeleton(other, withSlots: true);
            AddScoring(other);
            var otherCup = Components<Cup>(other).Single();
            var otherScore = Components<ScoreKeeper>(other).Single();
            otherScore.CountStroke(default);
            var position = otherCup.transform.position;

            Assert.That(AddScoring(target), Is.EqualTo(3));

            Assert.That(Components<Cup>(target).Length, Is.EqualTo(1));
            Assert.That(Components<ScoreKeeper>(target).Length, Is.EqualTo(1));
            Assert.That(Components<Cup>(other).Single(), Is.SameAs(otherCup));
            Assert.That(Components<ScoreKeeper>(other).Single(), Is.SameAs(otherScore));
            Assert.That(otherScore.Strokes, Is.EqualTo(1));
            Assert.That(otherCup.transform.position, Is.EqualTo(position));
            Assert.That(SceneManager.GetActiveScene(), Is.EqualTo(activeBefore));
        }

        [Test]
        public void DisabledTrigger_IsReportedAndPreserved_ThenSetupCanBeRetriedAfterManualRepair()
        {
            var scene = NewScratchScene();
            AddSkeleton(scene, withSlots: true);
            var cup = Find(scene, "Gameplay/Goal/Cup");
            var trigger = cup.GetComponent<BoxCollider>();
            trigger.enabled = false;
            LogAssert.Expect(LogType.Warning, new Regex(@"^\[Magic\] Cup needs an enabled trigger Collider"));

            Assert.That(AddScoring(scene), Is.EqualTo(2));

            Assert.That(cup.GetComponent<Cup>(), Is.Null);
            Assert.That(trigger.enabled, Is.False);
            Assert.That(cup.GetComponents<Collider>().Length, Is.EqualTo(1));
            trigger.enabled = true; // Represents the human's Inspector repair, never a setup-tool overwrite.
            Assert.That(AddScoring(scene), Is.EqualTo(1));
            Assert.That(cup.GetComponent<Cup>(), Is.Not.Null);
        }
    }
}
