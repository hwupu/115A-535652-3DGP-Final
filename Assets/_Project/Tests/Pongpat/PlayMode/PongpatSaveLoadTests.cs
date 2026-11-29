using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.MiniEx.Pongpat.SaveLoad;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Project3DGP.MiniEx.Pongpat.Tests
{
    public class PongpatSaveLoadTests
    {
        GameObject _root;
        SaveLoadActor[] _actors;
        SaveLoadDemo _demo;
        ActorState[] _initial;
        string _directory;
        string _path;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "pongpat-save-load-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_directory);
            _path = Path.Combine(_directory, "save.json");
            _root = new GameObject("Save load test");
            _root.SetActive(false);
            _actors = new SaveLoadActor[3];
            for (var i = 0; i < _actors.Length; i++)
            {
                var child = new GameObject("Actor " + i);
                child.transform.SetParent(_root.transform, false);
                child.transform.position = new Vector3(i * 2f - 2f, 0f, -2f);
                var actor = child.AddComponent<SaveLoadActor>();
                SetField(actor, "actorId", i == 0 ? "player" : "creature-" + i);
                SetField(actor, "playerControlled", i == 0);
                SetField(actor, "walkSpeed", 1.5f + i);
                SetField(actor, "restDuration", 1.5f);
                SetField(actor, "patrolPoints", new[]
                {
                    new Vector3(-4f, 0f, -4f), new Vector3(4f, 0f, -4f),
                    new Vector3(4f, 0f, 4f), new Vector3(-4f, 0f, 4f)
                });
                _actors[i] = actor;
            }
            _demo = _root.AddComponent<SaveLoadDemo>();
            SetField(_demo, "actors", _actors);
            _root.SetActive(true);
            _demo.enabled = false; // Drive simulation directly without depending on a physical keyboard.
            _initial = CaptureActors();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, true);
        }

        [Test]
        public void AllActorsMoveAndTurnWhilePlayerRestAndArenaBoundsAreRespected()
        {
            for (var i = 0; i < _actors.Length; i++)
            {
                var actor = _actors[i];
                var before = actor.transform.position;
                var direction = i == 0 ? Vector3.right :
                    (new Vector3(-4f, 0f, -4f) - before).normalized;
                actor.Tick(0.25f, Vector2.right);
                var displacement = actor.transform.position - before;
                Assert.That(displacement.magnitude, Is.EqualTo(actor.WalkSpeed * 0.25f).Within(0.0001f),
                    actor.ActorId + " must actually travel at its walking speed.");
                Assert.That(Vector3.Dot(actor.transform.forward, direction), Is.GreaterThan(0.9999f),
                    actor.ActorId + " must face its travel direction.");
                Assert.That(actor.Action, Is.EqualTo(ActorAction.Walking));
            }

            var player = _actors[0];
            player.ToggleRest();
            var resting = player.CaptureState();
            player.Tick(1f, Vector2.up);
            AssertStateEqual(resting, player.CaptureState());
            Assert.That(player.Action, Is.EqualTo(ActorAction.Resting));

            player.ToggleRest();
            player.Tick(0.25f, Vector2.up);
            Assert.That(player.transform.position.z - resting.Position.z,
                Is.EqualTo(player.WalkSpeed * 0.25f).Within(0.0001f));
            Assert.That(player.Action, Is.EqualTo(ActorAction.Walking));

            player.transform.position = new Vector3(7.9f, 0f, 7.9f);
            player.Tick(1f, Vector2.one);
            Assert.That(Vector3.Distance(player.transform.position, new Vector3(8f, 0f, 8f)),
                Is.LessThan(0.0001f), "Diagonal movement must stay inside the planar arena.");
        }

        [Test]
        public void RestoredNpcIdleSurvivesTicksAndInitializationBeforeAwake()
        {
            for (var i = 1; i < _actors.Length; i++)
            {
                var idle = _actors[i].CaptureState();
                idle.Action = ActorAction.Idle;
                idle.MoveDirection = Vector2.zero;
                _actors[i].RestoreState(idle);
                _actors[i].Tick(2f, Vector2.one);
                AssertStateEqual(idle, _actors[i].CaptureState());
            }

            // Restore an inactive component before Unity invokes its Awake method.
            var child = new GameObject("Restored before Awake");
            child.SetActive(false);
            child.transform.SetParent(_root.transform, false);
            var actor = child.AddComponent<SaveLoadActor>();
            SetField(actor, "actorId", "pre-awake-creature");
            SetField(actor, "patrolPoints", new[] { new Vector3(4f, 0f, 4f) });
            var saved = _actors[1].CaptureState();
            saved.Id = "pre-awake-creature";
            saved.PatrolIndex = 0;
            actor.RestoreState(saved);
            child.SetActive(true);
            actor.Tick(2f, Vector2.one);
            AssertStateEqual(saved, actor.CaptureState());
        }

        [Test]
        public void DiskRoundTripRestoresEveryActorFieldByIdRatherThanArrayOrder()
        {
            GiveActorsDistinctStates();
            var saved = CaptureActors();
            Assert.That(_demo.SaveTo(_path), Is.True);
            Assert.That(File.Exists(_path), Is.True);

            _demo.ResetDemo();
            // Scene references may be reordered without changing stable actor identity.
            SetField(_demo, "actors", new[] { _actors[2], _actors[0], _actors[1] });
            Assert.That(_demo.LoadFrom(_path), Is.True);
            AssertActorsEqual(saved);
        }

        [Test]
        public void RestoredPatrolTargetAndRestTimerContinueExactlyAsBeforeSaving()
        {
            GiveActorsDistinctStates();
            Assert.That(_demo.SaveTo(_path), Is.True);
            _actors[1].Tick(0.25f, Vector2.zero);
            _actors[2].Tick(0.25f, Vector2.zero);
            var expected = CaptureActors();

            Assert.That(_demo.LoadFrom(_path), Is.True);
            _actors[1].Tick(0.25f, Vector2.zero);
            _actors[2].Tick(0.25f, Vector2.zero);
            AssertActorsEqual(expected);
            Assert.That(_actors[1].Action, Is.EqualTo(ActorAction.Resting));
            Assert.That(_actors[2].Action, Is.EqualTo(ActorAction.Walking));
        }

        [TestCase("missing")]
        [TestCase("truncated")]
        [TestCase("empty-object")]
        [TestCase("version")]
        [TestCase("duplicate-id")]
        [TestCase("unknown-id")]
        [TestCase("missing-actor")]
        [TestCase("negative-speed")]
        [TestCase("unknown-action")]
        public void RejectedFileLeavesAllActorsUnchanged(string fault)
        {
            GiveActorsDistinctStates();
            Assert.That(_demo.TryCapture(out var snapshot, out var error), Is.True, error);
            var before = CaptureActors();
            // The first record would visibly change if loading applied records before validation.
            snapshot.Actors[0].Position = new Vector3(7f, 0f, 7f);
            switch (fault)
            {
                case "version": snapshot.Version = 999; break;
                case "duplicate-id": snapshot.Actors[2].Id = snapshot.Actors[1].Id; break;
                case "unknown-id": snapshot.Actors[2].Id = "not-in-this-scene"; break;
                case "missing-actor": Array.Resize(ref snapshot.Actors, 2); break;
                case "negative-speed": snapshot.Actors[2].WalkSpeed = -1f; break;
                case "unknown-action": snapshot.Actors[2].Action = (ActorAction)999; break;
            }
            if (fault != "missing")
                File.WriteAllText(_path, fault == "truncated" ? "{\"Version\":" :
                    fault == "empty-object" ? "{}" : JsonUtility.ToJson(snapshot));

            Assert.That(_demo.LoadFrom(_path), Is.False);
            AssertActorsEqual(before);
        }

        [Test]
        public void NonFiniteStateIsRejectedBeforeAnyActorIsRestored()
        {
            GiveActorsDistinctStates();
            Assert.That(_demo.TryCapture(out var snapshot, out var error), Is.True, error);
            var before = CaptureActors();
            snapshot.Actors[0].Position = new Vector3(7f, 0f, 7f);
            snapshot.Actors[2].WalkSpeed = float.NaN;
            Assert.That(_demo.TryRestore(snapshot, out error), Is.False);
            Assert.That(error, Is.Not.Empty);
            AssertActorsEqual(before);
        }

        [UnityTest]
        public IEnumerator SaveAndLoadWhilePausedKeepsRestoredActorsStill()
        {
            GiveActorsDistinctStates();
            var saved = CaptureActors();
            _demo.Paused = true;
            _demo.enabled = true;
            Assert.That(_demo.SaveTo(_path), Is.True);
            yield return null;
            AssertActorsEqual(saved);

            _actors[1].transform.position = Vector3.zero;
            _actors[2].WalkSpeed = 6f;
            Assert.That(_demo.LoadFrom(_path), Is.True);
            yield return null;
            Assert.That(_demo.Paused, Is.True);
            AssertActorsEqual(saved);
        }

        [Test]
        public void ResetRestoresAuthoredStatesAndPreservesTheSavedFile()
        {
            GiveActorsDistinctStates();
            var saved = CaptureActors();
            Assert.That(_demo.SaveTo(_path), Is.True);
            var contents = File.ReadAllText(_path);

            _demo.ResetDemo();
            AssertActorsEqual(_initial);
            Assert.That(File.ReadAllText(_path), Is.EqualTo(contents));
            Assert.That(_demo.LoadFrom(_path), Is.True);
            AssertActorsEqual(saved);
        }

        void GiveActorsDistinctStates()
        {
            for (var i = 0; i < _actors.Length; i++)
            {
                var state = _actors[i].CaptureState();
                state.HasState = true;
                state.Position = new Vector3(i * 2f - 3f, 0f, i + 1f);
                state.Rotation = Quaternion.Euler(0f, 25f + i * 60f, 0f);
                state.WalkSpeed = 2f + i * 0.5f;
                state.Action = i == 1 ? ActorAction.Resting : ActorAction.Walking;
                state.MoveDirection = Vector2.right;
                state.PatrolIndex = i == 0 ? 0 : i;
                state.RestRemaining = i == 1 ? 1.25f : 0f;
                Assert.That(_actors[i].CanRestore(state, out var error), Is.True, error);
                _actors[i].RestoreState(state);
            }
        }

        ActorState[] CaptureActors()
        {
            var result = new ActorState[_actors.Length];
            for (var i = 0; i < _actors.Length; i++)
                result[i] = _actors[i].CaptureState();
            return result;
        }

        void AssertActorsEqual(ActorState[] expected)
        {
            for (var i = 0; i < _actors.Length; i++)
                AssertStateEqual(expected[i], _actors[i].CaptureState());
        }

        static void AssertStateEqual(ActorState expected, ActorState actual)
        {
            Assert.That(actual.HasState, Is.EqualTo(expected.HasState), expected.Id);
            Assert.That(actual.Id, Is.EqualTo(expected.Id));
            Assert.That(Vector3.Distance(actual.Position, expected.Position), Is.LessThan(0.0001f), expected.Id + " position");
            Assert.That(Quaternion.Angle(actual.Rotation, expected.Rotation), Is.LessThan(0.001f), expected.Id + " orientation");
            Assert.That(actual.WalkSpeed, Is.EqualTo(expected.WalkSpeed).Within(0.0001f), expected.Id + " speed");
            Assert.That(actual.Action, Is.EqualTo(expected.Action), expected.Id + " action");
            Assert.That(Vector2.Distance(actual.MoveDirection, expected.MoveDirection), Is.LessThan(0.0001f), expected.Id + " movement direction");
            Assert.That(actual.PatrolIndex, Is.EqualTo(expected.PatrolIndex), expected.Id + " patrol target");
            Assert.That(actual.RestRemaining, Is.EqualTo(expected.RestRemaining).Within(0.0001f), expected.Id + " rest timer");
        }

        static void SetField(object target, string name, object value)
        {
            var field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(field, Is.Not.Null, "Missing serialized field: " + name);
            field.SetValue(target, value);
        }
    }
}
