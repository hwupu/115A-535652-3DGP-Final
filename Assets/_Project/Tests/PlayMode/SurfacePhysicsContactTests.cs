#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Surfaces;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Runs actual surface presets against isolated PhysX scenes and the real serialized Ball settings.</summary>
    public class SurfacePhysicsContactTests
    {
        readonly List<Object> _materials = new();
        readonly List<Scene> _scenes = new();
        Type _editorType;
        string _folder;
        PhysicsMaterial _ballMaterial;
        Object[] _previousSelection;
        Scene _previousScene;

        [SetUp]
        public void SetUp()
        {
            _previousSelection = Selection.objects;
            _previousScene = SceneManager.GetActiveScene();
            _editorType = EditorType("Project3DGP.EditorTools.SurfacePhysicsPresetsMenu");
            Assert.That(_editorType, Is.Not.Null);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_previousScene.IsValid() && _previousScene.isLoaded)
                SceneManager.SetActiveScene(_previousScene);
            foreach (var scene in _scenes)
                if (scene.IsValid() && scene.isLoaded)
                    yield return SceneManager.UnloadSceneAsync(scene);
            _scenes.Clear();
            foreach (var material in _materials)
                if (material != null)
                    Object.Destroy(material);
            _materials.Clear();
            if (!string.IsNullOrEmpty(_folder) && AssetDatabase.IsValidFolder(_folder))
                AssetDatabase.DeleteAsset(_folder);
            _folder = null;
            _ballMaterial = null;
            Selection.objects = _previousSelection;
        }


        [Test]
        public void Ramp_IceSlidesFurthest_GrassMovesLess_SandHolds()
        {
            // Freeze rotation to measure sliding friction rather than a sphere's free rolling.
            // Each probe uses the unchanged Ball material, as the real game ball does.
            var ice = SlideDistance(CreateMaterial("Ice"));
            var grass = SlideDistance(CreateMaterial("Grass"));
            var sand = SlideDistance(CreateMaterial("Sand"));
            TestContext.WriteLine($"Isolated downhill distance after 1.5 s: Grass={grass:F3}, Sand={sand:F3}, Ice={ice:F3} m");

            Assert.That(ice, Is.GreaterThan(grass + 1f), "Ice must stay slippery when paired with the Ball material.");
            Assert.That(grass, Is.GreaterThan(sand + 0.2f), "Grass should slide on this ramp while sand resists it.");
            Assert.That(sand, Is.LessThan(0.2f), "The 35 degree ramp is below sand's static-friction limit.");
        }

        [Test]
        public void Drop_WallRebounds_StronglyWhileSoftSurfacesSuppressBallBounce()
        {
            // A 3 m drop is safely above the project's 2 m/s bounce threshold.
            var wall = ReboundSpeed(CreateMaterial("Wall"));
            var grass = ReboundSpeed(CreateMaterial("Grass"));
            var sand = ReboundSpeed(CreateMaterial("Sand"));
            TestContext.WriteLine($"Peak rebound speed: Wall={wall:F3}, Grass={grass:F3}, Sand={sand:F3} m/s");

            Assert.That(wall, Is.GreaterThan(4f), "Wall Maximum must preserve a deliberate ricochet.");
            Assert.That(grass, Is.LessThan(1f), "Grass Minimum must suppress the Ball material's 0.45 bounce.");
            Assert.That(sand, Is.LessThan(0.5f), "Sand should absorb the impact rather than averaging in ball bounce.");
        }

        [Test]
        public void AuthoredRamp_SlidersShowFrictionRanking_WaterIsTrigger_BuildSettingsStayUnchanged()
        {
            var buildSettings = BuildSettingsSnapshot();
            var scene = LocalScene();
            var root = BuildRamp(scene, out var presets, out _);
            root.GetComponent<SurfacePhysicsRampDemo>().enabled = false;
            var demo = new SerializedObject(root.GetComponent<SurfacePhysicsRampDemo>());
            var sliders = demo.FindProperty("slidingBlocks");
            Assert.That(sliders.arraySize, Is.EqualTo(3));
            var blocks = new Rigidbody[3];
            var starts = new Vector3[3];
            var names = new[] { "Grass", "Sand", "Ice" };
            for (var i = 0; i < blocks.Length; i++)
            {
                blocks[i] = (Rigidbody)sliders.GetArrayElementAtIndex(i).objectReferenceValue;
                Assert.That(blocks[i], Is.Not.Null, "The runtime diagnostic must reference each authored slider.");
                Assert.That(blocks[i].constraints, Is.EqualTo(RigidbodyConstraints.FreezeRotation));
                starts[i] = blocks[i].position;
                var ramp = root.transform.Find(names[i] + " Friction/Ramp").GetComponent<Collider>();
                Assert.That(ramp.sharedMaterial, Is.SameAs(presets[i]));
            }

            var water = root.transform.Find("Water Reset/Water InvalidZone");
            var trigger = water.GetComponent<BoxCollider>();
            Assert.That(trigger.isTrigger, Is.True);
            Assert.That(trigger.sharedMaterial, Is.SameAs(presets[4]));
            Assert.That(water.GetComponent<InvalidZone>(), Is.Not.Null);
            Assert.That(root.transform.Find("Water Reset/Water Visual").GetComponent<Collider>(), Is.Null,
                "Water's visible surface must not become solid ground.");
            CollectionAssert.AreEqual(buildSettings, BuildSettingsSnapshot(), "A diagnostic scene must stay out of the playable scene list.");

            // Match GolfBall.Awake's resting state; Play-mode Start owns launching the real balls.
            foreach (var ball in root.GetComponentsInChildren<GolfBall>(true))
                ball.GetComponent<Rigidbody>().isKinematic = true;
            Physics.SyncTransforms();
            var physics = scene.GetPhysicsScene();
            for (var i = 0; i < 150; i++)
                physics.Simulate(0.01f);
            var downRamp = demo.FindProperty("rampDirection").vector3Value.normalized;
            var distances = new float[3];
            for (var i = 0; i < distances.Length; i++)
                distances[i] = Vector3.Dot(blocks[i].position - starts[i], downRamp);
            TestContext.WriteLine($"Authored downhill distance after 1.5 s: Grass={distances[0]:F3}, Sand={distances[1]:F3}, Ice={distances[2]:F3} m");
            Assert.That(distances[2], Is.GreaterThan(distances[0] + 1f));
            Assert.That(distances[0], Is.GreaterThan(distances[1] + 0.2f));
            Assert.That(distances[1], Is.LessThan(0.2f));
        }

        PhysicsMaterial CreateMaterial(string name)
        {
            var method = _editorType.GetMethod("CreateMaterial", BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            var material = (PhysicsMaterial)method.Invoke(null, new object[] { name });
            _materials.Add(material);
            return material;
        }

        static Type EditorType(string name)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = assembly.GetType(name);
                if (type != null)
                    return type;
            }
            return null;
        }

        GameObject BuildRamp(Scene scene, out PhysicsMaterial[] presets, out Material[] visuals)
        {
            presets = new[] { CreateMaterial("Grass"), CreateMaterial("Sand"), CreateMaterial("Ice"),
                CreateMaterial("Wall"), CreateMaterial("Water") };
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Assert.That(shader, Is.Not.Null);
            var visual = new Material(shader);
            _materials.Add(visual);
            visuals = new[] { visual, visual, visual, visual, visual };
            InvokeRampBuild(scene, presets, visuals);
            Assert.That(scene.GetRootGameObjects(), Has.Length.EqualTo(1));
            return scene.GetRootGameObjects()[0];
        }

        void InvokeRampBuild(Scene scene, PhysicsMaterial[] presets, Material[] visuals)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Shared/GolfBall.prefab");
            Assert.That(prefab, Is.Not.Null);
            // Inactive template defers GolfBall.Awake until after the fixture places its copies.
            var source = new GameObject("Inactive scratch ball source");
            SceneManager.MoveGameObjectToScene(source, scene);
            source.SetActive(false);
            var template = Object.Instantiate(prefab, source.transform);
            template.SetActive(false);
            template.GetComponent<SphereCollider>().sharedMaterial = BallMaterial();
            var type = EditorType("Project3DGP.EditorTools.SurfacePhysicsRampMenu");
            Assert.That(type, Is.Not.Null);
            var build = type.GetMethod("Build", BindingFlags.Public | BindingFlags.Static);
            Assert.That(build, Is.Not.Null);
            build.Invoke(null, new object[] { scene, template, presets, visuals });
            Object.DestroyImmediate(source);
        }

        PhysicsMaterial BallMaterial()
        {
            if (_ballMaterial != null)
                return _ballMaterial;
            _ballMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>("Assets/_Project/Prefabs/Shared/Ball.physicMaterial");
            if (_ballMaterial != null)
                return _ballMaterial;
            _folder = "Assets/__SurfacePhysicsContacts_" + Guid.NewGuid().ToString("N");
            AssetDatabase.CreateFolder("Assets", _folder.Substring("Assets/".Length));
            var path = _folder + "/Ball.physicMaterial";
            Assert.That(AssetDatabase.CopyAsset("Assets/_Project/Prefabs/Shared/Ball.physicsMaterial", path), Is.True);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            _ballMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
            Assert.That(_ballMaterial, Is.Not.Null, "Import the actual legacy ball settings in an isolated scratch asset.");
            return _ballMaterial;
        }

        static string[] BuildSettingsSnapshot()
        {
            var scenes = EditorBuildSettings.scenes;
            var result = new string[scenes.Length];
            for (var i = 0; i < scenes.Length; i++)
                result[i] = scenes[i].path + "|" + scenes[i].enabled;
            return result;
        }

        Scene LocalScene()
        {
            var scene = SceneManager.CreateScene("SurfacePhysicsTests_" + Guid.NewGuid().ToString("N"),
                new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            _scenes.Add(scene);
            return scene;
        }

        static GameObject Primitive(Scene scene, PrimitiveType shape, Vector3 position, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(shape);
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = position;
            go.transform.localScale = scale;
            return go;
        }

        float SlideDistance(PhysicsMaterial surface)
        {
            var scene = LocalScene();
            var rotation = Quaternion.Euler(35f, 0f, 0f);
            var normal = rotation * Vector3.up;
            var downRamp = rotation * Vector3.forward;
            var centre = new Vector3(0f, 10f, 0f);
            var ramp = Primitive(scene, PrimitiveType.Cube, centre, new Vector3(3f, 0.4f, 60f));
            ramp.transform.rotation = rotation;
            ramp.GetComponent<Collider>().sharedMaterial = surface;
            // One contact point keeps the friction comparison independent of box contact patches.
            var start = centre + normal * 0.4f;
            var probe = Primitive(scene, PrimitiveType.Sphere, start, Vector3.one * 0.4f);
            probe.GetComponent<Collider>().sharedMaterial = BallMaterial();
            var body = probe.AddComponent<Rigidbody>();
            body.constraints = RigidbodyConstraints.FreezeRotation;
            body.linearDamping = 0f;
            body.angularDamping = 0f;
            body.sleepThreshold = 0f;
            Physics.SyncTransforms();
            var physics = scene.GetPhysicsScene();
            for (var i = 0; i < 150; i++)
                physics.Simulate(0.01f);
            return Vector3.Dot(body.position - start, downRamp);
        }

        float ReboundSpeed(PhysicsMaterial surface)
        {
            var scene = LocalScene();
            var floor = Primitive(scene, PrimitiveType.Cube, new Vector3(0f, -0.25f, 0f), new Vector3(10f, 0.5f, 10f));
            floor.GetComponent<Collider>().sharedMaterial = surface;
            var ball = Primitive(scene, PrimitiveType.Sphere, Vector3.up * 3f, Vector3.one * 0.2f);
            ball.GetComponent<Collider>().sharedMaterial = BallMaterial();
            var body = ball.AddComponent<Rigidbody>();
            body.linearDamping = 0f;
            body.angularDamping = 0f;
            Physics.SyncTransforms();
            var physics = scene.GetPhysicsScene();
            var downward = false;
            var upwardSpeed = 0f;
            for (var i = 0; i < 350; i++)
            {
                physics.Simulate(0.005f);
                downward |= body.linearVelocity.y < -2f;
                if (downward)
                    upwardSpeed = Mathf.Max(upwardSpeed, body.linearVelocity.y);
            }
            Assert.That(downward, Is.True, "The ball must hit with enough speed to enable restitution.");
            return upwardSpeed;
        }
    }
}
#endif
