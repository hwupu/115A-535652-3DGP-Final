#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Game.Golf;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Runs the actual #17 Editor-authored harness, including its serialized runtime wiring.</summary>
    public class SurfacePhysicsRampTests
    {
        readonly List<Object> _materials = new();
        Scene _scene;
        Scene _previousScene;
        Object[] _previousSelection;
        float _previousTimeScale;
        string _folder;

        [SetUp]
        public void SetUp()
        {
            _previousScene = SceneManager.GetActiveScene();
            _previousSelection = Selection.objects;
            _previousTimeScale = Time.timeScale;
            Time.timeScale = 1f;
            _scene = SceneManager.CreateScene("SurfacePhysicsRamp_PlayMode_" + Guid.NewGuid().ToString("N"));
            SceneManager.SetActiveScene(_scene);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_previousScene.IsValid() && _previousScene.isLoaded)
                SceneManager.SetActiveScene(_previousScene);
            if (_scene.IsValid() && _scene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(_scene);
            foreach (var material in _materials)
                if (material != null)
                    Object.Destroy(material);
            _materials.Clear();
            if (!string.IsNullOrEmpty(_folder) && AssetDatabase.IsValidFolder(_folder))
                AssetDatabase.DeleteAsset(_folder);
            _folder = null;
            Selection.objects = _previousSelection;
            Time.timeScale = _previousTimeScale;
        }

        [UnityTest]
        public IEnumerator BuiltHarness_LaunchesFiveBalls_Ricochets_ResetsWater_WithoutSpawningObjects()
        {
            var presets = new PhysicsMaterial[5];
            var names = new[] { "Grass", "Sand", "Ice", "Wall", "Water" };
            var factory = EditorType("Project3DGP.EditorTools.SurfacePhysicsPresetsMenu")
                .GetMethod("CreateMaterial", BindingFlags.Public | BindingFlags.Static);
            Assert.That(factory, Is.Not.Null);
            for (var i = 0; i < presets.Length; i++)
            {
                presets[i] = (PhysicsMaterial)factory.Invoke(null, new object[] { names[i] });
                _materials.Add(presets[i]);
            }
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Assert.That(shader, Is.Not.Null);
            var visual = new Material(shader);
            _materials.Add(visual);
            var visuals = new[] { visual, visual, visual, visual, visual };
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Shared/GolfBall.prefab");
            Assert.That(prefab, Is.Not.Null);
            var ballMaterial = ActualBallMaterial();
            var source = new GameObject("Inactive test-only ball template");
            source.SetActive(false);
            var template = Object.Instantiate(prefab, source.transform);
            template.SetActive(false);
            template.GetComponent<SphereCollider>().sharedMaterial = ballMaterial;
            var build = EditorType("Project3DGP.EditorTools.SurfacePhysicsRampMenu")
                .GetMethod("Build", BindingFlags.Public | BindingFlags.Static);
            Assert.That(build, Is.Not.Null);
            build.Invoke(null, new object[] { _scene, template, presets, visuals });
            Object.DestroyImmediate(source);

            Assert.That(_scene.GetRootGameObjects(), Has.Length.EqualTo(1));
            var root = _scene.GetRootGameObjects()[0];
            // Build is normally called before Play. Re-enable here after serialization so OnEnable
            // sees the same assigned references it sees in the saved diagnostic scene.
            root.SetActive(false);
            var balls = root.GetComponentsInChildren<GolfBall>(true);
            Assert.That(balls, Has.Length.EqualTo(5));
            var launched = new HashSet<GolfBall>();
            foreach (var ball in balls)
            {
                ball.Launched += () => launched.Add(ball);
                // The inactive template defers Awake until its final authored position is assigned.
                ball.gameObject.SetActive(true);
            }
            var wallBall = root.transform.Find("Wall Ricochet/Wall Golf Ball").GetComponent<GolfBall>();
            var wall = root.transform.Find("Wall Ricochet/RicochetWall").GetComponent<Collider>();
            var waterBall = root.transform.Find("Water Reset/Water Golf Ball").GetComponent<GolfBall>();
            var waterTrigger = root.transform.Find("Water Reset/Water InvalidZone").GetComponent<Collider>();
            var waterEvents = new List<string>();
            var hitWall = false;
            var rebounded = false;
            wallBall.Collided += collision =>
            {
                if (collision.collider == wall)
                    hitWall = true;
            };
            waterBall.WentOutOfBounds += () => waterEvents.Add("out");
            waterBall.CameToRest += () => waterEvents.Add("rest");
            var initialObjects = ObjectIds(_scene);
            root.SetActive(true);
            Physics.SyncTransforms();

            for (var elapsed = 0f; elapsed < 3f; elapsed += Time.fixedDeltaTime)
            {
                yield return new WaitForFixedUpdate();
                if (hitWall && wallBall.Velocity.z < -0.1f)
                    rebounded = true;
            }

            Assert.That(launched, Has.Count.EqualTo(5), "The harness must launch every assigned golf ball.");
            Assert.That(hitWall, Is.True, "The authored Wall lane must lead to its wall.");
            Assert.That(rebounded, Is.True, "The Wall preset must send the real GolfBall back along -Z.");
            CollectionAssert.AreEqual(new[] { "out", "rest" }, waterEvents,
                "Water must raise out-of-bounds before returning the ball to rest, once each.");
            Assert.That(waterBall.IsAtRest, Is.True);
            Assert.That(waterBall.Position.x, Is.EqualTo(8f).Within(0.05f), "Reset should stay on the Water approach.");
            var sphere = waterBall.GetComponent<SphereCollider>();
            Assert.That(Physics.ComputePenetration(sphere, sphere.transform.position, sphere.transform.rotation,
                waterTrigger, waterTrigger.transform.position, waterTrigger.transform.rotation, out _, out _), Is.False,
                "The reset ball must be fully outside the InvalidZone.");
            CollectionAssert.AreEquivalent(initialObjects, ObjectIds(_scene),
                "Runtime demonstration code must only operate on Editor-authored objects.");
        }

        static Type EditorType(string name)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = assembly.GetType(name);
                if (type != null)
                    return type;
            }
            Assert.Fail("Missing compiled Editor tool: " + name);
            return null;
        }

        PhysicsMaterial ActualBallMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(
                "Assets/_Project/Prefabs/Shared/Ball.physicMaterial");
            if (material != null)
                return material;
            // Older checked-in scenes use an unsupported extension. Import an isolated copy of the
            // actual serialized values; the human-owned production asset and its GUID stay untouched.
            _folder = "Assets/__SurfacePhysicsRampTest_" + Guid.NewGuid().ToString("N");
            AssetDatabase.CreateFolder("Assets", _folder.Substring("Assets/".Length));
            var path = _folder + "/Ball.physicMaterial";
            Assert.That(AssetDatabase.CopyAsset("Assets/_Project/Prefabs/Shared/Ball.physicsMaterial", path), Is.True,
                "The real Ball material is required for the harness comparison.");
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
            Assert.That(material, Is.Not.Null, "The legacy Ball material's serialized values must import as PhysicsMaterial.");
            return material;
        }

        static HashSet<int> ObjectIds(Scene scene)
        {
            var ids = new HashSet<int>();
            foreach (var root in scene.GetRootGameObjects())
                foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                    ids.Add(transform.gameObject.GetInstanceID());
            return ids;
        }
    }
}
#endif
