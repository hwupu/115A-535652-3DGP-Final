using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Snow contact scope, authored puff preservation and complete scene Undo/Redo.</summary>
    public class LakeBallSnowSetupTests
    {
        Scene _scene;
        GolfBall _ball;
        LakeSnowLandingConfig _config, _customConfig;
        Material _snow, _particle, _customMaterial;
        PhysicsMaterial _sharedPhysics;
        Collider _hill, _shelf, _tower, _ice, _rim, _parentIce, _trigger, _stone;
        MethodInfo _build;
        int _undoStart;

        [SetUp]
        public void SetUp()
        {
            _scene = EditorSceneManager.NewPreviewScene();
            At("Gameplay/Hazards");
            _config = ScriptableObject.CreateInstance<LakeSnowLandingConfig>();
            _customConfig = ScriptableObject.CreateInstance<LakeSnowLandingConfig>();
            _snow = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/LakeSnowTexture/PowderSnow.mat") ??
                    AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/LakeLandscape/Snow.mat");
            Assert.That(_snow, Is.Not.Null, "Use the scene's already registered snow material; do not create production assets in this test.");
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Universal Render Pipeline/Unlit");
            Assert.That(shader, Is.Not.Null);
            _particle = new Material(shader);
            _customMaterial = new Material(shader);
            _sharedPhysics = new PhysicsMaterial("Shared by ice and snow");
            _hill = SnowBox("Environment/Course/LakeLandscape/SnowHills/WestHill");
            _shelf = SnowBox("Environment/Course/LakeGreybox/IceShelf_01");
            _tower = SnowBox("Environment/Props/LakeGreybox/RescueTower/SnowCap");
            _trigger = SnowBox("Environment/Course/LakeLandscape/SnowHills/TriggerOnly");
            _trigger.isTrigger = true;
            _ice = Box("Environment/Course/Ground");
            _rim = SnowBox("Environment/Boundary/LakeGreybox/Rim_West"); // Old white material is not semantic snow here.
            _stone = Box("Environment/Boundary/LakeGreybox/DirectShotBlocker");
            _parentIce = Box("Environment/Boundary/LakeLandscape/WestCliff");
            SnowRenderer("Environment/Boundary/LakeLandscape/WestCliff/SnowCap"); // Decorative: no direct collider.
            SnowRenderer("Environment/Props/LakeLandscape/Trees/Pine/SnowCap_1");
            foreach (var collider in new[] { _hill, _shelf, _tower, _ice, _rim, _parentIce, _trigger, _stone })
                collider.sharedMaterial = _sharedPhysics;
            var ball = At("Gameplay/Ball");
            ball.SetActive(false);
            _ball = ball.AddComponent<GolfBall>();
            ball.GetComponent<Rigidbody>().mass = 0.19f;
            ball.GetComponent<SphereCollider>().sharedMaterial = _sharedPhysics;
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("Project3DGP.EditorTools.LakeBallSnowLandingMenu"))
                .FirstOrDefault(t => t != null);
            Assert.That(type, Is.Not.Null);
            _build = type.GetMethod("Build", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.That(_build, Is.Not.Null);
            Undo.IncrementCurrentGroup();
            _undoStart = Undo.GetCurrentGroup();
        }

        [TearDown]
        public void TearDown()
        {
            Undo.RevertAllDownToGroup(_undoStart);
            if (_scene.IsValid() && _scene.isLoaded) EditorSceneManager.ClosePreviewScene(_scene);
            foreach (var asset in new Object[] { _config, _customConfig, _particle, _customMaterial, _sharedPhysics })
                Object.DestroyImmediate(asset);
        }

        [Test]
        public void Build_SelectsDirectSolidSnow_AndAuthorsOneManualWorldSpacePuff_WithoutChangingBallPhysics()
        {
            Build();
            var controller = Controller();
            var serialized = new SerializedObject(controller);
            Assert.That(serialized.FindProperty("ball").objectReferenceValue, Is.SameAs(_ball));
            Assert.That(serialized.FindProperty("config").objectReferenceValue, Is.SameAs(_config));
            CollectionAssert.AreEquivalent(new[] { _hill, _shelf, _tower }, Surfaces(serialized));
            foreach (var excluded in new[] { _ice, _rim, _parentIce, _trigger, _stone })
                Assert.That(Surfaces(serialized), Has.No.Member(excluded));
            var puff = serialized.FindProperty("impactPuff").objectReferenceValue as ParticleSystem;
            Assert.That(puff, Is.Not.Null);
            Assert.That(puff.main.simulationSpace, Is.EqualTo(ParticleSystemSimulationSpace.World));
            Assert.That(puff.main.loop, Is.False);
            Assert.That(puff.main.playOnAwake, Is.False);
            Assert.That(puff.main.useUnscaledTime, Is.False);
            Assert.That(puff.emission.enabled, Is.False);
            Assert.That(puff.main.maxParticles, Is.GreaterThanOrEqualTo(24));
            Assert.That(puff.GetComponent<ParticleSystemRenderer>().sharedMaterial, Is.SameAs(_particle));
            Assert.That(_ball.GetComponent<Rigidbody>().mass, Is.EqualTo(0.19f));
            Assert.That(_ball.GetComponent<SphereCollider>().sharedMaterial, Is.SameAs(_sharedPhysics));
            Assert.That(_hill.sharedMaterial, Is.SameAs(_sharedPhysics));
        }

        [Test]
        public void Rerun_PreservesReferencesPopulatedBindingsConfigAndParticleTuning_AndFillsOnlyMissingData()
        {
            Build();
            var controller = Controller();
            var serialized = new SerializedObject(controller);
            var puff = (ParticleSystem)serialized.FindProperty("impactPuff").objectReferenceValue;
            var position = new Vector3(2f, 3f, 4f);
            puff.transform.localPosition = position;
            var main = puff.main;
            main.startSize = 0.333f;
            main.maxParticles = 77;
            puff.GetComponent<ParticleSystemRenderer>().sharedMaterial = _customMaterial;
            serialized.FindProperty("ball").objectReferenceValue = null;
            serialized.FindProperty("config").objectReferenceValue = _customConfig;
            var surfaces = serialized.FindProperty("snowSurfaces");
            surfaces.arraySize = 1;
            surfaces.GetArrayElementAtIndex(0).objectReferenceValue = _stone;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var config = new SerializedObject(_customConfig);
            config.FindProperty("puffCount").intValue = 13;
            config.ApplyModifiedPropertiesWithoutUndo();
            controller.enabled = false;
            var count = ObjectCount();

            Build();

            Assert.That(ObjectCount(), Is.EqualTo(count));
            Assert.That(At("Gameplay/Hazards/SnowLanding").GetComponents<LakeBallSnow>(), Has.Length.EqualTo(1));
            serialized.Update();
            Assert.That(serialized.FindProperty("ball").objectReferenceValue, Is.SameAs(_ball));
            Assert.That(serialized.FindProperty("config").objectReferenceValue, Is.SameAs(_customConfig));
            Assert.That(serialized.FindProperty("impactPuff").objectReferenceValue, Is.SameAs(puff));
            CollectionAssert.AreEqual(new[] { _stone }, Surfaces(serialized));
            Assert.That(controller.enabled, Is.False);
            Assert.That(puff.transform.localPosition, Is.EqualTo(position));
            Assert.That(puff.main.startSize.constant, Is.EqualTo(0.333f));
            Assert.That(puff.main.maxParticles, Is.EqualTo(77));
            Assert.That(puff.GetComponent<ParticleSystemRenderer>().sharedMaterial, Is.SameAs(_customMaterial));
            config.Update();
            Assert.That(config.FindProperty("puffCount").intValue, Is.EqualTo(13));

            surfaces = serialized.FindProperty("snowSurfaces");
            surfaces.arraySize = 0;
            serialized.FindProperty("impactPuff").objectReferenceValue = null;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Build();
            serialized.Update();
            CollectionAssert.AreEquivalent(new[] { _hill, _shelf, _tower }, Surfaces(serialized));
            Assert.That(serialized.FindProperty("impactPuff").objectReferenceValue, Is.SameAs(puff));
            Assert.That(puff.main.maxParticles, Is.EqualTo(77));
        }

        [Test]
        public void FirstBuild_UndoAndRedoRestoreTheCompleteEffectAndReferences_WhileKeepingOriginalObjects()
        {
            var roots = _scene.GetRootGameObjects();
            var count = ObjectCount();
            Build();
            Undo.FlushUndoRecordObjects();
            Undo.PerformUndo();
            Assert.That(_scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<LakeBallSnow>(true)), Is.Empty);
            Assert.That(ObjectCount(), Is.EqualTo(count));
            CollectionAssert.AreEquivalent(roots, _scene.GetRootGameObjects());
            Assert.That(_ball, Is.Not.Null);
            Assert.That(_hill.sharedMaterial, Is.SameAs(_sharedPhysics));

            Undo.PerformRedo();

            var serialized = new SerializedObject(Controller());
            Assert.That(serialized.FindProperty("ball").objectReferenceValue, Is.SameAs(_ball));
            Assert.That(serialized.FindProperty("config").objectReferenceValue, Is.SameAs(_config));
            CollectionAssert.AreEquivalent(new[] { _hill, _shelf, _tower }, Surfaces(serialized));
            var puff = serialized.FindProperty("impactPuff").objectReferenceValue as ParticleSystem;
            Assert.That(puff, Is.Not.Null);
            Assert.That(puff.main.simulationSpace, Is.EqualTo(ParticleSystemSimulationSpace.World));
            Assert.That(puff.main.maxParticles, Is.EqualTo(96));
            Assert.That(puff.GetComponent<ParticleSystemRenderer>().sharedMaterial, Is.SameAs(_particle));
        }

        [Test]
        public void Validation_IsReadOnly_AndReportsOutOfRangeConfiguration()
        {
            Build();
            var validator = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("Project3DGP.EditorTools.ValidateLakeBallSnowLandingMenu"))
                .FirstOrDefault(t => t != null);
            Assert.That(validator, Is.Not.Null);
            var check = validator.GetMethod("Check", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.That(check, Is.Not.Null);
            var valid = (System.Collections.Generic.List<string>)check.Invoke(null, new object[] { _scene });
            Assert.That(valid, Is.Empty, "A newly authored setup should satisfy the read-only validator.");
            var serialized = new SerializedObject(_config);
            serialized.FindProperty("minUpNormal").floatValue = 0.09f;
            serialized.FindProperty("contactTolerance").floatValue = 0.06f;
            serialized.FindProperty("puffCount").intValue = 97;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            var problems = (System.Collections.Generic.List<string>)check.Invoke(null, new object[] { _scene });

            Assert.That(problems.Any(p => p.Contains("Min Up Normal")), Is.True);
            Assert.That(problems.Any(p => p.Contains("Contact Tolerance")), Is.True);
            Assert.That(problems.Any(p => p.Contains("Puff Count")), Is.True);
            serialized.Update();
            Assert.That(serialized.FindProperty("minUpNormal").floatValue, Is.EqualTo(0.09f));
            Assert.That(serialized.FindProperty("contactTolerance").floatValue, Is.EqualTo(0.06f));
            Assert.That(serialized.FindProperty("puffCount").intValue, Is.EqualTo(97));
        }

        LakeBallSnow Controller() => _scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<LakeBallSnow>(true)).Single();
        static Collider[] Surfaces(SerializedObject serialized)
        {
            var surfaces = serialized.FindProperty("snowSurfaces");
            return Enumerable.Range(0, surfaces.arraySize).Select(i => surfaces.GetArrayElementAtIndex(i).objectReferenceValue as Collider).ToArray();
        }
        void Build()
        {
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            _build.Invoke(null, new object[] { _scene, _ball, _config, _particle });
            Undo.CollapseUndoOperations(group);
        }
        Collider SnowBox(string path)
        {
            var renderer = SnowRenderer(path);
            return renderer.gameObject.AddComponent<BoxCollider>();
        }
        MeshRenderer SnowRenderer(string path)
        {
            var go = At(path);
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = _snow;
            return renderer;
        }
        Collider Box(string path) => At(path).AddComponent<BoxCollider>();
        int ObjectCount() => _scene.GetRootGameObjects().Sum(r => r.GetComponentsInChildren<Transform>(true).Length);
        GameObject At(string path)
        {
            GameObject current = null;
            foreach (var name in path.Split('/'))
            {
                var existing = current == null ? _scene.GetRootGameObjects().FirstOrDefault(r => r.name == name) : current.transform.Find(name)?.gameObject;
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
    }
}
