using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Lake;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Real GolfBall contacts, normal shot completion and replayable snow catches; scratch objects only.</summary>
    public class LakeBallSnowTests
    {
        static readonly Vector3 Origin = new(1200f, 0f, 1200f);
        GameObject _root;
        Collider _snow;
        GolfBall _ball;
        Rigidbody _body;
        LakeBallSnow _landing;
        LakeSnowLandingConfig _config;
        ParticleSystem _puff;
        float _previousScale, _previousCapture, _previousFixed;
        int _restEvents;

        [SetUp]
        public void SetUp()
        {
            _restEvents = 0; // NUnit reuses the fixture instance across individual shots/tests.
            _previousScale = Time.timeScale;
            _previousCapture = Time.captureDeltaTime;
            _previousFixed = Time.fixedDeltaTime;
            Time.timeScale = 1f;
            Time.captureDeltaTime = 1f / 60f;
            Time.fixedDeltaTime = 0.02f;
            _root = new GameObject("Lake snow landing test (scratch only)");
            _root.SetActive(false);
            _root.transform.position = Origin;
            _snow = Box("Solid snow", new Vector3(0f, -0.5f, 0f), new Vector3(20f, 1f, 20f));

            var ballObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ballObject.name = "Actual GolfBall";
            ballObject.transform.SetParent(_root.transform, false);
            ballObject.transform.localPosition = new Vector3(0f, 2f, 0f);
            ballObject.transform.localScale = Vector3.one * 0.2f;
            _body = ballObject.AddComponent<Rigidbody>();
            _body.mass = 0.1f;
#if UNITY_EDITOR
            var actualBallMaterial = UnityEditor.AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(
                "Assets/_Project/Prefabs/Shared/Ball.physicMaterial");
            Assert.That(actualBallMaterial, Is.Not.Null, "Exercise the production ball's friction and restitution.");
            ballObject.GetComponent<SphereCollider>().sharedMaterial = actualBallMaterial;
#endif
            _ball = ballObject.AddComponent<GolfBall>();
            _ball.CameToRest += () => _restEvents++;

            var effectObject = Child("Authored reusable snow puff");
            _puff = effectObject.AddComponent<ParticleSystem>();
            _puff.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = _puff.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 10f;
            main.startSpeed = 0f;
            main.maxParticles = 256;
            var emission = _puff.emission;
            emission.enabled = false;
            var shape = _puff.shape;
            shape.enabled = false;

            _config = ScriptableObject.CreateInstance<LakeSnowLandingConfig>();
            Set(_config, "minUpNormal", 0.65f);
            Set(_config, "puffCount", 24);
            Set(_config, "contactTolerance", 0.015f);
            _landing = Child("Authored Lake snow controller").AddComponent<LakeBallSnow>();
            Set(_landing, "ball", _ball);
            Set(_landing, "config", _config);
            Set(_landing, "snowSurfaces", new[] { _snow });
            Set(_landing, "impactPuff", _puff);
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = _previousScale;
            Time.captureDeltaTime = _previousCapture;
            Time.fixedDeltaTime = _previousFixed;
            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_config);
            Physics.SyncTransforms();
        }

        [UnityTest]
        public IEnumerator FallingOntoSnow_CatchesWithoutRolling_AndUsesNormalRestOnce()
        {
            Activate();
            yield return new WaitForFixedUpdate();
            _ball.Hit(new Vector3(2f, -1f, 0f));
            yield return Until(() => _landing.CatchCount == 1, 2f, "The actual downward collision should catch the ball.");
            var caughtPosition = _body.position;
            Assert.That(_body.linearVelocity.sqrMagnitude, Is.LessThan(0.001f));
            Assert.That(_body.angularVelocity.sqrMagnitude, Is.LessThan(0.001f));
            Assert.That(_puff.particleCount, Is.EqualTo(24), "One accepted catch emits one authored burst.");

            yield return Until(() => _ball.IsAtRest, 1f, "The normal RestDetector must complete this shot.");
            yield return Steps(0.3f);
            Assert.That(Vector3.Distance(_body.position, caughtPosition), Is.LessThan(0.025f));
            Assert.That(_restEvents, Is.EqualTo(1));
            Assert.That(_ball.LastStopTimedOut, Is.False);
            Assert.That(_body.isKinematic, Is.True, "GolfBall owns the eventual kinematic rest state.");
            Assert.That(_landing.CatchCount, Is.EqualTo(1));
            Assert.That(_puff.particleCount, Is.EqualTo(24), "Persistent resting contact must not repeat puffs.");
            Assert.That(Mathf.Abs(_puff.transform.position.y - Origin.y), Is.LessThan(0.06f),
                "The reused emitter belongs at the snow contact, rather than the ball centre.");
        }

        [UnityTest]
        public IEnumerator ASlopedSnowLanding_StopsSpinAndDoesNotDriftDownhill()
        {
            _snow.transform.localRotation = Quaternion.Euler(0f, 0f, 30f);
            var normal = _snow.transform.up;
            var top = _snow.transform.TransformPoint(Vector3.up * 0.5f);
            _ball.transform.position = top + normal * 1.5f;
            Activate();
            yield return new WaitForFixedUpdate();
            _ball.Hit(-normal * 3f + _snow.transform.right);
            _body.angularVelocity = Vector3.forward * 12f;
            yield return Until(() => _landing.CatchCount == 1, 2f, "The upward slope contact must count as snow.");
            var caught = _body.position;
            yield return Until(() => _ball.IsAtRest, 1f, "Snow on a slope must complete without waiting for timeout.");
            Assert.That(Vector3.Distance(_body.position, caught), Is.LessThan(0.025f));
            Assert.That(_body.angularVelocity.sqrMagnitude, Is.LessThan(0.001f));
            Assert.That(_restEvents, Is.EqualTo(1));
            Assert.That(_ball.LastStopTimedOut, Is.False);
            Assert.That(Vector3.Dot(_puff.transform.forward, normal), Is.GreaterThan(0.9f),
                "A snow burst should emerge along the contact normal.");
        }

        [UnityTest]
        public IEnumerator RollingFromIceOntoSnow_IsCaughtAtTheNewSupport()
        {
            Box("Unmapped ice approach", new Vector3(-12.5f, -0.5f, 0f), new Vector3(5f, 1f, 10f));
            _ball.transform.localPosition = new Vector3(-11f, 0.105f, 0f);
            Activate();
            yield return new WaitForFixedUpdate();
            _ball.Hit(Vector3.right * 5f);
            yield return Until(() => _landing.CatchCount == 1, 2f, "Entering a new snow support while rolling should catch.");
            Assert.That(_body.position.x - Origin.x, Is.InRange(-10.3f, -9.4f));
            yield return Until(() => _ball.IsAtRest, 1f, "A roll-in catch should end through the usual rest event.");
            Assert.That(_restEvents, Is.EqualTo(1));
            Assert.That(_puff.particleCount, Is.EqualTo(24));
        }

        [UnityTest]
        public IEnumerator AnUnmappedIceSupport_DoesNotReceiveSnowPhysicsOrParticles()
        {
            var distantSnow = Box("Different snow patch", new Vector3(30f, -0.5f, 0f), new Vector3(4f, 1f, 4f));
            Set(_landing, "snowSurfaces", new[] { distantSnow });
            _ball.transform.localPosition = new Vector3(0f, 0.105f, 0f);
            Activate();
            yield return new WaitForFixedUpdate();
            _ball.Hit(Vector3.right * 5f);
            var start = _body.position;
            yield return Steps(0.35f);
            Assert.That(_body.position.x - start.x, Is.GreaterThan(0.8f));
            Assert.That(_landing.CatchCount, Is.Zero);
            Assert.That(_puff.particleCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator AVerticalSnowFace_DoesNotCatchASideImpact()
        {
            _snow.gameObject.SetActive(false);
            var wall = Box("Snow wall side", new Vector3(3f, 1f, 0f), new Vector3(0.2f, 3f, 6f));
            Set(_landing, "snowSurfaces", new[] { wall });
            _ball.transform.localPosition = Vector3.up;
            Activate();
            yield return new WaitForFixedUpdate();
            _body.useGravity = false;
            _ball.Hit(Vector3.right * 6f);
            yield return Steps(0.65f);
            Assert.That(_body.position.x - Origin.x, Is.InRange(2.5f, 3.1f), "The real wall must have blocked this shot.");
            Assert.That(_landing.CatchCount, Is.Zero, "Snow catching needs an upward-facing support, not a wall hit.");
            Assert.That(_puff.particleCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator AThinUnmappedCover_MasksTheSnowImmediatelyBelowIt()
        {
            // Within contactTolerance: identity of the nearest solid support must win over an underlying mapping.
            Box("Thin stone cover", new Vector3(0f, 0.005f, 0f), new Vector3(20f, 0.01f, 20f));
            Activate();
            yield return new WaitForFixedUpdate();
            _ball.Hit(new Vector3(3f, -1f, 0f));
            yield return Steps(0.9f);
            Assert.That(_body.position.y - Origin.y, Is.InRange(0.08f, 0.2f), "The ball should have landed on the cover.");
            Assert.That(_landing.CatchCount, Is.Zero, "Do not look through stone to catch on mapped snow underneath.");
            Assert.That(_puff.particleCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator TheNextRollingShot_CanMoveAcrossItsInitialSnowWithoutBeingCaughtAgain()
        {
            Activate();
            yield return InitialCatchAndRest();
            var start = _body.position;
            _ball.Hit(Vector3.right * 5f);
            yield return Steps(0.3f);
            Assert.That(_body.position.x - start.x, Is.GreaterThan(0.8f), "A new shot must be able to escape its starting snow.");
            Assert.That(_landing.CatchCount, Is.EqualTo(1));
            Assert.That(_puff.particleCount, Is.EqualTo(24));
            Assert.That(_ball.IsAtRest, Is.False);
        }

        [UnityTest]
        public IEnumerator ALoftedNextShot_ClearsSnow_AndCanBeCaughtOnTheSamePatchAgain()
        {
            Activate();
            yield return InitialCatchAndRest();
            var start = _body.position;
            _ball.Hit(new Vector3(2f, 6f, 0f));
            yield return Steps(0.12f);
            Assert.That(_body.position.y - start.y, Is.GreaterThan(0.3f));
            Assert.That(_landing.CatchCount, Is.EqualTo(1), "The initial outgoing contact must not catch the new shot.");
            yield return Until(() => _landing.CatchCount == 2, 2f, "Clearing a support must rearm a landing on that same snow.");
            yield return Until(() => _ball.IsAtRest, 1f, "The second catch must complete normally too.");
            Assert.That(_restEvents, Is.EqualTo(2));
            Assert.That(_puff.particleCount, Is.EqualTo(48));
            Assert.That(_ball.LastStopTimedOut, Is.False);
        }

        [UnityTest]
        public IEnumerator EnablingDuringPersistentSnowContact_CatchesOnce_AndPauseFreezesTheCatch()
        {
            _landing.enabled = false;
            _ball.transform.localPosition = new Vector3(0f, 0.105f, 0f);
            Activate();
            yield return new WaitForFixedUpdate();
            _ball.Hit(Vector3.right * 4f);
            yield return Steps(0.15f);
            Assert.That(_landing.CatchCount, Is.Zero);
            _landing.enabled = true;
            yield return Until(() => _landing.CatchCount == 1, 0.3f,
                "The support probe should handle existing contact without waiting for a new collision-enter event.");
            Time.timeScale = 0f;
            var paused = _body.position;
            for (var frame = 0; frame < 5; frame++) yield return null;
            Assert.That(Vector3.Distance(_body.position, paused), Is.LessThan(0.001f));
            Assert.That(_ball.IsAtRest, Is.False, "Paused fixed time cannot complete the rest interval.");
            Assert.That(_landing.CatchCount, Is.EqualTo(1));
            Time.timeScale = 1f;
            yield return Until(() => _ball.IsAtRest, 1f, "Resuming should finish the same shot.");
            Assert.That(_restEvents, Is.EqualTo(1));
            Assert.That(_puff.particleCount, Is.EqualTo(24));
        }

        [UnityTest]
        public IEnumerator ScriptedFlight_ContinuesToBypassPhysicalSnowCatches()
        {
            Activate();
            yield return new WaitForFixedUpdate();
            var target = Origin + new Vector3(2f, 0.1f, 0f);
            _ball.FlyTo(target, 0f, 0.6f, 0.4f);
            yield return Until(() => _ball.IsAtRest, 1.5f, "The real scripted flight must finish itself.");
            Assert.That(Vector3.Distance(_body.position, target), Is.LessThan(0.01f));
            Assert.That(_landing.CatchCount, Is.Zero);
            Assert.That(_puff.particleCount, Is.Zero);
            Assert.That(_restEvents, Is.EqualTo(1));
        }

        IEnumerator InitialCatchAndRest()
        {
            yield return new WaitForFixedUpdate();
            _ball.Hit(Vector3.down);
            yield return Until(() => _landing.CatchCount == 1, 2f, "Initial test landing should catch.");
            yield return Until(() => _ball.IsAtRest, 1f, "Initial test shot should complete normally.");
        }

        static IEnumerator Steps(float seconds)
        {
            for (var elapsed = 0f; elapsed < seconds; elapsed += Time.fixedDeltaTime)
                yield return new WaitForFixedUpdate();
        }

        static IEnumerator Until(Func<bool> condition, float seconds, string failure)
        {
            for (var elapsed = 0f; !condition() && elapsed < seconds; elapsed += Time.fixedDeltaTime)
                yield return new WaitForFixedUpdate();
            Assert.That(condition(), Is.True, failure);
        }

        GameObject Child(string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root.transform, false);
            return go;
        }

        Collider Box(string name, Vector3 position, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(_root.transform, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            return go.GetComponent<Collider>();
        }

        void Activate()
        {
            _root.SetActive(true);
            Physics.SyncTransforms();
        }

        static void Set(object target, string name, object value)
        {
            var field = target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(field, Is.Not.Null, "Missing authored snow field: " + name);
            field.SetValue(target, value);
        }
    }
}
