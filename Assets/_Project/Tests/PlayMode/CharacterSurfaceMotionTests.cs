using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Levels.Lake;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    // Supply deterministic input before the real CharacterWalker Update, without reading keys.
    [DefaultExecutionOrder(-50)]
    public sealed class SurfaceMotionTestInput : MonoBehaviour
    {
        public CharacterWalker Walker;
        public Vector2 Input;

        void Update()
        {
            Walker.MoveInput = Input;
            Walker.ReferenceYaw = 0f;
            Walker.Sprint = false;
        }
    }

    /// <summary>Actual CharacterController movement plus isolated support/material selection checks.</summary>
    public class CharacterSurfaceMotionTests
    {
        static readonly Vector3 Origin = new(1100f, 0f, 1100f);
        readonly List<Object> _owned = new();
        GameObject _root;
        Collider _floor;
        CharacterSurfaceProfile _ice, _critical;
        float _previousTimeScale, _previousCaptureDelta;

        sealed class Rig
        {
            public CharacterWalker Walker;
            public CharacterController Controller;
            public CharacterSurfaceMotion Motion;
            public SurfaceMotionTestInput Input;
            public Transform Transform => Walker.transform;
        }

        [SetUp]
        public void SetUp()
        {
            _previousTimeScale = Time.timeScale;
            _previousCaptureDelta = Time.captureDeltaTime;
            Time.timeScale = 1f;
            // NullGfx can run hundreds of render frames before gravity advances a useful distance.
            Time.captureDeltaTime = 1f / 60f;
            _root = new GameObject("Surface movement test (scratch only)");
            _root.SetActive(false);
            _root.transform.position = Origin;
            _floor = Box("Ice floor", new Vector3(0f, -0.5f, 0f), new Vector3(40f, 1f, 40f));
            _ice = Profile(8f, 6f, 2f);
            _critical = Profile(2f, 1f, 0.5f);
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = _previousTimeScale;
            Time.captureDeltaTime = _previousCaptureDelta;
            Object.DestroyImmediate(_root);
            foreach (var item in _owned)
                if (item != null) Object.DestroyImmediate(item);
            _owned.Clear();
            Physics.SyncTransforms();
        }

        [UnityTest]
        public IEnumerator IceAcceleratesAndCoasts_WhileAnUnmodifiedWalkerKeepsItsExistingResponse()
        {
            var ice = Character("Ice walker", new Vector3(-4f, 0.02f, 0f), true);
            var normal = Character("Original walker", new Vector3(4f, 0.02f, 0f), false);
            Activate();
            yield return Grounded(ice, normal);

            ice.Input.Input = normal.Input.Input = Vector2.up;
            yield return new WaitForSeconds(0.15f);
            Assert.That(normal.Walker.Speed, Is.EqualTo(3f).Within(0.15f));
            Assert.That(ice.Walker.Speed, Is.GreaterThan(0.2f).And.LessThan(2.7f),
                "Ice must build speed rather than immediately adopting the requested 3 m/s.");

            yield return new WaitForSeconds(0.6f);
            Assert.That(ice.Walker.Speed, Is.EqualTo(3f).Within(0.2f));
            ice.Input.Input = normal.Input.Input = Vector2.zero;
            var iceStart = ice.Transform.position;
            var normalStart = normal.Transform.position;
            yield return new WaitForSeconds(0.12f);
            Assert.That(ice.Transform.position.z - iceStart.z, Is.GreaterThan(0.15f),
                "Releasing movement on ice should visibly coast.");
            Assert.That(normal.Transform.position.z - normalStart.z, Is.LessThan(0.06f),
                "An existing scene without the optional component must still stop immediately.");
            yield return new WaitForSeconds(0.7f);
            Assert.That(ice.Walker.Speed, Is.LessThan(0.05f), "Ice coasting must eventually settle.");
        }

        [UnityTest]
        public IEnumerator ReversingDirectionTakesTime_AndCriticalUsesTheExactAuthoredMaterial()
        {
            var rig = Character("Profile walker", new Vector3(0f, 0.02f, 0f), true);
            var criticalMaterial = Material("Critical ice");
            var equivalentMaterial = Material("Different material with identical friction");
            Bind(rig.Motion, _floor, _ice, criticalMaterial, _critical);
            Activate();
            yield return Grounded(rig);

            Reset(rig.Motion);
            var moving = Resolve(rig.Motion, Vector3.forward * 3f, true, 0.5f);
            var reverse = Resolve(rig.Motion, Vector3.back * 3f, true, 0.1f, moving);
            Assert.That(reverse.z, Is.GreaterThan(0f).And.LessThan(3f),
                "An opposite input should brake existing momentum before reversing it.");

            Reset(rig.Motion);
            _floor.sharedMaterial = equivalentMaterial;
            var regular = Resolve(rig.Motion, Vector3.forward * 3f, true, 0.1f);
            Reset(rig.Motion);
            _floor.sharedMaterial = criticalMaterial;
            var critical = Resolve(rig.Motion, Vector3.forward * 3f, true, 0.1f);
            Assert.That(regular.z, Is.EqualTo(0.8f).Within(0.01f));
            Assert.That(critical.z, Is.EqualTo(0.2f).Within(0.01f),
                "Only the exact material used by the danger swap selects the Critical profile.");
        }

        [UnityTest]
        public IEnumerator AnUnmappedSnowShelfAboveTheLakeRestoresNormalControl()
        {
            // Like L3's snow shelves: the snow collider may share the lake's low-friction material.
            var sharedPhysics = Material("Shared snow and ice contact settings");
            _floor.sharedMaterial = sharedPhysics;
            var shelf = Box("Unmapped snow", new Vector3(0f, 0.2f, 0f), new Vector3(5f, 0.4f, 5f));
            shelf.sharedMaterial = sharedPhysics;
            var rig = Character("Snow walker", new Vector3(0f, 0.42f, 0f), true);
            Activate();
            yield return Grounded(rig);

            var stopped = Resolve(rig.Motion, Vector3.zero, true, 0.1f, Vector3.forward * 3f);
            Assert.That(stopped.sqrMagnitude, Is.LessThan(0.0001f),
                "The nearest snow support must hide the explicitly bound ice floor below it.");
            var walking = Resolve(rig.Motion, Vector3.right * 3f, true, 0.1f);
            Assert.That(walking.x, Is.EqualTo(3f).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator IceUsesWalkerImpulseAndZoneGripOnce()
        {
            var rig = Character("Zone walker", new Vector3(0f, 0.02f, 0f), true);
            Activate();
            yield return Grounded(rig);
            rig.Walker.AddVelocityChange(Vector3.right * 2f);
            rig.Walker.ApplyGripFactor(0.5f);
            // Commit the pending zone effect before the next movement frame.
            rig.Walker.SendMessage("FixedUpdate");
            rig.Walker.SendMessage("Update");
            Assert.That(rig.Walker.Speed, Is.EqualTo(2f - 6f * 0.5f * Time.deltaTime).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator JumpingCarriesIceMomentum_WithoutASecondJump()
        {
            var rig = Character("Jumping walker", new Vector3(0f, 0.02f, 0f), true);
            Activate();
            yield return Grounded(rig);
            rig.Input.Input = Vector2.up;
            yield return new WaitForSeconds(0.7f);
            Assert.That(rig.Walker.Jump(), Is.True);
            rig.Input.Input = Vector2.zero;
            var takeoff = rig.Transform.position;
            yield return new WaitForSeconds(0.15f);
            Assert.That(rig.Walker.IsGrounded, Is.False);
            Assert.That(rig.Transform.position.y, Is.GreaterThan(takeoff.y + 0.2f));
            Assert.That(rig.Transform.position.z - takeoff.z, Is.GreaterThan(0.2f),
                "Leaving the ice must not discard horizontal momentum on the first airborne frame.");
            Assert.That(rig.Walker.Jump(), Is.False, "Surface movement must not enable a double jump.");
        }

        [UnityTest]
        public IEnumerator PauseFreezesMotion_AndDisablingForAShootingStanceClearsMomentum()
        {
            var rig = Character("Pausing walker", new Vector3(0f, 0.02f, 0f), true);
            Activate();
            yield return Grounded(rig);
            rig.Input.Input = Vector2.up;
            yield return new WaitForSeconds(0.7f);
            rig.Input.Input = Vector2.zero;
            Time.timeScale = 0f;
            var paused = rig.Transform.position;
            for (var frame = 0; frame < 5; frame++) yield return null;
            Assert.That(Vector3.Distance(rig.Transform.position, paused), Is.LessThan(0.0001f));
            Time.timeScale = 1f;
            yield return new WaitForSeconds(0.1f);
            Assert.That(rig.Transform.position.z, Is.GreaterThan(paused.z + 0.1f),
                "Pause should preserve momentum for resuming the same movement.");

            rig.Walker.enabled = false; // PlayerModeController does this before placing the shooting stance.
            rig.Transform.localPosition = new Vector3(0f, 0.02f, -4f);
            Physics.SyncTransforms();
            rig.Walker.enabled = true;
            var resumed = rig.Transform.position;
            yield return new WaitForSeconds(0.2f);
            Assert.That(Mathf.Abs(rig.Transform.position.z - resumed.z), Is.LessThan(0.01f),
                "Q/next-shot walking must not inherit velocity from the previous stance.");
        }

        [UnityTest]
        public IEnumerator ABlockedWalkerDoesNotStoreVelocityThatLaunchesItWhenTheWallMoves()
        {
            var wall = Box("Blocking wall", new Vector3(0f, 1.5f, 3f), new Vector3(10f, 3f, 0.4f));
            var rig = Character("Blocked walker", new Vector3(0f, 0.02f, 0f), true);
            Activate();
            yield return Grounded(rig);
            rig.Input.Input = Vector2.up;
            yield return new WaitForSeconds(1.8f);
            Assert.That(rig.Transform.localPosition.z, Is.InRange(2.2f, 2.65f));
            Assert.That(rig.Walker.Speed, Is.LessThan(0.05f));

            rig.Input.Input = Vector2.zero;
            wall.gameObject.SetActive(false);
            Physics.SyncTransforms();
            var before = rig.Transform.position;
            yield return new WaitForSeconds(0.2f);
            Assert.That(rig.Transform.position.z - before.z, Is.LessThan(0.03f),
                "Actual blocked motion, rather than requested velocity, must determine remaining momentum.");
        }

        [UnityTest]
        public IEnumerator AnExternalTeleportDoesNotCarryTheOldSlideIntoTheNewPosition()
        {
            var rig = Character("Teleported walker", new Vector3(0f, 0.02f, 0f), true);
            Activate();
            yield return Grounded(rig);
            rig.Input.Input = Vector2.up;
            yield return new WaitForSeconds(0.7f);
            rig.Input.Input = Vector2.zero;
            rig.Transform.localPosition = new Vector3(-5f, 0.02f, -5f);
            Physics.SyncTransforms();
            var destination = rig.Transform.position;
            yield return new WaitForSeconds(0.2f);
            Assert.That(Mathf.Abs(rig.Transform.position.z - destination.z), Is.LessThan(0.02f),
                "An external relocation must discard the pre-teleport slide even if the walker stays enabled.");
        }

        [UnityTest]
        public IEnumerator LakeCameraAndShootingModesStopSliding_AndResumeWithoutOldMomentum()
        {
            var rig = Character("Lake mode walker", new Vector3(0f, 0.02f, 0f), false);
            rig.Motion = rig.Walker.gameObject.AddComponent<LakePlayerIceMotion>();
            Bind(rig.Motion, _floor, _ice);
            // Only exercise the adapter's gating here. The golf controllers remain disabled,
            // so no ball, input asset, subscriptions or unrelated flow objects are needed.
            var modesObject = new GameObject("Disabled mode state");
            modesObject.transform.SetParent(_root.transform, false);
            var modes = modesObject.AddComponent<PlayerModeController>();
            modes.enabled = false;
            var camera = modesObject.AddComponent<Camera>();
            camera.enabled = false;
            var cameraRig = modesObject.AddComponent<CameraRig>();
            cameraRig.enabled = false;
            Set(cameraRig, "targetCamera", camera);
            Set(cameraRig, "startView", CameraView.ThirdPerson);
            Set(rig.Motion, "playerModes", modes);
            Set(rig.Motion, "cameraRig", cameraRig);
            Activate();
            yield return Grounded(rig);

            foreach (var disallowed in new[] { CameraView.FreeFly, CameraView.BallView })
            {
                cameraRig.SetView(CameraView.ThirdPerson);
                var moving = Resolve(rig.Motion, Vector3.forward * 3f, true, 0.5f);
                cameraRig.SetView(disallowed);
                Assert.That(Resolve(rig.Motion, Vector3.zero, true, 0.1f, moving), Is.EqualTo(Vector3.zero));
                cameraRig.SetView(CameraView.FirstPerson);
                Assert.That(Resolve(rig.Motion, Vector3.zero, true, 0.1f), Is.EqualTo(Vector3.zero),
                    "Returning to a walking camera must not restart the old slide.");
            }
            Set(modes, "<Mode>k__BackingField", PlayerMode.Shooting);
            Assert.That(Resolve(rig.Motion, Vector3.forward * 3f, true, 0.1f), Is.EqualTo(Vector3.zero));
            Set(modes, "<Mode>k__BackingField", PlayerMode.Walking);
            Assert.That(Resolve(rig.Motion, Vector3.forward * 3f, true, 0.1f).z,
                Is.EqualTo(0.8f).Within(0.01f), "Walking starts with fresh acceleration.");
        }

        Rig Character(string name, Vector3 position, bool surfaceMotion)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root.transform, false);
            go.transform.localPosition = position;
            var controller = go.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.center = Vector3.up;
            controller.radius = 0.35f;
            controller.skinWidth = 0.025f;
            controller.stepOffset = 0.2f;
            var motion = surfaceMotion ? go.AddComponent<CharacterSurfaceMotion>() : null;
            var walker = go.AddComponent<CharacterWalker>();
            var input = go.AddComponent<SurfaceMotionTestInput>();
            input.Walker = walker;
            if (motion != null) Bind(motion, _floor, _ice);
            return new Rig { Walker = walker, Controller = controller, Motion = motion, Input = input };
        }

        void Activate()
        {
            _root.SetActive(true);
            Physics.SyncTransforms();
        }

        static IEnumerator Grounded(params Rig[] rigs)
        {
            for (var frame = 0; frame < 240; frame++)
            {
                yield return null;
                var allGrounded = true;
                foreach (var rig in rigs) allGrounded &= rig.Walker.IsGrounded;
                if (allGrounded) yield break;
            }
            Assert.Fail("Scratch characters did not settle on their authored support.");
        }

        Collider Box(string name, Vector3 position, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(_root.transform, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            return go.GetComponent<Collider>();
        }

        CharacterSurfaceProfile Profile(float acceleration, float braking, float airAcceleration)
        {
            var profile = ScriptableObject.CreateInstance<CharacterSurfaceProfile>();
            _owned.Add(profile);
            Set(profile, "acceleration", acceleration);
            Set(profile, "braking", braking);
            Set(profile, "airAcceleration", airAcceleration);
            return profile;
        }

        PhysicsMaterial Material(string name)
        {
            var material = new PhysicsMaterial(name) { dynamicFriction = 0f, staticFriction = 0f };
            _owned.Add(material);
            return material;
        }

        static void Bind(CharacterSurfaceMotion motion, Collider surface, CharacterSurfaceProfile profile,
            PhysicsMaterial overrideMaterial = null, CharacterSurfaceProfile overrideProfile = null)
        {
            Set(motion, "surfaces", new[] { new CharacterSurfaceMotion.Surface
            {
                surface = surface, profile = profile,
                overrideMaterial = overrideMaterial, overrideProfile = overrideProfile,
            } });
        }

        static Vector3 Resolve(CharacterSurfaceMotion motion, Vector3 desired, bool ground, float seconds,
            Vector3 current = default) =>
            (Vector3)Invoke(motion, "ResolveVelocity", current, desired, ground, seconds, 60f, 1f);
        static void Reset(CharacterSurfaceMotion motion) => Invoke(motion, "ResetMotion");

        static object Invoke(object target, string name, params object[] arguments)
        {
            var method = typeof(CharacterSurfaceMotion).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(method, Is.Not.Null, "Missing surface movement test seam: " + name);
            return method.Invoke(target, arguments);
        }

        static void Set(object target, string name, object value)
        {
            var type = target.GetType();
            FieldInfo field = null;
            while (type != null && field == null)
            {
                field = type.GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
                type = type.BaseType;
            }
            Assert.That(field, Is.Not.Null, "Missing serialized field: " + name);
            field.SetValue(target, value);
        }
    }
}
