using System;
using System.Collections.Generic;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Player;
using Project3DGP.Game.Session;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>One human-clicked setup for L3's authored landscape and complete shared play loop.</summary>
    public static class LakePlayableSetupMenu
    {
        internal static readonly Vector3 FinishPosition = new(0f, 0f, 22.3f);

        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Build Playable Level", priority = MagicMenuUtil.LevelPriority + 36)]
        static void Build() => BuildActiveScene();

        // True means every setup step ran and the structural checklist passed; human playtesting is still required.
        internal static bool BuildActiveScene()
        {
            var scene = SceneManager.GetActiveScene();
            if (!CanRun(scene))
                return false;

            var duplicates = new List<string>();
            CheckDuplicates<GolfBall>(scene, duplicates);
            CheckDuplicates<ShotController>(scene, duplicates);
            CheckDuplicates<GolferAvatar>(scene, duplicates);
            CheckDuplicates<CameraRig>(scene, duplicates);
            CheckDuplicates<PlayerModeController>(scene, duplicates);
            CheckDuplicates<GameSession>(scene, duplicates);
            if (duplicates.Count > 0)
            {
                Debug.LogWarning("[Magic] Lake setup did not run: resolve duplicate components before the shared helpers choose a reference.\n- " +
                                 string.Join("\n- ", duplicates));
                return false;
            }

            var exitsBefore = InScene<LevelExit>(scene);
            if (exitsBefore.Count > 1)
            {
                MagicMenuUtil.Log("More than one LevelExit in L3. Resolve duplicates before building the playable level.");
                return false;
            }
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Build Playable Frozen Lake");
            var completed = false;
            try
            {
                Run("Level/Create Level Scene Skeleton");
                Run("Prefabs/Create Placeholder Prefabs");
                Run("Level/Add Ball, Shot and Avatar");
                Run("Level/Lake: Place Temporary Layout");
                Run("Level/Add Level Exit");
                var exitsAfter = InScene<LevelExit>(scene);
                if (exitsBefore.Count == 0 && exitsAfter.Count == 1)
                {
                    var exit = exitsAfter[0];
                    Undo.RecordObject(exit.transform, "Place New Lake Exit");
                    exit.transform.SetPositionAndRotation(FinishForScene(scene), Quaternion.identity);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(exit.transform);
                    MagicMenuUtil.Log("Placed the NEW Lake exit behind the cup at " + FinishForScene(scene) + "; review its walk target inside the active basin.");
                }
                else if (exitsBefore.Count == 1)
                {
                    MagicMenuUtil.Log("Kept existing Lake exit placement. The playable validator checks its direct walk from the cup.");
                    if (ExitNeedsPlacement(scene, exitsBefore[0]))
                        Debug.LogWarning("[Magic] Existing exit is near the tee or far from the final cup. Its transform was preserved. " +
                                         "In the Inspector, review Gameplay/Exit/Gate: the current default finish is Position " + FinishForScene(scene) + ", " +
                                         "Rotation (0, 0, 0). Move it there if this is still the default gate, then validate again.");
                }

                Run("Game/Add Game Session");
                Run("Level/Add Camera Rig and Explore Mode");
                Run("Level/Add Level Systems");
                Run("Level/Lake: Set Up Ice Danger");
                // The first systems pass may retain TEMP while the initial all-zero Lake budget is filled.
                Run("Level/Add Level Systems");
                Run("Level/Lake: Build Ice Landscape");
                Run("Level/Lake: Apply Ice Textures");
                Run("Level/Lake: Apply Snow Textures");
                Run("Level/Lake: Apply Granite Textures");
                Run("Level/Lake: Add Player Ice Physics");
                Run("Level/Lake: Add Ball Snow Landing");
                Run("Level/Lake: Add Ice Particles");
                Run("Level/Lake: Add Snow and Ice Wind");
                Run("Level/Add HUD and Menus");
                Run("Level/Lake: Add Time-Out Plunge");
                Run("Level/Lake: Set Up Audio");
                if (LakeCourseRouteChecks.Expansion(scene) != null)
                {
                    LakeCourseExpansionIntegration.Apply(scene);
                    LakeEastSwitchMenu.Ensure(scene);
                }
                completed = true;
            }
            catch (Exception error)
            {
                Debug.LogError("[Magic] Lake setup stopped after a failed step; changes already made remain undoable. " + error.Message);
            }
            finally
            {
                Undo.CollapseUndoOperations(group);
                EditorSceneManager.MarkSceneDirty(scene);
            }

            var problems = ValidateLakePlayableMenu.Check(scene);
            if (!completed || problems.Count > 0)
            {
                Debug.LogWarning("[Magic] Lake setup is PARTIAL. Review the messages, fix the following and rerun; nothing was saved.\n- " +
                                 (problems.Count > 0 ? string.Join("\n- ", problems) : "A setup step did not complete."));
                return false;
            }
            MagicMenuUtil.Log("Lake playable setup: structural checks OK. Review the hills/walls and save L3_Lake. " +
                              "Play-test tee -> bank -> rescue switch -> cup -> exit/Ending, plus pause, failure and Retry. " +
                              "This check does not certify shot balance or replace the human playthrough.");
            return true;
        }

        static void CheckDuplicates<T>(Scene scene, List<string> duplicates) where T : Component
        {
            var count = InScene<T>(scene).Count;
            if (count > 1)
                duplicates.Add(typeof(T).Name + ": " + count + " found (keep one authored level component).");
        }

        internal static bool ExitNeedsPlacement(Scene scene, LevelExit exit)
        {
            var cup = LevelSkeleton.Find(scene, "Gameplay/Goal/Cup");
            var tee = LevelSkeleton.Find(scene, "Gameplay/BallSpawn");
            static float DistanceXZ(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
            return tee != null && DistanceXZ(exit.transform.position, tee.transform.position) < 3f ||
                   cup != null && DistanceXZ(exit.transform.position, cup.transform.position) > 8f;
        }

        internal static Vector3 FinishForScene(Scene scene)
        {
            if (LakeCourseRouteChecks.Expansion(scene) == null) return FinishPosition;
            var cup = LevelSkeleton.Find(scene, "Gameplay/Goal/Cup");
            return cup == null ? new Vector3(0f, 0f, 78.3f) : new Vector3(cup.transform.position.x, 0f, cup.transform.position.z + 2.3f);
        }

        internal static bool CanRun(Scene scene)
        {
            var normalScenes = 0;
            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                var loaded = SceneManager.GetSceneAt(i);
                if (loaded.isLoaded && !EditorSceneManager.IsPreviewScene(loaded))
                    normalScenes++;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                !scene.IsValid() || scene.path != LakeGreyboxMenu.ScenePath || normalScenes != 1)
            {
                MagicMenuUtil.Log("Stop Play mode, exit Prefab Mode, and open ONLY L3_Lake before building the playable level. " +
                                  "The shared setup helpers search loaded scenes, so additive levels are not safe here.");
                return false;
            }
            return true;
        }

        static void Run(string menu)
        {
            if (!EditorApplication.ExecuteMenuItem(MagicMenuUtil.Root + menu))
                throw new InvalidOperationException("Could not run Magic > " + menu.Replace("/", " > ") + ". Let scripts compile and try again.");
        }

        internal static List<T> InScene<T>(Scene scene) where T : Component
        {
            var result = new List<T>();
            foreach (var root in scene.GetRootGameObjects())
                result.AddRange(root.GetComponentsInChildren<T>(true));
            return result;
        }
    }
}
