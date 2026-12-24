using System.Collections;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Core.Effects;
using Project3DGP.Core.Movement;
using Project3DGP.MiniEx.Pongpat.CharacterParticleEffects;
using UnityEngine;
using UnityEngine.TestTools;

namespace Project3DGP.MiniEx.Pongpat.Tests
{
    // Supply movement after the demo reads keys and before the real walker moves. This keeps
    // the tests independent of physical keyboards while exercising controller collisions.
    [DefaultExecutionOrder(-50)]
    public class CharacterParticleEffectsTestDriver : MonoBehaviour
    {
        public CharacterWalker Character;
        public Vector2 MoveInput;

        void Update()
        {
            Character.MoveInput = MoveInput;
            Character.Sprint = false;
            Character.ReferenceYaw = 0f;
        }
    }

    public class PongpatCharacterParticleEffectsTests
    {
        static readonly Vector3 Origin = new Vector3(1000f, 0f, 1000f);
        GameObject _root;
        CharacterWalker _character;
        CharacterController _controller;
        CharacterParticleEffectsTestDriver _driver;
        CharacterParticleEffectsDemo _demo;
        Transform _item;
        PairedEffect _run;
        PairedEffect _jump;
        PairedEffect _collect;
        AudioClip _clip;
        float _previousTimeScale;
        float _previousCaptureDelta;

        [SetUp]
        public void SetUp()
        {
            _previousTimeScale = Time.timeScale;
            _previousCaptureDelta = Time.captureDeltaTime;
            Time.timeScale = 1f;
            // Keep real CharacterController travel measurable in uncapped headless test frames.
            Time.captureDeltaTime = 1f / 60f;
            _root = new GameObject("Character particle effects test");
            _root.transform.position = Origin;
            _root.SetActive(false);

            Box("Floor", new Vector3(0f, -0.5f, 0f), new Vector3(30f, 1f, 30f));
            Box("Wall", new Vector3(0f, 2f, 3f), new Vector3(20f, 4f, 0.5f));
            var character = Child("Character");
            _controller = character.AddComponent<CharacterController>();
            _controller.height = 2f;
            _controller.radius = 0.35f;
            _controller.center = Vector3.up;
            character.transform.localRotation = Quaternion.Euler(0f, 25f, 0f);
            _character = character.AddComponent<CharacterWalker>();
            _driver = character.AddComponent<CharacterParticleEffectsTestDriver>();
            _driver.Character = _character;

            _clip = AudioClip.Create("Particle demo test sound", 22050, 1, 44100, false);
            _run = Effect("Run");
            _jump = Effect("Jump");
            _collect = Effect("Collect");
            _item = Child("Collectible").transform;
            _item.localPosition = new Vector3(3f, 0.8f, 0f);
            _demo = _root.AddComponent<CharacterParticleEffectsDemo>();
            SetField(_demo, "character", _character);
            SetField(_demo, "runEffect", _run);
            SetField(_demo, "jumpEffect", _jump);
            SetField(_demo, "collectEffect", _collect);
            SetField(_demo, "collectibles", new[] { _item });
            SetField(_demo, "stepDistance", 0.45f);

            _root.SetActive(true);
            Physics.SyncTransforms();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_clip);
            Physics.SyncTransforms();
            Time.timeScale = _previousTimeScale;
            Time.captureDeltaTime = _previousCaptureDelta;
        }

        GameObject Child(string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(_root.transform, false);
            return child;
        }

