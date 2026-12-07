using System;
using System.Collections.Generic;
using System.IO;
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
    /// <summary>Verify #124 using disposable previews. Production scenes and prefabs must never be saved.</summary>
    public class LevelSystemSlotsSetupTests
    {
        readonly List<Scene> _scenes = new();
        readonly Dictionary<string, byte[]> _unchangedFiles = new();
        string _folder;
        GameObject _levelPrefab, _dangerPrefab, _scorePrefab, _cupPrefab;
        GolfInput _input;
        DangerConfig _config;
        Scene _previousActive;
        MethodInfo _addToScene;
        int _undoStart = -1;

        [SetUp]
        public void SetUp()
        {
            Undo.IncrementCurrentGroup();
            _undoStart = Undo.GetCurrentGroup();
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("Project3DGP.EditorTools.LevelSystemSlotsMenu"))
                .FirstOrDefault(found => found != null);
            _addToScene = type?.GetMethod("AddToScene", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.That(_addToScene, Is.Not.Null, "The Magic tool must compile before testing scene setup.");
            _previousActive = SceneManager.GetActiveScene();
            _folder = "Assets/__LevelSystemSlotsSetupTests_" + Guid.NewGuid().ToString("N");
            Assert.That(AssetDatabase.CreateFolder("Assets", _folder.Substring("Assets/".Length)), Is.Not.Empty);
            foreach (var path in new[]
                     {
                         "Assets/_Project/Scenes/L1_Garden.unity", "Assets/_Project/Scenes/L2_Desert.unity",
                         "Assets/_Project/Scenes/L3_Lake.unity", "Assets/_Project/Prefabs/Shared/LevelManager.prefab",
                         "Assets/_Project/Prefabs/Shared/DangerManager.prefab", "Assets/_Project/Prefabs/Shared/ScoreKeeper.prefab",
                         "Assets/_Project/Prefabs/Course/Cup.prefab",
                     })
            {
                RememberFile(path);
                RememberFile(path + ".meta");
            }

            _input = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GolfInput>(
                "Assets/_Project/Settings/Input/GolfInput.asset"));
            AssetDatabase.CreateAsset(_input, _folder + "/Input.asset");
            _config = ScriptableObject.CreateInstance<DangerConfig>();
            _config.StartSeconds = 100f;
            _config.ShotCostSeconds = 10f;
            _config.WarningBelowSeconds = 30f;
            _config.CriticalBelowSeconds = 10f;
            AssetDatabase.CreateAsset(_config, _folder + "/Danger.asset");

            var fixture = NewPreview();
            _levelPrefab = CreatePrefab<LevelManager>(fixture, "LevelManager");
            _dangerPrefab = CreatePrefab<DangerManager>(fixture, "DangerManager");
            _scorePrefab = CreatePrefab<ScoreKeeper>(fixture, "ScoreKeeper");
            var cup = AddObject(fixture, "Cup");
            cup.AddComponent<BoxCollider>().isTrigger = true;
            cup.AddComponent<Cup>();
            _cupPrefab = PrefabUtility.SaveAsPrefabAsset(cup, _folder + "/Cup.prefab");
            Object.DestroyImmediate(cup);
            foreach (var path in Directory.GetFiles(_folder))
                RememberFile(path);
        }

        [TearDown]
        public void TearDown()
        {
            if (_undoStart >= 0)
                Undo.RevertAllDownToGroup(_undoStart);
            if (_previousActive.IsValid() && _previousActive.isLoaded)
                SceneManager.SetActiveScene(_previousActive);
            foreach (var scene in _scenes)
                if (scene.IsValid() && scene.isLoaded)
                    EditorSceneManager.ClosePreviewScene(scene);
            _scenes.Clear();
            // Check fixture prefab bytes too: filling a slot must not edit its source prefab.
            foreach (var (path, expected) in _unchangedFiles)
            {
                Assert.That(File.Exists(path), Is.EqualTo(expected != null), "File existence changed: " + path);
                if (expected != null)
                    CollectionAssert.AreEqual(expected, File.ReadAllBytes(path), "File changed: " + path);
            }
            _unchangedFiles.Clear();
            if (!string.IsNullOrEmpty(_folder) && AssetDatabase.IsValidFolder(_folder))
                AssetDatabase.DeleteAsset(_folder);
        }

        void RememberFile(string path) => _unchangedFiles[path] = File.Exists(path) ? File.ReadAllBytes(path) : null;

        Scene NewPreview()
        {
            var scene = EditorSceneManager.NewPreviewScene();
            _scenes.Add(scene);
            return scene;
        }

        GameObject CreatePrefab<T>(Scene scene, string name) where T : Component
        {
            var go = AddObject(scene, name);
            go.AddComponent<T>();
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, _folder + "/" + name + ".prefab");
            Object.DestroyImmediate(go);
            return prefab;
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
            return root == null || parts.Length == 1 ? root : root.transform.Find(string.Join("/", parts.Skip(1)))?.gameObject;
        }

        static T[] Components<T>(Scene scene) where T : Component => scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();

        static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        static Object Reference(Object target, string field) => new SerializedObject(target).FindProperty(field).objectReferenceValue;

        void AddSkeleton(Scene scene, bool withSlots, bool withExit = true)
        {
            var systems = AddObject(scene, "Systems");
            var gameplay = AddObject(scene, "Gameplay");
            var player = AddObject(scene, "Player", gameplay.transform);
            var ball = AddObject(scene, "GolfBall", player.transform).AddComponent<GolfBall>();
            var avatar = AddObject(scene, "GolferAvatar", player.transform).AddComponent<GolferAvatar>();
            var shot = AddObject(scene, "ShotController", systems.transform).AddComponent<ShotController>();
            Assign(shot, "ball", ball);
            Assign(shot, "input", _input);
            if (withExit)
                AddObject(scene, "Exit", gameplay.transform).AddComponent<LevelExit>();
            var temp = AddObject(scene, "AvatarWiring_TEMP", systems.transform).AddComponent<GolferAvatarTestWiring>();
            Assign(temp, "ball", ball);
            Assign(temp, "shot", shot);
            Assign(temp, "avatar", avatar);
            if (!withSlots)
                return;
            AddObject(scene, "LevelManager", systems.transform);
            AddObject(scene, "DangerManager", systems.transform);
            AddObject(scene, "ScoreKeeper", systems.transform);
            var goals = AddObject(scene, "Goal", gameplay.transform);
            var cup = AddObject(scene, "Cup", goals.transform);
            cup.transform.localPosition = new Vector3(4f, 0.1f, 17f);
            cup.transform.localScale = new Vector3(0.5f, 0.01f, 0.5f);
            cup.AddComponent<BoxCollider>().isTrigger = true;
        }

        int AddSystems(Scene scene) => (int)_addToScene.Invoke(null,
            new object[] { scene, _levelPrefab, _dangerPrefab, _scorePrefab, _cupPrefab, _config });

        static void AssertWired(Scene scene)
        {
            var level = Components<LevelManager>(scene).Single();
            Assert.That(Reference(level, "ball"), Is.SameAs(Components<GolfBall>(scene).Single()));
            Assert.That(Reference(level, "shot"), Is.SameAs(Components<ShotController>(scene).Single()));
            Assert.That(Reference(level, "avatar"), Is.SameAs(Components<GolferAvatar>(scene).Single()));
            Assert.That(Reference(level, "danger"), Is.SameAs(Components<DangerManager>(scene).Single()));
            Assert.That(Reference(level, "score"), Is.SameAs(Components<ScoreKeeper>(scene).Single()));
            Assert.That(Reference(level, "goals"), Is.SameAs(Components<LevelGoals>(scene).Single()));
            Assert.That(Reference(level, "exit"), Is.SameAs(Components<LevelExit>(scene).Single()));
            Assert.That(Reference(level, "input"), Is.Not.Null);
        }

        [Test]
        public void ExistingSlots_OneUndoRestoresTemporaryWiring_AndPreservesAuthoredObjects()
        {
            var scene = NewPreview();
            AddSkeleton(scene, withSlots: true);
            var cup = Find(scene, "Gameplay/Goal/Cup");
            var position = cup.transform.localPosition;
            var scale = cup.transform.localScale;
            var colliderJson = EditorJsonUtility.ToJson(cup.GetComponent<BoxCollider>());

            Assert.That(AddSystems(scene), Is.GreaterThan(0));
            AssertWired(scene);
            Assert.That(Find(scene, "Systems/AvatarWiring_TEMP"), Is.Null);
            Assert.That(Reference(Components<DangerManager>(scene).Single(), "config"), Is.SameAs(_config));
            Undo.FlushUndoRecordObjects();
            Undo.PerformUndo();

            Assert.That(Find(scene, "Systems/AvatarWiring_TEMP").GetComponent<GolferAvatarTestWiring>(), Is.Not.Null);
            Assert.That(Find(scene, "Systems/LevelManager").GetComponent<LevelManager>(), Is.Null);
            Assert.That(Find(scene, "Systems/DangerManager").GetComponent<DangerManager>(), Is.Null);
            Assert.That(Find(scene, "Systems/ScoreKeeper").GetComponent<ScoreKeeper>(), Is.Null);
            Assert.That(cup.GetComponent<Cup>(), Is.Null);
            Assert.That(Find(scene, "Gameplay/Goal").GetComponent<LevelGoals>(), Is.Null);
            Assert.That(cup.transform.localPosition, Is.EqualTo(position));
            Assert.That(cup.transform.localScale, Is.EqualTo(scale));
            Assert.That(EditorJsonUtility.ToJson(cup.GetComponent<BoxCollider>()), Is.EqualTo(colliderJson));
        }

        [Test]
        public void MissingSlots_InstantiateSharedPrefabs_AndRerunIsANoop()
        {
            var scene = NewPreview();
            AddSkeleton(scene, withSlots: false);
            Assert.That(AddSystems(scene), Is.GreaterThan(0));
            AssertWired(scene);
            foreach (var path in new[] { "Systems/LevelManager", "Systems/DangerManager", "Systems/ScoreKeeper", "Gameplay/Goal/Cup" })
                Assert.That(PrefabUtility.IsPartOfPrefabInstance(Find(scene, path)), Is.True, path);
            Assert.That(AddSystems(scene), Is.Zero);
            Assert.That(Components<LevelManager>(scene).Length, Is.EqualTo(1));
            Assert.That(Components<DangerManager>(scene).Length, Is.EqualTo(1));
            Assert.That(Components<ScoreKeeper>(scene).Length, Is.EqualTo(1));
            Assert.That(Components<Cup>(scene).Length, Is.EqualTo(1));
        }

        [Test]
        public void OtherPreviewCannotSupplyReferences_AndActiveSceneIsPreserved()
        {
            var active = SceneManager.GetActiveScene();
            var other = NewPreview();
            AddSkeleton(other, withSlots: true);
            AddSystems(other);
            var otherLevel = Components<LevelManager>(other).Single();
            var otherJson = EditorJsonUtility.ToJson(otherLevel);
            var target = NewPreview();
            AddSkeleton(target, withSlots: true);
            Assert.That(AddSystems(target), Is.GreaterThan(0));
            AssertWired(target);
            Assert.That(EditorJsonUtility.ToJson(otherLevel), Is.EqualTo(otherJson));
            Assert.That(SceneManager.GetActiveScene(), Is.EqualTo(active));
        }

        [Test]
        public void ExistingConfigurationAndInputReferences_AreNotOverwritten()
        {
            var scene = NewPreview();
            AddSkeleton(scene, withSlots: true);
            var danger = Find(scene, "Systems/DangerManager").AddComponent<DangerManager>();
            // This authored config differs from the config offered to AddToScene.
            var authoredConfig = Object.Instantiate(_config);
            authoredConfig.StartSeconds = 222f;
            AssetDatabase.CreateAsset(authoredConfig, _folder + "/AuthoredDanger.asset");
            Assign(danger, "config", authoredConfig);
            var level = Find(scene, "Systems/LevelManager").AddComponent<LevelManager>();
            var authoredInput = AssetDatabase.LoadAssetAtPath<GolfInput>("Assets/_Project/Settings/Input/GolfInput.asset");
            Assign(level, "input", authoredInput);
            Assert.That(AddSystems(scene), Is.GreaterThan(0));
            Assert.That(Reference(danger, "config"), Is.SameAs(authoredConfig));
            Assert.That(authoredConfig.StartSeconds, Is.EqualTo(222f));
            Assert.That(Reference(level, "input"), Is.SameAs(authoredInput));
            Assert.That(Find(scene, "Systems/AvatarWiring_TEMP"), Is.Not.Null,
                "Preserving mismatched authored inputs must not imply a valid flow handoff.");
            Assert.That(AddSystems(scene), Is.Zero);
            Assign(Components<ShotController>(scene).Single(), "input", authoredInput);
            Assert.That(AddSystems(scene), Is.EqualTo(1), "The owner fixed the mismatch; only TEMP removal remains.");
            Assert.That(Find(scene, "Systems/AvatarWiring_TEMP"), Is.Null);
        }

        [Test]
        public void DisabledCupTrigger_RetainsTemporaryFlowUntilOwnerRepairsIt()
        {
            var scene = NewPreview();
            AddSkeleton(scene, withSlots: true);
            var trigger = Find(scene, "Gameplay/Goal/Cup").GetComponent<BoxCollider>();
            trigger.enabled = false;
            UnityEngine.TestTools.LogAssert.Expect(LogType.Warning,
                "[Magic] Cup needs an enabled trigger Collider on its Cup object. Existing colliders were preserved; inspect the hole trigger before playing.");
            AddSystems(scene);
            Assert.That(trigger.enabled, Is.False);
            Assert.That(Find(scene, "Systems/AvatarWiring_TEMP"), Is.Not.Null);
            trigger.enabled = true;
            Assert.That(AddSystems(scene), Is.GreaterThan(0));
            Assert.That(Find(scene, "Systems/AvatarWiring_TEMP"), Is.Null);
        }

        [Test]
        public void ExistingManagers_OneUndoRestoresTheirEmptyReferences()
        {
            var scene = NewPreview();
            AddSkeleton(scene, withSlots: true);
            var level = Find(scene, "Systems/LevelManager").AddComponent<LevelManager>();
            var danger = Find(scene, "Systems/DangerManager").AddComponent<DangerManager>();
            Assert.That(AddSystems(scene), Is.GreaterThan(0));
            AssertWired(scene);
            Undo.FlushUndoRecordObjects();
            Undo.PerformUndo();

            Assert.That(level, Is.Not.Null);
            foreach (var field in new[] { "ball", "shot", "avatar", "danger", "score", "goals", "exit", "input" })
                Assert.That(Reference(level, field), Is.Null, field);
            Assert.That(Reference(danger, "config"), Is.Null);
            Assert.That(Find(scene, "Systems/AvatarWiring_TEMP"), Is.Not.Null);
        }

        [Test]
        public void InvalidBudget_KeepsTemporaryWiring_AndDoesNotInventBalanceValues()
        {
            var scene = NewPreview();
            AddSkeleton(scene, withSlots: true);
            _config.StartSeconds = 0f; // Like the committed, not-yet-tuned level configs.
            Assert.That(AddSystems(scene), Is.GreaterThan(0));
            Assert.That(Reference(Components<DangerManager>(scene).Single(), "config"), Is.SameAs(_config));
            Assert.That(_config.StartSeconds, Is.Zero);
            Assert.That(Find(scene, "Systems/AvatarWiring_TEMP"), Is.Not.Null);
            _config.StartSeconds = 100f; // Represents the owner's tuning in the Inspector.
            Assert.That(AddSystems(scene), Is.GreaterThan(0));
            Assert.That(Find(scene, "Systems/AvatarWiring_TEMP"), Is.Null);
        }

        [Test]
        public void MissingExit_KeepsTemporaryWiringUntilReferencesCanBeCompleted()
        {
            var scene = NewPreview();
            AddSkeleton(scene, withSlots: true, withExit: false);
            Assert.That(AddSystems(scene), Is.GreaterThan(0));
            Assert.That(Find(scene, "Systems/AvatarWiring_TEMP").GetComponent<GolferAvatarTestWiring>(), Is.Not.Null);
            Assert.That(Reference(Components<LevelManager>(scene).Single(), "exit"), Is.Null);
            AddObject(scene, "Exit", Find(scene, "Gameplay").transform).AddComponent<LevelExit>();
            Assert.That(AddSystems(scene), Is.GreaterThan(0));
            AssertWired(scene);
            Assert.That(Find(scene, "Systems/AvatarWiring_TEMP"), Is.Null);
        }

        [TestCase("L1_Garden")]
        [TestCase("L2_Desert")]
        [TestCase("L3_Lake")]
        public void RealLevelPreview_PreservesGeometryAndColliders_WithoutSaving(string level)
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/" + level + ".unity");
            _scenes.Add(scene);
            var temporary = Find(scene, "Systems/AvatarWiring_TEMP");
            var transforms = Components<Transform>(scene)
                .Where(t => temporary == null || !t.IsChildOf(temporary.transform))
                .Select(t => (Transform: t, Parent: t.parent, Position: t.localPosition, Rotation: t.localRotation, Scale: t.localScale))
                .ToArray();
            var colliders = Components<Collider>(scene).Select(c => (Collider: c, Json: EditorJsonUtility.ToJson(c))).ToArray();
            AddSystems(scene);
            Assert.That(Components<LevelManager>(scene).Length, Is.EqualTo(1));
            Assert.That(Components<DangerManager>(scene).Length, Is.EqualTo(1));
            Assert.That(AddSystems(scene), Is.Zero);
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
        }
    }
}
