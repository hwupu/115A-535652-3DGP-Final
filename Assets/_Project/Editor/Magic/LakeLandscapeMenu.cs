using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// L3's coherent landscape pass: faceted ice cliffs, broad snowy hills, capped Kenney pines and rocks.
    /// All construction happens in the Editor. Existing course, goal and danger objects are never changed.
    /// </summary>
    public static class LakeLandscapeMenu
    {
        public const string CoursePath = "Environment/Course/LakeLandscape";
        public const string BoundaryPath = "Environment/Boundary/LakeLandscape";
        public const string PropsPath = "Environment/Props/LakeLandscape";

        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Build Ice Landscape", priority = MagicMenuUtil.LevelPriority + 37)]
        static void Add()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                scene.path != LakeGreyboxMenu.ScenePath)
            {
                MagicMenuUtil.Log("Stop Play mode, exit Prefab Mode and open L3_Lake before building its ice landscape.");
                return;
            }
            Build(scene);
        }

        /// <summary>Entry point for the Lake setup command. Resource assets persist through scene Undo.</summary>
        public static int Build(Scene scene)
        {
            if (!Ready(scene))
                return 0;
            LakeLandscapeAssets.Ensure();
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Build Lake Ice Landscape");
            try
            {
                return Build(scene, LakeLandscapeAssets.Snow, LakeLandscapeAssets.Ice, LakeLandscapeAssets.DeepIce,
                    LakeLandscapeAssets.Trail, LakeLandscapeAssets.Cliff, LakeLandscapeAssets.Hill, LakeLandscapeAssets.Cone);
            }
            finally
            {
                Undo.CollapseUndoOperations(group);
            }
        }

        // Explicit resources allow preservation and Undo tests on disposable scenes without creating assets.
        public static int Build(Scene scene, Material snow, Material ice, Material deepIce, Material trail,
            Mesh cliff, Mesh hill, Mesh cone)
        {
            if (!Ready(scene) || snow == null || ice == null || deepIce == null || trail == null ||
                cliff == null || hill == null || cone == null)
            {
                MagicMenuUtil.Log("Lake landscape needs the three Environment slots and all landscape resources; nothing added.");
                return 0;
            }
            var builder = new Builder(scene, snow, ice, deepIce, trail, cliff, hill, cone);
            builder.Run();
            if (builder.Created > 0 && !EditorSceneManager.IsPreviewScene(scene))
                EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log($"Lake landscape: {builder.Created} objects created, {builder.Skipped} existing objects kept; " +
                              $"{builder.VisiblePieces} visible landscape pieces. Ground, bank face, goals and existing tuning kept. " +
                              "Inspect the hills, cliffs and open shot/exit lanes; validate and play-test before saving L3_Lake.");
            return builder.Created;
        }

        static bool Ready(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded)
                return false;
            foreach (var path in new[] { "Environment/Course", "Environment/Boundary", "Environment/Props" })
                if (LevelSkeleton.Find(scene, path) == null)
                {
                    MagicMenuUtil.Log("Missing " + path + ": run Create Level Scene Skeleton first.");
                    return false;
                }
            return true;
        }

        sealed class Builder
        {
            readonly Scene _scene;
            readonly Material _snow, _ice, _deepIce, _trail;
            readonly Mesh _cliff, _hill, _cone;
            Transform _course, _boundary, _props;
            public int Created { get; private set; }
            public int Skipped { get; private set; }
            public int VisiblePieces { get; private set; }

            public Builder(Scene scene, Material snow, Material ice, Material deepIce, Material trail, Mesh cliff, Mesh hill, Mesh cone)
            {
                _scene = scene;
                _snow = snow; _ice = ice; _deepIce = deepIce; _trail = trail;
                _cliff = cliff; _hill = hill; _cone = cone;
            }

            public void Run()
            {
                _course = Group(LevelSkeleton.Find(_scene, "Environment/Course").transform, "LakeLandscape");
                _boundary = Group(LevelSkeleton.Find(_scene, "Environment/Boundary").transform, "LakeLandscape");
                _props = Group(LevelSkeleton.Find(_scene, "Environment/Props").transform, "LakeLandscape");
                Hills();
                Perimeter();
                BankIce();
                DistantPeaks();
                Physics.SyncTransforms();
                Pines();
                Rocks();
                Markers();
                foreach (var root in new[] { _course, _boundary, _props })
                    foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                        if (renderer.enabled && renderer.gameObject.activeInHierarchy)
                            VisiblePieces++;
            }

            void Hills()
            {
                var hills = new[]
                {
                    ("WestSouthHill", new Vector3(-17f, 0f, -13f), new Vector3(6f, 3f, 5f)),
                    ("WestMiddleHill", new Vector3(-17f, 0f, 0f), new Vector3(5f, 2.5f, 5f)),
                    ("WestNorthHill", new Vector3(-17f, 0f, 18f), new Vector3(5f, 3f, 4f)),
                    ("SouthHill", new Vector3(9f, 0f, -15f), new Vector3(7f, 2.5f, 5f)),
                    ("EastSouthHill", new Vector3(19f, 0f, -8f), new Vector3(4f, 3f, 5f)),
                    ("EastNorthHill", new Vector3(20f, 0f, 19f), new Vector3(4f, 2.5f, 4f)),
                };
                foreach (var (name, position, scale) in hills)
                    MeshPart(_course, name, _hill, _snow, position, scale, solid: true);
            }

            void Perimeter()
            {
                var border = Group(_boundary, "PerimeterCliffs");
                for (var i = 0; i < 14; i++)
                {
                    var along = -26f + i * 4f;
                    CliffColumn(border, $"West_{i + 1:00}", new Vector3(-26f, 0f, along), i, new Vector2(4.4f, 4.4f));
                    CliffColumn(border, $"East_{i + 1:00}", new Vector3(26f, 0f, along), i + 3, new Vector2(4.4f, 4.4f));
                    if (i == 0 || i == 13)
                        continue; // The east/west corner columns already close these corners.
                    CliffColumn(border, $"South_{i + 1:00}", new Vector3(along, 0f, -26f), i + 1, new Vector2(4.4f, 4.4f));
                    if (Mathf.Abs(along) > 4f)
                        CliffColumn(border, $"North_{i + 1:00}", new Vector3(along, 0f, 26f), i + 2, new Vector2(4.4f, 4.4f));
                }
            }

            void CliffColumn(Transform parent, string name, Vector3 position, int variant, Vector2 footprint)
            {
                var height = 2.5f + (variant % 5) * 0.6f;
                MeshPart(parent, name, _cliff, variant % 3 == 0 ? _deepIce : _ice, position,
                    new Vector3(footprint.x, height, footprint.y), solid: true, yaw: variant % 2 == 0 ? 0f : 6f);
                MeshPart(parent, name + "_SnowCap", _cliff, _snow, position + Vector3.up * height,
                    new Vector3(footprint.x * 1.02f, 0.18f, footprint.y * 1.02f), solid: false,
                    yaw: variant % 2 == 0 ? 0f : 6f);
            }

            void BankIce()
            {
                var bank = Group(_boundary, "BankIceButtresses");
                for (var i = 0; i < 4; i++)
                    CliffColumn(bank, $"BankButtress_{i + 1:00}", new Vector3(12.8f, 0f, 1.7f + i * 3.8f),
                        i, new Vector2(0.5f, 1.4f));
            }

            void DistantPeaks()
            {
                var backdrop = Group(_props, "DistantIcePeaks");
                var positions = new[] { new Vector3(-38f, -3f, -8f), new Vector3(-32f, -3f, 27f),
                    new Vector3(-12f, -3f, 40f), new Vector3(18f, -3f, 39f), new Vector3(37f, -3f, 27f),
                    new Vector3(42f, -3f, 4f), new Vector3(36f, -3f, -24f), new Vector3(-26f, -3f, -37f) };
                for (var i = 0; i < positions.Length; i++)
                {
                    var height = 8f + (i % 4) * 1.5f;
                    var radius = 4f + (i % 3) * 0.7f;
                    MeshPart(backdrop, $"IcePeak_{i + 1:00}", _hill, _deepIce, positions[i],
                        new Vector3(radius, height, radius * 0.8f), solid: false, yaw: i * 23f);
                    MeshPart(backdrop, $"IcePeak_{i + 1:00}_Snow", _hill, _snow,
                        positions[i] + Vector3.up * (height * 0.6f), new Vector3(radius * 0.4f, height * 0.4f + 0.1f, radius * 0.32f),
                        solid: false, yaw: i * 23f);
                }
            }

            void Pines()
            {
                var prefab = KenneyPrefabsMenu.Load("Platformer", "tree-pine");
                if (prefab == null)
                {
                    MagicMenuUtil.Log("Registered Kenney tree-pine prefab is missing; existing terrain kept. Create/pull Kenney prefabs before adding snow pines.");
                    return;
                }
                var trees = Group(_props, "SnowPines");
                var points = new[]
                {
                    new Vector2(-19f, -14f), new Vector2(-15f, -11f), new Vector2(-20f, -9f),
                    new Vector2(-19f, -1f), new Vector2(-15f, 1f), new Vector2(-21f, 4f),
                    new Vector2(-19f, 18f), new Vector2(-15f, 20f), new Vector2(-21f, 22f),
                    new Vector2(5f, -15f), new Vector2(10f, -17f), new Vector2(13f, -13f),
                    new Vector2(18f, -10f), new Vector2(21f, -7f), new Vector2(22f, -13f),
                    new Vector2(20f, 19f), new Vector2(22f, 21f), new Vector2(19f, 22f),
                };
                for (var i = 0; i < points.Length; i++)
                {
                    var name = $"SnowPine_{i + 1:00}";
                    if (Keep(trees, name))
                        continue;
                    var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, _scene);
                    go.name = name;
                    go.transform.SetParent(trees, false);
                    go.transform.SetPositionAndRotation(At(points[i]), Quaternion.Euler(0f, (i * 137f) % 360f, 0f));
                    go.transform.localScale = Vector3.one * (0.7f + (i % 3) * 0.1f);
                    var bounds = KenneyPrefabsMenu.LocalBounds(go.transform, go);
                    for (var cap = 0; cap < 3; cap++)
                    {
                        var width = 0.95f - cap * 0.24f;
                        // These are new overrides on a new instance; source prefab materials and meshes stay intact.
                        RawMesh(go.transform, $"SnowCap_{cap + 1}", _cone, _snow,
                            new Vector3(bounds.center.x, bounds.min.y + bounds.size.y * (0.38f + cap * 0.17f), bounds.center.z),
                            new Vector3(bounds.size.x * width, bounds.size.y * 0.29f, bounds.size.z * width));
                    }
                    Undo.RegisterCreatedObjectUndo(go, "Create " + name);
                    Created += 4;
                }
            }

            void Rocks()
            {
                var prefab = KenneyPrefabsMenu.Load("MiniForest", "rocks-low");
                if (prefab == null)
                {
                    MagicMenuUtil.Log("Registered Kenney rocks-low prefab is missing; existing terrain kept. Pull/create Kenney prefabs before adding snow rocks.");
                    return;
                }
                var rocks = Group(_props, "SnowRocks");
                var points = new[] { new Vector2(-14f, -18f), new Vector2(-21f, -6f), new Vector2(-12f, -4f),
                    new Vector2(-21f, 14f), new Vector2(-13f, 22f), new Vector2(4f, -19f),
                    new Vector2(12f, -20f), new Vector2(20f, -13f), new Vector2(22f, -3f),
                    new Vector2(22f, 14f), new Vector2(18f, 23f), new Vector2(14f, 22f) };
                for (var i = 0; i < points.Length; i++)
                {
                    var name = $"SnowRock_{i + 1:00}";
                    if (Keep(rocks, name))
                        continue;
                    var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, _scene);
                    go.name = name;
                    go.transform.SetParent(rocks, false);
                    go.transform.SetPositionAndRotation(At(points[i]), Quaternion.Euler(0f, i * 47f, 0f));
                    go.transform.localScale = Vector3.one * (0.75f + (i % 3) * 0.15f);
                    var bounds = KenneyPrefabsMenu.LocalBounds(go.transform, go);
                    RawMesh(go.transform, "SnowCap", _hill, _snow,
                        new Vector3(bounds.center.x, bounds.max.y - bounds.size.y * 0.17f, bounds.center.z),
                        new Vector3(bounds.size.x * 0.48f, bounds.size.y * 0.25f, bounds.size.z * 0.48f));
                    Undo.RegisterCreatedObjectUndo(go, "Create " + name);
                    Created += 2;
                }
            }

            void Markers()
            {
                var markers = Group(_props, "CourseMarkers");
                var positions = new[] { new Vector3(-1.8f, 0f, -0.8f), new Vector3(1.8f, 0f, -0.8f),
                    new Vector3(10.7f, 0f, 3.3f), new Vector3(10.7f, 0f, 8.4f),
                    new Vector3(-2.7f, 0f, 10f), new Vector3(-2.7f, 0f, 14f),
                    new Vector3(-2.7f, 0f, 18f), new Vector3(-2.7f, 0f, 22f) };
                for (var i = 0; i < positions.Length; i++)
                {
                    MeshPart(markers, $"Marker_{i + 1:00}", _cliff, _ice, positions[i], new Vector3(0.45f, 0.45f, 0.45f), false);
                    MeshPart(markers, $"Marker_{i + 1:00}_Gold", _cliff, _trail,
                        positions[i] + Vector3.up * 0.45f, new Vector3(0.48f, 0.12f, 0.48f), false);
                }
            }

            Vector3 At(Vector2 point)
            {
                var height = 0f;
                foreach (var hit in Physics.RaycastAll(new Vector3(point.x, 40f, point.y), Vector3.down, 80f, ~0, QueryTriggerInteraction.Ignore))
                    if (hit.collider.gameObject.scene == _scene && hit.collider.transform.IsChildOf(_course))
                        height = Mathf.Max(height, hit.point.y);
                return new Vector3(point.x, height, point.y);
            }

            Transform Group(Transform parent, string name)
            {
                if (Keep(parent, name))
                    return parent.Find(name);
                var go = new GameObject(name);
                SceneManager.MoveGameObjectToScene(go, _scene);
                go.transform.SetParent(parent, false);
                Undo.RegisterCreatedObjectUndo(go, "Create " + name);
                Created++;
                return go.transform;
            }

            bool Keep(Transform parent, string name)
            {
                if (parent.Find(name) == null)
                    return false;
                Skipped++;
                return true;
            }

            void MeshPart(Transform parent, string name, Mesh mesh, Material material, Vector3 position,
                Vector3 scale, bool solid, float yaw = 0f)
            {
                if (Keep(parent, name))
                    return;
                var go = RawMesh(parent, name, mesh, material, position, scale);
                go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
                if (solid)
                    go.AddComponent<MeshCollider>().sharedMesh = mesh;
                Undo.RegisterCreatedObjectUndo(go, "Create " + name);
                Created++;
            }

            GameObject RawMesh(Transform parent, string name, Mesh mesh, Material material, Vector3 position, Vector3 scale)
            {
                var go = new GameObject(name);
                SceneManager.MoveGameObjectToScene(go, _scene);
                go.transform.SetParent(parent, false);
                go.transform.localPosition = position;
                go.transform.localScale = scale;
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = material;
                GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
                return go;
            }
        }
    }
}
