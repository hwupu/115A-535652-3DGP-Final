using System.Collections;
using System.Linq;
using NUnit.Framework;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Player;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using Project3DGP.Game.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Project3DGP.Game.Tests
{
    /// <summary>Exercise the real saved Lake's startup and goal-to-exit flow; physical shot balance stays a human check.</summary>
    public class LakePlayableFlowTests
    {
        Scene _lake, _previous;
        GameSession _ownedSession;

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            if (_previous.IsValid() && _previous.isLoaded)
                SceneManager.SetActiveScene(_previous);
            if (_lake.IsValid() && _lake.isLoaded)
                yield return SceneManager.UnloadSceneAsync(_lake);
            if (_ownedSession != null)
                Object.Destroy(_ownedSession.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator SavedLake_StartsWithMenusAndExplore_AndRescueThenCupOpensTheExit()
        {
            _previous = SceneManager.GetActiveScene();
            var previousSession = GameSession.Instance;
            SceneManager.sceneLoaded += ConfigureHeadlessPreview;
            try
            {
                yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/L3_Lake.unity", LoadSceneMode.Additive);
            }
            finally
            {
                SceneManager.sceneLoaded -= ConfigureHeadlessPreview;
            }
            _lake = SceneManager.GetSceneByName("L3_Lake");
            SceneManager.SetActiveScene(_lake);
            yield return null; // Let the scene's Start methods bind the authored flow and UI.
            if (GameSession.Instance != previousSession)
                _ownedSession = GameSession.Instance;

            var manager = InScene<LevelManager>().Single();
            Assert.That(manager.Phase, Is.EqualTo(LevelPhase.Playing));
            Assert.That(manager.Danger.IsRunning, Is.True);
            Assert.That(InScene<LevelMenus>().Single().isActiveAndEnabled, Is.True);
            Assert.That(InScene<HudView>().Single().isActiveAndEnabled, Is.True);
            Assert.That(InScene<PlayerModeController>().Single().Mode, Is.EqualTo(PlayerMode.Walking));
            Assert.That(manager.Ball.IsAtRest, Is.True);
            Assert.That(InScene<GolferAvatarTestWiring>(), Is.Empty, "Only the real level flow should run.");
            var rescue = InScene<BallHitTarget>().Single(t => t.name == "RescueSwitch");
            var cup = InScene<Cup>().Single();
            Assert.That(cup.Accepting, Is.False, "The rescue switch must precede the final cup.");

            rescue.ForceMet(); // Deterministic goal delivery; the natural ricochet is checked in the human demo.
            Assert.That(cup.Accepting, Is.True);
            cup.ForceMet();

            Assert.That(manager.Phase, Is.EqualTo(LevelPhase.Completed));
            Assert.That(manager.Exit.IsOpen, Is.True);
            Assert.That(manager.Danger.IsRunning, Is.False);
            Assert.That(manager.Avatar.IsWalking, Is.True, "The saved exit must start the automatic victory walk.");
            Assert.That(manager.Shot.InputEnabled, Is.False);
            // Keep this fixture in its loaded scene; the separate manual playthrough follows the walk into Ending.
            manager.Avatar.TeleportTo(manager.Ball.Position, 0f);
            LogAssert.NoUnexpectedReceived();
        }

        T[] InScene<T>() where T : Component => _lake.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();

        static void ConfigureHeadlessPreview(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "L3_Lake" || SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                return;
            // URP off-screen stage/minimap rendering needs a graphics device. Only the headless flow fixture
            // disables these runtime cameras; authored assets remain unchanged and visual QA stays in the Editor.
            foreach (var camera in scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Camera>(true)))
                camera.enabled = false;
        }
    }
}
