using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Landscape relief must preserve playable routes and authored work, including after Undo/Redo.</summary>
    public class LakeLandscapeSetupTests
    {
        const string Course = "Environment/Course/LakeLandscape";
        const string Boundary = "Environment/Boundary/LakeLandscape";
        const string Props = "Environment/Props/LakeLandscape";
        Scene _scene;
        Material _visual, _custom;
        PhysicsMaterial _physics;
        Mesh _cliff, _hill, _cone;
        GameObject _ground, _switch, _cup, _bank;
        MethodInfo _build;
        int _undoStart;
        bool _undoReady;

        [SetUp]
        public void SetUp()
        {
            _undoReady = false;
            _scene = EditorSceneManager.NewPreviewScene();
            var environment = Add("Environment");
            var course = Add("Course", environment.transform);
            var boundary = Add("Boundary", environment.transform);
            Add("Props", environment.transform);
            var gameplay = Add("Gameplay");
            var goals = Add("Goal", gameplay.transform);
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Assert.That(shader, Is.Not.Null);
            _visual = new Material(shader);
            _custom = new Material(shader) { color = Color.magenta };
            _physics = new PhysicsMaterial("Human surface tuning") { dynamicFriction = 0.31f };
            _ground = ProtectedPart("Ground", course.transform, Vector3.down * 0.5f, new Vector3(50f, 1f, 50f));
            _switch = ProtectedPart("RescueSwitch", goals.transform, new Vector3(8f, 0f, 8f), Vector3.one);
            _cup = ProtectedPart("Cup", goals.transform, new Vector3(0f, 0.01f, 20f), Vector3.one * 0.5f);
            _cup.GetComponent<Collider>().isTrigger = true;
            _bank = ProtectedPart("BankWall", boundary.transform, new Vector3(12f, 1f, 7.5f), new Vector3(0.5f, 2f, 15f));

            var resourceType = EditorType("Project3DGP.EditorTools.LakeLandscapeAssets");
            _cliff = Create(resourceType, "CreateCliff");
            _hill = Create(resourceType, "CreateHill");
            _cone = Create(resourceType, "CreateCone");
            _build = EditorType("Project3DGP.EditorTools.LakeLandscapeMenu").GetMethod("Build", BindingFlags.Public | BindingFlags.Static,
                null, new[] { typeof(Scene), typeof(Material), typeof(Material), typeof(Material), typeof(Material),
                    typeof(Mesh), typeof(Mesh), typeof(Mesh) }, null);
            Assert.That(_build, Is.Not.Null);
            Undo.IncrementCurrentGroup();
            _undoStart = Undo.GetCurrentGroup();
            _undoReady = true;
        }

        [TearDown]
        public void TearDown()
        {
            if (_undoReady) Undo.RevertAllDownToGroup(_undoStart);
            if (_scene.IsValid() && _scene.isLoaded) EditorSceneManager.ClosePreviewScene(_scene);
            foreach (var item in new Object[] { _visual, _custom, _physics, _cliff, _hill, _cone })
                if (item != null) Object.DestroyImmediate(item);
        }

        [Test]
        public void Relief_IsWalkable_WhileShotReturnAndRescueCorridorsRemainClear()
        {
            Build();
            Physics.SyncTransforms();
            var hills = At(Course).GetComponentsInChildren<MeshCollider>();
            Assert.That(hills, Is.Not.Empty, "A landscape pass needs actual sloped terrain.");
            foreach (var hill in hills)
            {
                Assert.That(hill.bounds.size.y, Is.GreaterThan(2f), "The hills must create substantial elevation.");
                var vertices = hill.sharedMesh.vertices;
                var triangles = hill.sharedMesh.triangles;
                for (var i = 0; i < triangles.Length; i += 3)
                {
                    var a = hill.transform.TransformPoint(vertices[triangles[i]]);
                    var b = hill.transform.TransformPoint(vertices[triangles[i + 1]]);
                    var c = hill.transform.TransformPoint(vertices[triangles[i + 2]]);
                    var normal = Vector3.Cross(b - a, c - a).normalized;
                    if (normal.y > 0.001f)
                        Assert.That(Vector3.Angle(normal, Vector3.up), Is.LessThan(45f), hill.name + " has an unwalkable slope.");
                }
            }
            var route = new[] { Vector2.zero, new Vector2(11.65f, 6.09f), new Vector2(8f, 8f), new Vector2(0f, 20f), new Vector2(0f, 24f) };
            foreach (var solid in LandscapeColliders())
            {
                if (!solid.enabled || solid.isTrigger) continue;
                for (var i = 0; i + 1 < route.Length; i++)
                    Assert.That(Intersects(solid.bounds, route[i], route[i + 1], 0.25f), Is.False,
                        solid.name + " obstructs the authored bank/switch/cup/exit corridor.");
                Assert.That(Overlaps(solid.bounds, new Rect(-2f, 8f, 4f, 16f)), Is.False,
                    solid.name + " obstructs the return lane.");
                foreach (var area in new[] { new Rect(-8f, 10f, 4f, 4f), new Rect(14f, 8f, 4f, 4f),
                             new Rect(3.5f, 19.5f, 3f, 3f), new Rect(5.5f, 14.3f, 2f, 5.9f) })
                    Assert.That(Overlaps(solid.bounds, area), Is.False, solid.name + " overlaps a danger patch or rescue route.");
            }
            AssertProtected();
        }

        [Test]
        public void Rerun_KeepsHumanPlacementMaterialsAndOriginalCourse_WithoutDuplicates()
        {
            Build();
            var edited = At(Course).GetComponentsInChildren<MeshRenderer>().First();
            var position = edited.transform.localPosition + new Vector3(-0.6f, 0.2f, 0.3f);
            edited.transform.localPosition = position;
            edited.sharedMaterial = _custom;
            edited.GetComponent<Collider>().sharedMaterial = _physics;
            var count = ObjectCount();

            Assert.That(Build(), Is.Zero, "A second pass should create nothing when every named piece exists.");

            Assert.That(ObjectCount(), Is.EqualTo(count));
            Assert.That(edited.transform.localPosition, Is.EqualTo(position));
            Assert.That(edited.sharedMaterial, Is.SameAs(_custom));
            Assert.That(edited.GetComponent<Collider>().sharedMaterial, Is.SameAs(_physics));
            AssertProtected();
        }

        [Test]
        public void OneUndoRemovesOnlyLandscape_AndRedoRestoresAllMeshReferences()
        {
            var originalCount = ObjectCount();
            Build();
            var count = ObjectCount();
            var meshCount = LandscapeRoots().Sum(r => r.GetComponentsInChildren<MeshFilter>(true).Length);
            Undo.FlushUndoRecordObjects();
            Undo.PerformUndo();
            Assert.That(At(Course), Is.Null);
            Assert.That(At(Boundary), Is.Null);
            Assert.That(At(Props), Is.Null);
            Assert.That(ObjectCount(), Is.EqualTo(originalCount));
            AssertProtected();

            Undo.PerformRedo();

            Assert.That(ObjectCount(), Is.EqualTo(count));
            var filters = LandscapeRoots().SelectMany(r => r.GetComponentsInChildren<MeshFilter>(true)).ToArray();
            Assert.That(filters.Length, Is.EqualTo(meshCount));
            foreach (var filter in filters)
                Assert.That(filter.sharedMesh, Is.Not.Null, "Redo lost the authored mesh on " + filter.name);
            AssertProtected();
        }

        void AssertProtected()
        {
            Assert.That(_custom.color, Is.EqualTo(Color.magenta));
            Assert.That(_physics.dynamicFriction, Is.EqualTo(0.31f));
            Assert.That(_ground.transform.localPosition, Is.EqualTo(Vector3.down * 0.5f));
            Assert.That(_ground.transform.localScale, Is.EqualTo(new Vector3(50f, 1f, 50f)));
            Assert.That(_switch.transform.localPosition, Is.EqualTo(new Vector3(8f, 0f, 8f)));
            Assert.That(_cup.transform.localPosition, Is.EqualTo(new Vector3(0f, 0.01f, 20f)));
            Assert.That(_cup.GetComponent<Collider>().isTrigger, Is.True);
            Assert.That(_bank.transform.localPosition, Is.EqualTo(new Vector3(12f, 1f, 7.5f)));
            Assert.That(_bank.transform.localScale, Is.EqualTo(new Vector3(0.5f, 2f, 15f)));
            foreach (var go in new[] { _ground, _switch, _cup, _bank })
            {
                Assert.That(go.activeSelf && go.GetComponent<Collider>().enabled, Is.True);
                Assert.That(go.GetComponent<Renderer>().sharedMaterial, Is.SameAs(_custom));
                Assert.That(go.GetComponent<Collider>().sharedMaterial, Is.SameAs(_physics));
            }
        }

        int Build()
        {
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            var changes = (int)_build.Invoke(null, new object[] { _scene, _visual, _visual, _visual, _visual, _cliff, _hill, _cone });
            Undo.CollapseUndoOperations(group);
            return changes;
        }

        GameObject[] LandscapeRoots() => new[] { At(Course), At(Boundary), At(Props) };
        Collider[] LandscapeColliders() => LandscapeRoots().SelectMany(r => r.GetComponentsInChildren<Collider>(true)).ToArray();
        int ObjectCount() => _scene.GetRootGameObjects().Sum(r => r.GetComponentsInChildren<Transform>(true).Length);

        GameObject Add(string name, Transform parent = null)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, _scene);
            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }

        GameObject ProtectedPart(string name, Transform parent, Vector3 position, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            SceneManager.MoveGameObjectToScene(go, _scene);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = _custom;
            go.GetComponent<Collider>().sharedMaterial = _physics;
            return go;
        }

        GameObject At(string path)
        {
            var parts = path.Split('/');
            var root = _scene.GetRootGameObjects().FirstOrDefault(r => r.name == parts[0]);
            return root?.transform.Find(string.Join("/", parts.Skip(1)))?.gameObject;
        }

        static Type EditorType(string name)
        {
            var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).FirstOrDefault(t => t != null);
            Assert.That(type, Is.Not.Null, name);
            return type;
        }

        static Mesh Create(Type type, string name) => (Mesh)type.GetMethod(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, null);

        static bool Overlaps(Bounds bounds, Rect area) => bounds.max.x > area.xMin && bounds.min.x < area.xMax &&
            bounds.max.z > area.yMin && bounds.min.z < area.yMax;

        static bool Intersects(Bounds bounds, Vector2 a, Vector2 b, float margin)
        {
            var min = 0f;
            var max = 1f;
            return Clip(a.x, b.x - a.x, bounds.min.x - margin, bounds.max.x + margin, ref min, ref max) &&
                   Clip(a.y, b.y - a.y, bounds.min.z - margin, bounds.max.z + margin, ref min, ref max);
        }

        static bool Clip(float start, float direction, float min, float max, ref float enter, ref float leave)
        {
            if (Mathf.Abs(direction) < 0.00001f) return start >= min && start <= max;
            var a = (min - start) / direction;
            var b = (max - start) / direction;
            if (a > b) (a, b) = (b, a);
            enter = Mathf.Max(enter, a);
            leave = Mathf.Min(leave, b);
            return enter <= leave;
        }
    }
}
