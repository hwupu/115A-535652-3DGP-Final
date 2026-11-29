using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// #11: author a primitive bank-shot pocket in L3_Lake. Keep the skeleton tee and cup, and all manual
    /// edits. Only missing children/material references are filled. Scene changes are one Undo operation;
    /// generated material assets persist. The human reviews and saves the scene (ADR-0011).
    /// </summary>
    public static class LakeGreyboxMenu
    {
        internal const string ScenePath = "Assets/_Project/Scenes/L3_Lake.unity";
        internal const string CoursePath = "Environment/Course/LakeGreybox";
        internal const string BoundaryPath = "Environment/Boundary/LakeGreybox";
        internal const string PropsPath = "Environment/Props/LakeGreybox";
        internal const string SwitchPath = "Gameplay/Goal/RescueSwitch";
        internal const string GuardianPath = "Gameplay/Hazards/GuardianPlaceholder";
        const string LeverPath = "Assets/_Project/Prefabs/Course/Lever.prefab";

        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Place Temporary Layout", priority = MagicMenuUtil.LevelPriority + 30)]
        static void PlaceLayout()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || scene.path != ScenePath)
            {
                MagicMenuUtil.Log("Stop Play mode and open L3_Lake first (the layout is Level 3 only).");
                return;
            }
            foreach (var slot in LevelSkeleton.Slots)
            {
                if (LevelSkeleton.Exists(scene, slot))
                    continue;
                MagicMenuUtil.Log("Run Magic > Level > Create Level Scene Skeleton first. Missing " + slot.Path);
                return;
            }
            var lever = AssetDatabase.LoadAssetAtPath<GameObject>(LeverPath);
            if (lever == null)
            {
                MagicMenuUtil.Log("Run Magic > Prefabs > Create Placeholder Prefabs first (RescueSwitch uses Course/Lever).");
                return;
            }

            LakeGreyboxMaterials.Ensure();
            Undo.IncrementCurrentGroup();
            var undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Place Frozen Lake Greybox");
            var layout = new Layout(scene);
            try
            {
                layout.Build(lever);
            }
            finally
            {
                Undo.CollapseUndoOperations(undoGroup);
                if (layout.Created + layout.Assigned > 0)
                    EditorSceneManager.MarkSceneDirty(scene);
            }
            MagicMenuUtil.Log($"Lake layout: {layout.Created} objects created, {layout.Skipped} existing objects skipped, " +
                              $"{layout.Assigned} empty material references filled. Tee and cup kept. " +
                              "Review the Hierarchy, run Lake: Validate Temporary Layout, then save. " +
                              "The switch is a BallHitTarget; cup completion (#18), puzzle and guardian behaviour are separate work.");
        }

        sealed class Layout
        {
            readonly Scene _scene;
            readonly PhysicsMaterial _ice = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(LakeGreyboxMaterials.IcePath);
            readonly PhysicsMaterial _bank = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(LakeGreyboxMaterials.BankPath);
            public int Created { get; private set; }
            public int Skipped { get; private set; }
            public int Assigned { get; private set; }

            internal Layout(Scene scene) => _scene = scene;

            internal void Build(GameObject lever)
            {
                var course = Group("Environment/Course", "LakeGreybox");
                // This is a visual skin only: the skeleton Ground remains the sole flat-floor collider at y=0.
                Part(course, "IceVisual", PrimitiveType.Plane, new Vector3(0f, 0.002f, 0f),
                    new Vector3(4.9f, 1f, 4.9f), LakeGreyboxMaterials.Ice, false);
                var ground = LevelSkeleton.Find(_scene, "Environment/Course/Ground");
                if (ground != null && ground.TryGetComponent<Collider>(out var collider))
                    FillMaterial(collider, _ice);
                else
                    MagicMenuUtil.Log("No Ground collider: kept the existing terrain. Assign IceSurface to its collider manually if appropriate.");

                // Shelves are clear of the tee -> bank -> switch -> cup route. Their top is y=0.4.
                var shelves = new[] { new Vector3(-12f, 0.2f, 6f), new Vector3(-14f, 0.2f, 17f),
                    new Vector3(18f, 0.2f, 5f), new Vector3(18f, 0.2f, 17f) };
                for (var i = 0; i < shelves.Length; i++)
                    Part(course, $"IceShelf_{i + 1:00}", PrimitiveType.Cube, shelves[i],
                        new Vector3(7f, 0.4f, 6f), LakeGreyboxMaterials.Snow, true, _ice);

                var walls = Group("Environment/Boundary", "LakeGreybox");
                Part(walls, "BankWall", PrimitiveType.Cube, new Vector3(12f, 1f, 7.5f),
                    new Vector3(0.5f, 2f, 15f), LakeGreyboxMaterials.Wall, true, _bank);
                Part(walls, "PocketBackWall", PrimitiveType.Cube, new Vector3(8.5f, 1f, 14f),
                    new Vector3(7f, 2f, 0.5f), LakeGreyboxMaterials.Wall, true, _bank);
                Part(walls, "DirectShotBlocker", PrimitiveType.Cube, new Vector3(4f, 0.8f, 4f),
                    new Vector3(2f, 1.6f, 1.5f), LakeGreyboxMaterials.Stone, true);
                Part(walls, "BankAimMarker", PrimitiveType.Cube, new Vector3(11.74f, 0.25f, 6.09f),
                    new Vector3(0.01f, 0.5f, 0.4f), LakeGreyboxMaterials.Marker, false);
                foreach (var side in new[] { -1f, 1f })
                {
                    var suffix = side < 0 ? "West" : "East";
                    Part(walls, "Rim_" + suffix, PrimitiveType.Cube, new Vector3(side * 24.5f, 1f, 0f),
                        new Vector3(0.5f, 2f, 49.5f), LakeGreyboxMaterials.Snow, true);
                    suffix = side < 0 ? "South" : "North";
                    Part(walls, "Rim_" + suffix, PrimitiveType.Cube, new Vector3(0f, 1f, side * 24.5f),
                        new Vector3(49.5f, 2f, 0.5f), LakeGreyboxMaterials.Snow, true);
                }

                if (LevelSkeleton.Find(_scene, SwitchPath) == null)
                {
                    var go = (GameObject)PrefabUtility.InstantiatePrefab(lever, _scene);
                    go.name = "RescueSwitch";
                    go.transform.SetParent(LevelSkeleton.Find(_scene, "Gameplay/Goal").transform, false);
                    go.transform.localPosition = new Vector3(8f, 0f, 8f);
                    Undo.RegisterCreatedObjectUndo(go, "Place RescueSwitch");
                    Created++;
                    MagicMenuUtil.Log("Created " + SwitchPath);
                }
                else
                {
                    Skipped++;
                    MagicMenuUtil.Log("Skipped (exists) " + SwitchPath);
                }

                var props = Group("Environment/Props", "LakeGreybox");
                var tower = Group(props, "RescueTower", new Vector3(5f, 0f, 21f));
                Part(tower, "Body", PrimitiveType.Cube, new Vector3(0f, 3f, 0f),
                    new Vector3(3f, 6f, 3f), LakeGreyboxMaterials.Stone, true);
                Part(tower, "SnowCap", PrimitiveType.Cube, new Vector3(0f, 6.2f, 0f),
                    new Vector3(3.5f, 0.4f, 3.5f), LakeGreyboxMaterials.Snow, true);
                Part(tower, "RescueWindow", PrimitiveType.Cube, new Vector3(0f, 4.5f, -1.51f),
                    new Vector3(0.8f, 1.2f, 0.02f), LakeGreyboxMaterials.Marker, false);

                // Neutral non-cat blockout; species, AI and final artwork remain PO decisions.
                var guardian = Group("Gameplay/Hazards", "GuardianPlaceholder", new Vector3(8f, 0f, 11f));
                Part(guardian, "Body", PrimitiveType.Cube, new Vector3(0f, 0.6f, 0f),
                    new Vector3(1.2f, 1.2f, 1.2f), LakeGreyboxMaterials.Stone, true);
                Part(guardian, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.6f, 0f),
                    Vector3.one * 0.8f, LakeGreyboxMaterials.Marker, false);
                AddCupFlag();
            }

            void AddCupFlag()
            {
                var cup = LevelSkeleton.Find(_scene, "Gameplay/Goal/Cup").transform;
                // A prefab cup already has a flag; keep its artwork. The original skeleton disc has none.
                if (PrefabUtility.IsPartOfPrefabInstance(cup.gameObject))
                    return;
                if (cup.Find("LakeFlag") == null)
                {
                    var scale = cup.lossyScale;
                    if (Mathf.Abs(scale.x * scale.y * scale.z) < 0.000001f)
                    {
                        MagicMenuUtil.Log("Cup has zero scale; skipped the flag. Restore its scale manually before retrying.");
                        return;
                    }
                    // The skeleton disc is scaled (0.5,0.01,0.5); keep its new flag in metre-sized units.
                    Group(cup, "LakeFlag", Vector3.zero, new Vector3(1f / scale.x, 1f / scale.y, 1f / scale.z));
                }
                var holder = cup.Find("LakeFlag");
                Part(holder, "Pin", PrimitiveType.Cylinder, new Vector3(0f, 1.25f, 0f),
                    new Vector3(0.04f, 1.25f, 0.04f), LakeGreyboxMaterials.Snow, false);
                Part(holder, "Flag", PrimitiveType.Cube, new Vector3(0.4f, 2.25f, 0f),
                    new Vector3(0.8f, 0.5f, 0.02f), LakeGreyboxMaterials.Marker, false);
            }

            Transform Group(string parentPath, string name, Vector3 position = default) =>
                Group(LevelSkeleton.Find(_scene, parentPath).transform, name, position);

            Transform Group(Transform parent, string name, Vector3 position, Vector3? scale = null)
            {
                var existing = parent.Find(name);
                if (existing != null)
                {
                    Skipped++;
                    MagicMenuUtil.Log("Skipped (exists) " + name);
                    return existing;
                }
                var go = new GameObject(name);
                SceneManager.MoveGameObjectToScene(go, _scene);
                go.transform.SetParent(parent, false);
                go.transform.localPosition = position;
                if (scale.HasValue)
                    go.transform.localScale = scale.Value;
                Undo.RegisterCreatedObjectUndo(go, "Create " + name);
                Created++;
                MagicMenuUtil.Log("Created " + name);
                return go.transform;
            }

            void Part(Transform parent, string name, PrimitiveType type, Vector3 position, Vector3 scale,
                Material material, bool solid, PhysicsMaterial physics = null)
            {
                if (parent.Find(name) != null)
                {
                    Skipped++;
                    MagicMenuUtil.Log("Skipped (exists) " + name);
                    return;
                }
                var go = GameObject.CreatePrimitive(type);
                go.name = name;
                SceneManager.MoveGameObjectToScene(go, _scene);
                go.transform.SetParent(parent, false);
                go.transform.localPosition = position;
                go.transform.localScale = scale;
                go.GetComponent<Renderer>().sharedMaterial = material;
                if (solid)
                    go.GetComponent<Collider>().sharedMaterial = physics;
                else
                    Object.DestroyImmediate(go.GetComponent<Collider>()); // Only the new primitive's collider.
                Undo.RegisterCreatedObjectUndo(go, "Create " + name);
                Created++;
                MagicMenuUtil.Log("Created " + name);
            }

            void FillMaterial(Collider collider, PhysicsMaterial material)
            {
                if (collider.sharedMaterial != null)
                {
                    MagicMenuUtil.Log("Kept existing physics material on " + collider.name);
                    return;
                }
                Undo.RecordObject(collider, "Add Lake Ice Material");
                collider.sharedMaterial = material;
                PrefabUtility.RecordPrefabInstancePropertyModifications(collider);
                Assigned++;
            }
        }
    }
}
