#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using Project3DGP.Game.Session;
using Project3DGP.Game.Showcase;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Project3DGP.Game.Tests
{
    /// <summary>
    /// The recording scenes (Magic > Showcase, #54, #160): the trailer autoplay must get through the whole game without
    /// helping itself, and every animation clip must play.
    /// </summary>
    public class ShowcaseSceneTests
    {
        const string Folder = "Assets/_Project/Scenes/Showcase/";

        static IEnumerator Load(string scene)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Folder + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            foreach (var autoplay in Object.FindObjectsByType<AutoplayShowcase>(FindObjectsSortMode.None))
                Object.Destroy(autoplay.gameObject);
            if (GameSession.Instance != null)
                Object.Destroy(GameSession.Instance.gameObject);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterShowcase"));
            foreach (var scene in Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt).ToList())
                if (scene != SceneManager.GetActiveScene() && !scene.name.StartsWith("InitTestScene"))
                    yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest, Timeout(180000)]
        public IEnumerator Autoplay_PlaysAllLevelsToTheEnding()
        {
            yield return Load("SC_Autoplay");
            var autoplay = Object.FindAnyObjectByType<AutoplayShowcase>();
            Time.timeScale = 3f;   // Restart set it to 1 in Start
            var start = Time.time;
            while (!autoplay.Finished && Time.time - start < 240f)
                yield return null;

            Assert.IsTrue(autoplay.Finished, "stuck at: " + autoplay.Beat);
            Assert.AreEqual(0, autoplay.Fallbacks, "the plan failed somewhere: see the [Autoplay] warnings");
            CollectionAssert.AreEqual(new[] { "L1_Garden", "L2_Desert", "L3_Lake" },
                GameSession.Instance.Data.RunResults.Select(r => r.LevelId).ToArray());
            var seconds = Time.time - start;
            Debug.Log($"[Autoplay] {seconds:0} s of video");
            Assert.That(seconds, Is.InRange(60f, 180f), "Form A: the trailer is 1-3 minutes");
        }

        [UnityTest]
        public IEnumerator Animations_EveryClipPlaysOnItsCharacter()
        {
            yield return Load("SC_Animations");
            var showcase = Object.FindAnyObjectByType<AnimationShowcase>();
            Assert.AreEqual(30, showcase.Count);
            for (var i = 0; i < showcase.Count; i++)
            {
                showcase.Select(i);
                yield return null;
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator Particles_EveryEffectEmits()
        {
            yield return Load("SC_Particles");
            var showcase = Object.FindAnyObjectByType<ParticleShowcase>();
            Assert.AreEqual(18, showcase.Stations.Count);
            Time.timeScale = 3f;
            for (var i = 0; i < showcase.Stations.Count; i++)
            {
                showcase.Select(i);
                var station = showcase.Stations[i];
                Assert.IsNotNull(station.Effect, station.Title);
                var start = Time.time;
                while (station.Effect.particleCount == 0 && Time.time - start < 5f)
                    yield return null;
                Assert.Greater(station.Effect.particleCount, 0, station.Title);
            }
        }

        [UnityTest]
        public IEnumerator Sounds_EveryEntryHasASound()
        {
            yield return Load("SC_Sounds");
            var showcase = Object.FindAnyObjectByType<SoundShowcase>();
            Assert.Greater(showcase.Entries.Count, 30);
            foreach (var entry in showcase.Entries)
                Assert.IsTrue(entry.Music != null || SoundShowcase.Resolve(entry)?.Pick() != null, entry.Title);
        }

        [UnityTest, Timeout(180000)]
        public IEnumerator Sounds_EveryActFinishesAndPlays()
        {
            yield return Load("SC_Sounds");
            var showcase = Object.FindAnyObjectByType<SoundShowcase>();
            var stage = Object.FindAnyObjectByType<SoundStage>();
            Time.timeScale = 4f;
            foreach (var entry in showcase.Entries.Where(e => e.Action != SoundAction.None))
            {
                var played = 0;
                stage.Perform(entry.Action, () => played++);
                var start = Time.time;
                while (stage.IsBusy && Time.time - start < 20f)
                    yield return null;
                Assert.IsFalse(stage.IsBusy, entry.Title + " never ends");
                Assert.Greater(played, 0, entry.Title + " never plays");
            }
        }
    }
}
#endif
