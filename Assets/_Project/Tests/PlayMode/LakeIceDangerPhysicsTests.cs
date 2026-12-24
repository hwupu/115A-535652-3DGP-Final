#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>A controlled sliding comparison, not a promise of shot distance on the flat course.</summary>
    public class LakeIceDangerPhysicsTests
    {
        readonly List<Scene> _scenes = new();
        readonly List<PhysicsMaterial> _materials = new();

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            foreach (var scene in _scenes)
                if (scene.IsValid() && scene.isLoaded)
                    yield return SceneManager.UnloadSceneAsync(scene);
            _scenes.Clear();
            foreach (var material in _materials)
                if (material != null) Object.Destroy(material);
            _materials.Clear();
        }

        [Test]
        public void CriticalZeroFriction_ExtendsSlideWithActualBallMaterialAndGameDamping()
        {
            var ball = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>("Assets/_Project/Prefabs/Shared/Ball.physicMaterial");
            Assert.That(ball, Is.Not.Null, "Use the shared ball's actual contact settings.");
            var marked = SlideDistance(0.2f, ball);
            var critical = SlideDistance(0f, ball);
            TestContext.WriteLine($"35 degree ramp, 1.5 s, game damping: marked={marked:F3} m; critical={critical:F3} m.");
            Assert.That(critical, Is.GreaterThan(marked + 0.5f),
                "Critical patches must produce a measurable friction change even with the ball's damping.");
        }

        float SlideDistance(float friction, PhysicsMaterial ballMaterial)
        {
            var scene = SceneManager.CreateScene("LakeSlide_" + Guid.NewGuid().ToString("N"),
                new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            _scenes.Add(scene);
            var material = new PhysicsMaterial("Lake slide comparison")
            {
                dynamicFriction = friction,
                staticFriction = friction,
                frictionCombine = PhysicsMaterialCombine.Minimum,
                bounciness = 0f,
                bounceCombine = PhysicsMaterialCombine.Minimum,
            };
            _materials.Add(material);
            var rotation = Quaternion.Euler(35f, 0f, 0f);
            var normal = rotation * Vector3.up;
            var downhill = rotation * Vector3.forward;
            var centre = Vector3.up * 10f;
            var ramp = Primitive(scene, PrimitiveType.Cube, centre, new Vector3(3f, 0.4f, 60f));
            ramp.transform.rotation = rotation;
            ramp.GetComponent<Collider>().sharedMaterial = material;
            var start = centre + normal * 0.3f;
            var probe = Primitive(scene, PrimitiveType.Sphere, start, Vector3.one * 0.2f);
            probe.GetComponent<Collider>().sharedMaterial = ballMaterial;
            var body = probe.AddComponent<Rigidbody>();
            body.mass = 0.1f;
            body.linearDamping = 0.5f;
            body.angularDamping = 2f;
            // Frozen rotation isolates sliding friction from a sphere's free rolling.
            body.constraints = RigidbodyConstraints.FreezeRotation;
            body.sleepThreshold = 0f;
            Physics.SyncTransforms();
            var physics = scene.GetPhysicsScene();
            for (var i = 0; i < 150; i++)
                physics.Simulate(0.01f);
            return Vector3.Dot(body.position - start, downhill);
        }

        static GameObject Primitive(Scene scene, PrimitiveType shape, Vector3 position, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(shape);
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = position;
            go.transform.localScale = scale;
            return go;
        }
    }
}
#endif
