#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Session;
using Project3DGP.Game.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Project3DGP.Game.Tests
{
    public class EndingRescueTests
    {
        [UnityTest]
        public IEnumerator SavedEnding_ChaseEscapeReturnThenCreditsAndBack()
        {
            float scale = Time.timeScale;
            var previousSession = GameSession.Instance;
            Scene ending = default;
            try
            {
                Time.timeScale = 0f;
                yield return SceneManager.LoadSceneAsync(GameScenes.Ending, LoadSceneMode.Additive);
                ending = SceneManager.GetSceneByName(GameScenes.Ending);
                Ticket118HeadlessCameraGuard.DisableForNullGraphics();
                var sceneRoots = ending.GetRootGameObjects();
                var rescue = sceneRoots.SelectMany(r => r.GetComponentsInChildren<EndingRescue>(true)).Single();
                var results = sceneRoots.SelectMany(r => r.GetComponentsInChildren<EndingView>(true)).Single();
                var credits = sceneRoots.SelectMany(r => r.GetComponentsInChildren<EndingCredits>(true)).Single();
                Assert.That(results.gameObject.activeSelf || credits.gameObject.activeSelf, Is.False);
                var gate = rescue.transform.Find("Frozen Lake/Tower/Gate");
                var princess = rescue.transform.Find("Princess");
                var cat = rescue.transform.Find("Cat");
                var ball = rescue.transform.Find("Ball");
                Assert.That(gate.gameObject.activeSelf, Is.True);
                Assert.That(princess.position.z, Is.GreaterThan(gate.position.z));
                float guard = cat.position.x;

                rescue.Tick(2.2f);
                Assert.That(gate.gameObject.activeSelf, Is.False);
                Assert.That(cat.position.x, Is.GreaterThan(guard));
                rescue.Tick(2.2f);
                Assert.That(princess.position.z, Is.LessThan(gate.position.z));
                Assert.That(Vector3.Distance(cat.position, ball.position), Is.LessThan(1.2f));
                rescue.Tick(2.1f);
                Assert.That(ball.position.x, Is.LessThan(princess.position.x));
                Assert.That(results.gameObject.activeSelf, Is.False);
                rescue.Tick(1.5f);
                Ticket118HeadlessCameraGuard.DisableForNullGraphics();
                yield return null;

                Assert.That(rescue.gameObject.activeSelf, Is.False);
                Assert.That(results.GetComponentInChildren<CharacterStageView>().isActiveAndEnabled, Is.True);
                var open = results.transform.Find("Credits").GetComponent<Button>();
                open.onClick.Invoke();
                Assert.That(credits.isActiveAndEnabled, Is.True);
                Assert.That(results.gameObject.activeSelf, Is.False);
                var scroll = credits.GetComponentInChildren<ScrollRect>();
                var entries = scroll.content.GetComponent<Text>().text;
                Assert.That(scroll.content.rect.height, Is.GreaterThan(scroll.viewport.rect.height));
                foreach (var row in File.ReadLines("CREDITS.md").Where(line => line.StartsWith("| ")).Skip(1))
                    foreach (var cell in row.Trim('|').Split('|'))
                        Assert.That(entries, Does.Contain(cell.Trim()));
                scroll.verticalNormalizedPosition = 0f;
                var back = credits.GetComponentInChildren<Button>();
                back.onClick.Invoke();
                Assert.That(results.isActiveAndEnabled, Is.True);
                Assert.That(rescue.gameObject.activeSelf, Is.False);
                open.onClick.Invoke();
                Assert.That(scroll.verticalNormalizedPosition, Is.EqualTo(1f).Within(0.001f));
                back.onClick.Invoke();
                Ticket118HeadlessCameraGuard.DisableForNullGraphics();
            }
            finally
            {
                Time.timeScale = scale;
                if (GameSession.Instance != null && GameSession.Instance != previousSession)
                    Object.Destroy(GameSession.Instance.gameObject);
                if (ending.IsValid() && ending.isLoaded) SceneManager.UnloadSceneAsync(ending);
            }
            yield return null;
            Assert.That(GameSession.Instance, Is.SameAs(previousSession));
        }
    }
}
#endif
