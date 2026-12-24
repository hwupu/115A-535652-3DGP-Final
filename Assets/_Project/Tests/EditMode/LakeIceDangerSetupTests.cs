using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Scratch-scene checks for create-only setup, playable-lane geometry and complete Undo/Redo.</summary>
    public class LakeIceDangerSetupTests
    {
        Scene _scene;
        DangerManager _danger;
        MethodInfo _build;
        Material _visual, _customVisual;
        PhysicsMaterial _grip, _slip, _customPhysics;
        int _undoStart;

        [SetUp]
        public void SetUp()
        {
            _scene = EditorSceneManager.NewPreviewScene();
            var environment = Add("Environment");
            Add("Course", environment.transform);
            var gameplay = Add("Gameplay");
            Add("Hazards", gameplay.transform);
            _danger = Add("DangerManager").AddComponent<DangerManager>();
            var shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            Assert.That(shader, Is.Not.Null);
            _visual = new Material(shader);
            _customVisual = new Material(shader);
            _grip = new PhysicsMaterial("Grip") { dynamicFriction = 0.2f, staticFriction = 0.2f };
            _slip = new PhysicsMaterial("Slip") { dynamicFriction = 0f, staticFriction = 0f };
            _customPhysics = new PhysicsMaterial("Human tuning");
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("Project3DGP.EditorTools.LakeIceDangerMenu"))
                .FirstOrDefault(t => t != null);
            Assert.That(type, Is.Not.Null);
            _build = type.GetMethod("Build", BindingFlags.Public | BindingFlags.Static);
            Assert.That(_build, Is.Not.Null);
            Undo.IncrementCurrentGroup();
            _undoStart = Undo.GetCurrentGroup();
        }

        [TearDown]
        public void TearDown()
        {
            Undo.RevertAllDownToGroup(_undoStart);
            if (_scene.IsValid() && _scene.isLoaded)
                EditorSceneManager.ClosePreviewScene(_scene);
            Object.DestroyImmediate(_visual);
            Object.DestroyImmediate(_customVisual);
            Object.DestroyImmediate(_grip);
            Object.DestroyImmediate(_slip);
            Object.DestroyImmediate(_customPhysics);
        }

        [Test]
        public void Build_AuthorsNoncollidingCracks_SidePatches_AndOneElevatedCollapseSection()
        {
            Build();
            AssertAuthoredGeometry();
            var controller = At("Gameplay/Hazards/IceDanger").GetComponent<LakeIceDanger>();
            var serialized = new SerializedObject(controller);
            Assert.That(serialized.FindProperty("danger").objectReferenceValue, Is.SameAs(_danger));
            Assert.That(serialized.FindProperty("criticalSurface").objectReferenceValue, Is.SameAs(_slip));
            Assert.That(serialized.FindProperty("crackSegments").arraySize, Is.EqualTo(18));
            Assert.That(serialized.FindProperty("slipperySurfaces").arraySize, Is.EqualTo(2));
            Assert.That(serialized.FindProperty("rescueRouteSections").arraySize, Is.EqualTo(1));
            Assert.That(serialized.FindProperty("rescueRouteColliders").arraySize, Is.EqualTo(1));
        }

        [Test]
        public void Rerun_PreservesHumanTransformsMaterialsTuningAndPopulatedArrays_WithoutDuplicates()
        {
            Build();
            var patch = At("Environment/Course/IceDanger/SidePatches/WestMarkedIce");
            var editedPosition = patch.transform.localPosition + new Vector3(-1f, 0.2f, 1f);
            patch.transform.localPosition = editedPosition;
            patch.GetComponent<Collider>().sharedMaterial = _customPhysics;
            patch.GetComponent<Renderer>().sharedMaterial = _customVisual;
            var customCrack = At("Environment/Course/IceDanger/Cracks/Crack_01_01").GetComponent<Renderer>();
            customCrack.enabled = true;
            var serialized = new SerializedObject(At("Gameplay/Hazards/IceDanger").GetComponent<LakeIceDanger>());
            serialized.FindProperty("crackSpreadSeconds").floatValue = 7.75f;
            serialized.FindProperty("criticalSurface").objectReferenceValue = _customPhysics;
            var cracks = serialized.FindProperty("crackSegments");
            cracks.arraySize = 1;
            cracks.GetArrayElementAtIndex(0).objectReferenceValue = customCrack;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var count = ObjectCount();

            Build();

            Assert.That(ObjectCount(), Is.EqualTo(count));
            Assert.That(patch.transform.localPosition, Is.EqualTo(editedPosition));
            Assert.That(patch.GetComponent<Collider>().sharedMaterial, Is.SameAs(_customPhysics));
            Assert.That(patch.GetComponent<Renderer>().sharedMaterial, Is.SameAs(_customVisual));
            Assert.That(customCrack.enabled, Is.True);
            serialized.Update();
            Assert.That(serialized.FindProperty("crackSpreadSeconds").floatValue, Is.EqualTo(7.75f));
            Assert.That(serialized.FindProperty("criticalSurface").objectReferenceValue, Is.SameAs(_customPhysics));
            Assert.That(serialized.FindProperty("crackSegments").arraySize, Is.EqualTo(1));
            Assert.That(serialized.FindProperty("crackSegments").GetArrayElementAtIndex(0).objectReferenceValue,
                Is.SameAs(customCrack));
        }

        [Test]
        public void FirstSetup_OneUndoPreservesOriginalRoots_AndRedoRestoresAllAuthoredComponents()
        {
            var originalRoots = _scene.GetRootGameObjects();
            Build();
            var count = ObjectCount();
            Undo.FlushUndoRecordObjects();
            Undo.PerformUndo();
            Assert.That(At("Environment/Course/IceDanger"), Is.Null);
            Assert.That(At("Gameplay/Hazards/IceDanger"), Is.Null);
            CollectionAssert.AreEquivalent(originalRoots, _scene.GetRootGameObjects());

            Undo.PerformRedo();

            Assert.That(ObjectCount(), Is.EqualTo(count));
            AssertAuthoredGeometry();
            var serialized = new SerializedObject(At("Gameplay/Hazards/IceDanger").GetComponent<LakeIceDanger>());
            var cracks = serialized.FindProperty("crackSegments");
            Assert.That(cracks.arraySize, Is.EqualTo(18));
            for (var i = 0; i < cracks.arraySize; i++)
                Assert.That(cracks.GetArrayElementAtIndex(i).objectReferenceValue, Is.Not.Null);
        }

        void AssertAuthoredGeometry()
        {
            Physics.SyncTransforms();
            var crackRoot = At("Environment/Course/IceDanger/Cracks");
            var cracks = crackRoot.GetComponentsInChildren<LineRenderer>(true);
            Assert.That(cracks, Has.Length.EqualTo(18));
            Assert.That(crackRoot.GetComponentsInChildren<Collider>(true), Is.Empty);
            foreach (var crack in cracks)
            {
                Assert.That(crack.enabled, Is.False);
                Assert.That(crack.useWorldSpace, Is.False);
                Assert.That(crack.positionCount, Is.EqualTo(3));
            }
            var patches = At("Environment/Course/IceDanger/SidePatches").GetComponentsInChildren<Collider>();
            Assert.That(patches, Has.Length.EqualTo(2));
            foreach (var patch in patches)
            {
                Assert.That(patch.enabled && !patch.isTrigger, Is.True);
                Assert.That(patch.bounds.max.x < -2f || patch.bounds.min.x > 12f, Is.True,
                    "Selected side patches must stay clear of the return lane and bank-shot corridor.");
            }
            var deck = At("Environment/Course/IceDanger/RescueWalkway/CollapsingDeck");
            Assert.That(deck, Is.Not.Null);
            Assert.That(deck.GetComponent<Collider>().bounds.min.y, Is.GreaterThan(0.1f),
                "The dropped deck must be a separate elevated route, not a skin over Ground.");
            Assert.That(_scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true))
                .Count(t => t.name == "CollapsingDeck"), Is.EqualTo(1));
        }

        void Build()
        {
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            _build.Invoke(null, new object[] { _scene, _danger, _visual, _visual, _visual, _grip, _slip });
            Undo.CollapseUndoOperations(group);
        }

        GameObject Add(string name, Transform parent = null)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, _scene);
            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }

        GameObject At(string path)
        {
            var parts = path.Split('/');
            var root = _scene.GetRootGameObjects().FirstOrDefault(r => r.name == parts[0]);
            return parts.Length == 1 ? root : root?.transform.Find(string.Join("/", parts.Skip(1)))?.gameObject;
        }

        int ObjectCount() => _scene.GetRootGameObjects().Sum(r => r.GetComponentsInChildren<Transform>(true).Length);
    }
}
