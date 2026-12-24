using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Authored player-surface selection, preservation and Undo; no production asset writes.</summary>
    public class LakePlayerIceSetupTests
    {
        Scene _scene;
        CharacterWalker _walker;
        CameraRig _camera;
        PlayerModeController _modes;
        CharacterSurfaceProfile _ice, _critical, _custom;
        PhysicsMaterial _criticalMaterial, _sharedIceMaterial;
        Collider _ground, _west, _east, _deck, _bank, _rim, _snow, _stone, _trigger;
        MethodInfo _build;
        int _undoStart;

        [SetUp]
        public void SetUp()
        {
            _scene = EditorSceneManager.NewPreviewScene();
            _ice = ScriptableObject.CreateInstance<CharacterSurfaceProfile>();
            _critical = ScriptableObject.CreateInstance<CharacterSurfaceProfile>();
            _custom = ScriptableObject.CreateInstance<CharacterSurfaceProfile>();
            _criticalMaterial = new PhysicsMaterial("Critical test identity");
            _sharedIceMaterial = new PhysicsMaterial("Shared by ice and snow");

            _ground = Box("Environment/Course/Ground");
            _west = Box("Environment/Course/IceDanger/SidePatches/WestMarkedIce");
            _east = Box("Environment/Course/IceDanger/SidePatches/EastMarkedIce");
            _deck = Box("Environment/Course/IceDanger/RescueWalkway/CollapsingDeck");
            _bank = Box("Environment/Boundary/LakeGreybox/BankWall");
            _rim = Box("Environment/Boundary/LakeGreybox/Rim_West");
            _snow = Box("Environment/Course/LakeGreybox/IceShelf_01");
            _stone = Box("Environment/Boundary/LakeGreybox/DirectShotBlocker");
            _trigger = Box("Environment/Course/IceDanger/SidePatches/TriggerOnly");
            _trigger.isTrigger = true;
            Box("Environment/Course/LakeGreybox/IceVisual");
            Box("Environment/Course/LakeLandscape/SnowHills/WestSnowHill");
            Box("Environment/Boundary/LakeLandscape/IceColumns/West_01");
            foreach (var surface in new[] { _ground, _west, _east, _deck, _bank, _rim, _snow, _stone })
                surface.sharedMaterial = _sharedIceMaterial;

            var avatar = At("Gameplay/Player");
            avatar.SetActive(false);
            avatar.AddComponent<CharacterController>();
            _walker = avatar.AddComponent<CharacterWalker>();
            var camera = At("Cameras/CameraRig");
            camera.SetActive(false);
            _camera = camera.AddComponent<CameraRig>();
            var modes = At("Systems/PlayerModes");
            modes.SetActive(false);
            _modes = modes.AddComponent<PlayerModeController>();

            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("Project3DGP.EditorTools.LakePlayerIceMotionMenu"))
                .FirstOrDefault(t => t != null);
            Assert.That(type, Is.Not.Null);
            _build = type.GetMethod("Build", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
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
            foreach (var asset in new Object[] { _ice, _critical, _custom, _criticalMaterial, _sharedIceMaterial })
                Object.DestroyImmediate(asset);
        }

        [Test]
        public void Build_ExplicitlyMarksIce_ExcludesSnowStoneAndTriggers_AndLimitsCriticalToSidePatches()
        {
            Build();
            var motion = _walker.GetComponent<LakePlayerIceMotion>();
            Assert.That(motion, Is.Not.Null);
            var serialized = new SerializedObject(motion);
            Assert.That(serialized.FindProperty("playerModes").objectReferenceValue, Is.SameAs(_modes));
            Assert.That(serialized.FindProperty("cameraRig").objectReferenceValue, Is.SameAs(_camera));
            var bindings = serialized.FindProperty("surfaces");
            var expected = new[] { _ground, _west, _east, _deck, _bank, _rim };
            var actual = new List<Collider>();
            for (var i = 0; i < bindings.arraySize; i++)
            {
                var binding = bindings.GetArrayElementAtIndex(i);
                var collider = binding.FindPropertyRelative("surface").objectReferenceValue as Collider;
                actual.Add(collider);
                Assert.That(binding.FindPropertyRelative("profile").objectReferenceValue, Is.SameAs(_ice));
                var critical = collider == _west || collider == _east;
                Assert.That(binding.FindPropertyRelative("overrideMaterial").objectReferenceValue,
                    critical ? Is.SameAs(_criticalMaterial) : Is.Null);
                Assert.That(binding.FindPropertyRelative("overrideProfile").objectReferenceValue,
                    critical ? Is.SameAs(_critical) : Is.Null);
            }
            CollectionAssert.AreEquivalent(expected, actual);
            Assert.That(actual, Has.No.Member(_snow));
            Assert.That(actual, Has.No.Member(_stone));
            Assert.That(actual, Has.No.Member(_trigger));
            Assert.That(_snow.sharedMaterial, Is.SameAs(_sharedIceMaterial), "Selection must not rewrite shared snow physics.");
        }

        [Test]
        public void Rerun_KeepsCustomBindingsLayersTuningTransformAndPhysics_WhileFillingMissingReferences()
        {
            Build();
            var motion = _walker.GetComponent<LakePlayerIceMotion>();
            var position = new Vector3(4f, 0.6f, 2f);
            _walker.transform.position = position;
            var serialized = new SerializedObject(motion);
            serialized.FindProperty("playerModes").objectReferenceValue = null;
            serialized.FindProperty("cameraRig").objectReferenceValue = null;
            serialized.FindProperty("groundLayers").intValue = 1 << 9;
            var bindings = serialized.FindProperty("surfaces");
            bindings.arraySize = 1;
            var binding = bindings.GetArrayElementAtIndex(0);
            binding.FindPropertyRelative("surface").objectReferenceValue = _stone;
            binding.FindPropertyRelative("profile").objectReferenceValue = _custom;
            binding.FindPropertyRelative("overrideMaterial").objectReferenceValue = _sharedIceMaterial;
            binding.FindPropertyRelative("overrideProfile").objectReferenceValue = _custom;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var profile = new SerializedObject(_ice);
            profile.FindProperty("braking").floatValue = 7.75f;
            profile.ApplyModifiedPropertiesWithoutUndo();
            motion.enabled = false;
            var objects = ObjectCount();

            Build();

            Assert.That(ObjectCount(), Is.EqualTo(objects));
            Assert.That(_walker.GetComponents<CharacterSurfaceMotion>(), Has.Length.EqualTo(1));
            Assert.That(_walker.transform.position, Is.EqualTo(position));
            Assert.That(motion.enabled, Is.False);
            Assert.That(_stone.sharedMaterial, Is.SameAs(_sharedIceMaterial));
            serialized.Update();
            Assert.That(serialized.FindProperty("groundLayers").intValue, Is.EqualTo(1 << 9));
            Assert.That(serialized.FindProperty("playerModes").objectReferenceValue, Is.SameAs(_modes));
            Assert.That(serialized.FindProperty("cameraRig").objectReferenceValue, Is.SameAs(_camera));
            bindings = serialized.FindProperty("surfaces");
            Assert.That(bindings.arraySize, Is.EqualTo(1));
            binding = bindings.GetArrayElementAtIndex(0);
            Assert.That(binding.FindPropertyRelative("surface").objectReferenceValue, Is.SameAs(_stone));
            Assert.That(binding.FindPropertyRelative("profile").objectReferenceValue, Is.SameAs(_custom));
            Assert.That(binding.FindPropertyRelative("overrideMaterial").objectReferenceValue, Is.SameAs(_sharedIceMaterial));
            Assert.That(binding.FindPropertyRelative("overrideProfile").objectReferenceValue, Is.SameAs(_custom));
            profile.Update();
            Assert.That(profile.FindProperty("braking").floatValue, Is.EqualTo(7.75f));

            bindings.arraySize = 0;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Build();
            serialized.Update();
            Assert.That(serialized.FindProperty("surfaces").arraySize, Is.EqualTo(6), "An empty list is the only automatic population case.");
        }

        [Test]
        public void FirstBuild_OneUndoKeepsOriginalScene_AndRedoRestoresCompleteWiring()
        {
            var roots = _scene.GetRootGameObjects();
            var objects = ObjectCount();
            Build();
            Undo.FlushUndoRecordObjects();
            Undo.PerformUndo();
            Assert.That(_walker.GetComponent<LakePlayerIceMotion>(), Is.Null);
            Assert.That(_walker.GetComponent<CharacterController>(), Is.Not.Null);
            Assert.That(ObjectCount(), Is.EqualTo(objects));
            CollectionAssert.AreEquivalent(roots, _scene.GetRootGameObjects());

            Undo.PerformRedo();

            var motion = _walker.GetComponent<LakePlayerIceMotion>();
            Assert.That(motion, Is.Not.Null);
            var serialized = new SerializedObject(motion);
            Assert.That(serialized.FindProperty("surfaces").arraySize, Is.EqualTo(6));
            Assert.That(serialized.FindProperty("playerModes").objectReferenceValue, Is.SameAs(_modes));
            Assert.That(serialized.FindProperty("cameraRig").objectReferenceValue, Is.SameAs(_camera));
            Assert.That(_ground.sharedMaterial, Is.SameAs(_sharedIceMaterial));
        }

        void Build()
        {
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            _build.Invoke(null, new object[] { _scene, _ice, _critical, _criticalMaterial });
            Undo.CollapseUndoOperations(group);
        }

        Collider Box(string path) => At(path).AddComponent<BoxCollider>();

        GameObject At(string path)
        {
            GameObject current = null;
            foreach (var name in path.Split('/'))
            {
                var existing = current == null ? _scene.GetRootGameObjects().FirstOrDefault(r => r.name == name) :
                    current.transform.Find(name)?.gameObject;
                if (existing == null)
                {
                    existing = new GameObject(name);
                    SceneManager.MoveGameObjectToScene(existing, _scene);
                    if (current != null) existing.transform.SetParent(current.transform, false);
                }
                current = existing;
            }
            return current;
        }

        int ObjectCount() => _scene.GetRootGameObjects().Sum(r => r.GetComponentsInChildren<Transform>(true).Length);
    }
}
