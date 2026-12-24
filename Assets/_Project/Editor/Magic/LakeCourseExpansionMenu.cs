using System.Collections.Generic;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Player;
using Project3DGP.Game.Session;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Add L3's northern challenge basin; retain the original opening and migrate only known finish defaults.</summary>
    public static class LakeCourseExpansionMenu
    {
        internal const string CoursePath = LakeLandscapeMenu.CoursePath + "/NorthExpansion";
        internal const string BoundaryPath = LakeLandscapeMenu.BoundaryPath + "/NorthExpansion";
        internal const string PropsPath = LakeLandscapeMenu.PropsPath + "/NorthExpansion";
        internal const string DataPath = CoursePath;
        internal static readonly Vector3 CupPosition = new(0f, 0.01f, 76f);
        internal static readonly Vector3 ExitPosition = new(0f, 0f, 78.3f);

        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Expand Challenge Course", priority = MagicMenuUtil.LevelPriority + 50)]
        static void Expand()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            if (!Single<GolfBall>(scene) || !Single<ShotController>(scene) || !Single<GolferAvatar>(scene) ||
                !Single<LevelManager>(scene) || !Single<CameraRig>(scene) || !Single<PlayerModeController>(scene) ||
                !Single<GameSession>(scene) || !Single<LevelExit>(scene))
            {
                MagicMenuUtil.Log("Expansion needs the existing complete player/camera/level setup without duplicates. " +
                                  "Run Lake: Build Playable Level, review it, then expand the course.");
                return;
            }
            if (!CheckMigrations(scene, out var reason))
            {
                Debug.LogWarning("[Magic] Lake expansion did not change the scene: " + reason);
                return;
            }
            LakeLandscapeAssets.Ensure();
            LakeIceTextureAssets.Ensure();
            LakeSnowTextureAssets.Ensure();
            LakeGreyboxMaterials.Ensure();
            LakeIceDangerMaterials.Ensure();
            Build(scene, LakeIceTextureAssets.Ground, LakeIceTextureAssets.Wall, LakeSnowTextureAssets.Snow,
                LakeIceTextureAssets.Marked, AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(LakeGreyboxMaterials.IcePath),
                AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(LakeGreyboxMaterials.BankPath),
                AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(LakeIceDangerMaterials.GripPath),
                LakeLandscapeAssets.Cliff, LakeLandscapeAssets.Hill);
            LakeCourseExpansionIntegration.Apply(scene);
            var problems = ValidateLakePlayableMenu.Check(scene);
            if (problems.Count > 0)
                Debug.LogWarning("[Magic] Expanded Lake needs review; nothing was saved.\n- " + string.Join("\n- ", problems));
            else
                MagicMenuUtil.Log("Expanded Lake authoring checks OK. Review the new basin, three narrowing gates, snow traps and " +
                                  "clear final walk; save L3_Lake and play-test natural shots, pause, danger and Retry.");
        }

        static bool Single<T>(Scene scene) where T : Component => LakePlayableSetupMenu.InScene<T>(scene).Count == 1;

        /// <summary>Preflight all migrated properties before geometry/Undo changes; custom placements remain untouched.</summary>
        internal static bool CheckMigrations(Scene scene, out string reason)
        {
            reason = null;
            if (!scene.IsValid() || !scene.isLoaded)
            {
                reason = "Open the authored Lake scene first.";
                return false;
            }
            foreach (var path in new[] { LakeLandscapeMenu.CoursePath, LakeLandscapeMenu.BoundaryPath, LakeLandscapeMenu.PropsPath })
            {
                var root = LevelSkeleton.Find(scene, path);
                if (root == null || Quaternion.Angle(root.transform.rotation, Quaternion.identity) > 0.1f ||
                    (root.transform.lossyScale - Vector3.one).sqrMagnitude > 0.0001f)
                {
                    reason = path + " must exist with unrotated unit scale. Its authored transform was preserved.";
                    return false;
                }
            }
            var ground = LevelSkeleton.Find(scene, "Environment/Course/Ground")?.GetComponent<Collider>();
            if (ground == null || !ground.enabled || ground.isTrigger || !ground.gameObject.activeInHierarchy)
            {
                reason = "The existing Ground needs its active solid collider.";
                return false;
            }
            var cup = LevelSkeleton.Find(scene, "Gameplay/Goal/Cup");
            var gate = LevelSkeleton.Find(scene, "Gameplay/Exit/Gate");
            var rim = LevelSkeleton.Find(scene, LakeGreyboxMenu.BoundaryPath + "/Rim_North");
            if (cup == null || gate == null || gate.GetComponent<LevelExit>() == null || rim == null ||
                LevelSkeleton.Find(scene, "Gameplay/BallSpawn") == null ||
                LevelSkeleton.Find(scene, LakeGreyboxMenu.BoundaryPath + "/BankAimMarker") == null ||
                LevelSkeleton.Find(scene, LakeGreyboxMenu.SwitchPath) == null)
            {
                reason = "The original tee, bank marker, rescue switch, cup, Gate/LevelExit and north rim are required.";
                return false;
            }
            var markers = LakePlayableSetupMenu.InScene<LakeCourseExpansion>(scene);
            foreach (var path in new[] { CoursePath, BoundaryPath, PropsPath })
            {
                var root = LevelSkeleton.Find(scene, path);
                if (root != null && (root.transform.localPosition.sqrMagnitude > 0.0001f ||
                    Quaternion.Angle(root.transform.rotation, Quaternion.identity) > 0.1f ||
                    (root.transform.lossyScale - Vector3.one).sqrMagnitude > 0.0001f))
                {
                    reason = path + " has a custom root transform. It was preserved; review its floor seam before adding missing geometry.";
                    return false;
                }
            }
            var expected = LevelSkeleton.Find(scene, DataPath);
            if (markers.Count > 1 || markers.Count == 1 && markers[0].gameObject != expected)
            {
                reason = "Resolve the custom/duplicate expansion data component before building.";
                return false;
            }
            if (markers.Count == 1) return true; // Reruns never reset hand-tuned finish transforms.

            Physics.SyncTransforms();
            var bounds = ground.bounds;
            if (Mathf.Abs(bounds.max.z - 25f) > 0.02f || Mathf.Abs(bounds.max.y) > 0.02f ||
                bounds.min.x > -24.99f || bounds.max.x < 24.99f)
            {
                reason = "Custom Ground bounds do not match the connection at z25/y0. Review the seam manually; Ground was preserved.";
                return false;
            }
            if (!KnownPose(rim.transform, new Vector3(0f, 1f, 24.5f), new Vector3(0f, 1f, 84.5f),
                    new Vector3(49.5f, 2f, 0.5f), new Vector3(79.5f, 2f, 0.5f)) ||
                !KnownPose(cup.transform, new Vector3(0f, 0.01f, 20f), CupPosition) ||
                !KnownPose(gate.transform, LakePlayableSetupMenu.FinishPosition, ExitPosition))
            {
                reason = "The north rim, cup or Gate has a custom pose. Expansion moves only known opening-layout defaults " +
                         "(or their expanded targets); review those transforms before migrating. No existing edit was changed.";
                return false;
            }
            return true;
        }

        static bool KnownPose(Transform target, Vector3 from, Vector3 to, Vector3? oldScale = null, Vector3? newScale = null)
        {
            if (Quaternion.Angle(target.rotation, Quaternion.identity) > 0.1f) return false;
            bool Matches(Vector3 position, Vector3? scale) => (target.position - position).sqrMagnitude < 0.0001f &&
                (!scale.HasValue || (target.localScale - scale.Value).sqrMagnitude < 0.0001f);
            return Matches(from, oldScale) || Matches(to, newScale);
        }

        internal static int Build(Scene scene, Material ground, Material wall, Material snow, Material marked,
            PhysicsMaterial ice, PhysicsMaterial bank, PhysicsMaterial grip, Mesh cliff, Mesh hill)
        {
            if (!CheckMigrations(scene, out var reason))
            {
                MagicMenuUtil.Log("Lake expansion kept all authored work: " + reason);
                return 0;
            }
            if (ground == null || wall == null || snow == null || marked == null || ice == null || bank == null ||
                grip == null || cliff == null || hill == null)
            {
                MagicMenuUtil.Log("Lake expansion needs all injected materials/physics/meshes; nothing changed.");
                return 0;
            }
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Expand Frozen Lake Challenge Course");
            var builder = new Builder(scene, ground, wall, snow, marked, ice, bank, grip, cliff, hill);
            try { builder.Run(); }
            finally { Undo.CollapseUndoOperations(group); }
            if (builder.Changed > 0 && !EditorApplication.isPlaying && !EditorSceneManager.IsPreviewScene(scene))
                EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log($"Lake expansion: {builder.Changed} authoring change(s). Existing opening, named geometry, tuning " +
                              "and populated expansion references kept. Original floor joins the new basin at z25; nothing saved.");
            return builder.Changed;
        }

        sealed class Builder
        {
            readonly Scene _scene;
            readonly Material _ground, _wall, _snow, _marked;
            readonly PhysicsMaterial _ice, _bank, _grip;
            readonly Mesh _cliff, _hill;
            readonly List<Transform> _newRoots = new();
            readonly List<Collider> _iceSurfaces = new(), _snowSurfaces = new(), _criticalSurfaces = new();
            Transform _course, _boundary, _props;
            public int Changed { get; private set; }

            internal Builder(Scene scene, Material ground, Material wall, Material snow, Material marked,
                PhysicsMaterial ice, PhysicsMaterial bank, PhysicsMaterial grip, Mesh cliff, Mesh hill)
            {
                _scene = scene; _ground = ground; _wall = wall; _snow = snow; _marked = marked;
                _ice = ice; _bank = bank; _grip = grip; _cliff = cliff; _hill = hill;
            }

            internal void Run()
            {
                var existingMarker = LevelSkeleton.Find(_scene, DataPath)?.GetComponent<LakeCourseExpansion>();
                if (existingMarker == null)
                {
                    Move(LevelSkeleton.Find(_scene, LakeGreyboxMenu.BoundaryPath + "/Rim_North").transform,
                        new Vector3(0f, 1f, 84.5f), new Vector3(79.5f, 2f, 0.5f));
                    Move(LevelSkeleton.Find(_scene, "Gameplay/Goal/Cup").transform, CupPosition);
                    Move(LevelSkeleton.Find(_scene, "Gameplay/Exit/Gate").transform, ExitPosition);
                }
                _course = Root(CoursePath);
                _boundary = Root(BoundaryPath);
                _props = Root(PropsPath);
                var floor = Cube(_course, "NorthIceFloor", new Vector3(0f, -0.2f, 55f), new Vector3(80f, 0.4f, 60f), _ground, _ice);
                Add(_iceSurfaces, floor);
                Rims();
                Crossbar(1, 38f, -20f, -8f);
                Crossbar(2, 54f, 8f, 16f);
                Crossbar(3, 68f, -8f, -4f);
                SnowTraps();
                foreach (var sign in new[] { -1f, 1f })
                    Add(_criticalSurfaces, Cube(_course, sign < 0 ? "CriticalApron_West" : "CriticalApron_East",
                        new Vector3(sign * 9.5f, 0.025f, 73f), new Vector3(4f, 0.05f, 5f), _marked, _grip));
                Perimeter();
                var route = Route();
                var data = _course.GetComponent<LakeCourseExpansion>();
                if (data == null)
                {
                    data = IsInsideNewRoot(_course) ? _course.gameObject.AddComponent<LakeCourseExpansion>() :
                        Undo.AddComponent<LakeCourseExpansion>(_course.gameObject);
                    Changed++;
                }
                // Snapshot complete geometry before recording cross-root serialized reference changes.
                foreach (var root in _newRoots) Undo.RegisterCreatedObjectUndo(root.gameObject, "Create " + root.name);
                var serialized = new SerializedObject(data);
                Fill(serialized, "floorSections", new[] { LevelSkeleton.Find(_scene, "Environment/Course/Ground").GetComponent<Collider>(), floor });
                Fill(serialized, "iceSurfaces", _iceSurfaces);
                Fill(serialized, "snowSurfaces", _snowSurfaces);
                Fill(serialized, "criticalSurfaces", _criticalSurfaces);
                Fill(serialized, "shotRoute", route);
                serialized.ApplyModifiedProperties();
                PrefabUtility.RecordPrefabInstancePropertyModifications(data);
                Physics.SyncTransforms();
            }

            void Move(Transform target, Vector3 position, Vector3? scale = null)
            {
                if ((target.position - position).sqrMagnitude < 0.000001f &&
                    Quaternion.Angle(target.rotation, Quaternion.identity) < 0.01f &&
                    (!scale.HasValue || (target.localScale - scale.Value).sqrMagnitude < 0.000001f)) return;
                Undo.RecordObject(target, "Migrate Lake Finish " + target.name);
                target.SetPositionAndRotation(position, Quaternion.identity);
                if (scale.HasValue) target.localScale = scale.Value;
                PrefabUtility.RecordPrefabInstancePropertyModifications(target);
                Changed++;
            }

            Transform Root(string path)
            {
                var existing = LevelSkeleton.Find(_scene, path);
                if (existing != null) return existing.transform;
                var split = path.LastIndexOf('/');
                var go = new GameObject(path.Substring(split + 1));
                SceneManager.MoveGameObjectToScene(go, _scene);
                go.transform.SetParent(LevelSkeleton.Find(_scene, path.Substring(0, split)).transform, false);
                _newRoots.Add(go.transform);
                Changed++;
                return go.transform;
            }

            void Rims()
            {
                foreach (var sign in new[] { -1f, 1f })
                {
                    Add(_iceSurfaces, Cube(_boundary, sign < 0 ? "Rim_West" : "Rim_East",
                        new Vector3(sign * 39.5f, 1f, 55f), new Vector3(0.5f, 2f, 60f), _wall, _ice));
                    Add(_iceSurfaces, Cube(_boundary, sign < 0 ? "EntranceShoulder_West" : "EntranceShoulder_East",
                        new Vector3(sign * 32.5f, 1f, 25f), new Vector3(15f, 2f, 0.5f), _wall, _ice));
                }
            }

            void Crossbar(int index, float z, float gapLeft, float gapRight)
            {
                const float edge = 39.25f;
                Add(_iceSurfaces, Cube(_boundary, $"Crossbar_{index:00}_Left",
                    new Vector3((-edge + gapLeft) * 0.5f, 1.6f, z), new Vector3(gapLeft + edge, 3.2f, 0.8f), _wall, _bank));
                Add(_iceSurfaces, Cube(_boundary, $"Crossbar_{index:00}_Right",
                    new Vector3((gapRight + edge) * 0.5f, 1.6f, z), new Vector3(edge - gapRight, 3.2f, 0.8f), _wall, _bank));
            }

            void SnowTraps()
            {
                var traps = new[]
                {
                    ("SnowTrap_01", new Vector3(-26f, 0f, 34f), new Vector3(5f, 0.6f, 4f)),
                    ("SnowTrap_02", new Vector3(7f, 0f, 41f), new Vector3(4f, 0.5f, 3f)),
                    ("SnowTrap_03", new Vector3(-7f, 0f, 51f), new Vector3(4f, 0.5f, 3f)),
                    ("SnowTrap_04", new Vector3(23f, 0f, 55f), new Vector3(4f, 0.6f, 4f)),
                    ("SnowTrap_05", new Vector3(-15f, 0f, 65f), new Vector3(4f, 0.5f, 3f)),
                    ("SnowTrap_06", new Vector3(15f, 0f, 65f), new Vector3(4f, 0.5f, 3f)),
                    ("WestSnowRise", new Vector3(-31f, 0f, 61f), new Vector3(7f, 3.2f, 7f)),
                    ("EastSnowRise", new Vector3(31f, 0f, 40f), new Vector3(7f, 3f, 7f)),
                };
                foreach (var (name, position, scale) in traps)
                    Add(_snowSurfaces, MeshPart(_course, name, _hill, _snow, position, scale, true));
            }

            void Perimeter()
            {
                for (var i = 0; i <= 15; i++)
                    foreach (var sign in new[] { -1f, 1f })
                        Cliff(sign < 0 ? $"Cliff_West_{i:00}" : $"Cliff_East_{i:00}",
                            new Vector3(sign * 41f, 0f, 27f + i * 4f), i);
                for (var i = 0; i < 19; i++)
                {
                    var x = -37f + i * 4f;
                    if (Mathf.Abs(x) < 4f) continue;
                    Cliff($"Cliff_North_{i:00}", new Vector3(x, 0f, 86f), i + 1);
                }
            }

            void Cliff(string name, Vector3 position, int variant)
            {
                var height = 2.5f + variant % 5 * 0.6f;
                MeshPart(_boundary, name, _cliff, _wall, position, new Vector3(4.4f, height, 4.4f), true, _ice);
                // Snow-capped scenery stays outside the walking ice bindings; decorative caps do not gain collision.
                MeshPart(_boundary, name + "_SnowCap", _cliff, _snow, position + Vector3.up * height,
                    new Vector3(4.5f, 0.18f, 4.5f), false);
            }

            List<Transform> Route()
            {
                var routeRoot = Group(_course, "ShotRoute");
                var route = new List<Transform>
                {
                    LevelSkeleton.Find(_scene, "Gameplay/BallSpawn").transform,
                    LevelSkeleton.Find(_scene, LakeGreyboxMenu.BoundaryPath + "/BankAimMarker").transform,
                    LevelSkeleton.Find(_scene, LakeGreyboxMenu.SwitchPath).transform,
                };
                foreach (var point in new[]
                {
                    ("PocketExit", new Vector3(0f, 0f, 20f)),
                    ("Gateway", new Vector3(0f, 0f, 26f)),
                    ("GatewayClear", new Vector3(0f, 0f, 31f)),
                    ("Bend_01", new Vector3(-14f, 0f, 38f)),
                    ("Bend_02", new Vector3(12f, 0f, 54f)),
                    ("FinalSetup", new Vector3(-9f, 0f, 64f)),
                    ("FinalApproach", new Vector3(-6f, 0f, 68f)),
                })
                {
                    var existing = routeRoot.Find(point.Item1);
                    if (existing == null)
                    {
                        var go = new GameObject(point.Item1);
                        SceneManager.MoveGameObjectToScene(go, _scene);
                        go.transform.SetParent(routeRoot, false);
                        go.transform.position = point.Item2;
                        Register(go);
                        existing = go.transform;
                    }
                    route.Add(existing);
                }
                route.Add(LevelSkeleton.Find(_scene, "Gameplay/Goal/Cup").transform);
                route.Add(LevelSkeleton.Find(_scene, "Gameplay/Exit/Gate").GetComponent<LevelExit>().WalkTarget);
                // Route posts show the bends without adding collision or another mandatory goal.
                var postTargets = new[] { "Bend_01", "Bend_02", "FinalApproach" };
                for (var i = 0; i < postTargets.Length; i++)
                {
                    var p = routeRoot.Find(postTargets[i]).position;
                    MeshPart(_props, $"RoutePost_{i + 1:00}", _cliff, _marked,
                        p + new Vector3(-2.7f, 0f, -0.8f), new Vector3(0.35f, 0.7f, 0.35f), false);
                }
                return route;
            }

            Transform Group(Transform parent, string name)
            {
                var existing = parent.Find(name);
                if (existing != null) return existing;
                var go = new GameObject(name);
                SceneManager.MoveGameObjectToScene(go, _scene);
                go.transform.SetParent(parent, false);
                Register(go);
                return go.transform;
            }

            Collider Cube(Transform parent, string name, Vector3 position, Vector3 size, Material material, PhysicsMaterial physics)
            {
                var existing = parent.Find(name);
                if (existing != null) return existing.GetComponent<Collider>();
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = name;
                SceneManager.MoveGameObjectToScene(go, _scene);
                go.transform.SetParent(parent, false);
                go.transform.SetPositionAndRotation(position, Quaternion.identity);
                go.transform.localScale = size;
                go.GetComponent<MeshRenderer>().sharedMaterial = material;
                var collider = go.GetComponent<BoxCollider>();
                collider.sharedMaterial = physics;
                Register(go);
                return collider;
            }

            Collider MeshPart(Transform parent, string name, Mesh mesh, Material material, Vector3 position, Vector3 size,
                bool solid, PhysicsMaterial physics = null)
            {
                var existing = parent.Find(name);
                if (existing != null) return existing.GetComponent<Collider>();
                var go = new GameObject(name);
                SceneManager.MoveGameObjectToScene(go, _scene);
                go.transform.SetParent(parent, false);
                go.transform.SetPositionAndRotation(position, Quaternion.identity);
                go.transform.localScale = size;
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = material;
                Collider collider = null;
                if (solid) collider = go.AddComponent<MeshCollider>();
                if (collider is MeshCollider meshCollider) meshCollider.sharedMesh = mesh;
                if (collider != null && physics != null) collider.sharedMaterial = physics;
                Register(go);
                return collider;
            }

            bool IsInsideNewRoot(Transform value)
            {
                foreach (var root in _newRoots)
                    if (value == root || value.IsChildOf(root)) return true;
                return false;
            }

            void Register(GameObject go)
            {
                if (!IsInsideNewRoot(go.transform)) Undo.RegisterCreatedObjectUndo(go, "Create " + go.name);
                Changed++;
            }

            void Fill<T>(SerializedObject target, string field, IEnumerable<T> values) where T : Object
            {
                var property = target.FindProperty(field);
                if (property.arraySize != 0) return;
                var unique = new List<T>();
                foreach (var value in values)
                    if (value != null && !unique.Contains(value)) unique.Add(value);
                property.arraySize = unique.Count;
                for (var i = 0; i < unique.Count; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = unique[i];
                if (unique.Count > 0) Changed++;
            }

            static void Add(List<Collider> values, Collider value)
            {
                if (value != null && !values.Contains(value)) values.Add(value);
            }
        }
    }
}
