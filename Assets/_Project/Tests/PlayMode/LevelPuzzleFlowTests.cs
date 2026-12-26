#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Core.Environment;
using Project3DGP.Core.Gauges;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Controls;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Desert;
using Project3DGP.Game.Levels.Garden;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using Project3DGP.Game.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Project3DGP.Game.Tests
{
    /// <summary>
    /// #35. One run through the saved scenes. Reposition between challenges and for the final putts.
    /// All shots use the real controller and physics. Only LevelManager advances the campaign.
    /// </summary>
    public class LevelPuzzleFlowTests : InputTestFixture
    {
        Scene _previous;
        GameSession _session;
        GameObject _guard;
        GolfInput _input;
        InputActionAsset _originalActions, _testActions, _uiActions;
        UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? _previousDevices;
        bool _gameplay;
        float _capture, _scale;
        Random.State _random;
        Keyboard _keyboard;
        Mouse _mouse;
        LevelManager _level;
        Cup _cup;

        public override void Setup()
        {
            base.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();
            _previous = SceneManager.GetActiveScene();
            _random = Random.state;
            Random.InitState(35);
            _capture = Time.captureDeltaTime;
            _scale = Time.timeScale;
            _input = AssetDatabase.LoadAssetAtPath<GolfInput>("Assets/_Project/Settings/Input/GolfInput.asset");
            _gameplay = _input.GameplayEnabled;
            // Earlier scene tests may have resolved bindings against the Editor's real devices.
            // Resolve a copy of the same actions against this fixture's keyboard and mouse.
            _originalActions = (InputActionAsset)new SerializedObject(_input).FindProperty("actions").objectReferenceValue;
            _testActions = InputActionAsset.FromJson(_originalActions.ToJson());
            _input.SetActions(_testActions);
            // The scene EventSystems reuse the package UI asset. Rebind it too so a previous
            // scene's native device indices never enter the isolated InputTestFixture.
            _uiActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(
                "Packages/com.unity.inputsystem/InputSystem/Runtime/Plugins/PlayerInput/DefaultInputActions.inputactions");
            _previousDevices = _uiActions.devices;
            _uiActions.devices = new InputDevice[] { _keyboard, _mouse };
            Time.timeScale = 1f;
            Time.captureDeltaTime = Time.fixedDeltaTime;
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                _guard = new GameObject("Puzzle test camera guard", typeof(Ticket118HeadlessCameraGuard));
                Object.DontDestroyOnLoad(_guard);
            }
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            var current = SceneManager.GetActiveScene();
            if (current != _previous)
            {
                // Single-mode victory transitions unload the test runner's initial scene.
                var restored = _previous.isLoaded ? _previous : SceneManager.CreateScene("Puzzle test cleanup");
                SceneManager.SetActiveScene(restored);
                yield return SceneManager.UnloadSceneAsync(current);
            }
            if (_session != null) Object.Destroy(_session.gameObject);
            if (_guard != null) Object.Destroy(_guard);
            _uiActions.devices = _previousDevices;
            _input.SetActions(_originalActions);
            Object.Destroy(_testActions);
            yield return null;
            _input.GameplayEnabled = _gameplay;
            Time.captureDeltaTime = _capture;
            Time.timeScale = _scale;
            Random.state = _random;
        }

        static readonly string[] Courses = { GameScenes.FirstLevel, "L2_Desert", "L3_Lake" };

        IEnumerator StartCritical(string course)
        {
            yield return SceneManager.LoadSceneAsync(course, LoadSceneMode.Additive);
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(course));
            _session = GameSession.Instance;
            yield return StartLevel(course);
            // These short cases end in the course. Release UI pointer callbacks while the
            // fixture's mouse is still alive, before NUnit restores the Editor devices.
            foreach (var module in Objects<UnityEngine.InputSystem.UI.InputSystemUIInputModule>())
                module.enabled = false;
            _level.DangerManager.Tick(_level.Danger.RemainingSeconds - 5f);
            Assert.That(_level.Danger.State, Is.EqualTo(DangerState.Critical));
        }

        void TakeLastShot()
        {
            Shoot(0f, 0f);
            Assert.That(_level.Strokes.Strokes, Is.EqualTo(1));
            Assert.That(_level.Danger.RemainingSeconds, Is.Zero);
            Assert.That(_level.Danger.State, Is.EqualTo(DangerState.Critical));
            Assert.That(_level.Phase, Is.EqualTo(LevelPhase.Playing));
        }

        [UnityTest]
        public IEnumerator CriticalLastPuttWinsAtZero([ValueSource(nameof(Courses))] string course)
        {
            yield return StartCritical(course);
            // Isolate the timer from puzzle difficulty. The existing campaign test plays each puzzle.
            foreach (var goal in _level.Goals.GetComponentsInChildren<LevelGoal>(true))
                if (goal is not Cup) goal.ForceMet();
            Assert.That(_cup.Accepting, Is.True);
            PlaceBall(_cup.transform.position + Vector3.back * 1.6f + Vector3.up * 0.1f);
            TakeLastShot();
            yield return Until(() => _cup.IsMet, 2f, "The last putt missed the cup.");
            Assert.That(_level.Phase, Is.EqualTo(LevelPhase.Completed));
            Assert.That(_level.Exit.IsOpen, Is.True);
            Assert.That(_session.Data.RunResults.Single().RemainingSeconds, Is.Zero);
        }

        [UnityTest]
        public IEnumerator CriticalLastMissFailsOnlyAfterRest([ValueSource(nameof(Courses))] string course)
        {
            yield return StartCritical(course);
            TakeLastShot();
            var failedInFlight = false;
            _level.LevelFailed += () => failedInFlight = !_level.Ball.IsAtRest;
            yield return WaitForRest();
            yield return Until(() => _level.Phase == LevelPhase.Failed, 1f, "The miss did not end the attempt.");
            Assert.That(failedInFlight, Is.False);
            Assert.That(_level.Danger.State, Is.EqualTo(DangerState.Failed));
            Assert.That(_level.Exit.IsOpen, Is.False);
            Assert.That(_session.Data.RunResults, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Splash_WindAndKey_BankAndRescue_RecordThreeWinsAtEnding()
        {
            Assert.That(GameSession.Instance == null, Is.True, "Run from a fresh test session.");
            yield return SceneManager.LoadSceneAsync(GameScenes.FirstLevel, LoadSceneMode.Additive);
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(GameScenes.FirstLevel));
            _session = GameSession.Instance;
            yield return StartLevel(GameScenes.FirstLevel);
            yield return Splash();
            yield return FinishHole();

            yield return StartLevel("L2_Desert");
            yield return WindAndKey();
            yield return FinishHole();

            yield return StartLevel("L3_Lake");
            yield return BankAndRescue();
            yield return FinishHole();

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(GameScenes.Ending));
            var rescue = Find<EndingRescue>();
            var view = SceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<EndingView>(true)).Single();
            Assert.That(view.isActiveAndEnabled, Is.False, "The rescue should play before the totals.");
            rescue.Tick(8f);
            yield return null;
            Assert.That(view.isActiveAndEnabled, Is.True);
            Assert.That(GameSession.Instance, Is.SameAs(_session));
            var results = _session.Data.RunResults;
            Assert.That(results.Select(r => r.LevelId), Is.EqualTo(new[] { GameScenes.FirstLevel, "L2_Desert", "L3_Lake" }));
            Assert.That(results.Select(r => r.Strokes), Is.EqualTo(new[] { 4, 3, 3 }));
            foreach (var result in results)
                Assert.That(result.Score, Is.EqualTo(10_000 - 300 * result.Strokes + Mathf.FloorToInt(result.RemainingSeconds)), result.LevelId);
            var summary = view.transform.Find("Summary").GetComponent<UnityEngine.UI.Text>().text;
            Assert.That(summary, Is.EqualTo(EndingView.Format(results)));
            StringAssert.EndsWith($"{results.Sum(r => r.Score)} points", summary);
        }

        IEnumerator StartLevel(string name)
        {
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(name));
            yield return null;
            yield return null; // PlayerModeController enables walking one frame after Start.
            _level = Find<LevelManager>();
            _cup = _level.Goals.GetComponentInChildren<Cup>();
            Assert.That(_level.Phase, Is.EqualTo(LevelPhase.Playing));
            Assert.That(_level.Danger.IsRunning, Is.True);
            Assert.That(_level.Exit.IsOpen, Is.False);
            Assert.That(_level.Goals.MetCount, Is.Zero);
            Assert.That(_level.Strokes.Strokes, Is.Zero);
        }

        IEnumerator Splash()
        {
            var trap = Find<GardenSplashTrap>();
            var target = trap.GetComponent<BallHitTarget>();
            Assert.That(_cup.Accepting, Is.True, "The branch is optional.");
            // The ball often rests in front of the target: the searching cat must not walk into the hamster there.
            var cat = new SerializedObject(Find<GardenCat>());
            var centre = (Transform)cat.FindProperty("searchCentre").objectReferenceValue;
            var gap = Vector3.Distance(Vector3.Scale(trap.transform.position, new Vector3(1f, 0f, 1f)), Vector3.Scale(centre.position, new Vector3(1f, 0f, 1f)));
            Assert.That(gap, Is.GreaterThan(cat.FindProperty("searchRadius").floatValue + 4f), "The target is in the cat's search area.");
            Assert.That(_session.PlayerLevel, Is.EqualTo(1));
            Shoot(YawTo(trap.transform.position), 0.985f);
            yield return WaitForRest();
            Shoot(YawTo(trap.transform.position), 0.5f);
            yield return WaitForRest();
            Shoot(YawTo(trap.transform.position), 0.82f);
            yield return Until(() => target.IsMet, 2f, "The third shot missed the splash trap.");
            Assert.That(Objects<ParticleSystem>().Single(p => p.name == "FX_WaterSplash").isPlaying, Is.True);
            Assert.That(trap.LastXpGiven, Is.Positive);
            Assert.That(_session.PlayerLevel, Is.EqualTo(2));
            Assert.That(_level.Shot.AvailableClubs.Any(c => c.name == "Sledgehammer"), Is.True);
            Assert.That(_level.Goals.MetCount, Is.Zero);
            yield return WaitForRest();
        }

        IEnumerator WindAndKey()
        {
            var door = Find<DesertDoor>();
            var blocker = door.GetComponent<Collider>();
            var key = Find<DesertKey>();
            var gate = blocker.bounds;
            Assert.That(blocker.enabled && !blocker.isTrigger, Is.True);
            Assert.That(door.IsOpen || key.IsCollected, Is.False);

            // The first wind zone blows towards -Z across the diagonal tee shot.
            var ball = _level.Ball;
            var hammer = _level.Shot.AvailableClubs.Single(c => c.name == "Sledgehammer");
            _level.Shot.SelectClub(hammer);
            Shoot(-45f, 1f);
            yield return new WaitForSeconds(1.25f);
            Assert.That(Objects<SandWindZone>().Any(w => w.GetComponent<Collider>().bounds.Contains(ball.Position)), Is.True);
            Assert.That(ball.Position.y, Is.GreaterThan(1f));
            Assert.That(ball.Velocity.x + ball.Velocity.z, Is.LessThan(-0.5f), "Wind should deflect the flying ball.");
            yield return WaitForRest();

            var plate = Find<HotPlateZone>();
            var walker = _level.Avatar.GetComponent<CharacterWalker>();
            walker.enabled = false;
            walker.transform.position = plate.transform.position + Vector3.up * 0.25f;
            walker.enabled = true;
            yield return Until(() => walker.transform.position.y > plate.transform.position.y + 0.5f, 1f,
                "The hot plate did not launch the player.");
            _level.CameraRig.SetAimYaw(180f);
            Press(_keyboard.wKey);
            yield return Until(() => key.IsCollected, 1.5f, "Steering towards the key missed it.");
            Release(_keyboard.wKey);
            Assert.That(key.gameObject.activeSelf, Is.False);
            Assert.That(blocker.enabled, Is.True, "Keep the gate solid during its descent.");
            yield return Until(() => door.IsOpen, 3f, "The key did not open the arena gate.");
            Assert.That(blocker.enabled, Is.False);
            Assert.That(_level.Exit.IsOpen, Is.False, "The arena gate and level exit are separate.");
            _level.Shot.SelectClub(_level.Shot.AvailableClubs.Single(c => c.name == "Standard"));

            // Clear the steps on both sides while travelling below the stone arch.
            PlaceBall(new Vector3(gate.center.x, 0.1f, gate.min.z - 2f));
            Shoot(0f, 0.5f);
            yield return Until(() => ball.Position.z > gate.max.z + 0.5f, 2f, "The open gate still blocks the ball.");
            yield return WaitForRest();
        }

        IEnumerator BankAndRescue()
        {
            var puzzle = Find<LakeRescuePuzzle>();
            var golem = Find<LakeIceGolem>();
            Assert.That(_cup.Accepting, Is.False);
            var banked = false;
            _level.Ball.Collided += hit =>
            {
                if (hit.collider.name == "BankWall" && puzzle.State == RescueState.Guarded) banked = true;
            };
            Shoot(62.5f, 0.75f);
            yield return Until(() => puzzle.State != RescueState.Guarded, 4f, "The bank shot missed the lever.");
            Assert.That(banked, Is.True, "The ball must hit the bank before the lever.");
            Assert.That(puzzle.State, Is.EqualTo(RescueState.Turning));
            Assert.That(_cup.Accepting, Is.False);
            var east = Objects<BallHitTarget>().Single(t => t.name == "EastSwitch");
            Assert.That(east.Accepting, Is.False);
            yield return Until(() => east.Accepting, 2f, "The guardian's turn did not arm the east lever.");
            Assert.That(golem.State, Is.EqualTo(IceGolemState.Distracted));
            Assert.That(puzzle.State, Is.EqualTo(RescueState.EastSwitchReady));
            Assert.That(_cup.Accepting, Is.False);
            yield return WaitForRest();

            // Use a Standard shot through the east dogleg opening, from the south side of its wall.
            PlaceBall(new Vector3(12f, 0.1f, 50f));
            Shoot(YawTo(east.transform.position), 0.5f);
            yield return Until(() => east.IsMet, 5f, "The shot through the east gap missed the second lever.");
            Assert.That(_cup.Accepting, Is.True);
            Assert.That(puzzle.State, Is.EqualTo(RescueState.CupUnlocked));
            yield return WaitForRest();
        }

        IEnumerator FinishHole()
        {
            Assert.That(_level.Phase, Is.EqualTo(LevelPhase.Playing));
            Assert.That(_cup.Accepting, Is.True);
            PlaceBall(_cup.transform.position + Vector3.back * 1.6f + Vector3.up * 0.1f);
            Shoot(0f, 0f);
            yield return Until(() => _cup.IsMet, 2f, "The physical putt failed to register.");
            Assert.That(_level.Phase, Is.EqualTo(LevelPhase.Completed));
            Assert.That(_level.Exit.IsOpen, Is.True);
            Assert.That(_level.Danger.IsRunning, Is.False);
            Assert.That(_level.Avatar.IsWalking, Is.True);
            var scene = SceneManager.GetActiveScene();
            yield return Until(() => SceneManager.GetActiveScene() != scene, 10f, "Victory walk failed to advance.");
        }

        void PlaceBall(Vector3 position)
        {
            var ball = _level.Ball;
            Assert.That(ball.IsAtRest, Is.True);
            ball.GetComponent<Rigidbody>().position = position;
            ball.transform.position = position;
        }

        float YawTo(Vector3 target)
        {
            var offset = target - _level.Ball.Position;
            return Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
        }

        void Shoot(float yaw, float power)
        {
            // As in the #118 flow test, control the timing and aim without waiting for UI input.
            // Offset the upcoming random spread so a fixed shot stays reproducible with any skill unlocks.
            var shot = _level.Shot;
            Find<PlayerModeController>().SendMessage("EnterShooting");
            const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
            var marker = (PingPongGauge)typeof(ShotController).GetField("_marker", fields).GetValue(shot);
            marker.Begin();
            marker.Tick(power * shot.MarkerCycleSeconds * 0.5f);
            typeof(ShotController).GetField("_pointerOverUi", fields).SetValue(shot, false);
            var camera = Objects<Camera>().Single(c => c.CompareTag("MainCamera"));
            var wasEnabled = camera.enabled;
            camera.enabled = true;
            var state = Random.state;
            camera.transform.rotation = Quaternion.Euler(0f, yaw - Random.Range(-1f, 1f) * shot.AimConeDegrees * 0.5f, 0f);
            Random.state = state;
            Click(_mouse.leftButton);
            InputSystem.Update(); // Process the click before the next camera or power update.
            camera.enabled = wasEnabled;
            Assert.That(shot.Phase, Is.EqualTo(ShotPhase.InFlight));
        }

        IEnumerator WaitForRest() => Until(() => _level.Ball.IsAtRest, 22f, "Ball did not settle.");

        static IEnumerator Until(System.Func<bool> done, float seconds, string reason)
        {
            var deadline = Time.unscaledTime + seconds;
            while (!done() && Time.unscaledTime < deadline) yield return null;
            Assert.That(done(), Is.True, SceneManager.GetActiveScene().name + " — " + reason);
        }

        static T Find<T>() where T : Component => Objects<T>().Single();

        static T[] Objects<T>() where T : Component => SceneManager.GetActiveScene().GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>()).ToArray();
    }
}
#endif
