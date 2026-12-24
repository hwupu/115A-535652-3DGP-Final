using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Expansion geometry must be playable, preserve the original opening, and be fully undoable.</summary>
    public class LakeCourseExpansionTests
    {
        const string Course = "Environment/Course/LakeLandscape/NorthExpansion";
        const string Boundary = "Environment/Boundary/LakeLandscape/NorthExpansion";
        const string Props = "Environment/Props/LakeLandscape/NorthExpansion";
        Scene _scene;
        GameObject _ground, _cup, _rim, _gate, _bank, _rescue;
        Transform _walkTarget;
        Material _iceVisual, _wall, _snow, _marked, _human;
        PhysicsMaterial _ice, _bankPhysics, _grip, _humanPhysics;
        Mesh _cliff, _hill;
        MethodInfo _build;
        int _undoStart;
        bool _undoReady;

        [SetUp]
        public void SetUp()
        {
            _undoReady = false;
            _scene = EditorSceneManager.NewPreviewScene();
            foreach (var path in new[] { "Environment/Course/LakeLandscape", "Environment/Boundary/LakeLandscape",
                         "Environment/Props/LakeLandscape", "Gameplay/Goal", "Gameplay/Exit" }) At(path, true);
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Assert.That(shader, Is.Not.Null);
            _iceVisual = new Material(shader);
            _wall = new Material(shader);
            _snow = new Material(shader);
            _marked = new Material(shader);
            _human = new Material(shader) { color = Color.magenta };
            _ice = new PhysicsMaterial("Injected ice") { dynamicFriction = 0.02f, staticFriction = 0.02f };
            _bankPhysics = new PhysicsMaterial("Injected bank") { bounciness = 1f };
            _grip = new PhysicsMaterial("Injected marked grip") { dynamicFriction = 0.2f };
            _humanPhysics = new PhysicsMaterial("Human tuning") { dynamicFriction = 0.31f };

            _ground = Box("Environment/Course/Ground", new Vector3(0f, -0.5f, 0f), new Vector3(50f, 1f, 50f));
            At("Gameplay/BallSpawn", true).transform.position = Vector3.zero;
            At("Environment/Boundary/LakeGreybox/BankAimMarker", true).transform.position = new Vector3(11.74f, 0.25f, 6.09f);
            _bank = Box("Environment/Boundary/LakeGreybox/BankWall", new Vector3(12f, 1f, 7.5f), new Vector3(0.5f, 2f, 15f));
            _rescue = At("Gameplay/Goal/RescueSwitch", true);
            _rescue.transform.position = new Vector3(8f, 0f, 8f);
            _cup = At("Gameplay/Goal/Cup", true);
            _cup.transform.position = new Vector3(0f, 0.01f, 20f);
            _rim = Box("Environment/Boundary/LakeGreybox/Rim_North", new Vector3(0f, 1f, 24.5f), new Vector3(49.5f, 2f, 0.5f));
            _gate = At("Gameplay/Exit/Gate", true);
            _gate.SetActive(false); // Only its authored component/transform are relevant to this EditMode fixture.
            _gate.transform.position = new Vector3(0f, 0f, 22.3f);
            var exit = _gate.AddComponent<LevelExit>();
            _walkTarget = At("Gameplay/Exit/Gate/WalkTarget", true).transform;
            _walkTarget.localPosition = new Vector3(0f, 0f, 1.5f);
            var serializedExit = new SerializedObject(exit);
            serializedExit.FindProperty("walkTarget").objectReferenceValue = _walkTarget;
            serializedExit.ApplyModifiedPropertiesWithoutUndo();
            var assets = EditorType("Project3DGP.EditorTools.LakeLandscapeAssets");
            _cliff = (Mesh)assets.GetMethod("CreateCliff", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
            _hill = (Mesh)assets.GetMethod("CreateHill", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
            _build = EditorType("Project3DGP.EditorTools.LakeCourseExpansionMenu").GetMethod("Build",
                BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static, null,
                new[] { typeof(Scene), typeof(Material), typeof(Material), typeof(Material), typeof(Material),
                    typeof(PhysicsMaterial), typeof(PhysicsMaterial), typeof(PhysicsMaterial), typeof(Mesh), typeof(Mesh) }, null);
            Assert.That(_build, Is.Not.Null);
            Physics.SyncTransforms();
            Undo.IncrementCurrentGroup();
            _undoStart = Undo.GetCurrentGroup();
            _undoReady = true;
        }

        [TearDown]
        public void TearDown()
        {
            if (_undoReady) Undo.RevertAllDownToGroup(_undoStart);
            if (_scene.IsValid() && _scene.isLoaded) EditorSceneManager.ClosePreviewScene(_scene);
            foreach (var asset in new Object[] { _iceVisual, _wall, _snow, _marked, _human, _ice,
                         _bankPhysics, _grip, _humanPhysics, _cliff, _hill })
                if (asset != null) Object.DestroyImmediate(asset);
        }

        [Test]
        public void FloorExtension_MeetsTheOldBasin_AndMovesOnlyTheAuthoredFinishAndNorthRim()
        {
            Assert.That(Build(), Is.GreaterThan(0));
            Physics.SyncTransforms();
            var data = Data();
            Assert.That(data.LayoutVersion, Is.GreaterThanOrEqualTo(1));
            Assert.That(data.FloorSections.Count, Is.EqualTo(2));
            Assert.That(data.FloorSections, Has.Member(_ground.GetComponent<Collider>()));
            var north = data.FloorSections.Single(c => c != _ground.GetComponent<Collider>());
            Assert.That(north.bounds.size.x, Is.EqualTo(80f).Within(0.001f));
            Assert.That(north.bounds.min.z, Is.EqualTo(25f).Within(0.001f));
            Assert.That(north.bounds.max.z, Is.EqualTo(85f).Within(0.001f));
            Assert.That(north.bounds.max.y, Is.EqualTo(0f).Within(0.001f));
            Assert.That(north.bounds.min.z, Is.EqualTo(_ground.GetComponent<Collider>().bounds.max.z).Within(0.001f),
                "The extension must neither leave an air gap nor stack coplanar floor contacts.");
            Assert.That(_cup.transform.position, Is.EqualTo(new Vector3(0f, 0.01f, 76f)));
            Assert.That(_gate.transform.position, Is.EqualTo(new Vector3(0f, 0f, 78.3f)));
            Assert.That(Vector3.Distance(_walkTarget.position, new Vector3(0f, 0f, 79.8f)), Is.LessThan(0.001f));
            Assert.That(north.bounds.Contains(new Vector3(_walkTarget.position.x, -0.1f, _walkTarget.position.z)), Is.True);
            Assert.That(_rim.transform.position, Is.EqualTo(new Vector3(0f, 1f, 84.5f)));
            AssertOpeningPreserved();
        }

        [Test]
        public void AlternatingDoglegsNarrowTowardTheCup_AndHaveAContinuousSupportedClearRoute()
        {
            Build();
            Physics.SyncTransforms();
            var gaps = new float[3];
            for (var row = 1; row <= 3; row++)
            {
                var left = At(Boundary + $"/Crossbar_{row:00}_Left").GetComponent<Collider>().bounds;
                var right = At(Boundary + $"/Crossbar_{row:00}_Right").GetComponent<Collider>().bounds;
                gaps[row - 1] = right.min.x - left.max.x;
                Assert.That(left.size.y, Is.GreaterThanOrEqualTo(3f));
                Assert.That(right.size.y, Is.GreaterThanOrEqualTo(3f));
            }
            CollectionAssert.AreEqual(new[] { 12f, 8f, 4f }, gaps);
            var data = Data();
            Assert.That(data.ShotRoute.Count, Is.GreaterThanOrEqualTo(9));
            Assert.That(data.ShotRoute.All(t => t != null), Is.True);
            Assert.That(data.ShotRoute.Select(t => t.position.z).Max(), Is.GreaterThan(79f));
            var expandedSolids = new[] { At(Course), At(Boundary), At(Props) }
                .SelectMany(r => r.GetComponentsInChildren<Collider>(true))
                .Where(c => c.enabled && !c.isTrigger && !data.FloorSections.Contains(c)).ToArray();
            for (var i = 0; i + 1 < data.ShotRoute.Count; i++)
            {
                var a = data.ShotRoute[i].position;
                var b = data.ShotRoute[i + 1].position;
                for (var step = 0; step <= 30; step++)
                {
                    var point = Vector3.Lerp(a, b, step / 30f);
                    Assert.That(data.FloorSections.Any(f => CoversXZ(f.bounds, point)), Is.True,
                        "A Standard Club player needs supported stopping positions, not a mandatory long airborne gap.");
                }
                foreach (var solid in expandedSolids)
                    Assert.That(IntersectsXZ(solid.bounds, a, b, 0.5f), Is.False,
                        solid.name + " blocks the authored shot/walking route.");
            }
            foreach (var critical in data.CriticalSurfaces)
                Assert.That(IntersectsXZ(critical.bounds, _cup.transform.position, _walkTarget.position, 0.75f), Is.False,
                    "The completed cup-to-exit walk must remain clear and solid.");
        }

        [TestCase("Cup")]
        [TestCase("Gate")]
        [TestCase("Rim")]
        public void UnknownMigrationPose_RefusesTheEntireExpansionWithoutChangingAnyObjects(string edited)
        {
            var target = edited == "Cup" ? _cup.transform : edited == "Gate" ? _gate.transform : _rim.transform;
            target.position += Vector3.right * 0.25f;
            var positions = new[] { _cup.transform.position, _gate.transform.position, _rim.transform.position };
            var count = ObjectCount();
            Assert.That(Build(), Is.Zero, "An unrecognized authored pose needs human review before migration.");
            Assert.That(ObjectCount(), Is.EqualTo(count));
            Assert.That(At(Course), Is.Null);
            Assert.That(At(Boundary), Is.Null);
            Assert.That(At(Props), Is.Null);
            CollectionAssert.AreEqual(positions, new[] { _cup.transform.position, _gate.transform.position, _rim.transform.position });
            AssertOpeningPreserved();
        }

        [Test]
        public void Rerun_PreservesHumanEditsAndPopulatedData_WithoutDuplicateSurfacesOrObjects()
        {
            Build();
            var part = At(Boundary + "/Crossbar_01_Left");
            var edited = part.transform.localPosition + new Vector3(0.3f, 0.1f, -0.2f);
            part.transform.localPosition = edited;
            part.GetComponent<Renderer>().sharedMaterial = _human;
            part.GetComponent<Collider>().sharedMaterial = _humanPhysics;
            var cup = _cup.transform.position + Vector3.right * 0.5f;
            _cup.transform.position = cup;
            var count = ObjectCount();
            var serialized = new SerializedObject(Data());
            var floors = serialized.FindProperty("floorSections");
            floors.arraySize = 1;
            floors.GetArrayElementAtIndex(0).objectReferenceValue = _ground.GetComponent<Collider>();
            serialized.ApplyModifiedPropertiesWithoutUndo();

            Assert.That(Build(), Is.Zero);

            Assert.That(ObjectCount(), Is.EqualTo(count));
            Assert.That(part.transform.localPosition, Is.EqualTo(edited));
            Assert.That(part.GetComponent<Renderer>().sharedMaterial, Is.SameAs(_human));
            Assert.That(part.GetComponent<Collider>().sharedMaterial, Is.SameAs(_humanPhysics));
            Assert.That(_cup.transform.position, Is.EqualTo(cup));
            CollectionAssert.AreEqual(new[] { _ground.GetComponent<Collider>() }, Data().FloorSections);
            foreach (var surfaces in new[] { Data().IceSurfaces, Data().SnowSurfaces, Data().CriticalSurfaces })
                Assert.That(surfaces.Distinct().Count(), Is.EqualTo(surfaces.Count));
            AssertOpeningPreserved();
        }

        [Test]
        public void OneUndoRestoresTheOriginalFinish_AndRedoRestoresGeometryMeshesAndRouteReferences()
        {
            var count = ObjectCount();
            Build();
            var expandedCount = ObjectCount();
            var filters = ExpansionRoots().SelectMany(r => r.GetComponentsInChildren<MeshFilter>(true)).Count();
            Undo.FlushUndoRecordObjects();

            Undo.PerformUndo();

            Assert.That(ObjectCount(), Is.EqualTo(count));
            Assert.That(At(Course), Is.Null);
            Assert.That(At(Boundary), Is.Null);
            Assert.That(At(Props), Is.Null);
            Assert.That(_cup.transform.position, Is.EqualTo(new Vector3(0f, 0.01f, 20f)));
            Assert.That(_gate.transform.position, Is.EqualTo(new Vector3(0f, 0f, 22.3f)));
            Assert.That(_rim.transform.position, Is.EqualTo(new Vector3(0f, 1f, 24.5f)));
            AssertOpeningPreserved();

            Undo.PerformRedo();

            Assert.That(ObjectCount(), Is.EqualTo(expandedCount));
            Assert.That(ExpansionRoots().SelectMany(r => r.GetComponentsInChildren<MeshFilter>(true)).Count(), Is.EqualTo(filters));
            foreach (var filter in ExpansionRoots().SelectMany(r => r.GetComponentsInChildren<MeshFilter>(true)))
                Assert.That(filter.sharedMesh, Is.Not.Null, "Redo lost geometry on " + filter.name);
            var data = Data();
            Assert.That(data.FloorSections.Count, Is.EqualTo(2));
            Assert.That(data.FloorSections.All(c => c != null), Is.True);
            Assert.That(data.ShotRoute.Count, Is.GreaterThanOrEqualTo(9));
            Assert.That(data.ShotRoute.All(t => t != null), Is.True);
            Assert.That(data.IceSurfaces.All(c => c != null), Is.True);
            Assert.That(data.SnowSurfaces.All(c => c != null), Is.True);
            Assert.That(_cup.transform.position.z, Is.EqualTo(76f));
            Assert.That(_gate.transform.position.z, Is.EqualTo(78.3f));
            AssertOpeningPreserved();
        }

        int Build()
        {
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            var changes = (int)_build.Invoke(null, new object[] { _scene, _iceVisual, _wall, _snow, _marked,
                _ice, _bankPhysics, _grip, _cliff, _hill });
            Undo.CollapseUndoOperations(group);
            return changes;
        }

        void AssertOpeningPreserved()
        {
            Assert.That(_ground.transform.position, Is.EqualTo(new Vector3(0f, -0.5f, 0f)));
            Assert.That(_ground.transform.localScale, Is.EqualTo(new Vector3(50f, 1f, 50f)));
            Assert.That(_ground.GetComponent<Renderer>().sharedMaterial, Is.SameAs(_human));
            Assert.That(_ground.GetComponent<Collider>().sharedMaterial, Is.SameAs(_humanPhysics));
            Assert.That(_bank.transform.position, Is.EqualTo(new Vector3(12f, 1f, 7.5f)));
            Assert.That(_bank.transform.localScale, Is.EqualTo(new Vector3(0.5f, 2f, 15f)));
            Assert.That(_rescue.transform.position, Is.EqualTo(new Vector3(8f, 0f, 8f)));
            Assert.That(_human.color, Is.EqualTo(Color.magenta));
            Assert.That(_humanPhysics.dynamicFriction, Is.EqualTo(0.31f));
        }

        GameObject[] ExpansionRoots() => new[] { At(Course), At(Boundary), At(Props) };
        LakeCourseExpansion Data() => At(Course).GetComponent<LakeCourseExpansion>();
        int ObjectCount() => _scene.GetRootGameObjects().Sum(r => r.GetComponentsInChildren<Transform>(true).Length);

        GameObject At(string path, bool create = false)
        {
            GameObject current = null;
            foreach (var name in path.Split('/'))
            {
                var found = current == null ? _scene.GetRootGameObjects().FirstOrDefault(r => r.name == name) : current.transform.Find(name)?.gameObject;
                if (found == null)
                {
                    if (!create) return null;
                    found = new GameObject(name);
                    SceneManager.MoveGameObjectToScene(found, _scene);
                    if (current != null) found.transform.SetParent(current.transform, false);
                }
                current = found;
            }
            return current;
        }

        GameObject Box(string path, Vector3 position, Vector3 scale)
        {
            var slot = At(path, true);
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = slot.name;
            SceneManager.MoveGameObjectToScene(box, _scene);
            box.transform.SetParent(slot.transform.parent, false);
            Object.DestroyImmediate(slot);
            box.transform.position = position;
            box.transform.localScale = scale;
            box.GetComponent<Renderer>().sharedMaterial = _human;
            box.GetComponent<Collider>().sharedMaterial = _humanPhysics;
            return box;
        }

        static Type EditorType(string name)
        {
            var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).FirstOrDefault(t => t != null);
            Assert.That(type, Is.Not.Null, name);
            return type;
        }

        static bool CoversXZ(Bounds bounds, Vector3 point) => point.x >= bounds.min.x - 0.001f && point.x <= bounds.max.x + 0.001f &&
            point.z >= bounds.min.z - 0.001f && point.z <= bounds.max.z + 0.001f;

        static bool IntersectsXZ(Bounds bounds, Vector3 a, Vector3 b, float margin)
        {
            var flat = new Bounds(new Vector3(bounds.center.x, 0f, bounds.center.z), new Vector3(bounds.size.x + margin * 2f, 2f, bounds.size.z + margin * 2f));
            a.y = b.y = 0f;
            var offset = b - a;
            return flat.Contains(a) || flat.Contains(b) || offset.sqrMagnitude > 0.0001f &&
                flat.IntersectRay(new Ray(a, offset.normalized), out var distance) && distance <= offset.magnitude;
        }

    }
}
