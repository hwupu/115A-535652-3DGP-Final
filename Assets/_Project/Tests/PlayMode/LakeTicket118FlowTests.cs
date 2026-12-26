#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Core.Gauges;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Controls;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using Project3DGP.Game.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    // Test-only guard: stage/minimap scripts may activate cameras after sceneLoaded. Native NullGfx cannot render RTs.
    [DefaultExecutionOrder(31000)]
    public sealed class Ticket118HeadlessCameraGuard : MonoBehaviour
    {
        void LateUpdate() => DisableForNullGraphics();

        public static void DisableForNullGraphics()
        {
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            foreach (var camera in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                camera.enabled = false;
        }
    }

    /// <summary>
    /// Real ShotController -> Rigidbody -> rest/strokes, then actual authored WalkTo -> LevelManager.LoadNext -> Ending.
    /// Goal delivery is deterministic; this test does not claim to balance the natural rescue/bank challenge.
    /// </summary>
    public class LakeTicket118FlowTests
    {
        const string LakePath = "Assets/_Project/Scenes/L3_Lake.unity";
        Scene _previous, _lake, _ending;
        string _previousPath, _previousName;
        GameObject _cameraGuard;
        GameSession _previousSession, _ownedSession;
        GameSessionData _previousSessionData;
        GolfInput _input;
        bool _previousGameplay, _endingLoaded;
        float _previousScale, _previousCapture;
        UnityEngine.Random.State _previousRandom;
        int _shots, _rests;

        [SetUp]
        public void SetUp()
        {
            _previous = SceneManager.GetActiveScene();
            _previousPath = _previous.path;
            _previousName = _previous.name;
            _previousScale = Time.timeScale;
            _previousCapture = Time.captureDeltaTime;
            _previousRandom = UnityEngine.Random.state;
            UnityEngine.Random.InitState(118);
            Time.timeScale = 1f;
            Time.captureDeltaTime = 1f / 60f;
            _shots = _rests = 0;
            _endingLoaded = false;
            _previousSession = GameSession.Instance;
            _previousSessionData = _previousSession != null ? JsonUtility.FromJson<GameSessionData>(JsonUtility.ToJson(_previousSession.Data)) : null;
            _input = AssetDatabase.LoadAssetAtPath<GolfInput>("Assets/_Project/Settings/Input/GolfInput.asset");
            if (_input != null) _previousGameplay = _input.GameplayEnabled;
            _cameraGuard = new GameObject("Ticket118 headless camera guard (test only)");
            _cameraGuard.AddComponent<Ticket118HeadlessCameraGuard>();
            Object.DontDestroyOnLoad(_cameraGuard);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            Scene restored;
            if (_previous.IsValid() && _previous.isLoaded)
                restored = _previous;
            else if (!_previousName.StartsWith("InitTestScene", StringComparison.Ordinal) &&
                     !string.IsNullOrEmpty(_previousPath) && File.Exists(_previousPath))
                restored = EditorSceneManager.LoadSceneInPlayMode(_previousPath, new LoadSceneParameters(LoadSceneMode.Additive));
            else
                // Reloading the test runner's bootstrap asset would instantiate another test controller.
                restored = SceneManager.CreateScene("Ticket118 restored test scene");
            SceneManager.SetActiveScene(restored);
            foreach (var scene in new[] { _lake, _ending })
                if (scene.IsValid() && scene.isLoaded && scene != restored)
                    yield return SceneManager.UnloadSceneAsync(scene);
            if (_ownedSession != null) Object.Destroy(_ownedSession.gameObject);
            if (_previousSession != null && _previousSessionData != null) _previousSession.Load(_previousSessionData);
            if (_cameraGuard != null) Object.Destroy(_cameraGuard);
            yield return null;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (_input != null) _input.GameplayEnabled = _previousGameplay;
            Time.captureDeltaTime = _previousCapture;
            Time.timeScale = _previousScale;
            UnityEngine.Random.state = _previousRandom;
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Ticket118HeadlessCameraGuard.DisableForNullGraphics();
            if (scene.path == LakePath) _lake = scene;
            if (scene.name == GameScenes.Ending)
            {
                _ending = scene;
                _endingLoaded = true;
            }
        }

        IEnumerator StartLake()
        {
            yield return SceneManager.LoadSceneAsync(LakePath, LoadSceneMode.Additive);
            _lake = SceneManager.GetSceneByName("L3_Lake");
            SceneManager.SetActiveScene(_lake);
            yield return null;
            yield return null; // PlayerModeController.Start enables walking one frame after the other Start methods.
            if (GameSession.Instance != _previousSession) _ownedSession = GameSession.Instance;
        }

        [UnityTest]
        public IEnumerator SavedLake_CountdownAloneRevealsCracksThenSlipsAndFails()
        {
            // Let the regular Unity Update loop consume the full budget. No shortcuts, shots or manual ticks.
            Time.captureDeltaTime = 0.1f;
            yield return StartLake();
            var manager = InScene<LevelManager>(_lake).Single();
            var danger = manager.Danger;
            var ice = InScene<LakeIceDanger>(_lake).Single();
            var hud = InScene<HudView>(_lake).Single();
            Assert.That(hud.Flow.Danger, Is.SameAs(danger));
            var deck = InScene<Collider>(_lake).Single(c => c.name == "CollapsingDeck");
            var lines = deck.transform.parent.parent.GetComponentsInChildren<LineRenderer>();
            var cracks = lines.Where(l => !l.loop).ToArray();
            var edges = lines.Where(l => l.loop).ToArray();
            Assert.That(cracks, Is.Not.Empty);
            Assert.That(edges.Length, Is.EqualTo(4));
            Assert.That(danger.RemainingSeconds, Is.InRange(215f, 216f));
            Assert.That(lines.All(l => !l.enabled), Is.True);

            IEnumerator At(float remaining, DangerState expected)
            {
                for (var frames = 0; frames < 1900 && danger.RemainingSeconds > remaining; frames++)
                    yield return null;
                Assert.That(danger.RemainingSeconds, Is.InRange(remaining - 0.25f, remaining));
                Assert.That(danger.State, Is.EqualTo(expected));
                Assert.That(ice.State, Is.EqualTo(expected));
                TestContext.WriteLine($"L3 countdown {danger.RemainingSeconds:F1}s, {ice.State}, {cracks.Count(l => l.enabled)} cracks, {edges.Count(l => l.enabled)} edges");
            }

            var tee = cracks.Single(l => l.name == "Tee_Spine");
            var finish = cracks.Single(l => l.name == "Finish_Spine");
            var fork = cracks.Single(l => l.name == "Tee_ForkA");
            var link = cracks.Single(l => l.name == "Tee_To_Switch");
            var next = cracks.Single(l => l.name == "Switch_Spine");
            var block = new MaterialPropertyBlock();
            float LengthShown(LineRenderer line)
            {
                line.GetPropertyBlock(block);
                return block.GetFloat("_Reveal");
            }

            // Hairlines begin after 10 seconds. Ribbon lengths then follow the remaining 206-second span.
            yield return At(207f, DangerState.Normal);
            Assert.That(lines.All(l => !l.enabled), Is.True);
            yield return At(205f, DangerState.Normal);
            Assert.That(tee.enabled, Is.True);
            Assert.That(cracks.Count(l => l.enabled), Is.EqualTo(1));
            var tip = LengthShown(tee);
            Assert.That(tip, Is.GreaterThan(0f).And.LessThan(0.25f));
            Assert.That(fork.enabled, Is.False);
            yield return At(197.5f, DangerState.Normal);
            Assert.That(LengthShown(tee), Is.GreaterThan(tip).And.LessThan(1f));
            Assert.That(fork.enabled, Is.True);
            Assert.That(LengthShown(link), Is.GreaterThan(0f).And.LessThan(1f));
            Assert.That(next.enabled, Is.False);
            yield return At(180f, DangerState.Normal);
            Assert.That(LengthShown(tee), Is.EqualTo(1f));
            Assert.That(LengthShown(link), Is.EqualTo(1f));
            Assert.That(next.enabled, Is.True);
            yield return At(139f, DangerState.Normal);
            int middle = cracks.Count(l => l.enabled);
            Assert.That(middle, Is.InRange(5, cracks.Length - 1));
            Assert.That(finish.enabled, Is.False);
            yield return At(61f, DangerState.Normal);
            Assert.That(cracks.Count(l => l.enabled), Is.GreaterThan(middle));
            Assert.That(edges.All(l => !l.enabled), Is.True);
            yield return At(59f, DangerState.Warning);
            int warning = cracks.Count(l => l.enabled);
            Assert.That(warning, Is.LessThan(cracks.Length));
            Assert.That(finish.enabled, Is.False);
            yield return At(47f, DangerState.Warning);
            Assert.That(finish.enabled, Is.True);
            Assert.That(cracks.Count(l => l.enabled), Is.GreaterThan(warning));
            Assert.That(edges.All(l => !l.enabled), Is.True);
            yield return At(19f, DangerState.Critical);
            Assert.That(edges.All(l => l.enabled), Is.True);
            Assert.That(cracks.Any(l => !l.enabled || LengthShown(l) < 1f), Is.True);
            Assert.That(deck.enabled, Is.True);
            yield return At(1f, DangerState.Critical);
            Assert.That(cracks.All(l => l.enabled), Is.True);
            yield return At(0f, DangerState.Failed);
            Assert.That(manager.Phase, Is.EqualTo(LevelPhase.Failed));
            Assert.That(deck.enabled, Is.False);
        }

        [UnityTest]
        public IEnumerator SavedLake_DangerSpreadsPlungesThroughIceAndReloadsOnRetry()
        {
            yield return StartLake();
            var manager = InScene<LevelManager>(_lake).Single();
            var ice = InScene<LakeIceDanger>(_lake).Single();
            var camera = InScene<Camera>(_lake).Single(c => c.CompareTag("MainCamera"));
            var deck = InScene<Collider>(_lake).Single(c => c.name == "CollapsingDeck");
            var home = deck.transform.position;
            var lines = InScene<LineRenderer>(_lake).Where(l => l.transform.IsChildOf(
                deck.transform.parent.parent)).ToArray();
            var cracks = lines.Where(l => !l.loop).ToArray();
            var edges = lines.Where(l => l.loop).ToArray();
            var patches = InScene<Collider>(_lake).Where(c => edges.Any(l => l.name == "Edge_" + c.name)).ToArray();
            Assert.That(lines.All(l => !l.enabled), Is.True);
            Assert.That(patches.Length, Is.EqualTo(4));
            Assert.That(patches.All(c => c.sharedMaterial.dynamicFriction > 0f), Is.True);
            Assert.That(ice.State, Is.EqualTo(DangerState.Normal));

            GodKeys.SkipTo(DangerState.Warning);
            Assert.That(ice.State, Is.EqualTo(DangerState.Warning));
            yield return new WaitForSeconds(1.6f);
            var catchingUp = cracks.Count(l => l.enabled);
            Assert.That(catchingUp, Is.InRange(1, cracks.Length - 1));
            yield return new WaitForSeconds(1.6f);
            Assert.That(cracks.Count(l => l.enabled), Is.GreaterThan(catchingUp).And.LessThan(cracks.Length));
            Assert.That(edges.All(l => !l.enabled), Is.True);
            GodKeys.SkipTo(DangerState.Critical);
            Assert.That(ice.State, Is.EqualTo(DangerState.Critical));
            Assert.That(edges.All(l => l.enabled), Is.True);
            Assert.That(patches.All(c => c.sharedMaterial.dynamicFriction == 0f), Is.True);
            Assert.That(deck.enabled, Is.True);

            var plunge = InScene<LakeBreakthrough>(_lake).Single();
            Assert.That(plunge.gameObject.activeSelf, Is.False);
            var slab = plunge.transform.Find("Slab_00");
            var startAngle = slab.localRotation;
            var mask = camera.cullingMask;
            var feet = manager.Avatar.transform.position;
            var hud = InScene<HudView>(_lake).Single().GetComponentInParent<Canvas>();
            manager.CameraRig.SetView(CameraView.FirstPerson);
            // The time-up sequence runs on the realtime clock, independently of captureDeltaTime.
            GodKeys.TimeUp();
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.That(manager.Phase, Is.EqualTo(LevelPhase.Failed));
            Assert.That(deck.enabled, Is.False);
            Assert.That(deck.transform.position, Is.EqualTo(home));
            Assert.That(plunge.gameObject.activeInHierarchy, Is.True);
            Assert.That(plunge.transform.position, Is.EqualTo(feet));
            Assert.That(hud.enabled, Is.False);
            Assert.That(camera.cullingMask, Is.EqualTo(1 << plunge.gameObject.layer));
            var offset = feet + Vector3.up * 0.6f - camera.transform.position;
            Assert.That(Vector3.Angle(camera.transform.forward, offset), Is.LessThan(2f));
            Assert.That(manager.Avatar.GetComponentsInChildren<Renderer>().Any(r =>
                r.gameObject.layer == plunge.gameObject.layer && r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly), Is.True);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(deck.transform.position.y, Is.InRange(home.y - 1.95f, home.y - 0.05f));
            yield return new WaitForSecondsRealtime(0.6f);
            Assert.That(deck.transform.position, Is.EqualTo(home + Vector3.down * 2f));
            Assert.That(Quaternion.Angle(slab.localRotation, startAngle), Is.GreaterThan(30f));
            yield return new WaitForSecondsRealtime(0.25f);
            Assert.That(manager.Avatar.transform.position.y, Is.LessThan(feet.y - 0.9f));
            Assert.That(plunge.GetComponentInChildren<ParticleSystem>().particleCount, Is.Positive);
            Assert.That(InScene<LevelMenus>(_lake).Single().IsTimeUpOpen, Is.False);
            yield return new WaitForSecondsRealtime(1.65f);
            Assert.That(InScene<LevelMenus>(_lake).Single().IsTimeUpOpen, Is.True);
            Assert.That(manager.Avatar.transform.position.y, Is.LessThan(feet.y - 2f));

            var previousLake = _lake;
            manager.Retry();
            yield return Until(() => _lake != previousLake && _lake.isLoaded, 8f, "Retry did not reload L3.");
            yield return null;
            Assert.That(InScene<LakeIceDanger>(_lake).Single().State, Is.EqualTo(DangerState.Normal));
            Assert.That(InScene<LakeBreakthrough>(_lake).Single().gameObject.activeSelf, Is.False);
            Assert.That(InScene<Camera>(_lake).Single(c => c.CompareTag("MainCamera")).cullingMask, Is.EqualTo(mask));
            Assert.That(InScene<HudView>(_lake).Single().GetComponentInParent<Canvas>().enabled, Is.True);
            Assert.That(InScene<LevelManager>(_lake).Single().Danger.RemainingSeconds, Is.InRange(215f, 216f));
            var reset = InScene<Collider>(_lake).Single(c => c.name == "CollapsingDeck");
            Assert.That(reset.enabled, Is.True);
            Assert.That(reset.transform.position, Is.EqualTo(home));
            Assert.That(reset.transform.parent.parent.GetComponentsInChildren<LineRenderer>().All(l => !l.enabled), Is.True);
            Assert.That(InScene<Collider>(_lake).Count(c => c.sharedMaterial != null &&
                c.sharedMaterial.name == "MarkedIce" && c.sharedMaterial.dynamicFriction > 0f &&
                (c.name.EndsWith("MarkedIce") || c.name.StartsWith("CriticalApron"))), Is.EqualTo(4));
        }

        [UnityTest]
        public IEnumerator SavedLake_LastBudgetShotCanRollIntoTheCupThroughTheNarrowGate()
        {
            yield return StartLake();
            var manager = InScene<LevelManager>(_lake).Single();
            var cup = InScene<Cup>(_lake).Single();
            foreach (var goal in manager.Goals.GetComponentsInChildren<LevelGoal>(true))
                if (goal is not Cup) goal.ForceMet();
            var finish = cup.GetComponent<LakeHoleFinish>();
            var burst = InScene<ParticleSystem>(_lake).Single(p => p.name == "FX_Confetti");
            var victory = finish.GetComponent<AudioSource>();
            Assert.That(victory.clip.name, Is.EqualTo("LakeVictory"));
            Assert.That(burst.isPlaying || victory.isPlaying, Is.False);
            var start = InScene<LakeCourseExpansion>(_lake).Single().ShotRoute.Single(p => p.name == "FinalSetup").position;
            manager.Ball.GetComponent<Rigidbody>().position = start + Vector3.up * 0.1f;
            manager.Ball.transform.position = start + Vector3.up * 0.1f;
            manager.DangerManager.Tick(manager.Danger.RemainingSeconds - 5f);
            Assert.That(manager.Danger.State, Is.EqualTo(DangerState.Critical));
            Assert.That(InScene<LakeBreakthrough>(_lake).Single().gameObject.activeSelf, Is.False);
            manager.DangerManager.ApplyShot(default);
            Assert.That(manager.Danger.RemainingSeconds, Is.Zero);
            var aim = cup.transform.position - start;
            var yaw = Mathf.Atan2(aim.x, aim.z) * Mathf.Rad2Deg;
            manager.Ball.Hit(ShotMath.Velocity(manager.Shot.CurrentClub, yaw, 0.78f, 0f));
            yield return Until(() => cup.IsMet || manager.Ball.IsAtRest, 12f, "The ball never reached the cup or came to rest.");
            Assert.That(cup.IsMet, Is.True, "Final shot stopped at " + manager.Ball.Position);
            Assert.That(manager.Phase, Is.EqualTo(LevelPhase.Completed));
            Assert.That(manager.Danger.State, Is.EqualTo(DangerState.Critical));
            Assert.That(InScene<Collider>(_lake).Single(c => c.name == "CollapsingDeck").enabled, Is.True);
            Assert.That(victory.isPlaying && burst.isPlaying, Is.True);
            yield return new WaitForSeconds(0.45f);
            Assert.That(manager.Ball.Position.y, Is.LessThan(cup.transform.position.y));
            Assert.That(manager.Ball.GetComponentsInChildren<Renderer>().Any(r => r.enabled), Is.False);
            Assert.That(manager.Phase, Is.EqualTo(LevelPhase.Completed));
        }

        [UnityTest]
        public IEnumerator NormalShotsCompleteThroughRest_ThenTheVictoryWalkActuallyLoadsEnding()
        {
            yield return StartLake();
            var manager = InScene<LevelManager>(_lake).Single();
            var modes = InScene<PlayerModeController>(_lake).Single();
            var ball = manager.Ball;
            var shot = manager.Shot;
            Assert.That(manager.Phase, Is.EqualTo(LevelPhase.Playing));
            Assert.That(modes.Mode, Is.EqualTo(PlayerMode.Walking));
            Assert.That(shot.CurrentClub, Is.Not.Null);
            shot.ShotTaken += _ => _shots++;
            ball.CameToRest += () => _rests++;
            var config = (Project3DGP.Game.Danger.DangerConfig)new SerializedObject(manager.DangerManager)
                .FindProperty("config").objectReferenceValue;
            Assert.That(config, Is.Not.Null);

            for (var attempt = 0; attempt < 2; attempt++)
            {
                // Simulate reaching the ball via the real mode transition. The subsequent shot path is ordinary physics,
                // not TakeScriptedShot/FlyTo, and uses the authored club, marker and all production event subscribers.
                Invoke(modes, "EnterShooting");
                Assert.That(modes.Mode, Is.EqualTo(PlayerMode.Shooting));
                Assert.That(shot.InputEnabled, Is.True);
                var marker = (PingPongGauge)typeof(ShotController).GetField("_marker", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(shot);
                marker.Begin(); // Deterministic low power keeps this shared-flow check within the opening area.
                typeof(ShotController).GetField("_pointerOverUi", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(shot, false);
                var start = ball.Position;
                var seconds = manager.Danger.RemainingSeconds;
                Invoke(shot, "OnShoot");

                Assert.That(_shots, Is.EqualTo(attempt + 1));
                Assert.That(manager.Strokes.Strokes, Is.EqualTo(attempt + 1));
                Assert.That(shot.Phase, Is.EqualTo(ShotPhase.InFlight));
                Assert.That(modes.Mode, Is.EqualTo(PlayerMode.BallInFlight));
                Assert.That(ball.GetComponent<Rigidbody>().isKinematic, Is.False, "The actual ball must use physics rather than scripted flight.");
                Assert.That(manager.Danger.RemainingSeconds, Is.EqualTo(Mathf.Max(0f, seconds - config.ShotCostSeconds)).Within(0.02f));
                Assert.That(manager.Danger.IsRunning, Is.False);
                yield return Until(() => ball.IsAtRest && shot.Phase == ShotPhase.Aiming, 25f, "The physical shot never returned to its normal rest/aiming state.");
                Assert.That(Vector3.Distance(ball.Position, start), Is.GreaterThan(0.1f));
                Assert.That(_rests, Is.EqualTo(attempt + 1));
                Assert.That(ball.LastStopTimedOut, Is.False);
                Assert.That(manager.Phase, Is.EqualTo(LevelPhase.Playing));
                Assert.That(modes.Mode, Is.EqualTo(PlayerMode.Walking));
                Assert.That(manager.Danger.IsRunning, Is.True);
            }

            var cup = InScene<Cup>(_lake).Single();
            Assert.That(cup.Accepting, Is.False);
            // Deterministic goal delivery isolates exit wiring; the human test still plays the authored bank/rescue route.
            manager.Avatar.TeleportTo(cup.transform.position, 0f);
            foreach (var goal in manager.Goals.GetComponentsInChildren<LevelGoal>(true))
                if (goal is not Cup) goal.ForceMet();
            Assert.That(cup.Accepting, Is.True);
            var target = manager.Exit.WalkTarget.position;
            cup.ForceMet();
            Assert.That(manager.Phase, Is.EqualTo(LevelPhase.Completed));
            Assert.That(manager.Exit.IsOpen, Is.True);
            Assert.That(manager.Avatar.IsWalking, Is.True);
            Assert.That(_endingLoaded, Is.False, "Ending must wait for the actual walk-arrival callback.");
            var closest = Vector3.Distance(manager.Avatar.transform.position, target);
            var initialDistance = closest;
            for (var seconds = 0f; !_endingLoaded && seconds < 20f; seconds += Time.deltaTime)
            {
                if (manager != null) closest = Mathf.Min(closest, Vector3.Distance(manager.Avatar.transform.position, target));
                yield return null;
            }
            Assert.That(initialDistance, Is.GreaterThan(0.5f));
            Assert.That(closest, Is.LessThan(0.2f), "The avatar must really reach the gate target before the scene changes.");
            Assert.That(_endingLoaded, Is.True, "The real LevelManager.LoadNext callback must load Ending for L3.");
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(GameScenes.Ending));
            var view = InScene<EndingView>(_ending).Single();
            var rescue = InScene<EndingRescue>(_ending).Single();
            Assert.That(rescue.isActiveAndEnabled, Is.True);
            Assert.That(view.gameObject.activeSelf, Is.False);
            rescue.GetComponentInChildren<UnityEngine.UI.Button>().onClick.Invoke(); // Skip
            yield return null;
            Assert.That(rescue.gameObject.activeSelf, Is.False);
            Assert.That(view.isActiveAndEnabled, Is.True);
            Assert.That(view.transform.Find("Summary").GetComponent<UnityEngine.UI.Text>().text,
                Is.EqualTo(EndingView.Format(GameSession.Instance.Data.RunResults)));
            Assert.That(GameSession.Instance.Data.RunResults.Any(result => result.LevelId == "L3_Lake" && result.Strokes == 2), Is.True);
            LogAssert.NoUnexpectedReceived();
        }

        static T[] InScene<T>(Scene scene) where T : Component => scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();

        static void Invoke(object target, string method)
        {
            var info = target.GetType().GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(info, Is.Not.Null, "Missing test seam " + method);
            info.Invoke(target, null);
        }

        static IEnumerator Until(Func<bool> condition, float seconds, string failure)
        {
            for (var elapsed = 0f; !condition() && elapsed < seconds; elapsed += Time.fixedDeltaTime)
                yield return new WaitForFixedUpdate();
            Assert.That(condition(), Is.True, failure);
        }
    }
}
#endif
