using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>North-basin weather must preserve its sources and human tuning, including after Undo/Redo.</summary>
    public class LakeCourseExpansionWeatherTests
    {
        const string SnowName = "FX_LakeSnowfall_North";
        const string GustName = "FX_LakeIceGusts_North";
        Scene _scene;
        Transform _weather;
        ParticleSystem _sourceSnow, _sourceGust;
        Material _sourceMaterial, _customMaterial;
        MethodInfo _addWeather;
        int _undoStart;
        bool _undoReady;

        [SetUp]
        public void SetUp()
        {
            _undoReady = false;
            _scene = EditorSceneManager.NewPreviewScene();
            var environment = new GameObject("Environment");
            SceneManager.MoveGameObjectToScene(environment, _scene);
            var weather = new GameObject("Weather");
            SceneManager.MoveGameObjectToScene(weather, _scene);
            weather.transform.SetParent(environment.transform, false);
            _weather = weather.transform;
            _weather.SetPositionAndRotation(new Vector3(2f, 0.5f, -3f), Quaternion.Euler(0f, 20f, 0f));
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Unlit/Color");
            Assert.That(shader, Is.Not.Null);
            _sourceMaterial = new Material(shader);
            _customMaterial = new Material(shader);
            _sourceSnow = Source("FX_LakeSnowfall", true);
            _sourceGust = Source("FX_LakeIceGusts", false);
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("Project3DGP.EditorTools.LakeCourseExpansionIntegration"))
                .FirstOrDefault(t => t != null);
            Assert.That(type, Is.Not.Null);
            _addWeather = type.GetMethod("AddWeather", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.That(_addWeather, Is.Not.Null);
            Undo.IncrementCurrentGroup();
            _undoStart = Undo.GetCurrentGroup();
            _undoReady = true;
        }

        [TearDown]
        public void TearDown()
        {
            if (_undoReady) Undo.RevertAllDownToGroup(_undoStart);
            if (_scene.IsValid() && _scene.isLoaded) EditorSceneManager.ClosePreviewScene(_scene);
            Object.DestroyImmediate(_sourceMaterial);
            Object.DestroyImmediate(_customMaterial);
        }

        [Test]
        public void AddsCoverageWithoutEditingSourceEmitters_AndRerunKeepsHumanNorthTuningAndRootPose()
        {
            var count = ObjectCount();
            Assert.That(AddWeather(), Is.EqualTo(2));
            Assert.That(ObjectCount(), Is.EqualTo(count + 2));
            AssertNorthDefaults();
            AssertSourceSettings();
            var snow = North(SnowName);
            var gust = North(GustName);
            snow.transform.localPosition += new Vector3(1f, 2f, 3f);
            var snowMain = snow.main;
            snowMain.startSize = 0.41f;
            snowMain.maxParticles = 73;
            var snowEmission = snow.emission;
            snowEmission.rateOverTime = 13f;
            snow.GetComponent<ParticleSystemRenderer>().sharedMaterial = _customMaterial;
            gust.transform.localPosition += new Vector3(-1f, 0.1f, 2f);
            var gustMain = gust.main;
            gustMain.startLifetime = new ParticleSystem.MinMaxCurve(2f, 3f);
            gustMain.startColor = Color.green;
            _weather.SetPositionAndRotation(new Vector3(-4f, 2f, 7f), Quaternion.Euler(0f, 35f, 0f));
            var snowPosition = snow.transform.position;
            var gustPosition = gust.transform.position;
            var rootPosition = _weather.position;
            var rootRotation = _weather.rotation;

            Assert.That(AddWeather(), Is.Zero);

            Assert.That(ObjectCount(), Is.EqualTo(count + 2));
            Assert.That(_weather.position, Is.EqualTo(rootPosition));
            Assert.That(Quaternion.Angle(_weather.rotation, rootRotation), Is.LessThan(0.001f));
            Assert.That(North(SnowName), Is.SameAs(snow));
            Assert.That(North(GustName), Is.SameAs(gust));
            Assert.That(snow.transform.position, Is.EqualTo(snowPosition));
            Assert.That(gust.transform.position, Is.EqualTo(gustPosition));
            Assert.That(snow.main.startSize.constant, Is.EqualTo(0.41f).Within(0.0001f));
            Assert.That(snow.main.maxParticles, Is.EqualTo(73));
            Assert.That(snow.emission.rateOverTime.constant, Is.EqualTo(13f));
            Assert.That(snow.GetComponent<ParticleSystemRenderer>().sharedMaterial, Is.SameAs(_customMaterial));
            Assert.That(gust.main.startLifetime.constantMin, Is.EqualTo(2f));
            Assert.That(gust.main.startLifetime.constantMax, Is.EqualTo(3f));
            Assert.That(gust.main.startColor.color, Is.EqualTo(Color.green));
            AssertSourceSettings();
        }

        [Test]
        public void OneUndoRemovesOnlyNorthCopies_AndRedoRestoresCompleteConfiguredParticleSystems()
        {
            var count = ObjectCount();
            var rootPosition = _weather.position;
            var rootRotation = _weather.rotation;
            AddWeather();
            Undo.FlushUndoRecordObjects();

            Undo.PerformUndo();

            Assert.That(_weather.Find(SnowName), Is.Null);
            Assert.That(_weather.Find(GustName), Is.Null);
            Assert.That(ObjectCount(), Is.EqualTo(count));
            Assert.That(_weather.position, Is.EqualTo(rootPosition));
            Assert.That(Quaternion.Angle(_weather.rotation, rootRotation), Is.LessThan(0.001f));
            AssertSourceSettings();

            Undo.PerformRedo();

            Assert.That(ObjectCount(), Is.EqualTo(count + 2));
            AssertNorthDefaults();
            AssertSourceSettings();
        }

        void AssertNorthDefaults()
        {
            var snow = North(SnowName);
            var gust = North(GustName);
            Assert.That(snow, Is.Not.Null);
            Assert.That(gust, Is.Not.Null);
            Assert.That(Vector3.Distance(snow.transform.position, new Vector3(0f, 8f, 55f)), Is.LessThan(0.001f));
            Assert.That(Vector3.Distance(gust.transform.position, new Vector3(-39f, 0.5f, 55f)), Is.LessThan(0.001f));
            foreach (var system in new[] { snow, gust })
            {
                Assert.That(Quaternion.Angle(system.transform.rotation, Quaternion.identity), Is.LessThan(0.001f));
                Assert.That(system.main.simulationSpace, Is.EqualTo(ParticleSystemSimulationSpace.World));
                Assert.That(system.main.useUnscaledTime, Is.False);
                Assert.That(system.main.loop && system.main.playOnAwake, Is.True);
                Assert.That(system.GetComponent<ParticleSystemRenderer>().sharedMaterial, Is.SameAs(_sourceMaterial));
            }
            Assert.That(snow.main.maxParticles, Is.EqualTo(2300));
            Assert.That(snow.main.prewarm, Is.True);
            Assert.That(snow.shape.scale, Is.EqualTo(new Vector3(80f, 2f, 60f)));
            Assert.That(snow.emission.rateOverTime.constant, Is.EqualTo(200f));
            Assert.That(snow.main.startLifetime.constantMin, Is.EqualTo(2.3f).Within(0.0001f), "Snow keeps the selected source's lifetime style.");
            Assert.That(snow.main.startColor.color, Is.EqualTo(new Color(1f, 0.25f, 0.9f, 0.5f)));
            Assert.That(gust.main.maxParticles, Is.EqualTo(384));
            Assert.That(gust.main.duration, Is.EqualTo(20f));
            Assert.That(gust.main.startLifetime.constantMin, Is.EqualTo(11f));
            Assert.That(gust.main.startLifetime.constantMax, Is.EqualTo(14f));
            Assert.That(gust.shape.scale, Is.EqualTo(new Vector3(1f, 0.6f, 56f)));
            Assert.That(gust.main.startColor.color, Is.EqualTo(new Color(0.2f, 0.8f, 1f, 0.4f)));
        }

        void AssertSourceSettings()
        {
            Assert.That(_sourceSnow.transform.localPosition, Is.EqualTo(new Vector3(1f, 7f, 2f)));
            Assert.That(_sourceGust.transform.localPosition, Is.EqualTo(new Vector3(-12f, 0.3f, 10f)));
            foreach (var system in new[] { _sourceSnow, _sourceGust })
            {
                Assert.That(system.main.loop, Is.False);
                Assert.That(system.main.playOnAwake, Is.False);
                Assert.That(system.main.useUnscaledTime, Is.True);
                Assert.That(system.main.simulationSpace, Is.EqualTo(ParticleSystemSimulationSpace.Local));
                Assert.That(system.main.prewarm, Is.False);
                Assert.That(system.main.duration, Is.EqualTo(6f));
                Assert.That(system.shape.scale, Is.EqualTo(new Vector3(7f, 3f, 9f)));
                Assert.That(system.GetComponent<ParticleSystemRenderer>().sharedMaterial, Is.SameAs(_sourceMaterial));
            }
            Assert.That(_sourceSnow.main.maxParticles, Is.EqualTo(17));
            Assert.That(_sourceSnow.emission.rateOverTime.constant, Is.EqualTo(37f));
            Assert.That(_sourceSnow.main.startLifetime.constantMin, Is.EqualTo(2.3f).Within(0.0001f));
            Assert.That(_sourceSnow.main.startLifetime.constantMax, Is.EqualTo(4.7f).Within(0.0001f));
            Assert.That(_sourceSnow.main.startColor.color, Is.EqualTo(new Color(1f, 0.25f, 0.9f, 0.5f)));
            Assert.That(_sourceGust.main.maxParticles, Is.EqualTo(19));
            Assert.That(_sourceGust.emission.rateOverTime.constant, Is.EqualTo(7f));
            Assert.That(_sourceGust.main.startLifetime.constantMin, Is.EqualTo(0.2f).Within(0.0001f));
            Assert.That(_sourceGust.main.startLifetime.constantMax, Is.EqualTo(0.7f).Within(0.0001f));
            Assert.That(_sourceGust.main.startColor.color, Is.EqualTo(new Color(0.2f, 0.8f, 1f, 0.4f)));
        }

        ParticleSystem Source(string name, bool snow)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, _scene);
            go.transform.SetParent(_weather, false);
            go.transform.localPosition = snow ? new Vector3(1f, 7f, 2f) : new Vector3(-12f, 0.3f, 10f);
            var particles = go.AddComponent<ParticleSystem>();
            particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.loop = false;
            main.playOnAwake = false;
            main.prewarm = false;
            main.useUnscaledTime = true;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.duration = 6f;
            main.maxParticles = snow ? 17 : 19;
            main.startLifetime = snow ? new ParticleSystem.MinMaxCurve(2.3f, 4.7f) : new ParticleSystem.MinMaxCurve(0.2f, 0.7f);
            main.startColor = snow ? new Color(1f, 0.25f, 0.9f, 0.5f) : new Color(0.2f, 0.8f, 1f, 0.4f);
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(7f, 3f, 9f);
            var emission = particles.emission;
            emission.rateOverTime = snow ? 37f : 7f;
            particles.GetComponent<ParticleSystemRenderer>().sharedMaterial = _sourceMaterial;
            return particles;
        }

        ParticleSystem North(string name) => _weather.Find(name)?.GetComponent<ParticleSystem>();

        int AddWeather()
        {
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            var changes = (int)_addWeather.Invoke(null, new object[] { _scene });
            Undo.CollapseUndoOperations(group);
            return changes;
        }

        int ObjectCount() => _scene.GetRootGameObjects().Sum(r => r.GetComponentsInChildren<Transform>(true).Length);
    }
}
