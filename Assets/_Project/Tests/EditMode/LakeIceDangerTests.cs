using System.Reflection;
using NUnit.Framework;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.Game.Tests
{
    /// <summary>Ice escalation follows the real timer without removing the last shot or authored reset state.</summary>
    public class LakeIceDangerTests
    {
        GameObject _root;
        DangerManager _timer;
        DangerConfig _config;
        LakeIceDanger _ice;
        Renderer[] _cracks;
        Collider _patch, _finalLane, _route, _alreadyDisabledRoute;
        PhysicsMaterial _normal, _critical;
        Vector3 _routeHome;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Ice danger test");
            _root.SetActive(false);
            _config = ScriptableObject.CreateInstance<DangerConfig>();
            _config.StartSeconds = 100f;
            _config.ShotCostSeconds = 10f;
            _config.WarningBelowSeconds = 30f;
            _config.CriticalBelowSeconds = 10f;
            _timer = Child("Danger").AddComponent<DangerManager>();
            SetObject(_timer, "config", _config);

            _normal = new PhysicsMaterial("Authored surface") { dynamicFriction = 0.3f };
            _critical = new PhysicsMaterial("Critical surface") { dynamicFriction = 0f };
            _patch = Surface("Selected patch");
            _finalLane = Surface("Unrelated final shot lane");
            _route = Surface("Rescue route");
            _routeHome = _route.transform.localPosition = new Vector3(2f, 0.4f, 5f);
            _alreadyDisabledRoute = Surface("Already disabled route collider");
            _alreadyDisabledRoute.enabled = false;
            _cracks = new Renderer[4];
            for (var i = 0; i < _cracks.Length; i++)
            {
                _cracks[i] = Child("Crack " + i).AddComponent<MeshRenderer>();
                _cracks[i].enabled = false;
            }
            _ice = Child("Ice danger").AddComponent<LakeIceDanger>();
            SetObject(_ice, "danger", _timer);
            SetObjects(_ice, "crackSegments", _cracks);
            SetObjects(_ice, "slipperySurfaces", new[] { _patch });
            SetObject(_ice, "criticalSurface", _critical);
            SetObjects(_ice, "rescueRouteSections", new[] { _route.transform });
            SetObjects(_ice, "rescueRouteColliders", new[] { _route, _alreadyDisabledRoute });
            var serialized = new SerializedObject(_ice);
            serialized.FindProperty("crackSpreadSeconds").floatValue = 3f;
            serialized.FindProperty("collapseOffset").vector3Value = Vector3.down * 2f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EnableIce();
            _timer.Begin();
        }

        [TearDown]
        public void TearDown()
        {
            Lifecycle("OnDisable");
            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_normal);
            Object.DestroyImmediate(_critical);
        }

        [Test]
        public void EarlyHairlines_UseShotCostFreezeWithBudgetAndResetWithinNormal()
        {
            Lifecycle("OnDisable");
            var line = Child("Early line").AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.enabled = false;
            line.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/LakeIceDanger/Fracture.mat");
            line.positionCount = 2;
            line.SetPosition(0, Vector3.zero);
            line.SetPosition(1, Vector3.right * 8f);
            line.widthMultiplier = 0.2f;
            var block = new MaterialPropertyBlock();
            block.SetFloat("_Reveal", 0.25f);
            line.SetPropertyBlock(block);
            float Reveal()
            {
                line.GetPropertyBlock(block);
                return block.GetFloat("_Reveal");
            }

            _cracks[2] = line;
            SetObjects(_ice, "crackSegments", _cracks);
            SetObjects(_ice, "earlyCracks", new[] { line });
            EnableIce();
            _timer.Tick(2f);
            _timer.ApplyShot(default);
            _ice.Tick(0.02f);
            Assert.That(_ice.State, Is.EqualTo(DangerState.Normal));
            Assert.That(line.enabled, Is.False, "Hold growth during flight.");
            _timer.OnBallAtRest();
            _ice.Tick(0.02f);
            Assert.That(line.enabled, Is.True);
            var tip = Reveal();
            Assert.That(tip, Is.GreaterThan(0f).And.LessThan(0.2f));
            _timer.Pause();
            _timer.Tick(20f);
            _ice.Tick(20f);
            Assert.That(Reveal(), Is.EqualTo(tip));
            _timer.Resume();
            _timer.Tick(1f);
            _ice.Tick(1f);
            Assert.That(Reveal(), Is.GreaterThan(tip).And.LessThan(1f));
            Assert.That(line.GetPosition(1), Is.EqualTo(Vector3.right * 8f));
            Assert.That(_patch.sharedMaterial, Is.SameAs(_normal));
            AssertRouteIntact();
            _timer.ResetDanger();
            _ice.Tick(0.02f);
            Assert.That(line.enabled, Is.False);
            Assert.That(Reveal(), Is.EqualTo(0.25f), "Reset restores pre-existing renderer overrides.");
        }

        [Test]
        public void Warning_SpreadsAcrossAuthoredSegments_WithoutChangingSurfaceOrRoute()
        {
            Assert.That(VisibleCracks(), Is.Zero);
            _timer.Tick(70f);
            Assert.That(_ice.State, Is.EqualTo(DangerState.Warning));
            Assert.That(VisibleCracks(), Is.EqualTo(1));
            _ice.Tick(1f);
            Assert.That(VisibleCracks(), Is.EqualTo(2));
            _ice.Tick(2f);
            Assert.That(VisibleCracks(), Is.EqualTo(4));
            Assert.That(_patch.sharedMaterial, Is.SameAs(_normal));
            AssertRouteIntact();
        }

        [Test]
        public void WarningSpread_PausesForMenuAndBallFlight_ThenResumes()
        {
            _timer.Tick(70f);
            _timer.Pause();
            _ice.Tick(10f);
            Assert.That(VisibleCracks(), Is.EqualTo(1));
            _timer.Resume();
            _timer.ApplyShot(default); // 20 seconds remain: still Warning, but in flight.
            _ice.Tick(10f);
            Assert.That(VisibleCracks(), Is.EqualTo(1));
            _timer.OnBallAtRest();
            _ice.Tick(3f);
            Assert.That(VisibleCracks(), Is.EqualTo(4));
        }

        [Test]
        public void SkippingWarning_CriticalChangesOnlySelectedSurface_AndKeepsFinalLaneSolid()
        {
            _timer.Tick(90f);
            Assert.That(_ice.State, Is.EqualTo(DangerState.Critical));
            Assert.That(VisibleCracks(), Is.EqualTo(4));
            Assert.That(_patch.sharedMaterial, Is.SameAs(_critical));
            Assert.That(_finalLane.sharedMaterial, Is.SameAs(_normal));
            Assert.That(_finalLane.enabled && !_finalLane.isTrigger, Is.True);
            AssertRouteIntact();
        }

        [Test]
        public void ZeroBudgetShot_LeavesRouteIntactUntilTheMissComesToRest()
        {
            _timer.Tick(90f);
            _timer.ApplyShot(default);
            _timer.Tick(500f);
            _ice.Tick(500f);
            Assert.That(_timer.RemainingSeconds, Is.Zero);
            Assert.That(_ice.State, Is.EqualTo(DangerState.Critical));
            AssertRouteIntact();

            _timer.OnBallAtRest();
            Assert.That(_ice.State, Is.EqualTo(DangerState.Failed));
            Assert.That(_route.transform.localPosition, Is.EqualTo(_routeHome + Vector3.down * 2f));
            Assert.That(_route.enabled, Is.False);
            Assert.That(_finalLane.enabled, Is.True);
        }

        [Test]
        public void WinningLastShot_CompletionPausePreventsRouteCollapse()
        {
            _timer.Tick(90f);
            _timer.ApplyShot(default);
            _timer.Pause(); // LevelManager's all-goals-met path precedes the final rest resolution.
            _timer.OnBallAtRest();
            _timer.Tick(500f);
            Assert.That(_ice.State, Is.EqualTo(DangerState.Critical));
            AssertRouteIntact();
        }

        [Test]
        public void ResetAfterFailure_RestoresAuthoredVisibilityMaterialsPositionsAndColliderFlags()
        {
            // An existing visible segment is part of the authored baseline, not ours to hide on reset.
            Lifecycle("OnDisable");
            _cracks[3].enabled = true;
            EnableIce();
            _timer.Tick(100f);
            _timer.ResetDanger();

            Assert.That(_ice.State, Is.EqualTo(DangerState.Normal));
            Assert.That(VisibleCracks(), Is.EqualTo(1));
            Assert.That(_cracks[3].enabled, Is.True);
            Assert.That(_patch.sharedMaterial, Is.SameAs(_normal));
            AssertRouteIntact();
            Assert.That(_alreadyDisabledRoute.enabled, Is.False);
            _timer.Begin();
            _timer.Tick(90f);
            Assert.That(_patch.sharedMaterial, Is.SameAs(_critical), "The next attempt must subscribe normally.");
        }

        [Test]
        public void DisableRestoresBaseline_AndReenableSynchronizesCurrentFailureWithoutCumulativeDrop()
        {
            _timer.Tick(100f);
            Lifecycle("OnDisable");
            Assert.That(_patch.sharedMaterial, Is.SameAs(_normal));
            Assert.That(VisibleCracks(), Is.Zero);
            AssertRouteIntact();

            EnableIce();
            Assert.That(_ice.State, Is.EqualTo(DangerState.Failed));
            Assert.That(_route.transform.localPosition, Is.EqualTo(_routeHome + Vector3.down * 2f));
            Assert.That(_route.enabled, Is.False);
            Lifecycle("OnDisable");
            EnableIce();
            Assert.That(_route.transform.localPosition, Is.EqualTo(_routeHome + Vector3.down * 2f));
            _timer.ResetDanger();
            AssertRouteIntact();
        }

        [Test]
        public void DisabledListener_IgnoresChanges_AndLateEnableSynchronizesCritical()
        {
            Lifecycle("OnDisable");
            _timer.Tick(90f);
            Assert.That(_patch.sharedMaterial, Is.SameAs(_normal));
            Assert.That(VisibleCracks(), Is.Zero);
            EnableIce();
            Assert.That(_ice.State, Is.EqualTo(DangerState.Critical));
            Assert.That(_patch.sharedMaterial, Is.SameAs(_critical));
            Assert.That(VisibleCracks(), Is.EqualTo(4));
            AssertRouteIntact();
        }

        void AssertRouteIntact()
        {
            Assert.That(_route.transform.localPosition, Is.EqualTo(_routeHome));
            Assert.That(_route.enabled, Is.True);
        }

        int VisibleCracks()
        {
            var count = 0;
            foreach (var crack in _cracks)
                if (crack.enabled) count++;
            return count;
        }

        GameObject Child(string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(_root.transform, false);
            return child;
        }

        Collider Surface(string name)
        {
            var collider = Child(name).AddComponent<BoxCollider>();
            collider.sharedMaterial = _normal;
            return collider;
        }

        // EditMode does not run normal player-loop lifecycle. Explicit calls keep this fixture deterministic.
        void EnableIce() => Lifecycle("OnEnable");
        void Lifecycle(string name) => typeof(LakeIceDanger).GetMethod(name,
            BindingFlags.Instance | BindingFlags.NonPublic).Invoke(_ice, null);

        static void SetObject(Object target, string name, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(name).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetObjects(Object target, string name, Object[] values)
        {
            var serialized = new SerializedObject(target);
            var property = serialized.FindProperty(name);
            property.arraySize = values.Length;
            for (var i = 0; i < values.Length; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
