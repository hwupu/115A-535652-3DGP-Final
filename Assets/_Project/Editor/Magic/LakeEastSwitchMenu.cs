using Project3DGP.Core.UI;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    public static class LakeEastSwitchMenu
    {
        internal const string SwitchPath = "Gameplay/Goal/EastSwitch";
        const string LeverPath = "Assets/_Project/Prefabs/Course/Lever.prefab";
        static readonly Vector3 Position = new(10f, 0f, 60f);

        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Add East Switch", priority = MagicMenuUtil.LevelPriority + 57)]
        static void Add()
        {
            var scene = SceneManager.GetActiveScene();
            if (LakePlayableSetupMenu.CanRun(scene)) Ensure(scene);
        }

        internal static void Ensure(Scene scene)
        {
            var puzzle = LevelSkeleton.Find(scene, LakeGreyboxMenu.SwitchPath)?.GetComponent<LakeRescuePuzzle>();
            var goals = LevelSkeleton.Find(scene, "Gameplay/Goal")?.GetComponent<LevelGoals>();
            var bars = LakePlayableSetupMenu.InScene<DialogBar>(scene);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(LeverPath)?.GetComponent<BallHitTarget>();
            if (puzzle == null || goals == null || puzzle.GetComponentInParent<LevelGoals>() != goals ||
                LakeCourseRouteChecks.Expansion(scene) == null || bars.Count != 1 || prefab == null)
            {
                MagicMenuUtil.Log("East switch needs the expanded Lake, ice golem puzzle, HUD and Course/Lever prefab.");
                return;
            }

            var data = new SerializedObject(puzzle);
            var link = data.FindProperty("eastSwitch");
            var hints = data.FindProperty("hints");
            var existing = LevelSkeleton.Find(scene, SwitchPath);
            var target = existing != null ? existing.GetComponent<BallHitTarget>() : null;
            if ((existing != null && target == null) ||
                (link.objectReferenceValue != null && link.objectReferenceValue != target) ||
                goals.GetComponentsInChildren<BallHitTarget>(true).Length != (existing == null ? 1 : 2))
            {
                MagicMenuUtil.Log("Kept custom switches or wiring. Check RescueSwitch and EastSwitch under Gameplay/Goal.");
                return;
            }
            if (existing == null && !LakeCourseRouteChecks.Supported(scene, Position, 1f))
            {
                MagicMenuUtil.Log("No supported ice at the east lever position. Check the expanded course first.");
                return;
            }

            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Add Lake east switch");
            var changed = false;
            if (existing == null)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, goals.transform);
                go.name = "EastSwitch";
                go.transform.position = Position;
                PrefabUtility.RecordPrefabInstancePropertyModifications(go);
                PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
                Undo.RegisterCreatedObjectUndo(go, "Place Lake east switch");
                target = go.GetComponent<BallHitTarget>();
                changed = true;
            }
            var layer = LevelMinimap.Layer;
            if (layer >= 0) changed |= LevelMinimap.AddIcon(target.transform, layer, "Goal", LevelMinimap.GoalColor, 1.8f);
            if (link.objectReferenceValue == null) link.objectReferenceValue = target;
            if (hints.objectReferenceValue == null) hints.objectReferenceValue = bars[0];
            changed |= data.ApplyModifiedProperties();
            Undo.CollapseUndoOperations(group);
            if (changed) EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log(changed ? "EastSwitch ready. Check Gameplay/Goal and save L3_Lake." :
                "Skipped existing EastSwitch. Kept its placement and wiring.");
        }
    }
}
