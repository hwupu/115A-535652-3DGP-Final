using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Level > Garden: S-Shaped Fairway (#74, PO 2026-12-03 "change L-shape path to S-shape"): moves the bend
    /// markers under Environment/Course/FairwayPath to an S (adds Bend_4 if missing). Tee (-18, -15) > up the west side
    /// > across the north > back down past the sleeping cat > across the south > up the east side to the cup (18, 18),
    /// clear of the pond (x 3..13, z 2..22) and the trees. Only the markers move: to rebuild the trail and the plateaus
    /// along it, delete Environment/Kenney and run Garden: Build Kenney Level, then rebake the NavMesh (Environment).
    /// One Undo step; the scene is marked dirty, not saved.
    /// </summary>
    public static class GardenFairwaySMenu
    {
        const string SceneName = "L1_Garden";

        static readonly Vector3[] SBends = { new(-18f, 0f, 14f), new(-7f, 0f, 16f), new(-6f, 0f, -14f), new(18f, 0f, -15f) };

        [MenuItem(MagicMenuUtil.Root + "Level/Garden: S-Shaped Fairway", priority = MagicMenuUtil.LevelPriority + 31)]
        static void Apply()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != SceneName)
            {
                MagicMenuUtil.Log($"Open {SceneName} first.");
                return;
            }
            var path = LevelSkeleton.Find(scene, GardenKenneyLevelMenu.PathRoot);
            if (path == null)
            {
                MagicMenuUtil.Log($"Missing {GardenKenneyLevelMenu.PathRoot}: run Garden: Build Kenney Level once first.");
                return;
            }

            Undo.SetCurrentGroupName("S-Shaped Fairway");
            var undoGroup = Undo.GetCurrentGroup();
            for (var i = 0; i < SBends.Length; i++)
            {
                var name = $"Bend_{i + 1}";
                var bend = path.transform.Find(name);
                if (bend == null)
                {
                    var go = new GameObject(name);
                    Undo.RegisterCreatedObjectUndo(go, "Add " + name);
                    go.transform.SetParent(path.transform, false);
                    bend = go.transform;
                    MagicMenuUtil.Log($"Added {name}");
                }
                Undo.RecordObject(bend, "Move " + name);
                bend.SetSiblingIndex(i);   // the trail follows the children's order
                bend.localPosition = SBends[i];
            }
            if (path.transform.childCount > SBends.Length)
                MagicMenuUtil.Log($"{path.transform.childCount - SBends.Length} extra marker(s) after Bend_{SBends.Length}: delete them, or the trail detours through them.");

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log("Fairway bends set to an S. Now delete Environment/Kenney, run Magic > Level > Garden: Build Kenney Level, then Bake the NavMeshSurface on Environment.");
        }
    }
}
