using System.Collections.Generic;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Controls;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Player;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Fill missing #124 systems, preserve authored values, and hand TEMP(#27) over to LevelManager.</summary>
    public static class LevelSystemSlotsMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Add Level Systems", priority = MagicMenuUtil.LevelPriority + 18)]
        public static void Add()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                MagicMenuUtil.Log("Exit Play mode and Prefab Mode, then open a level scene before adding level systems.");
                return;
            }
            var scene = EditorSceneManager.GetActiveScene();
            if (string.IsNullOrEmpty(scene.path) ||
                (scene.name != "L1_Garden" && scene.name != "L2_Desert" && scene.name != "L3_Lake"))
            {
                MagicMenuUtil.Log("Double-click L1_Garden, L2_Desert or L3_Lake under Assets/_Project/Scenes first.");
                return;
            }
            if (LevelSkeleton.Find(scene, "Systems") == null || LevelSkeleton.Find(scene, "Gameplay") == null)
            {
                MagicMenuUtil.Log("Run Magic > Level > Create Level Scene Skeleton first.");
                return;
            }

            // Asset creation is separate from the undoable scene edit; no existing scene is ever saved.
            var levelPrefab = LevelManagerPrefabMenu.Create();
            DangerManagerPrefabMenu.Create();
            var dangerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(DangerManagerPrefabMenu.PrefabPath);
            var scorePrefab = ScoreKeeperPrefabMenu.Create();
            var cupPrefab = CupPrefabMenu.Create();
            DangerConfigsMenu.CreateAll();
            var config = AssetDatabase.LoadAssetAtPath<DangerConfig>(DangerConfigsMenu.Folder + "/" + scene.name + ".asset");
            AddToScene(scene, levelPrefab, dangerPrefab, scorePrefab, cupPrefab, config);
        }

        // Explicit assets and scene make isolation, preservation and Undo testable on disposable previews.
        internal static int AddToScene(Scene scene, GameObject levelPrefab, GameObject dangerPrefab,
            GameObject scorePrefab, GameObject cupPrefab, DangerConfig config)
        {
            if (!scene.IsValid() || !scene.isLoaded || LevelSkeleton.Find(scene, "Systems") == null ||
                LevelSkeleton.Find(scene, "Gameplay") == null || levelPrefab == null || dangerPrefab == null ||
                scorePrefab == null || cupPrefab == null || levelPrefab.GetComponent<LevelManager>() == null ||
                dangerPrefab.GetComponent<DangerManager>() == null || scorePrefab.GetComponent<ScoreKeeper>() == null ||
                cupPrefab.GetComponent<Cup>() == null)
            {
                MagicMenuUtil.Log("Level systems need the skeleton roots and valid shared prefabs; nothing added.");
                return 0;
            }
            // Never choose an arbitrary component when a level already contains conflicting managers.
            if (FindAll<LevelManager>(scene).Count > 1 || FindAll<DangerManager>(scene).Count > 1 ||
                FindAll<ScoreKeeper>(scene).Count > 1)
            {
                Debug.LogWarning("[Magic] Duplicate level systems. Run Validate Level Scene and resolve them before setup.");
                return 0;
            }

            Undo.IncrementCurrentGroup();
            var undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Add Level Systems");
            var changed = 0;
            try
            {
                // This existing command also fills the cup-last goal group; collapse its Undo into ours.
                changed += LevelScoringMenu.AddToScene(scene, cupPrefab, scorePrefab);
                var danger = EnsureSystem<DangerManager>(scene, "Systems/DangerManager", dangerPrefab, ref changed);
                var manager = EnsureSystem<LevelManager>(scene, "Systems/LevelManager", levelPrefab, ref changed);
                changed += ConnectIfEmpty(danger, "config", config);

                changed += ConnectIfEmpty(manager, "ball", Unique<GolfBall>(scene));
                var shot = Unique<ShotController>(scene);
                changed += ConnectIfEmpty(manager, "shot", shot);
                changed += ConnectIfEmpty(manager, "avatar", Unique<GolferAvatar>(scene));
                changed += ConnectIfEmpty(manager, "cameraRig", Unique<CameraRig>(scene));
                changed += ConnectIfEmpty(manager, "danger", danger);
                changed += ConnectIfEmpty(manager, "score", Unique<ScoreKeeper>(scene));
                changed += ConnectIfEmpty(manager, "goals", Unique<LevelGoals>(scene));
                changed += ConnectIfEmpty(manager, "exit", Unique<LevelExit>(scene));
                // Use the same input as this scene's ShotController (including custom authored inputs).
                var input = shot == null ? null : new SerializedObject(shot).FindProperty("input").objectReferenceValue;
                changed += ConnectIfEmpty(manager, "input", input);

                if (ReadyForHandoff(scene, manager, danger))
                    changed += RemoveStandIn(scene);
                else
                    MagicMenuUtil.Log("TEMP(#27) retained until LevelManager references, DangerConfig and the Cup trigger are valid. " +
                                      "Run Validate Level Scene, fix prerequisites/config, then Add Level Systems again before Play.");
            }
            finally
            {
                Undo.CollapseUndoOperations(undoGroup);
                if (changed > 0 && !EditorSceneManager.IsPreviewScene(scene))
                    EditorSceneManager.MarkSceneDirty(scene);
            }
            MagicMenuUtil.Log($"Level systems in {scene.name}: {changed} change(s). " +
                              "Existing components and assigned references were preserved. Validate, inspect, then save the scene yourself.");
            return changed;
        }

        static T EnsureSystem<T>(Scene scene, string path, GameObject prefab, ref int changed) where T : Component
        {
            var existing = Unique<T>(scene);
            if (existing != null)
            {
                MagicMenuUtil.Log($"Skipped (exists) {typeof(T).Name} on {existing.name}.");
                return existing;
            }
            var slot = LevelSkeleton.Find(scene, path);
            T component;
            if (slot == null)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                instance.name = LevelSkeleton.Name(path);
                instance.transform.SetParent(LevelSkeleton.Find(scene, "Systems").transform, false);
                Undo.RegisterCreatedObjectUndo(instance, "Add " + typeof(T).Name);
                component = instance.GetComponent<T>();
            }
            else
            {
                component = Undo.AddComponent<T>(slot);
                // Only the newly added component receives prefab defaults; preserve the existing slot object.
                EditorUtility.CopySerialized(prefab.GetComponent<T>(), component);
            }
            changed++;
            MagicMenuUtil.Log("Added " + typeof(T).Name + " at " + path + ".");
            return component;
        }

        static int ConnectIfEmpty(Object target, string field, Object value)
        {
            if (target == null || value == null)
                return 0;
            var serialized = new SerializedObject(target);
            var property = serialized.FindProperty(field);
            if (property.objectReferenceValue != null)
                return 0;
            property.objectReferenceValue = value;
            serialized.ApplyModifiedProperties();
            MagicMenuUtil.Log($"Connected {target.name}.{field} to {value.name}.");
            return 1;
        }

        static bool ReadyForHandoff(Scene scene, LevelManager manager, DangerManager danger)
        {
            if (!manager.enabled || !danger.enabled || !manager.gameObject.activeInHierarchy ||
                !danger.gameObject.activeInHierarchy)
                return false;
            var serialized = new SerializedObject(manager);
            foreach (var field in new[] { "ball", "shot", "avatar", "danger", "score", "goals", "exit" })
                if (serialized.FindProperty(field).objectReferenceValue is not Component component ||
                    component.gameObject.scene != scene || !component.gameObject.activeInHierarchy ||
                    component is Behaviour behaviour && !behaviour.enabled)
                    return false;
            var shot = Unique<ShotController>(scene);
            if (shot == null || serialized.FindProperty("input").objectReferenceValue is not GolfInput input ||
                new SerializedObject(shot).FindProperty("input").objectReferenceValue != input)
                return false;
            if (Unique<GolfBall>(scene) == null || Unique<ShotController>(scene) == null ||
                Unique<GolferAvatar>(scene) == null || Unique<LevelGoals>(scene) == null || Unique<LevelExit>(scene) == null)
                return false;
            var cup = LevelSkeleton.Find(scene, "Gameplay/Goal/Cup")?.GetComponent<Cup>();
            if (cup == null || !cup.isActiveAndEnabled || !CupPrefabMenu.HasTrigger(cup.gameObject))
                return false;
            if (serialized.FindProperty("cameraRig").objectReferenceValue is CameraRig rig &&
                (rig.gameObject.scene != scene || !rig.isActiveAndEnabled))
                return false;
            var config = new SerializedObject(danger).FindProperty("config").objectReferenceValue as DangerConfig;
            return ConfigIsValid(config);
        }

        internal static bool ConfigIsValid(DangerConfig config)
        {
            // Same invariants as DangerConfig.TryValidate (internal to the runtime assembly).
            if (config == null)
                return false;
            foreach (var value in new[] { config.StartSeconds, config.ShotCostSeconds,
                         config.WarningBelowSeconds, config.CriticalBelowSeconds })
                if (float.IsNaN(value) || float.IsInfinity(value))
                    return false;
            return config.StartSeconds > 0f && config.ShotCostSeconds >= 0f && config.CriticalBelowSeconds >= 0f &&
                   config.WarningBelowSeconds >= config.CriticalBelowSeconds && config.StartSeconds >= config.WarningBelowSeconds;
        }

        static int RemoveStandIn(Scene scene)
        {
            var standIn = LevelSkeleton.Find(scene, "Systems/" + LevelPlayerSlotsMenu.WiringName);
            if (standIn == null || standIn.GetComponent<GolferAvatarTestWiring>() == null)
                return 0;
            if (standIn.transform.childCount > 0 || standIn.GetComponents<Component>().Length != 2)
            {
                Debug.LogWarning("[Magic] AvatarWiring_TEMP has extra authored content. Inspect and remove it by hand before Play.", standIn);
                return 0;
            }
            Undo.DestroyObjectImmediate(standIn);
            MagicMenuUtil.Log("Removed Systems/AvatarWiring_TEMP; LevelManager now owns the flow (Esc stays with LevelMenus).");
            return 1;
        }

        static T Unique<T>(Scene scene) where T : Component
        {
            var components = FindAll<T>(scene);
            return components.Count == 1 ? components[0] : null;
        }

        static List<T> FindAll<T>(Scene scene) where T : Component
        {
            var components = new List<T>();
            foreach (var root in scene.GetRootGameObjects())
                components.AddRange(root.GetComponentsInChildren<T>(true));
            return components;
        }
    }
}
