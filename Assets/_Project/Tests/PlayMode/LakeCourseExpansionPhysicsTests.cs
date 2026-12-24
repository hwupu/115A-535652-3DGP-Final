#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Native physics verifies the original plane-to-box seam, using the real Editor-authored extension.</summary>
    public class LakeCourseExpansionPhysicsTests
    {
        Scene _scene, _previousScene;
        float _previousScale, _previousCapture, _previousFixed;
        int _undoStart;
        bool _undoReady;

        [SetUp]
        public void SetUp()
        {
            _undoReady = false;
            _previousScale = Time.timeScale;
            _previousCapture = Time.captureDeltaTime;
            _previousFixed = Time.fixedDeltaTime;
            Time.timeScale = 1f;
            Time.captureDeltaTime = 1f / 60f;
            Time.fixedDeltaTime = 0.02f;
            _previousScene = SceneManager.GetActiveScene();
            _scene = SceneManager.CreateScene("LakeExpansionSeam_" + Guid.NewGuid().ToString("N"));
            SceneManager.SetActiveScene(_scene);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_undoReady) Undo.RevertAllDownToGroup(_undoStart);
            if (_previousScene.IsValid() && _previousScene.isLoaded) SceneManager.SetActiveScene(_previousScene);
            if (_scene.IsValid() && _scene.isLoaded) yield return SceneManager.UnloadSceneAsync(_scene);
            Time.timeScale = _previousScale;
            Time.captureDeltaTime = _previousCapture;
            Time.fixedDeltaTime = _previousFixed;
        }

        [UnityTest]
        public IEnumerator ActualBallCrossesTheOriginalPlaneIntoTheNewFloorWithoutAnEdgeCatchOrBump()
        {
            foreach (var path in new[] { "Environment/Course/LakeLandscape", "Environment/Boundary/LakeLandscape",
                         "Environment/Props/LakeLandscape", "Gameplay/Goal", "Gameplay/Exit" }) At(path);
            var ground = Primitive("Environment/Course/Ground", PrimitiveType.Plane, Vector3.zero, new Vector3(5f, 1f, 5f));
            var groundCollider = ground.GetComponent<MeshCollider>();
            var ice = Asset<PhysicsMaterial>("Assets/_Project/Materials/LakeGreybox/IceSurface.physicMaterial");
            groundCollider.sharedMaterial = ice;
            var originalMesh = groundCollider.sharedMesh;
            var originalPosition = ground.transform.position;
            var originalRotation = ground.transform.rotation;
            var originalScale = ground.transform.localScale;

            At("Gameplay/BallSpawn").transform.position = new Vector3(0f, 0.1f, 0f);
            At("Environment/Boundary/LakeGreybox/BankAimMarker").transform.position = new Vector3(11.74f, 0.25f, 6.09f);
            At("Gameplay/Goal/RescueSwitch").transform.position = new Vector3(8f, 0f, 8f);
            At("Gameplay/Goal/Cup").transform.position = new Vector3(0f, 0.01f, 20f);
            Primitive("Environment/Boundary/LakeGreybox/Rim_North", PrimitiveType.Cube,
                new Vector3(0f, 1f, 24.5f), new Vector3(49.5f, 2f, 0.5f));
            var gate = At("Gameplay/Exit/Gate");
            gate.SetActive(false);
            gate.transform.position = new Vector3(0f, 0f, 22.3f);
            var exit = gate.AddComponent<LevelExit>();
            var walkTarget = At("Gameplay/Exit/Gate/WalkTarget").transform;
            walkTarget.localPosition = new Vector3(0f, 0f, 1.5f);
            var exitData = new SerializedObject(exit);
            exitData.FindProperty("walkTarget").objectReferenceValue = walkTarget;
            exitData.ApplyModifiedPropertiesWithoutUndo();

            var ballObject = Primitive("Gameplay/TestBall", PrimitiveType.Sphere,
                new Vector3(0f, 0.105f, 22f), Vector3.one * 0.2f);
            ballObject.SetActive(false);
            ballObject.GetComponent<SphereCollider>().sharedMaterial = Asset<PhysicsMaterial>(
                "Assets/_Project/Prefabs/Shared/Ball.physicMaterial");
            var body = ballObject.AddComponent<Rigidbody>();
            body.mass = 0.1f;
            var ball = ballObject.AddComponent<GolfBall>();
            var outOfBounds = 0;
            ball.WentOutOfBounds += () => outOfBounds++;

            var editor = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("Project3DGP.EditorTools.LakeCourseExpansionMenu"))
                .FirstOrDefault(type => type != null);
            Assert.That(editor, Is.Not.Null);
            var build = editor.GetMethod("Build", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.That(build, Is.Not.Null);
            Physics.SyncTransforms();
            Undo.IncrementCurrentGroup();
            _undoStart = Undo.GetCurrentGroup();
            _undoReady = true;
            var changed = (int)build.Invoke(null, new object[]
            {
                _scene,
                Asset<Material>("Assets/_Project/Materials/LakeIceTexture/GroundIce.mat"),
                Asset<Material>("Assets/_Project/Materials/LakeIceTexture/WallIce.mat"),
                Asset<Material>("Assets/_Project/Materials/LakeSnowTexture/PowderSnow.mat"),
                Asset<Material>("Assets/_Project/Materials/LakeIceTexture/MarkedIce.mat"),
                ice,
                Asset<PhysicsMaterial>("Assets/_Project/Materials/LakeGreybox/BankWall.physicMaterial"),
                Asset<PhysicsMaterial>("Assets/_Project/Materials/LakeIceDanger/MarkedIce.physicMaterial"),
                Asset<Mesh>("Assets/_Project/Art/LakeLandscape/IceColumn.asset"),
                Asset<Mesh>("Assets/_Project/Art/LakeLandscape/SnowHill.asset"),
            });
            Assert.That(changed, Is.GreaterThan(0), "Use the production expansion builder and its north-rim migration.");
            var north = At("Environment/Course/LakeLandscape/NorthExpansion/NorthIceFloor").GetComponent<Collider>();
            Assert.That(north, Is.Not.Null);
            Physics.SyncTransforms();
            Assert.That(north.bounds.min.z, Is.EqualTo(groundCollider.bounds.max.z).Within(0.001f));
            Assert.That(north.bounds.max.y, Is.EqualTo(groundCollider.bounds.max.y).Within(0.001f));

            ballObject.SetActive(true);
            Physics.SyncTransforms();
            yield return new WaitForFixedUpdate();
            ball.Hit(Vector3.forward * 5f);
            var highestSeamY = float.NegativeInfinity;
            var crossed = false;
            for (var elapsed = 0f; elapsed < 3f; elapsed += Time.fixedDeltaTime)
            {
                yield return new WaitForFixedUpdate();
                var position = body.position;
                if (position.z >= 24.5f && position.z <= 26f) highestSeamY = Mathf.Max(highestSeamY, position.y);
                if (position.z >= 28.5f) { crossed = true; break; }
            }
            TestContext.WriteLine($"Plane -> Box seam: reached z={body.position.z:F3}; maximum seam centre y={highestSeamY:F4}.");
            Assert.That(crossed, Is.True, "A modest northward shot must roll several metres beyond the z25 seam within three seconds.");
            Assert.That(highestSeamY, Is.GreaterThan(0.05f).And.LessThan(0.15f),
                "The 0.1 m-radius ball must stay on the floor rather than jump off an exposed box edge.");
            Assert.That(outOfBounds, Is.Zero);
            Assert.That(ball.LastStopTimedOut, Is.False);
            Assert.That(body.position.y, Is.InRange(0.07f, 0.15f));
            Assert.That(ground.transform.position, Is.EqualTo(originalPosition));
            Assert.That(ground.transform.rotation, Is.EqualTo(originalRotation));
            Assert.That(ground.transform.localScale, Is.EqualTo(originalScale));
            Assert.That(groundCollider.sharedMesh, Is.SameAs(originalMesh));
            Assert.That(groundCollider.sharedMaterial, Is.SameAs(ice));
            Assert.That(groundCollider.enabled && !groundCollider.isTrigger, Is.True);
        }

        static T Asset<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            Assert.That(asset, Is.Not.Null, "Read the existing registered asset without creating or editing it: " + path);
            return asset;
        }

        GameObject At(string path)
        {
            GameObject current = null;
            foreach (var name in path.Split('/'))
            {
                var existing = current == null ? _scene.GetRootGameObjects().FirstOrDefault(root => root.name == name) :
                    current.transform.Find(name)?.gameObject;
                if (existing == null)
                {
                    existing = new GameObject(name);
                    SceneManager.MoveGameObjectToScene(existing, _scene);
                    if (current != null) existing.transform.SetParent(current.transform, false);
                }
                current = existing;
            }
            return current;
        }

        GameObject Primitive(string path, PrimitiveType shape, Vector3 position, Vector3 scale)
        {
            var slot = At(path);
            var go = GameObject.CreatePrimitive(shape);
            go.name = slot.name;
            SceneManager.MoveGameObjectToScene(go, _scene);
            go.transform.SetParent(slot.transform.parent, false);
            Object.DestroyImmediate(slot);
            go.transform.SetPositionAndRotation(position, Quaternion.identity);
            go.transform.localScale = scale;
            return go;
        }
    }
}
#endif