        void Box(string name, Vector3 position, Vector3 scale)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(_root.transform, false);
            box.transform.localPosition = position;
            box.transform.localScale = scale;
        }

        PairedEffect Effect(string name)
        {
            var go = Child(name);
            var particles = go.AddComponent<ParticleSystem>();
            particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 10f;
            main.startSpeed = 0f;
            main.maxParticles = 1000;
            var emission = particles.emission;
            emission.enabled = false;
            var audio = go.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            var effect = go.AddComponent<PairedEffect>();
            SetField(effect, "particles", particles);
            SetField(effect, "audioSource", audio);
            SetField(effect, "clip", _clip);
            return effect;
        }

        static void SetField(object target, string name, object value)
        {
            var field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(field, Is.Not.Null, "Missing serialized field: " + name);
            field.SetValue(target, value);
        }

        IEnumerator WaitForGrounded()
        {
            var deadline = Time.time + 2f;
            for (var frame = 0; frame < 240 && Time.time < deadline; frame++)
            {
                yield return null;
                if (_character.IsGrounded)
                    yield break;
            }
            Assert.Fail("The character did not settle on the test floor.");
        }

        [UnityTest]
        public IEnumerator ActualWalkingEmitsButIdleAndBlockedMovementDoNot()
        {
            yield return WaitForGrounded();
            yield return new WaitForSeconds(0.15f);
            Assert.That(_demo.RunCount, Is.Zero, "Idle must not emit footsteps.");

            _driver.MoveInput = Vector2.up;
            yield return new WaitForSeconds(1.6f);
            Assert.That(_character.transform.localPosition.z, Is.GreaterThan(2f));
            Assert.That(_character.transform.localPosition.z, Is.LessThan(2.7f),
                "The actual CharacterController must stop at the wall.");
            Assert.That(_demo.RunCount, Is.GreaterThan(0));
            var blockedCount = _demo.RunCount;
            yield return new WaitForSeconds(0.3f);
            Assert.That(_demo.RunCount, Is.EqualTo(blockedCount), "Held input into a wall is not travel.");

            _driver.MoveInput = Vector2.zero;
            yield return new WaitForSeconds(0.2f);
            Assert.That(_demo.RunCount, Is.EqualTo(blockedCount));
        }

        [UnityTest]
        public IEnumerator AcceptedJumpEmitsOnceAndAirborneAttemptsDoNot()
        {
            yield return WaitForGrounded();
            Assert.That(_demo.TryJump(), Is.True);
            Assert.That(_demo.JumpCount, Is.EqualTo(1));
            Assert.That(_demo.TryJump(), Is.False, "Repeated calls in one frame must not jump twice.");

            var takeoffPosition = _character.transform.position;
            _driver.MoveInput = Vector2.right;
            yield return new WaitForSeconds(0.2f);
            Assert.That(_character.transform.position.x - takeoffPosition.x, Is.GreaterThan(0.45f),
                "The airborne character must really travel beyond a step distance during this check.");
            Assert.That(_demo.RunCount, Is.Zero, "Airborne travel must not produce ground footsteps.");
            _driver.MoveInput = Vector2.zero;
            yield return null;
            Assert.That(_character.IsGrounded, Is.False);
            Assert.That(_demo.TryJump(), Is.False, "An airborne character cannot jump again.");
            Assert.That(_demo.JumpCount, Is.EqualTo(1));
            Assert.That(_demo.RunCount, Is.Zero, "An airborne jump is not a ground step.");

            yield return WaitForGrounded();
            Assert.That(_demo.TryJump(), Is.True, "Jumping must work again after landing.");
            Assert.That(_demo.JumpCount, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator CollectionIsProximityGatedAndResetRestoresAuthoredState()
        {
            yield return WaitForGrounded();
            var initialPosition = Origin;
            var initialRotation = Quaternion.Euler(0f, 25f, 0f);
            Assert.That(_demo.TryCollect(0), Is.False, "The item starts outside the collection radius.");
            Assert.That(_item.gameObject.activeSelf, Is.True);

            _driver.MoveInput = Vector2.up;
            yield return new WaitForSeconds(0.35f);
            _driver.MoveInput = Vector2.zero;
            Assert.That(_demo.RunCount, Is.GreaterThan(0));
            Assert.That(_demo.TryJump(), Is.True);

            // Position the controller beside the item without changing the authored spawn pose.
            _controller.enabled = false;
            _character.transform.localPosition = new Vector3(3f, 0f, 0f);
            _controller.enabled = true;
            Assert.That(_demo.TryCollect(0), Is.True);
            Assert.That(_demo.TryCollect(0), Is.False);
            Assert.That(_demo.CollectedCount, Is.EqualTo(1));
            Assert.That(_demo.CollectCount, Is.EqualTo(1));
            Assert.That(_item.gameObject.activeSelf, Is.False);

            _demo.ResetDemo();
            Assert.That(Vector3.Distance(_character.transform.position, initialPosition), Is.LessThan(0.001f));
            Assert.That(Quaternion.Angle(_character.transform.rotation, initialRotation), Is.LessThan(0.001f));
            Assert.That(_item.gameObject.activeSelf, Is.True);
            Assert.That(_demo.CollectedCount, Is.Zero);
            foreach (var effect in new[] { _run, _jump, _collect })
            {
                Assert.That(effect.PlayCount, Is.Zero);
                Assert.That(effect.GetComponent<ParticleSystem>().particleCount, Is.Zero);
                Assert.That(effect.GetComponent<AudioSource>().isPlaying, Is.False);
            }

            yield return null;
            Assert.That(_demo.RunCount + _demo.JumpCount + _demo.CollectCount, Is.Zero,
                "Restoring the spawn pose must not emit a teleport step or collect a distant item.");

            _controller.enabled = false;
            _character.transform.localPosition = new Vector3(3f, 0f, 0f);
            _controller.enabled = true;
            _demo.enabled = false;
            Assert.That(_demo.TryCollect(0), Is.False);
            Assert.That(_demo.TryJump(), Is.False);
            _demo.enabled = true;
            SetField(_demo, "collectEffect", null);
            Assert.That(_demo.TryCollect(0), Is.False, "Missing feedback must leave the item available.");
            Assert.That(_item.gameObject.activeSelf, Is.True);
            Assert.That(_demo.CollectedCount, Is.Zero);
        }
    }
}
