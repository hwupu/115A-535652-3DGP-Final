using Project3DGP.Game.Danger;
using Project3DGP.Game.Player;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Level > Garden: Turn On Timer (#31): runs L1's danger timer before LevelManager (#27) exists.
    ///   Settings/Danger/L1_Garden   PO values 2026-12-03 (150 s, 10 s per shot, Warning below 75 s, Critical below 35 s),
    ///                               only while all four are still 0 (tuning in the Inspector is kept)
    ///   Systems/DangerManager       + DangerManager with that config (the slot from the level skeleton)
    ///   Systems/AvatarWiring_TEMP   its Danger, Score and Goals fields (ScoreKeeper and LevelGoals from Add Cup, Goals and Score)
    ///   Systems/CatTestKeys_TEMP    removed (TEMP(#7) F1-F4 and its label; GodKeys F2 / F3 jump the timer instead)
    /// Only what is missing; one Undo step (the config asset excepted); the scene is marked dirty, not saved.
    /// </summary>
    public static class GardenTimerMenu
    {
        const string SceneName = "L1_Garden";
        const string ConfigPath = "Assets/_Project/Settings/Danger/L1_Garden.asset";
        const string TestKeysName = "CatTestKeys_TEMP";
        const float StartSeconds = 150f, ShotCostSeconds = 10f, WarningBelowSeconds = 75f, CriticalBelowSeconds = 35f;

        [MenuItem(MagicMenuUtil.Root + "Level/Garden: Turn On Timer", priority = MagicMenuUtil.LevelPriority + 25)]
        static void TurnOn()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != SceneName)
            {
                MagicMenuUtil.Log($"Open {SceneName} first.");
                return;
            }
            var config = AssetDatabase.LoadAssetAtPath<DangerConfig>(ConfigPath);
            if (config == null)
            {
                MagicMenuUtil.Log($"Missing {ConfigPath}: run Magic > Game > Create Danger Configs first.");
                return;
            }
            var slot = LevelSkeleton.Find(scene, "Systems/DangerManager");
            var wiring = Object.FindAnyObjectByType<GolferAvatarTestWiring>(FindObjectsInactive.Include);
            if (slot == null || wiring == null)
            {
                MagicMenuUtil.Log(slot == null
                    ? "Missing Systems/DangerManager: run Magic > Level > Create Level Scene Skeleton first."
                    : "Missing the AvatarWiring_TEMP: run Magic > Level > Add Ball, Shot and Avatar first.");
                return;
            }

            SetValues(config);

            Undo.SetCurrentGroupName("Turn On Garden Timer");
            var undoGroup = Undo.GetCurrentGroup();
            var changed = 0;

            if (!slot.TryGetComponent(out DangerManager danger))
            {
                danger = Undo.AddComponent<DangerManager>(slot);
                MagicMenuUtil.Log("Added DangerManager to Systems/DangerManager");
                changed++;
            }
            changed += SetIfEmpty(danger, "config", config);

            var score = Object.FindAnyObjectByType<ScoreKeeper>(FindObjectsInactive.Include);
            var goals = Object.FindAnyObjectByType<LevelGoals>(FindObjectsInactive.Include);
            changed += SetIfEmpty(wiring, "danger", danger);
            changed += SetIfEmpty(wiring, "score", score);
            changed += SetIfEmpty(wiring, "goals", goals);
            if (score == null || goals == null)
                MagicMenuUtil.Log("No ScoreKeeper or LevelGoals in the scene: run Magic > Level > Add Cup, Goals and Score, then this again.");

            // The TEMP(#7) cat test keys (F1-F4 + the label at the top) are replaced by the timer and GodKeys F2/F3.
            var testKeys = LevelSkeleton.Find(scene, "Systems/" + TestKeysName);
            if (testKeys != null)
            {
                Undo.DestroyObjectImmediate(testKeys);
                MagicMenuUtil.Log($"Removed TEMP(#7) Systems/{TestKeysName} (now GodKeys F2 warning, F3 critical)");
                changed++;
            }

            Undo.CollapseUndoOperations(undoGroup);
            if (changed > 0)
                EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log($"Garden timer: {changed} change(s). Press Play: the HUD bar fills, each shot costs {config.ShotCostSeconds} s; then save the scene.");
        }

        // The PO's values, only into an untouched config (all four 0, as Create Danger Configs leaves it).
        static void SetValues(DangerConfig config)
        {
            if (config.StartSeconds != 0f || config.ShotCostSeconds != 0f || config.WarningBelowSeconds != 0f || config.CriticalBelowSeconds != 0f)
            {
                MagicMenuUtil.Log($"Skipped (already tuned) {ConfigPath}");
                return;
            }
            config.StartSeconds = StartSeconds;
            config.ShotCostSeconds = ShotCostSeconds;
            config.WarningBelowSeconds = WarningBelowSeconds;
            config.CriticalBelowSeconds = CriticalBelowSeconds;
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssetIfDirty(config);
            MagicMenuUtil.Log($"Set {ConfigPath}: {StartSeconds} s, {ShotCostSeconds} s per shot, Warning < {WarningBelowSeconds} s, Critical < {CriticalBelowSeconds} s");
        }

        static int SetIfEmpty(Object target, string property, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(property);
            if (prop == null || prop.objectReferenceValue != null || value == null)
                return 0;
            prop.objectReferenceValue = value;
            so.ApplyModifiedProperties();   // recorded for Undo
            MagicMenuUtil.Log($"Set {target.name}.{property} = {value.name}");
            return 1;
        }
    }
}
