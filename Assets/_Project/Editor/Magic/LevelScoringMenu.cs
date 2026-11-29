using Project3DGP.Game.Golf;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Fills the active level's missing Cup, LevelGoals and ScoreKeeper components (#18).
    /// Existing objects stay in place. One Undo step; the scene is marked dirty, never saved automatically.
    /// </summary>
    public static class LevelScoringMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Add Cup, Goals and Score", priority = MagicMenuUtil.LevelPriority + 17)]
        public static void Add()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                MagicMenuUtil.Log("Exit Play mode before adding level scoring.");
                return;
            }
            if (PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                MagicMenuUtil.Log("Leave Prefab Mode using the Hierarchy back arrow, then open a level scene " +
                                  "from Assets/_Project/Scenes and run Add Cup, Goals and Score again.");
                return;
            }
            var scene = EditorSceneManager.GetActiveScene();
            if (string.IsNullOrEmpty(scene.path))
            {
                MagicMenuUtil.Log("The active scene is unsaved. In the Project window, double-click " +
                                  "Assets/_Project/Scenes/L3_Lake.unity (or L1_Garden / L2_Desert), " +
                                  "then run Add Cup, Goals and Score again. The existing levels already have a skeleton.");
                return;
            }
            var gameplay = LevelSkeleton.Find(scene, "Gameplay");
            var systems = LevelSkeleton.Find(scene, "Systems");
            if (gameplay == null || systems == null)
            {
                MagicMenuUtil.Log($"{scene.name} ({scene.path}) is missing the Gameplay or Systems root. " +
                                  "Open L1_Garden, L2_Desert or L3_Lake from Assets/_Project/Scenes. " +
                                  "If this is your intended level, run Magic > Level > Create Level Scene Skeleton first.");
                return;
            }

            var cupPrefab = CupPrefabMenu.Create();
            var scorePrefab = ScoreKeeperPrefabMenu.Create();
            if (cupPrefab == null || scorePrefab == null)
                return;

            AddToScene(scene, cupPrefab, scorePrefab);
        }

        // Keep prefab generation separate so setup can be verified on disposable scenes and prefab copies.
        internal static int AddToScene(Scene scene, GameObject cupPrefab, GameObject scorePrefab)
        {
            var gameplay = LevelSkeleton.Find(scene, "Gameplay");
            var systems = LevelSkeleton.Find(scene, "Systems");
            if (gameplay == null || systems == null || cupPrefab == null || scorePrefab == null)
                return 0;

            Undo.IncrementCurrentGroup();
            var undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Add Cup, Goals and Score");
            var added = 0;
            var goalRoot = LevelSkeleton.Find(scene, "Gameplay/Goal");
            if (goalRoot == null)
            {
                goalRoot = new GameObject("Goal");
                SceneManager.MoveGameObjectToScene(goalRoot, scene);
                goalRoot.transform.SetParent(gameplay.transform, false);
                Undo.RegisterCreatedObjectUndo(goalRoot, "Add Goal group");
                MagicMenuUtil.Log("Created Gameplay/Goal.");
                added++;
            }

            var cups = goalRoot.GetComponentsInChildren<Cup>(true);
            if (cups.Length == 0)
            {
                var slot = LevelSkeleton.Find(scene, "Gameplay/Goal/Cup");
                if (slot == null)
                {
                    slot = (GameObject)PrefabUtility.InstantiatePrefab(cupPrefab, scene);
                    slot.transform.SetParent(goalRoot.transform, false);
                    slot.transform.localPosition = new Vector3(0f, 0.01f, 20f);
                    Undo.RegisterCreatedObjectUndo(slot, "Add Cup");
                    MagicMenuUtil.Log("Added Gameplay/Goal/Cup. Move the new cup to this level's hole.");
                    added++;
                }
                else if (CupPrefabMenu.HasTrigger(slot))
                {
                    Undo.AddComponent<Cup>(slot);
                    MagicMenuUtil.Log("Added Cup to Gameplay/Goal/Cup; placement, scale and colliders preserved.");
                    added++;
                }
                else
                {
                    CupPrefabMenu.WarnIfNoTrigger(slot);
                }
            }
            else
            {
                MagicMenuUtil.Log($"Skipped (exists) {cups.Length} Cup component(s) under Gameplay/Goal.");
                foreach (var cup in cups)
                    CupPrefabMenu.WarnIfNoTrigger(cup.gameObject);
            }

            if (goalRoot.GetComponent<LevelGoals>() == null)
            {
                Undo.AddComponent<LevelGoals>(goalRoot);
                MagicMenuUtil.Log("Added LevelGoals to Gameplay/Goal (all child goals, cup last).");
                added++;
            }
            else
            {
                MagicMenuUtil.Log("Skipped (exists) LevelGoals on Gameplay/Goal.");
            }

            if (FindInScene<ScoreKeeper>(scene) == null)
            {
                var slot = LevelSkeleton.Find(scene, "Systems/ScoreKeeper");
                if (slot != null)
                {
                    Undo.AddComponent<ScoreKeeper>(slot);
                    MagicMenuUtil.Log("Added ScoreKeeper to the existing Systems/ScoreKeeper slot.");
                }
                else
                {
                    slot = (GameObject)PrefabUtility.InstantiatePrefab(scorePrefab, scene);
                    slot.transform.SetParent(systems.transform, false);
                    Undo.RegisterCreatedObjectUndo(slot, "Add ScoreKeeper");
                    MagicMenuUtil.Log("Added the shared ScoreKeeper prefab to Systems/ScoreKeeper.");
                }
                added++;
            }
            else
            {
                MagicMenuUtil.Log("Skipped (exists) ScoreKeeper in " + scene.name + ".");
            }

            Undo.CollapseUndoOperations(undoGroup);
            if (added > 0 && !EditorSceneManager.IsPreviewScene(scene))
                EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log($"Scoring in {scene.name}: {added} added. Check Gameplay/Goal and Systems/ScoreKeeper, then save the scene. " +
                              "LevelManager (#27) connects strokes to the HUD and AllMet to level completion; score formula is #43.");
            if (FindInScene<ShotController>(scene) == null || FindInScene<GolfBall>(scene) == null)
                MagicMenuUtil.Log("This scene still needs Magic > Level > Add Ball, Shot and Avatar before a ball can reach the cup.");
            return added;
        }

        static T FindInScene<T>(Scene scene) where T : Component
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var component = root.GetComponentInChildren<T>(true);
                if (component != null)
                    return component;
            }
            return null;
        }
    }
}
