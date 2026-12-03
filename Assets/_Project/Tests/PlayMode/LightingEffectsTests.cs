using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Flow;
using Project3DGP.Game.UI;
using UnityEngine;
using UnityEngine.TestTools;

namespace Project3DGP.Game.Tests
{
    /// <summary>
    /// #74 lighting and scene effects: the exit glows only once it opens; the danger volume is off until Critical,
    /// then pulses, and holds at time up.
    /// </summary>
    public class LightingEffectsTests
    {
        readonly List<GameObject> _objects = new();

        [TearDown]
        public void TearDown()
        {
            foreach (var go in _objects)
                if (go != null) Object.Destroy(go);
            _objects.Clear();
        }

        GameObject New(string name)
        {
            var go = new GameObject(name);
            go.SetActive(false);
            _objects.Add(go);
            return go;
        }

        [UnityTest]
        public IEnumerator ExitGlow_IsOffUntilTheExitOpens_ThenLightsUp()
        {
            var exitObject = New("Gate");
            var exit = exitObject.AddComponent<LevelExit>();
            var glowObject = New("ExitGlow");
            glowObject.transform.SetParent(exitObject.transform, false);
            var light = glowObject.AddComponent<Light>();
            light.intensity = 5f;
            var glow = glowObject.AddComponent<ExitGlow>();
            glowObject.SetActive(true);
            exitObject.SetActive(true);
            yield return null;

            Assert.That(light.enabled, Is.False);
            Assert.That(glow.IsGlowing, Is.False);

            exit.Open();
            yield return new WaitForSeconds(1.5f);   // past the 1.2 s fade

            Assert.That(glow.IsGlowing, Is.True);
            Assert.That(light.enabled, Is.True);
            Assert.That(light.intensity, Is.GreaterThan(3f));
        }

        [UnityTest]
        public IEnumerator DangerVignette_OnlyAtCriticalAndTimeUp()
        {
            var flowObject = New("Flow");
            var flow = flowObject.AddComponent<UiTestLevelFlow>();
            flow.SetForTests(total: 100f, cost: 10f);   // Warning at 50 s left, Critical at 20 s left
            var volumeObject = New("Danger Volume");
            var vignette = volumeObject.AddComponent<DangerVignette>();
            vignette.SetFlowForTests(flow);
            flowObject.SetActive(true);
            volumeObject.SetActive(true);
            yield return null;   // both Starts

            Assert.That(vignette.TargetWeight(0f), Is.EqualTo(0f));
            flow.SetRemaining(40f);
            Assert.That(vignette.State, Is.EqualTo(DangerState.Warning));
            Assert.That(vignette.TargetWeight(0f), Is.EqualTo(0f), "no pulse at Warning");
            flow.SetRemaining(15f);
            Assert.That(vignette.TargetWeight(0f), Is.GreaterThan(0.3f), "pulses at Critical");
            Assert.That(vignette.TargetWeight(0.25f / 1.1f), Is.GreaterThan(vignette.TargetWeight(0.75f / 1.1f)), "the weight goes up and down");
            flow.SetRemaining(0f);
            Assert.That(vignette.State, Is.EqualTo(DangerState.Failed));
            Assert.That(vignette.TargetWeight(0f), Is.GreaterThan(0.5f));
        }
    }
}
