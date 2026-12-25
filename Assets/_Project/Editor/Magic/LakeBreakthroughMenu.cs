using System.Collections.Generic;
using System.Linq;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Bake interlocking ice plates and their fixed rim. All geometry is exclusive to the failure shot.</summary>
    public static class LakeBreakthroughMenu
    {
        const string MeshPath = "Assets/_Project/Art/LakeLandscape/BreakawayIce.asset";
        const string WaterPath = "Assets/_Project/Materials/LakeIceDanger/Meltwater.mat";
        const string Stage = "LakeBreakthrough";
        const int Count = 11;

        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Add Time-Out Plunge", priority = MagicMenuUtil.LevelPriority + 56)]
        static void Add()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            var dangers = LakePlayableSetupMenu.InScene<LakeIceDanger>(scene);
            var golfers = LakePlayableSetupMenu.InScene<GolferAvatar>(scene);
            var hud = LevelSkeleton.Find(scene, "UI/HUD")?.GetComponent<Canvas>();
            var splash = AssetDatabase.LoadAssetAtPath<GameObject>(ParticlePrefabs.Folder + "/FX_WaterSplash.prefab");
            var sound = AssetDatabase.LoadAssetAtPath<SoundSet>("Assets/_Project/Settings/Audio/Sounds_L1_Garden.asset")?.Extra("PondSplash");
            var shader = Shader.Find("Project3DGP/Lake/Meltwater");
            if (dangers.Count != 1 || golfers.Count != 1 || hud == null || shader == null || splash == null ||
                sound == null || sound.IsEmpty || LakeIceTextureAssets.Ground == null || LakeIceTextureAssets.DeepWall == null)
            {
                Debug.LogWarning("[Magic] Time-out needs Lake danger, golfer, HUD, textured ice, meltwater shader and the shared splash assets.");
                return;
            }
            var data = new SerializedObject(dangers[0]);
            var slot = data.FindProperty("breakthrough");
            if (slot.objectReferenceValue != null)
            {
                MagicMenuUtil.Log("Kept the assigned Lake time-out plunge and its tuning.");
                return;
            }
            var existing = dangers[0].transform.Find(Stage);
            if (existing != null)
            {
                if (existing.TryGetComponent<LakeBreakthrough>(out var effect))
                {
                    slot.objectReferenceValue = effect;
                    data.ApplyModifiedProperties();
                    MagicMenuUtil.Log("Reconnected existing Lake time-out plunge.");
                }
                else Debug.LogWarning("[Magic] Kept existing LakeBreakthrough object. Check its missing component.");
                return;
            }

            var material = AssetDatabase.LoadAssetAtPath<Material>(WaterPath);
            if (material == null && !System.IO.File.Exists(WaterPath))
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, WaterPath);
                MagicMenuUtil.Log("Created " + WaterPath);
            }
            BakeIce();
            var meshes = AssetDatabase.LoadAllAssetsAtPath(MeshPath).OfType<Mesh>().ToArray();
            Mesh FindMesh(string name) => meshes.FirstOrDefault(mesh => mesh.name == name);
            var rim = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
            if (material == null || rim == null || Enumerable.Range(0, Count).Any(i => FindMesh($"Slab_{i:00}") == null))
            {
                Debug.LogWarning("[Magic] Kept incomplete ice assets. Check " + MeshPath + " and " + WaterPath);
                return;
            }

            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            var root = new GameObject(Stage) { layer = LayerMask.NameToLayer("Water") };
            root.SetActive(false);
            root.transform.SetParent(dangers[0].transform, false);
            var controller = root.AddComponent<LakeBreakthrough>();
            var settings = new SerializedObject(controller);
            settings.FindProperty("golfer").objectReferenceValue = golfers[0];
            settings.FindProperty("hud").objectReferenceValue = hud;
            var top = LakeIceTextureAssets.Ground;
            var side = LakeIceTextureAssets.DeepWall;
            Surface(rim, top, side);
            var pieces = settings.FindProperty("slabs");
            pieces.arraySize = Count;
            for (var i = 0; i < Count; i++)
            {
                var piece = Surface(FindMesh($"Slab_{i:00}"), top, side).transform;
                var pivot = Pivot(i);
                piece.SetLocalPositionAndRotation(pivot.position, pivot.rotation);
                pieces.GetArrayElementAtIndex(i).objectReferenceValue = piece;
            }
            var plane = Resources.GetBuiltinResource<Mesh>("Plane.fbx");
            var water = Surface(plane, material);
            water.transform.localScale = Vector3.one * (7f / plane.bounds.size.x);
            water.name = "DarkWater";
            water.transform.localPosition = Vector3.down * 0.44f;
            settings.FindProperty("water").objectReferenceValue = water;
            var spray = (GameObject)PrefabUtility.InstantiatePrefab(splash, root.transform);
            spray.layer = root.layer;
            spray.transform.localPosition = water.transform.localPosition;
            spray.transform.localScale = Vector3.one * 1.85f;
            var droplets = spray.GetComponent<ParticleSystem>();
            var main = droplets.main;
            main.useUnscaledTime = true;
            var shape = droplets.shape;
            shape.radius = 0.26f;
            shape.radiusThickness = 0.35f;
            var renderer = spray.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 1.6f;
            renderer.velocityScale = 0.08f;
            PrefabUtility.RecordPrefabInstancePropertyModifications(droplets);
            PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            PrefabUtility.RecordPrefabInstancePropertyModifications(spray);
            PrefabUtility.RecordPrefabInstancePropertyModifications(spray.transform);
            settings.FindProperty("splash").objectReferenceValue = droplets;
            settings.FindProperty("splashSound").boxedValue = sound;
            settings.ApplyModifiedPropertiesWithoutUndo();
            Undo.RegisterCreatedObjectUndo(root, "Author Lake Time-Out Plunge");
            slot.objectReferenceValue = controller;
            data.ApplyModifiedProperties();
            Undo.CollapseUndoOperations(group);
            EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log("Created Lake time-out plunge. Save L3_Lake, then use F6 and Retry to preview.");

            MeshRenderer Surface(Mesh mesh, params Material[] materials)
            {
                var go = new GameObject(mesh.name) { layer = root.layer };
                go.transform.SetParent(root.transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = go.AddComponent<MeshRenderer>();
                renderer.sharedMaterials = materials;
                return renderer;
            }
        }

        // The exact same jagged edge is used by both neighbours. Bake the slab in hinge space
        // so a rotation around local X sends the broken inner point down into the water.
        static Vector3 Edge(int index, int step)
        {
            var i = index % Count;
            var angle = 2f * Mathf.PI * i / Count + 0.09f * Mathf.Sin(i * 4f);
            var radius = (1.93f + 0.24f * Mathf.Sin(i * 7.4f)) * step / 5f;
            angle += step is > 0 and < 5 ? 0.105f * Mathf.Sin(i * 13.3f + step * 2.5f) : 0f;
            return new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * radius;
        }

        static Pose Pivot(int i)
        {
            var point = (Edge(i, 5) + Edge(i + 1, 5)) * 0.5f;
            return new Pose(point, Quaternion.LookRotation(point));
        }

        static void BakeIce()
        {
            var rim = new IceMesh(Pose.identity);
            var pieces = new List<Mesh>();
            for (var i = 0; i < Count; i++)
            {
                var a = Edge(i, 5);
                var b = Edge(i + 1, 5);
                var outerA = a.normalized * 30f;
                var outerB = b.normalized * 30f;
                rim.Top(a, outerA, outerB);
                rim.Top(a, outerB, b);
                rim.Wall(a, b);
                var piece = new IceMesh(Pivot(i));
                for (var j = 0; j < 5; j++)
                {
                    var left = Edge(i, j);
                    var right = Edge(i + 1, j);
                    var nextLeft = Edge(i, j + 1);
                    var nextRight = Edge(i + 1, j + 1);
                    piece.Top(left, nextLeft, nextRight);
                    if (j > 0) piece.Top(left, nextRight, right);
                    piece.Wall(nextLeft, left);
                    piece.Wall(right, nextRight);
                }
                piece.Wall(b, a);
                pieces.Add(piece.Build($"Slab_{i:00}"));
            }
            var asset = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
            if (asset == null)
            {
                if (System.IO.File.Exists(MeshPath)) return;
                asset = rim.Build("BreakawayIce");
                AssetDatabase.CreateAsset(asset, MeshPath);
                MagicMenuUtil.Log("Created " + MeshPath);
            }
            var existing = AssetDatabase.LoadAllAssetsAtPath(MeshPath).Select(obj => obj.name).ToHashSet();
            foreach (var piece in pieces)
            {
                if (existing.Contains(piece.name)) Object.DestroyImmediate(piece);
                else AssetDatabase.AddObjectToAsset(piece, asset);
            }
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);
        }

        sealed class IceMesh
        {
            readonly Pose _pivot;
            readonly List<Vector3> _vertices = new();
            readonly List<Vector2> _uv = new();
            readonly List<int> _top = new(), _walls = new();

            public IceMesh(Pose pivot) => _pivot = pivot;

            void Vertex(List<int> indices, Vector3 p, Vector2 uv)
            {
                indices.Add(_vertices.Count);
                _vertices.Add(Quaternion.Inverse(_pivot.rotation) * (p - _pivot.position));
                _uv.Add(uv);
            }

            public void Top(Vector3 a, Vector3 b, Vector3 c)
            {
                Vertex(_top, a, new Vector2(a.x, a.z));
                Vertex(_top, b, new Vector2(b.x, b.z));
                Vertex(_top, c, new Vector2(c.x, c.z));
            }

            public void Wall(Vector3 a, Vector3 b)
            {
                var down = Vector3.down * 0.55f;
                var width = Vector2.right * Vector3.Distance(a, b);
                Vertex(_walls, a, Vector2.zero);
                Vertex(_walls, b, width);
                Vertex(_walls, b + down, width + Vector2.down);
                Vertex(_walls, a, Vector2.zero);
                Vertex(_walls, b + down, width + Vector2.down);
                Vertex(_walls, a + down, Vector2.down);
            }

            public Mesh Build(string name)
            {
                var mesh = new Mesh { name = name, subMeshCount = 2 };
                mesh.SetVertices(_vertices);
                mesh.SetUVs(0, _uv);
                mesh.SetTriangles(_top, 0);
                mesh.SetTriangles(_walls, 1);
                mesh.RecalculateNormals();
                mesh.RecalculateTangents();
                return mesh;
            }
        }
    }
}
