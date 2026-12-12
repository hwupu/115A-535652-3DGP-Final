using System.Collections;
using NUnit.Framework;
using Project3DGP.Core.Environment;
using Project3DGP.Game.Levels.Desert;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Project3DGP.Game.Tests
{
    /// <summary>
    /// L2 Windy Desert (#75, #32): the key opens the door once and frees the path; wind pushes the ball only in the
    /// air (AirborneEffectsOnly); the sandstorm shows its haze and fog and gives the scene its own fog back.
    /// Test-only objects.
    /// </summary>
    public class DesertLevelTests
    {
        GameObject _root;

        [SetUp]
        public void SetUp() => _root = new GameObject("Desert test");

        [TearDown]
        public void TearDown() => Object.Destroy(_root);

        GameObject Add(GameObject go)
        {
            go.transform.SetParent(_root.transform, true);
            return go;
        }

        [UnityTest]
        public IEnumerator Key_OpensTheDoorOnce_AndFreesThePath()
        {
            var grid = Add(GameObject.CreatePrimitive(PrimitiveType.Cube));
            grid.transform.position = new Vector3(0f, 2f, 5f);
            var blocker = grid.GetComponent<Collider>();
            var door = Add(new GameObject("Door")).AddComponent<DesertDoor>();
            door.SetForTests(grid.transform, new[] { blocker }, 0.2f);
            var opened = 0;
            door.Opened += () => opened++;

            var key = Add(GameObject.CreatePrimitive(PrimitiveType.Sphere)).AddComponent<DesertKey>();
            key.SetForTests(door);
            key.Collect();
            key.Collect();

            Assert.That(key.IsCollected, Is.True);
            Assert.That(key.gameObject.activeSelf, Is.False, "the key disappears");
            Assert.That(blocker.enabled, Is.True, "still blocked while the grid moves");

            for (var t = 0f; t < 0.5f; t += Time.deltaTime)
                yield return null;
            door.Open();
            yield return null;

            Assert.That(door.IsOpen, Is.True);
            Assert.That(opened, Is.EqualTo(1), "opens only once");
            Assert.That(blocker.enabled, Is.False, "the path is free");
            Assert.That(grid.transform.position.y, Is.EqualTo(2f - 4.5f).Within(0.01f), "the grid sank by the open offset");
        }

        [UnityTest]
        public IEnumerator Wind_PushesTheBallInTheAir_ButNotOnTheGround()
        {
            Add(GameObject.CreatePrimitive(PrimitiveType.Plane)).transform.localScale = new Vector3(3f, 1f, 3f);
            var zone = Add(GameObject.CreatePrimitive(PrimitiveType.Cube));
            zone.transform.position = new Vector3(0f, 3f, 0f);
            zone.transform.localScale = new Vector3(30f, 6f, 30f);
            zone.GetComponent<Collider>().isTrigger = true;
            zone.AddComponent<SandWindZone>();   // default wind: +X

            var groundedMarked = Ball(new Vector3(-4f, 0.1f, 0f), airborneOnly: true);
            var groundedPlain = Ball(new Vector3(4f, 0.1f, -4f), airborneOnly: false);
            var flyingMarked = Ball(new Vector3(0f, 4f, 4f), airborneOnly: true);

            for (var t = 0f; t < 0.4f; t += Time.fixedDeltaTime)
                yield return new WaitForFixedUpdate();

            Assert.That(groundedMarked.linearVelocity.x, Is.LessThan(0.05f), "a resting marked ball stays put, so it can stop");
            Assert.That(groundedPlain.linearVelocity.x, Is.GreaterThan(0.3f), "an unmarked body (tumbleweed) still rolls with the wind");
            Assert.That(flyingMarked.linearVelocity.x, Is.GreaterThan(0.5f), "the ball in the air drifts with the wind");
        }

        Rigidbody Ball(Vector3 position, bool airborneOnly)
        {
            var ball = Add(GameObject.CreatePrimitive(PrimitiveType.Sphere));
            ball.transform.position = position;
            ball.transform.localScale = Vector3.one * 0.2f;
            var body = ball.AddComponent<Rigidbody>();
            body.mass = 0.05f;
            if (airborneOnly)
                ball.AddComponent<AirborneEffectsOnly>();
            return body;
        }

        [UnityTest]
        public IEnumerator Sandstorm_ShowsHazeAndFog_ThenGivesTheSceneItsFogBack()
        {
            var sceneFog = RenderSettings.fog;
            var sceneMode = RenderSettings.fogMode;
            var sceneEnd = RenderSettings.fogEndDistance;

            var canvas = Add(new GameObject("Canvas", typeof(Canvas)));
            var haze = Image("Haze", canvas.transform);
            var edges = Image("Edges", canvas.transform);
            var stormObject = Add(new GameObject("Sandstorm"));
            stormObject.SetActive(false);   // wire before Awake
            var storm = stormObject.AddComponent<DesertSandstorm>();
            storm.SetForTests(haze, edges);
            stormObject.SetActive(true);
            yield return null;

            Assert.That(haze.texture, Is.Not.Null, "the haze texture is generated");
            Assert.That(haze.enabled, Is.False, "no level timer: the sky stays clear");

            storm.ApplyStrength(0.8f, 1f);
            Assert.That(RenderSettings.fog, Is.True);
            Assert.That(RenderSettings.fogMode, Is.EqualTo(FogMode.Linear));
            Assert.That(RenderSettings.fogEndDistance, Is.EqualTo(DesertSandstorm.FogEnd(0.8f, 220f, 20f)).Within(0.01f));
            Assert.That(haze.enabled && edges.enabled, Is.True);
            Assert.That(haze.color.a, Is.GreaterThan(0.3f));

            Object.DestroyImmediate(stormObject);
            Assert.That(RenderSettings.fog, Is.EqualTo(sceneFog), "the scene's fog setting is back");
            Assert.That(RenderSettings.fogMode, Is.EqualTo(sceneMode));
            Assert.That(RenderSettings.fogEndDistance, Is.EqualTo(sceneEnd));
        }

        static RawImage Image(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RawImage>();
        }
    }
}
