using System.Collections.Generic;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Author #33 once. Reruns fill missing objects/references and preserve all existing tuning.</summary>
    public static class LakeIceDangerMenu
    {
        internal const string ControllerPath = "Gameplay/Hazards/IceDanger";
        internal const string CoursePath = "Environment/Course/IceDanger";

        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Set Up Ice Danger", priority = MagicMenuUtil.LevelPriority + 32)]
        static void SetUp()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                scene.path != LakeGreyboxMenu.ScenePath)
            {
                MagicMenuUtil.Log("Stop Play mode, exit Prefab Mode and open L3_Lake first.");
                return;
            }
            var managers = FindAll<LevelManager>(scene);
            var timers = FindAll<DangerManager>(scene);
            if (managers.Count != 1 || timers.Count != 1 || managers[0].DangerManager != timers[0])
            {
                MagicMenuUtil.Log("Run Magic > Level > Add Level Systems first; ice danger needs one wired LevelManager and DangerManager.");
                return;
            }
            if (LevelSkeleton.Find(scene, LakeGreyboxMenu.CoursePath) == null ||
                LevelSkeleton.Find(scene, LakeGreyboxMenu.SwitchPath) == null)
            {
                MagicMenuUtil.Log("Run Magic > Level > Lake: Place Temporary Layout first. Existing layout edits will be kept.");
                return;
            }
            var controllers = FindAll<LakeIceDanger>(scene);
            if (controllers.Count > 1 || (controllers.Count == 1 &&
                controllers[0].gameObject != LevelSkeleton.Find(scene, ControllerPath)))
            {
                MagicMenuUtil.Log("Ice danger already exists at a custom location or has duplicates. Wire it in the Inspector; nothing added.");
                return;
            }

            LakeIceDangerMaterials.Ensure();
            Undo.IncrementCurrentGroup();
            var undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Set Up Lake Ice Danger");
            try
            {
                Build(scene, timers[0],
                    LakeIceDangerMaterials.Colour("MarkedIce"), LakeIceDangerMaterials.Fracture,
                    LakeIceDangerMaterials.Colour("RescueRoute"),
                    AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(LakeIceDangerMaterials.GripPath),
                    AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(LakeIceDangerMaterials.SlipPath));
                LakeDangerVisuals.Build(scene);
                InitializeBudget(timers[0]);
            }
            finally
            {
                Undo.CollapseUndoOperations(undoGroup);
            }
            MagicMenuUtil.Log("Lake ice danger setup complete. Validate Ice Danger, review and save L3_Lake. " +
                              "In Play mode use F2 for spreading fractures, F3 for highlighted slippery patches and F6 for the deck collapse. Retry restores the lake.");
        }

        static void InitializeBudget(DangerManager danger)
        {
            var config = new SerializedObject(danger).FindProperty("config").objectReferenceValue as DangerConfig;
            if (config == null || AssetDatabase.GetAssetPath(config) != DangerConfigsMenu.Folder + "/L3_Lake.asset")
            {
                MagicMenuUtil.Log("Kept custom/missing DangerConfig. Set L3's approved initial budget manually: 180 / 10 / 60 / 20 seconds.");
                return;
            }
            if (config.StartSeconds != 0f || config.ShotCostSeconds != 0f ||
                config.WarningBelowSeconds != 0f || config.CriticalBelowSeconds != 0f)
            {
                MagicMenuUtil.Log("Skipped (already tuned) L3 DangerConfig; preserved all values.");
                return;
            }
            // PO explicitly approved these initial values on 2026-12-07. Never replace existing tuning.
            Undo.RecordObject(config, "Initialize Approved Lake Time Budget");
            config.StartSeconds = 180f;
            config.ShotCostSeconds = 10f;
            config.WarningBelowSeconds = 60f;
            config.CriticalBelowSeconds = 20f;
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssetIfDirty(config);
            MagicMenuUtil.Log("Initialized empty L3 DangerConfig: 180 start / 10 shot cost / 60 Warning / 20 Critical seconds (PO approved).");
        }

        // Explicit dependencies allow preservation/Undo tests on disposable scenes without generating project assets.
        public static void Build(Scene scene, DangerManager danger, Material markedIce, Material crack,
            Material route, PhysicsMaterial grip, PhysicsMaterial slip)
        {
            var builder = new Builder(scene);
            var course = builder.Group(LevelSkeleton.Find(scene, "Environment/Course").transform, "IceDanger");
            var patches = builder.Group(course, "SidePatches");
            var surfaces = new[]
            {
                builder.Part(patches, "WestMarkedIce", new Vector3(-6f, 0.025f, 12f), new Vector3(4f, 0.05f, 4f), markedIce, grip),
                builder.Part(patches, "EastMarkedIce", new Vector3(16f, 0.025f, 10f), new Vector3(4f, 0.05f, 4f), markedIce, grip),
            };
            var cracks = builder.Group(course, "Cracks");
            var segments = new List<Renderer>();
            var centres = new[] { new Vector3(-6f, 0.06f, 12f), new Vector3(16f, 0.06f, 10f), new Vector3(0f, 0.014f, 15f) };
            // Branching line segments are authored now; runtime only reveals their renderers in this order.
            for (var branch = 0; branch < 6; branch++)
                for (var cluster = 0; cluster < centres.Length; cluster++)
                    segments.Add(builder.Crack(cracks, $"Crack_{branch + 1:00}_{cluster + 1:00}", centres[cluster], branch, crack));

            var walkway = builder.Group(course, "RescueWalkway");
            builder.Part(walkway, "ApproachRamp", new Vector3(6.5f, 0.3f, 15.5f), new Vector3(2f, 0.15f, 2.4f),
                route, grip, Quaternion.Euler(-20f, 0f, 0f));
            builder.Part(walkway, "NearDeck", new Vector3(6.5f, 0.6f, 17.2f), new Vector3(2f, 0.2f, 1.2f), route, grip);
            var falling = builder.Part(walkway, "CollapsingDeck", new Vector3(6.5f, 0.6f, 18.4f),
                new Vector3(2f, 0.2f, 1.2f), route, grip);
            builder.Part(walkway, "TowerDeck", new Vector3(6.5f, 0.6f, 19.6f), new Vector3(2f, 0.2f, 1.2f), route, grip);

            var host = builder.Group(LevelSkeleton.Find(scene, "Gameplay/Hazards").transform, "IceDanger").gameObject;
            if (!host.TryGetComponent<LakeIceDanger>(out var controller))
            {
                controller = Undo.AddComponent<LakeIceDanger>(host);
                builder.Changed++;
                MagicMenuUtil.Log("Added LakeIceDanger to " + ControllerPath);
            }
            var serialized = new SerializedObject(controller);
            builder.Fill(serialized, "danger", danger);
            builder.Fill(serialized, "criticalSurface", slip);
            builder.FillArray(serialized, "crackSegments", segments.ToArray());
            builder.FillArray(serialized, "slipperySurfaces", surfaces);
            builder.FillArray(serialized, "rescueRouteSections", new[] { walkway.Find("CollapsingDeck") });
            builder.FillArray(serialized, "rescueRouteColliders", new[] { falling });
            serialized.ApplyModifiedProperties();
            if (builder.Changed > 0 && !EditorSceneManager.IsPreviewScene(scene))
                EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log($"Lake ice danger: {builder.Changed} change(s); existing transforms, materials and assigned references kept.");
        }

        static List<T> FindAll<T>(Scene scene) where T : Component
        {
            var result = new List<T>();
            foreach (var root in scene.GetRootGameObjects())
                result.AddRange(root.GetComponentsInChildren<T>(true));
            return result;
        }

        sealed class Builder
        {
            readonly Scene _scene;
            public int Changed;
            public Builder(Scene scene) => _scene = scene;

            public Transform Group(Transform parent, string name)
            {
                var existing = parent.Find(name);
                if (existing != null)
                {
                    MagicMenuUtil.Log("Skipped (exists) " + name);
                    return existing;
                }
                var go = new GameObject(name);
                SceneManager.MoveGameObjectToScene(go, _scene);
                go.transform.SetParent(parent, false);
                Undo.RegisterCreatedObjectUndo(go, "Create " + name);
                Changed++;
                MagicMenuUtil.Log("Created " + name);
                return go.transform;
            }

            public Collider Part(Transform parent, string name, Vector3 position, Vector3 scale, Material visual,
                PhysicsMaterial physics, Quaternion? rotation = null)
            {
                var existing = parent.Find(name);
                if (existing != null)
                {
                    MagicMenuUtil.Log("Skipped (exists) " + name);
                    return existing.GetComponent<Collider>();
                }
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = name;
                SceneManager.MoveGameObjectToScene(go, _scene);
                go.transform.SetParent(parent, false);
                go.transform.localPosition = position;
                go.transform.localScale = scale;
                if (rotation.HasValue) go.transform.localRotation = rotation.Value;
                go.GetComponent<Renderer>().sharedMaterial = visual;
                var collider = go.GetComponent<Collider>();
                collider.sharedMaterial = physics;
                Undo.RegisterCreatedObjectUndo(go, "Create " + name);
                Changed++;
                MagicMenuUtil.Log("Created " + name);
                return collider;
            }

            public Renderer Crack(Transform parent, string name, Vector3 centre, int branch, Material material)
            {
                var existing = parent.Find(name);
                if (existing != null)
                {
                    MagicMenuUtil.Log("Skipped (exists) " + name);
                    return existing.GetComponent<Renderer>();
                }
                var go = new GameObject(name);
                SceneManager.MoveGameObjectToScene(go, _scene);
                go.transform.SetParent(parent, false);
                var child = go.transform;
                child.localPosition = centre;
                child.localRotation = Quaternion.Euler(0f, branch * 60f, 0f);
                var line = child.gameObject.AddComponent<LineRenderer>();
                line.useWorldSpace = false;
                line.positionCount = 3;
                line.widthMultiplier = 0.045f;
                line.alignment = LineAlignment.TransformZ;
                // TransformZ ribbons face local -Z. Point +Z down so the top survives back-face culling.
                child.localRotation *= Quaternion.Euler(90f, 0f, 0f);
                line.SetPositions(new[] { Vector3.zero, new Vector3(0.3f, -0.5f, 0f), new Vector3(0.1f, -1.5f, 0f) });
                line.sharedMaterial = material;
                line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                line.receiveShadows = false;
                line.enabled = false;
                LakeFractureArt.Style(line, material);
                Undo.RegisterCreatedObjectUndo(go, "Create " + name);
                Changed++;
                MagicMenuUtil.Log("Created " + name);
                return line;
            }

            public void Fill(SerializedObject serialized, string field, Object value)
            {
                var property = serialized.FindProperty(field);
                if (property.objectReferenceValue != null || value == null)
                    return;
                property.objectReferenceValue = value;
                Changed++;
                MagicMenuUtil.Log("Connected IceDanger." + field);
            }

            public void FillArray<T>(SerializedObject serialized, string field, T[] values) where T : Object
            {
                var property = serialized.FindProperty(field);
                if (property.arraySize != 0)
                    return;
                foreach (var value in values)
                    if (value == null)
                    {
                        MagicMenuUtil.Log("Kept custom geometry missing its expected component. Assign IceDanger." + field +
                                          " manually in the Inspector; validation will report the empty array.");
                        return;
                    }
                property.arraySize = values.Length;
                for (var i = 0; i < values.Length; i++)
                    property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
                Changed++;
                MagicMenuUtil.Log("Connected IceDanger." + field);
            }
        }
    }
}
