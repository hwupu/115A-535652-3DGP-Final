using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Controls;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Player;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Project3DGP.Game.Tests
{
    /// <summary>Real component event wiring on disposable objects; no production scenes are changed.</summary>
    public class LevelManagerTests : InputTestFixture
    {
        GameObject _root;
        InputActionAsset _actions;
        GolfInput _input;
        DangerConfig _config;
        ClubProfile _club;
        GolfBall _ball;
        ShotController _shot;
        GolferAvatar _avatar;
        DangerManager _danger;
        ScoreKeeper _score;
        LevelGoals _goals;
        Cup _cup;
        LevelExit _exit;
        LevelManager _manager;
        GameSession _session;
        float _previousFixedDeltaTime;

        public override void Setup()
        {
            base.Setup();
            Time.timeScale = 1f;
            _previousFixedDeltaTime = Time.fixedDeltaTime;
            _actions = InputActionAsset.FromJson(File.ReadAllText("Assets/_Project/Settings/Input/GolfControls.inputactions"));
            _input = ScriptableObject.CreateInstance<GolfInput>();
            _input.SetActions(_actions);
            _club = ScriptableObject.CreateInstance<ClubProfile>();
            _config = ScriptableObject.CreateInstance<DangerConfig>();
            // Fixture values only; the tools do not choose the levels' time budgets.
            _config.StartSeconds = 100f;
            _config.ShotCostSeconds = 10f;
            _config.WarningBelowSeconds = 30f;
            _config.CriticalBelowSeconds = 10f;

            _root = new GameObject("LevelManager test");
            _root.SetActive(false);
            var ballObject = Child("Ball");
            ballObject.transform.position = new Vector3(2f, 10f, 3f);
            ballObject.AddComponent<SphereCollider>().radius = 0.1f;
            ballObject.AddComponent<Rigidbody>().useGravity = false;
            _ball = ballObject.AddComponent<GolfBall>();
            _shot = Child("Shot").AddComponent<ShotController>();
            _shot.Configure(_input, _ball, new[] { _club });
            _avatar = Child("Avatar").AddComponent<GolferAvatar>();
            _danger = Child("Danger").AddComponent<DangerManager>();
            Assign(_danger, "config", _config);
            _danger.enabled = false; // Tests advance its real countdown explicitly, avoiding frame-time noise.
            _score = Child("Score").AddComponent<ScoreKeeper>();
            _goals = Child("Goals").AddComponent<LevelGoals>();
            var cupObject = new GameObject("Cup");
            cupObject.transform.SetParent(_goals.transform, false);
            cupObject.transform.position = new Vector3(100f, 10f, 100f);
            cupObject.AddComponent<BoxCollider>().isTrigger = true;
            _cup = cupObject.AddComponent<Cup>();
            _exit = Child("Exit").AddComponent<LevelExit>();
            _exit.transform.position = new Vector3(0f, 10f, 1000f); // No scene load during a test's short walk.
            _manager = Child("LevelManager").AddComponent<LevelManager>();
            Assign(_manager, "ball", _ball);
            Assign(_manager, "shot", _shot);
            Assign(_manager, "avatar", _avatar);
            Assign(_manager, "danger", _danger);
            Assign(_manager, "score", _score);
            Assign(_manager, "goals", _goals);
            Assign(_manager, "exit", _exit);
            Assign(_manager, "input", _input);
        }

        public override void TearDown()
        {
            Time.timeScale = 1f;
            Time.fixedDeltaTime = _previousFixedDeltaTime;
            Object.DestroyImmediate(_root);
            if (_session != null) Object.DestroyImmediate(_session.gameObject);
            Object.DestroyImmediate(_input);
            Object.DestroyImmediate(_actions);
            Object.DestroyImmediate(_club);
            Object.DestroyImmediate(_config);
            base.TearDown();
        }

        GameObject Child(string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root.transform, false);
            return go;
        }

        static void Assign(object target, string field, object value) =>
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);

        void Begin()
        {
            _root.SetActive(true);
            _manager.StartLevel();
            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Playing));
        }

        void Shoot()
        {
            Assert.That(_shot.TakeScriptedShot(_ball.Position + Vector3.forward * 10f, launchDelay: 5f), Is.True);
        }

        [UnityTest]
        public IEnumerator Start_BeginsOnce_ExposesRealTimerAndCounter_AndEquipsAvatar()
        {
            var started = 0;
            _manager.LevelStarted += () => started++;
            _root.SetActive(true);
            yield return null;
            _manager.StartLevel();

            Assert.That(started, Is.EqualTo(1));
            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Playing));
            Assert.That(_manager.Danger, Is.SameAs(_danger));
            Assert.That(_manager.Strokes, Is.SameAs(_score));
            Assert.That(_danger.IsRunning, Is.True);
            Assert.That(_danger.RemainingSeconds, Is.EqualTo(100f));
            Assert.That(_score.Strokes, Is.Zero);
            Assert.That(_avatar.CurrentTool, Is.SameAs(_club));
            Assert.That(_shot.InputEnabled && _input.GameplayEnabled, Is.True);
        }

        [Test]
        public void Shot_ChargesExactlyOnce_SuspendsThroughLaunchDelay_AndRestResumes()
        {
            Begin();
            Shoot();

            Assert.That(_score.Strokes, Is.EqualTo(1));
            Assert.That(_danger.RemainingSeconds, Is.EqualTo(90f));
            Assert.That(_danger.IsRunning || _input.GameplayEnabled || _shot.InputEnabled, Is.False);
            _danger.Tick(20f);
            Assert.That(_danger.RemainingSeconds, Is.EqualTo(90f), "launch delay is part of flight");

            _ball.ResetToLastValid();
            Assert.That(_danger.IsRunning, Is.True);
            Assert.That(_shot.InputEnabled && _input.GameplayEnabled, Is.True);
            Assert.That(_score.Strokes, Is.EqualTo(1));
            Assert.That(Vector3.Distance(_avatar.transform.position, _ball.Position), Is.LessThan(2f));
        }

        [Test]
        public void Rest_ReenablesInput_WhenManagerCallbackRunsBeforeShotController()
        {
            Begin();
            // Force ShotController's rest subscription behind LevelManager's.
            _shot.enabled = false;
            _shot.enabled = true;
            Shoot();
            _ball.ResetToLastValid();

            Assert.That(_shot.Phase, Is.EqualTo(ShotPhase.Aiming));
            Assert.That(_input.GameplayEnabled && _shot.InputEnabled, Is.True);
            Shoot();
            Assert.That(_score.Strokes, Is.EqualTo(2));
            Assert.That(_danger.RemainingSeconds, Is.EqualTo(80f));
        }

        [Test]
        public void MenuPause_AndFlightSuspension_AreIndependent()
        {
            Begin();
            Shoot();
            _manager.SetPaused(true);
            Assert.That(_manager.IsPaused, Is.True);
            Assert.That(Time.timeScale, Is.Zero);
            _manager.SetPaused(false);
            Assert.That(_danger.IsRunning, Is.False, "closing the menu cannot resume a moving ball");
            _manager.SetPaused(true);
            _ball.ResetToLastValid();
            _danger.Tick(20f);
            Assert.That(_danger.RemainingSeconds, Is.EqualTo(90f), "rest cannot close the pause menu");
            Assert.That(_shot.InputEnabled || _input.GameplayEnabled, Is.False);
            _manager.SetPaused(false);
            Assert.That(_danger.IsRunning && _shot.InputEnabled && _input.GameplayEnabled, Is.True);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator ExhaustedFinalShot_ResolvesMissAfterPhysics_AndPauseKeepsInputLocked()
        {
            _config.ShotCostSeconds = 100f;
            var failures = 0;
            var completions = 0;
            _manager.LevelFailed += () => failures++;
            _manager.LevelCompleted += _ => completions++;
            Begin();
            Shoot();
            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Playing));
            Assert.That(_danger.RemainingSeconds, Is.Zero);
            _ball.ResetToLastValid();
            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Playing), "allow the landing's trigger callbacks first");
            Assert.That(_shot.InputEnabled || _input.GameplayEnabled, Is.False);
            _manager.SetPaused(true);
            yield return null;
            yield return null;
            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Playing), "a paused game has no next physics step");
            Assert.That(failures, Is.Zero);
            _manager.SetPaused(false);
            Assert.That(_shot.InputEnabled || _input.GameplayEnabled, Is.False, "unpause must preserve pending landing resolution");
            yield return new WaitForFixedUpdate();
            yield return null;
            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Failed), "the completed physics step must resolve the miss itself");
            Assert.That(failures, Is.EqualTo(1));
            _manager.ForceFail();
            _cup.ForceMet();

            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Failed));
            Assert.That(failures, Is.EqualTo(1));
            Assert.That(completions, Is.Zero);
            Assert.That(_exit.IsOpen, Is.False);
            Assert.That(_shot.InputEnabled || _input.GameplayEnabled || _danger.IsRunning, Is.False);
        }

        [UnityTest]
        public IEnumerator ExhaustedScriptedFinalShot_LandingTriggerWinsBeforeMissResolution()
        {
            _config.ShotCostSeconds = 100f;
            // A long F5-style arc and shallow hole leave the final prelanding physics sample above
            // the trigger. Its exact landing is assigned after physics, just before CameToRest.
            Time.fixedDeltaTime = 0.03f;
            _cup.GetComponent<BoxCollider>().size = new Vector3(0.5f, 0.02f, 0.5f);
            var completions = 0;
            var failures = 0;
            var rested = false;
            var cupMetAtRest = false;
            _manager.LevelCompleted += _ => completions++;
            _manager.LevelFailed += () => failures++;
            Begin();
            _ball.CameToRest += () => { rested = true; cupMetAtRest = _cup.IsMet; };
            Physics.SyncTransforms();
            var radius = _ball.GetComponent<SphereCollider>().radius;
            Assert.That(_shot.TakeScriptedShot(_cup.transform.position - Vector3.up * radius, 0f), Is.True);
            var deadline = Time.realtimeSinceStartup + 10f;
            while (!rested && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(rested, Is.True, "the actual scripted flight must reach its landing");
            Assert.That(cupMetAtRest, Is.False, "this regression requires trigger delivery after CameToRest");
            while (_manager.Phase == LevelPhase.Playing && Time.realtimeSinceStartup < deadline)
                yield return null;

            Assert.That(_cup.IsMet, Is.True, "the real Cup trigger must receive the landed ball");
            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Completed));
            Assert.That(completions, Is.EqualTo(1));
            Assert.That(failures, Is.Zero);
            Assert.That(_score.Strokes, Is.EqualTo(1));
            Assert.That(_danger.RemainingSeconds, Is.Zero);
            Assert.That(_exit.IsOpen, Is.True);
            Assert.That(_danger.IsRunning || _shot.InputEnabled || _input.GameplayEnabled, Is.False);
        }

        [Test]
        public void ExhaustedWinningShot_CompletesBeforeRest_RecordsOneResult_AndOpensExit()
        {
            _config.ShotCostSeconds = 100f;
            _session = new GameObject("Test session").AddComponent<GameSession>();
            var completions = 0;
            var failures = 0;
            LevelResult result = default;
            _manager.LevelCompleted += completed => { completions++; result = completed; };
            _manager.LevelFailed += () => failures++;
            Begin();
            Shoot();
            _cup.ForceMet();
            _ball.ResetToLastValid();
            _goals.ResetGoals();
            _cup.ForceMet();

            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Completed));
            Assert.That(completions, Is.EqualTo(1));
            Assert.That(failures, Is.Zero);
            Assert.That(result.Strokes, Is.EqualTo(1));
            Assert.That(result.RemainingSeconds, Is.Zero);
            Assert.That(result.Score, Is.EqualTo(9_700));
            Assert.That(_session.Data.RunResults.Count, Is.EqualTo(1));
            Assert.That(_session.Data.RunResults[0].Score, Is.EqualTo(result.Score));
            Assert.That(_session.Xp, Is.EqualTo(100));
            Assert.That(_exit.IsOpen && _avatar.IsWalking, Is.True);
            Assert.That(_danger.IsRunning || _shot.InputEnabled || _input.GameplayEnabled, Is.False);
        }

        [Test]
        public void F6_FailsOnce_WhilePaused()
        {
            var failures = 0;
            _manager.LevelFailed += () => failures++;
            Begin();
            _manager.SetPaused(true);
            _manager.ForceFail();
            _manager.ForceFail();
            _danger.Tick(200f);

            Assert.That(failures, Is.EqualTo(1));
            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Failed));
            Assert.That(_danger.State, Is.EqualTo(DangerState.Failed));
            Assert.That(_danger.RemainingSeconds, Is.Zero);
            Assert.That(_manager.IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [Test]
        public void F6_FailsOnce_DuringFlight_AndLaterRestCannotResumeGameplay()
        {
            var failures = 0;
            _manager.LevelFailed += () => failures++;
            Begin();
            Shoot();
            Assert.That(_ball.IsAtRest, Is.False);
            _manager.ForceFail();
            _manager.ForceFail();
            _ball.ResetToLastValid();

            Assert.That(failures, Is.EqualTo(1));
            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Failed));
            Assert.That(_danger.State, Is.EqualTo(DangerState.Failed));
            Assert.That(_danger.RemainingSeconds, Is.Zero);
            Assert.That(_danger.IsRunning || _shot.InputEnabled || _input.GameplayEnabled, Is.False);
        }

        [Test]
        public void NaturalCountdownExpiry_RaisesFailureAndLocksInput()
        {
            var failures = 0;
            _manager.LevelFailed += () => failures++;
            Begin();
            _danger.Tick(100f);
            _danger.Tick(100f);
            _manager.SetPaused(false);

            Assert.That(failures, Is.EqualTo(1));
            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Failed));
            Assert.That(_shot.InputEnabled || _input.GameplayEnabled, Is.False);
        }

        [Test]
        public void DisableAndReenable_DoesNotDuplicateShotSubscriptions()
        {
            Begin();
            _manager.enabled = false;
            Shoot();
            Assert.That(_score.Strokes, Is.Zero);
            _ball.ResetToLastValid();
            _manager.enabled = true;
            Shoot();

            Assert.That(_score.Strokes, Is.EqualTo(1));
            Assert.That(_danger.RemainingSeconds, Is.EqualTo(90f));
        }

        [UnityTest]
        public IEnumerator ExploreMode_PreservesAuthoredPosition_AndRestDoesNotTeleportPlayer()
        {
            var position = new Vector3(30f, 10f, 30f);
            _avatar.transform.position = position;
            var walker = _avatar.gameObject.AddComponent<CharacterWalker>();
            var camera = Child("Test camera").AddComponent<Camera>();
            var rig = Child("Camera rig").AddComponent<CameraRig>();
            Assign(rig, "targetCamera", camera);
            Assign(rig, "input", _input);
            Assign(rig, "ball", _ball);
            Assign(rig, "shot", _shot);
            var mode = Child("Explore mode").AddComponent<PlayerModeController>();
            Assign(mode, "input", _input);
            Assign(mode, "ball", _ball);
            Assign(mode, "shot", _shot);
            Assign(mode, "avatar", _avatar);
            Assign(mode, "walker", walker);
            Assign(mode, "cameraRig", rig);
            Assign(mode, "exit", _exit);
            Assign(_manager, "cameraRig", rig);
            Begin();
            Assert.That(_avatar.transform.position, Is.EqualTo(position));
            yield return null;
            yield return null;
            var beforeRest = _avatar.transform.position;
            _ball.ResetToLastValid();

            Assert.That(_avatar.transform.position, Is.EqualTo(beforeRest));
            Assert.That(_shot.InputEnabled, Is.False, "walking is not a shooting stance");
            _manager.SetPaused(true);
            _manager.SetPaused(false);
            Assert.That(_shot.InputEnabled, Is.False, "closing the menu preserves walking mode");
            _manager.ForceFail();
            Assert.That(mode.enabled || walker.enabled || _shot.InputEnabled, Is.False);
        }

        [Test]
        public void InvalidConfig_LeavesLevelInIntro_AndGameplayDisabled()
        {
            _config.StartSeconds = 0f;
            LogAssert.Expect(LogType.Error, "[Danger] Invalid DangerConfig: StartSeconds must be finite and greater than zero.");
            _root.SetActive(true);
            _manager.StartLevel();
            Assert.That(_manager.Phase, Is.EqualTo(LevelPhase.Intro));
            Assert.That(_danger.IsRunning || _shot.InputEnabled || _input.GameplayEnabled, Is.False);
        }
    }
}
