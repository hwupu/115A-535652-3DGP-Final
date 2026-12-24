using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Expansion repairs append new physics scope without replacing a human's existing bindings.</summary>
    public class LakeCourseExpansionIntegrationTests
    {
        Scene _scene;
        GameObject _root;
        LakeCourseExpansion _layout;
        LakePlayerIceMotion _motion;
        LakeBallSnow _snow;
        LakeIceDanger _danger;
        CharacterSurfaceProfile _ice, _critical, _custom;
        LakeSnowLandingConfig _snowConfig;
        PhysicsMaterial _criticalMaterial, _customMaterial;
        Collider _oldIce, _oldCustomIce, _oldSnow, _customSnow, _oldDanger, _customDanger;
        Collider _newIce, _newSnow, _newCritical, _criticalOnly;
        MethodInfo _bind;
        int _undoStart;

        [SetUp]
        public void SetUp()
        {
            _scene = EditorSceneManager.NewPreviewScene();
            _root = new GameObject("Inactive expansion integration fixture");
            SceneManager.MoveGameObjectToScene(_root, _scene);
            _root.SetActive(false);
            _layout = Child("Authored expansion data").AddComponent<LakeCourseExpansion>();
            _motion = Child("Existing player surface response").AddComponent<LakePlayerIceMotion>();
            _snow = Child("Existing ball snow response").AddComponent<LakeBallSnow>();
            _danger = Child("Existing ice escalation").AddComponent<LakeIceDanger>();
            _ice = ScriptableObject.CreateInstance<CharacterSurfaceProfile>();
            _critical = ScriptableObject.CreateInstance<CharacterSurfaceProfile>();
            _custom = ScriptableObject.CreateInstance<CharacterSurfaceProfile>();
            _snowConfig = ScriptableObject.CreateInstance<LakeSnowLandingConfig>();
            _criticalMaterial = new PhysicsMaterial("Actual Critical identity");
            _customMaterial = new PhysicsMaterial("Human-selected alternate material");
            _oldIce = Surface("Existing ice");
            _oldCustomIce = Surface("Existing custom walking surface");
            _oldSnow = Surface("Existing snow");
            _customSnow = Surface("Existing custom snow");
            _oldDanger = Surface("Existing danger patch");
            _customDanger = Surface("Existing custom danger patch");
            _newIce = Surface("New northern floor");
            _newSnow = Surface("New snow trap");
            _newCritical = Surface("New Critical apron");
            _criticalOnly = Surface("Critical-only source binding");
            SetBindings(new[]
            {
                new CharacterSurfaceMotion.Surface { surface = _oldIce, profile = _custom,
                    overrideMaterial = _customMaterial, overrideProfile = _custom },
                new CharacterSurfaceMotion.Surface { surface = _oldCustomIce, profile = _custom },
            });
            SetObjects(_layout, "iceSurfaces", _oldIce, _newIce, _newCritical, _newIce);
            SetObjects(_layout, "snowSurfaces", _oldSnow, _newSnow, _newSnow);
            SetObjects(_layout, "criticalSurfaces", _newCritical, _criticalOnly, _newCritical);
            SetObjects(_snow, "snowSurfaces", _oldSnow, _customSnow);
            SetObjects(_danger, "slipperySurfaces", _oldDanger, _customDanger);
            var motion = new SerializedObject(_motion);
            motion.FindProperty("groundLayers").intValue = 1 << 9;
            motion.ApplyModifiedPropertiesWithoutUndo();
            var snow = new SerializedObject(_snow);
            snow.FindProperty("config").objectReferenceValue = _snowConfig;
            snow.ApplyModifiedPropertiesWithoutUndo();
            var danger = new SerializedObject(_danger);
            danger.FindProperty("criticalSurface").objectReferenceValue = _criticalMaterial;
            danger.FindProperty("crackSpreadSeconds").floatValue = 7.75f;
            danger.ApplyModifiedPropertiesWithoutUndo();
            var config = new SerializedObject(_snowConfig);
            config.FindProperty("puffCount").intValue = 13;
            config.ApplyModifiedPropertiesWithoutUndo();
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("Project3DGP.EditorTools.LakeCourseExpansionIntegration"))
                .FirstOrDefault(t => t != null);
            Assert.That(type, Is.Not.Null);
            _bind = type.GetMethod("BindPhysics", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.That(_bind, Is.Not.Null);
            Undo.IncrementCurrentGroup();
            _undoStart = Undo.GetCurrentGroup();
        }

        [TearDown]
        public void TearDown()
        {
            Undo.RevertAllDownToGroup(_undoStart);
            if (_scene.IsValid() && _scene.isLoaded) EditorSceneManager.ClosePreviewScene(_scene);
            foreach (var asset in new Object[] { _ice, _critical, _custom, _snowConfig, _criticalMaterial, _customMaterial })
                Object.DestroyImmediate(asset);
        }

        [Test]
        public void AppendsNormalCriticalAndSnowScope_WhilePreservingEveryExistingEntryAndSetting()
        {
            Assert.That(Bind(), Is.GreaterThan(0));

            AssertCompleteScope();
            AssertOriginalTuning();
            AssertBinding(_oldIce, _custom, _customMaterial, _custom);
            AssertBinding(_oldCustomIce, _custom, null, null);
            AssertBinding(_newIce, _ice, null, null);
            AssertBinding(_newCritical, _ice, _criticalMaterial, _critical);
            AssertBinding(_criticalOnly, _ice, _criticalMaterial, _critical);
        }

        [Test]
        public void RerunDoesNotDuplicateBindings_OrResetAHumansNewSurfaceResponse()
        {
            Bind();
            var serialized = new SerializedObject(_motion);
            var entries = serialized.FindProperty("surfaces");
            var entry = Enumerable.Range(0, entries.arraySize).Select(entries.GetArrayElementAtIndex)
                .Single(p => p.FindPropertyRelative("surface").objectReferenceValue == _newCritical);
            entry.FindPropertyRelative("profile").objectReferenceValue = _custom;
            entry.FindPropertyRelative("overrideMaterial").objectReferenceValue = _customMaterial;
            entry.FindPropertyRelative("overrideProfile").objectReferenceValue = _custom;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var objects = ObjectCount();

            Assert.That(Bind(), Is.Zero);

            Assert.That(ObjectCount(), Is.EqualTo(objects));
            AssertCompleteScope();
            AssertBinding(_newCritical, _custom, _customMaterial, _custom);
            AssertOriginalTuning();
        }

        [Test]
        public void OneUndoRemovesOnlyAppendedScope_AndRedoRestoresTheCompleteCriticalAndSnowBindings()
        {
            var objects = ObjectCount();
            Bind();
            Undo.FlushUndoRecordObjects();

            Undo.PerformUndo();

            CollectionAssert.AreEqual(new[] { _oldIce, _oldCustomIce }, PlayerSurfaces());
            CollectionAssert.AreEqual(new[] { _oldSnow, _customSnow }, Colliders(_snow, "snowSurfaces"));
            CollectionAssert.AreEqual(new[] { _oldDanger, _customDanger }, Colliders(_danger, "slipperySurfaces"));
            AssertOriginalTuning();
            Assert.That(ObjectCount(), Is.EqualTo(objects));

            Undo.PerformRedo();

            AssertCompleteScope();
            AssertBinding(_criticalOnly, _ice, _criticalMaterial, _critical);
            AssertBinding(_oldIce, _custom, _customMaterial, _custom);
            AssertOriginalTuning();
            Assert.That(ObjectCount(), Is.EqualTo(objects));
        }

        void AssertCompleteScope()
        {
            CollectionAssert.AreEqual(new[] { _oldIce, _oldCustomIce, _newIce, _newCritical, _criticalOnly }, PlayerSurfaces());
            CollectionAssert.AreEqual(new[] { _oldSnow, _customSnow, _newSnow }, Colliders(_snow, "snowSurfaces"));
            CollectionAssert.AreEqual(new[] { _oldDanger, _customDanger, _newCritical, _criticalOnly }, Colliders(_danger, "slipperySurfaces"));
        }

        void AssertOriginalTuning()
        {
            Assert.That(new SerializedObject(_motion).FindProperty("groundLayers").intValue, Is.EqualTo(1 << 9));
            Assert.That(new SerializedObject(_snow).FindProperty("config").objectReferenceValue, Is.SameAs(_snowConfig));
            Assert.That(new SerializedObject(_snowConfig).FindProperty("puffCount").intValue, Is.EqualTo(13));
            Assert.That(new SerializedObject(_danger).FindProperty("crackSpreadSeconds").floatValue, Is.EqualTo(7.75f));
            Assert.That(new SerializedObject(_danger).FindProperty("criticalSurface").objectReferenceValue, Is.SameAs(_criticalMaterial));
        }

        void AssertBinding(Collider surface, CharacterSurfaceProfile profile, PhysicsMaterial material, CharacterSurfaceProfile alternate)
        {
            var entries = new SerializedObject(_motion).FindProperty("surfaces");
            var matches = Enumerable.Range(0, entries.arraySize).Select(entries.GetArrayElementAtIndex)
                .Where(p => p.FindPropertyRelative("surface").objectReferenceValue == surface).ToArray();
            Assert.That(matches, Has.Length.EqualTo(1), "Each collider should have exactly one player response.");
            Assert.That(matches[0].FindPropertyRelative("profile").objectReferenceValue, Is.SameAs(profile));
            Assert.That(matches[0].FindPropertyRelative("overrideMaterial").objectReferenceValue, Is.SameAs(material));
            Assert.That(matches[0].FindPropertyRelative("overrideProfile").objectReferenceValue, Is.SameAs(alternate));
        }

        Collider[] PlayerSurfaces()
        {
            var entries = new SerializedObject(_motion).FindProperty("surfaces");
            return Enumerable.Range(0, entries.arraySize).Select(i => entries.GetArrayElementAtIndex(i)
                .FindPropertyRelative("surface").objectReferenceValue as Collider).ToArray();
        }

        static Collider[] Colliders(Object owner, string field)
        {
            var entries = new SerializedObject(owner).FindProperty(field);
            return Enumerable.Range(0, entries.arraySize).Select(i => entries.GetArrayElementAtIndex(i).objectReferenceValue as Collider).ToArray();
        }

        void SetBindings(CharacterSurfaceMotion.Surface[] bindings)
        {
            var serialized = new SerializedObject(_motion);
            var entries = serialized.FindProperty("surfaces");
            entries.arraySize = bindings.Length;
            for (var i = 0; i < bindings.Length; i++)
            {
                var entry = entries.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("surface").objectReferenceValue = bindings[i].surface;
                entry.FindPropertyRelative("profile").objectReferenceValue = bindings[i].profile;
                entry.FindPropertyRelative("overrideMaterial").objectReferenceValue = bindings[i].overrideMaterial;
                entry.FindPropertyRelative("overrideProfile").objectReferenceValue = bindings[i].overrideProfile;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetObjects(Object owner, string field, params Object[] values)
        {
            var serialized = new SerializedObject(owner);
            var entries = serialized.FindProperty(field);
            entries.arraySize = values.Length;
            for (var i = 0; i < values.Length; i++) entries.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        int Bind()
        {
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            var changed = (int)_bind.Invoke(null, new object[] { _scene, _layout, _ice, _critical, _criticalMaterial });
            Undo.CollapseUndoOperations(group);
            return changed;
        }

        GameObject Child(string name)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, _scene);
            go.transform.SetParent(_root.transform, false);
            return go;
        }

        Collider Surface(string name) => Child(name).AddComponent<BoxCollider>();
        int ObjectCount() => _scene.GetRootGameObjects().Sum(r => r.GetComponentsInChildren<Transform>(true).Length);
    }
}
