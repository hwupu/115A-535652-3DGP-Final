#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Desert;
using Project3DGP.Game.Levels.Garden;
using Project3DGP.Game.Levels.Lake;
using NUnit.Framework;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using Project3DGP.Game.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Project3DGP.Game.Tests
{
    public class SaveProgressTests
    {
        Scene _previous;
        GameObject _guard;
        GameSession _session;
        string _path;
        float _volume, _timeScale;

        [UnitySetUp]
        public IEnumerator OpenDesert()
        {
            _previous = SceneManager.GetActiveScene();
            _volume = AudioListener.volume;
            _timeScale = Time.timeScale;
            _path = Path.Combine(Application.temporaryCachePath, Path.GetRandomFileName());
            Assert.That(GameSession.Instance == null, Is.True, "Run from a fresh test session.");
            _guard = new GameObject("Save test camera guard", typeof(Ticket118HeadlessCameraGuard));
            Object.DontDestroyOnLoad(_guard);
            yield return SceneManager.LoadSceneAsync("L2_Desert", LoadSceneMode.Additive);
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("L2_Desert"));
            yield return null;
            _session = GameSession.Instance;
            Assert.That(_session.SaveStore, Is.TypeOf<JsonSaveStore>(), "Run Magic > Game > Add Save Store.");
            ((JsonSaveStore)_session.SaveStore).PathForTests = _path;
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene != _previous)
            {
                SceneManager.SetActiveScene(_previous.isLoaded ? _previous : SceneManager.CreateScene("Save test cleanup"));
                yield return SceneManager.UnloadSceneAsync(scene);
            }
            if (_session != null) Object.Destroy(_session.gameObject);
            Object.Destroy(_guard);
            File.Delete(_path);
            yield return null;
            AudioListener.volume = _volume;
            Time.timeScale = _timeScale;
        }

        static Button Continue => GameObject.Find("MainMenu/Menu/Box/Continue").GetComponent<Button>();

        [UnityTest]
        public IEnumerator WriteFailure_ReportsFailureAndDoesNotCreateASlot()
        {
            var level = Object.FindAnyObjectByType<LevelManager>();
            var menus = Object.FindAnyObjectByType<LevelMenus>();
            level.SetPaused(true);
            // A regular file cannot be the parent directory of a save.
            File.WriteAllText(_path, "occupied");
            ((JsonSaveStore)_session.SaveStore).PathForTests = Path.Combine(_path, "progress.json");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"^\[Save\] Could not save"));
            menus.Save();
            Assert.That(menus.transform.Find("PauseDialog/Box/Message").GetComponent<Text>().text,
                Is.EqualTo("Save failed."));
            Assert.That(_session.SaveStore.HasSave, Is.False);
            menus.Resume();
            yield return SceneManager.LoadSceneAsync(GameScenes.MainMenu);
            yield return null;
            Assert.That(Continue.interactable, Is.False);
        }

        [UnityTest]
        public IEnumerator PauseSave_ContinueRestoresProgressAndStrokes()
        {
            var level = Object.FindAnyObjectByType<LevelManager>();
            var menus = Object.FindAnyObjectByType<LevelMenus>();
            _session.RecordResult(new LevelResult(GameScenes.FirstLevel, 3, 40f, 9140));
            _session.Data.Settings.MasterVolume = 0.5f;
            level.Score.CountStroke(default);
            level.SetPaused(true);
            menus.Save();
            Assert.That(_session.SaveStore.HasSave, Is.True);
            _session.AddXp(200);
            menus.Save();
            Assert.That(menus.IsConfirmOpen, Is.True);
            menus.CancelOverwrite();
            menus.Resume();

            _session.Load(_session.NewGame());
            yield return SceneManager.LoadSceneAsync(GameScenes.MainMenu);
            yield return null;
            Assert.That(_session.Xp, Is.Zero);
            Assert.That(Continue.interactable, Is.True);
            Continue.onClick.Invoke();
            yield return null;
            yield return null;

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("L2_Desert"));
            Assert.That(Object.FindAnyObjectByType<LevelManager>().Score.Strokes, Is.EqualTo(1));
            Assert.That(_session.Xp, Is.EqualTo(140));
            Assert.That(_session.PlayerLevel, Is.EqualTo(2));
            Assert.That(_session.UnlockedClubs.Count, Is.GreaterThan(1));
            Assert.That(_session.GetBestResult(GameScenes.FirstLevel).Value.Score, Is.EqualTo(9140));
            Assert.That(_session.Data.RunResults, Has.Count.EqualTo(1));
            Assert.That(AudioListener.volume, Is.EqualTo(0.5f));
        }

        [UnityTest]
        public IEnumerator CorruptionAfterMenuOpens_LeavesTheSessionAloneAndDisablesContinue()
        {
            _session.SaveStore.Save(new SaveGame { LevelScene = "L2_Desert", Session = _session.Data });
            yield return SceneManager.LoadSceneAsync(GameScenes.MainMenu);
            yield return null;
            Assert.That(Continue.interactable, Is.True);
            var original = _session.Data;
            File.WriteAllText(_path, "{broken");
            Continue.onClick.Invoke();
            yield return null;
            Assert.That(Continue.interactable, Is.False);
            Assert.That(_session.Data, Is.SameAs(original));
            yield return SceneManager.LoadSceneAsync(GameScenes.MainMenu);
            yield return null;
            Assert.That(Continue.interactable, Is.False);
            Object.FindAnyObjectByType<MainMenuView>().StartGame();
            Assert.That(File.ReadAllText(_path), Is.EqualTo("{broken"), "Starting a run never replaces the slot.");
        }

        static T Find<T>() where T : Component => Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);

        IEnumerator RoundTrip()
        {
            var level = Find<LevelManager>();
            var scene = level.gameObject.scene.name;
            level.SetPaused(true);
            var menus = Find<LevelMenus>();
            menus.Save();
            if (menus.IsConfirmOpen) menus.ConfirmOverwrite();
            Assert.That(_session.SaveStore.TryLoad(out var save), Is.True);
            Assert.That(save.Version, Is.EqualTo(1));
            Assert.That(save.Attempt.Course, Is.EqualTo(scene));
            menus.Resume();

            // Recreate the singleton as well as the level. Never touch the player's real slot.
            Object.Destroy(_session.gameObject);
            yield return null;
            yield return SceneManager.LoadSceneAsync(GameScenes.MainMenu);
            _session = GameSession.Instance;
            ((JsonSaveStore)_session.SaveStore).PathForTests = _path;
            yield return null;
            Assert.That(Continue.interactable, Is.True);
            // Hold the simulation still for the first frame so even a moving shot can be compared.
            Time.timeScale = 0f;
            Continue.onClick.Invoke();
            yield return null;
            yield return null;
            level = Find<LevelManager>();
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(scene));
            Assert.That(_session.PendingResume, Is.Null);
            Assert.That(level.IsPaused, Is.False);
            Assert.That(level.Score.Strokes, Is.EqualTo(save.Attempt.Strokes));
            Assert.That(level.Danger.RemainingSeconds, Is.EqualTo(save.Attempt.Seconds).Within(0.001f));
            Assert.That(level.Modes.Mode, Is.EqualTo(save.Attempt.Mode));
            Assert.That(level.CameraRig.View, Is.EqualTo(save.Attempt.Camera.View));
            Assert.That(level.CameraRig.AimYaw, Is.EqualTo(save.Attempt.Camera.Yaw).Within(0.001f));
            Assert.That(Vector3.Distance(level.Avatar.transform.position, save.Attempt.PlayerPosition), Is.LessThan(0.001f));
            Assert.That(Vector3.Distance(level.Ball.Position, save.Attempt.Ball.Position), Is.LessThan(0.001f));
            // Kinematic demo shots follow the saved arc clock. PhysX derives their velocity on the next step.
            if (save.Attempt.Ball.Arc.Duration > 0f)
                Assert.That(level.Ball.Capture().Arc.Elapsed, Is.EqualTo(save.Attempt.Ball.Arc.Elapsed));
            else
                Assert.That(Vector3.Distance(level.Ball.Velocity, save.Attempt.Ball.Velocity), Is.LessThan(0.001f));
            Assert.That(_session.Xp, Is.EqualTo(save.Session.Xp));
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator Garden_RestoresAimAndCatWithoutAwardingSeedOrBonusAgain()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.FirstLevel);
            yield return null;
            yield return null;
            var level = Find<LevelManager>();
            Find<GardenSplashTrap>().GetComponent<BallHitTarget>().ForceMet();
            Find<XpCollectible>().Collect();
            var xp = _session.Xp;
            level.Shot.SelectClub(level.Shot.AvailableClubs.Last());
            var club = level.Shot.CurrentClub.name;
            level.DangerManager.Tick(85f);
            Assert.That(Find<GardenCat>().State, Is.EqualTo(CatState.Twitching));
            level.Modes.SendMessage("EnterShooting");
            level.CameraRig.SetAimYaw(75f);
            yield return new WaitForSeconds(0.15f);
            var power = level.Shot.PowerMarker01;
            yield return RoundTrip();
            level = Find<LevelManager>();
            Assert.That(level.Shot.CurrentClub.name, Is.EqualTo(club));
            Assert.That(level.Shot.PowerMarker01, Is.EqualTo(power).Within(0.001f));
            Assert.That(level.Shot.InputEnabled, Is.True);
            Assert.That(Find<GardenCat>().State, Is.EqualTo(CatState.Twitching));
            Assert.That(Find<GardenSplashTrap>().GetComponent<BallHitTarget>().IsMet, Is.True);
            var seeds = Object.FindObjectsByType<XpCollectible>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var seed = seeds.Single(x => x.IsCollected);
            Assert.That(seed.gameObject.activeSelf, Is.False);
            seed.Collect();
            Assert.That(_session.Xp, Is.EqualTo(xp));
        }

        [UnityTest]
        public IEnumerator Desert_ResumesDoorMotionAndStormAndPreservesOpenGate()
        {
            var level = Find<LevelManager>();
            level.DangerManager.Tick(220f);
            Find<DesertKey>().Collect();
            Find<DesertBannerBonus>().GetComponent<BallHitTarget>().ForceMet();
            yield return new WaitForSeconds(0.35f);
            var weather = Find<DesertSandstorm>().Strength;
            var golem = Find<DesertGolem>().transform.position;
            Assert.That(weather, Is.GreaterThan(0f));
            yield return RoundTrip();
            Assert.That(Find<DesertKey>().IsCollected, Is.True);
            Assert.That(Find<DesertDoor>().IsOpen, Is.False);
            Assert.That(Find<DesertSandstorm>().Strength, Is.EqualTo(weather).Within(0.001f));
            Assert.That(Vector3.Distance(golem, Find<DesertGolem>().transform.position), Is.LessThan(0.01f));
            Assert.That(Find<DesertBannerBonus>().GetComponent<BallHitTarget>().IsMet, Is.True);
            yield return new WaitForSeconds(2.5f);
            Assert.That(Find<DesertDoor>().IsOpen, Is.True);
            yield return RoundTrip();
            Assert.That(Find<DesertDoor>().IsOpen, Is.True);
            Assert.That(Find<DesertDoor>().GetComponent<Collider>().enabled, Is.False);
        }

        [UnityTest]
        public IEnumerator Lake_RestoresChainedLeversGuardianCracksAndWalkingMomentum()
        {
            yield return SceneManager.LoadSceneAsync("L3_Lake");
            yield return null;
            yield return null;
            var level = Find<LevelManager>();
            level.DangerManager.Tick(level.Danger.RemainingSeconds - 15f);
            Find<LakeRescuePuzzle>().GetComponent<BallHitTarget>().ForceMet();
            yield return new WaitForSeconds(2f);
            Assert.That(Find<LakeRescuePuzzle>().State, Is.EqualTo(RescueState.EastSwitchReady));
            var walker = level.Avatar.GetComponent<CharacterWalker>();
            walker.AddVelocityChange(new Vector3(1f, 2f, 3f));
            var velocity = walker.CaptureMotion().Velocity;
            Assert.That(level.Danger.State, Is.EqualTo(DangerState.Critical));
            var progress = LevelSnapshot.Capture(level).CrackProgress;
            Assert.That(progress, Is.GreaterThan(0f));
            yield return RoundTrip();
            level = Find<LevelManager>();
            Assert.That(Find<LakeRescuePuzzle>().State, Is.EqualTo(RescueState.EastSwitchReady));
            Assert.That(Find<LakeIceGolem>().State, Is.EqualTo(IceGolemState.Distracted));
            Assert.That(Find<LakeIceDanger>().State, Is.EqualTo(DangerState.Critical));
            Assert.That(LevelSnapshot.Capture(level).CrackProgress, Is.EqualTo(progress).Within(0.001f));
            Assert.That(level.Avatar.GetComponent<CharacterWalker>().CaptureMotion().Velocity, Is.EqualTo(velocity));
            Assert.That(Find<Cup>().Accepting, Is.False);
            var east = Object.FindObjectsByType<BallHitTarget>(FindObjectsSortMode.None).Single(t => t.name == "EastSwitch");
            Assert.That(east.Accepting, Is.True);
            east.ForceMet();
            yield return RoundTrip();
            Assert.That(Find<LakeRescuePuzzle>().State, Is.EqualTo(RescueState.CupUnlocked));
            Assert.That(Find<Cup>().Accepting, Is.True);
            Assert.That(Find<LevelManager>().Goals.MetCount, Is.EqualTo(3));
        }

        [UnityTest]
        public IEnumerator MovingShot_ResumesPhysicsAndSuspendsClockUntilRest()
        {
            yield return null;
            var level = Find<LevelManager>();
            level.Modes.SendMessage("EnterShooting");
            level.Shot.SendMessage("OnShoot");
            Assert.That(level.Shot.Phase, Is.EqualTo(ShotPhase.InFlight));
            yield return new WaitForFixedUpdate();
            yield return RoundTrip();
            level = Find<LevelManager>();
            Assert.That(level.Modes.Mode, Is.EqualTo(PlayerMode.BallInFlight));
            Assert.That(level.Shot.Phase, Is.EqualTo(ShotPhase.InFlight));
            Assert.That(level.Danger.IsRunning, Is.False);
            Assert.That(level.Score.Strokes, Is.EqualTo(1));
            level.Ball.ResetToLastValid();
            Assert.That(level.Modes.Mode, Is.EqualTo(PlayerMode.Walking));
            Assert.That(level.Shot.Phase, Is.EqualTo(ShotPhase.Aiming));
            Assert.That(level.Danger.IsRunning, Is.True);
            Assert.That(level.Score.Strokes, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator GuardianKick_DoesNotBecomeAPlayerShotOrSuspendTheTimer()
        {
            yield return null;
            var level = Find<LevelManager>();
            level.Ball.Hit(new Vector3(2f, 6f, 1f));
            yield return new WaitForFixedUpdate();
            yield return RoundTrip();
            level = Find<LevelManager>();
            Assert.That(level.Ball.IsAtRest, Is.False);
            Assert.That(level.Modes.Mode, Is.EqualTo(PlayerMode.Walking));
            Assert.That(level.Shot.Phase, Is.EqualTo(ShotPhase.Aiming));
            Assert.That(level.Danger.IsRunning, Is.True);
            Assert.That(level.Score.Strokes, Is.Zero);
        }

        [UnityTest]
        public IEnumerator ScriptedFlight_ContinuesToItsOriginalLandingWithoutExtraStrokes()
        {
            yield return null;
            var level = Find<LevelManager>();
            var landing = level.Ball.Position + Vector3.forward * 4f;
            Assert.That(level.Shot.TakeScriptedShot(landing, 0f), Is.True);
            yield return new WaitForSeconds(0.25f);
            yield return RoundTrip();
            level = Find<LevelManager>();
            yield return new WaitForSeconds(0.8f);
            Assert.That(level.Ball.IsAtRest, Is.True);
            Assert.That(Vector3.Distance(level.Ball.Position, landing), Is.LessThan(0.001f));
            Assert.That(level.Score.Strokes, Is.EqualTo(1));
            Assert.That(level.Danger.IsRunning, Is.True);
        }
    }
}
#endif
