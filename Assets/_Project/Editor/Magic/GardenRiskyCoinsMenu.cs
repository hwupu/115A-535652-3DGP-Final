using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Level > Garden: Place Risky Coins (#74, PO 2026-12-03 "a few, risky only"): three more XpSeeds (+20 XP
    /// each; with the one at the tee, 80 XP: Lv2 still needs the splash trap or finishing the level), each where
    /// getting it costs a risk, under Gameplay/Bonus:
    ///   Coin_Pond      on the shore nearest the cup: the ball may roll on into the water
    ///   Coin_Cat       right in front of the sleeping cat
    ///   Coin_Plateau   on top of the plateau nearest the cup (Build Kenney Level): only a lofted shot gets there
    /// Run it after the fairway and plateaus are final (S-Shaped Fairway + Build Kenney Level), then Garden: Kenney
    /// Course Objects for their coin looks. Each only if missing (by name); one Undo step; the scene is marked dirty,
    /// not saved. Move them freely.
    /// </summary>
    public static class GardenRiskyCoinsMenu
    {
        const string SceneName = "L1_Garden";
        const string GroupPath = "Gameplay/Bonus";
        const float Shore = 2.6f, InFrontOfCat = 2.2f;   // the basin blocks reach ~2 m past the water

        [MenuItem(MagicMenuUtil.Root + "Level/Garden: Place Risky Coins", priority = MagicMenuUtil.LevelPriority + 32)]
        static void Place()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != SceneName)
            {
                MagicMenuUtil.Log($"Open {SceneName} first.");
                return;
            }
            var seed = AssetDatabase.LoadAssetAtPath<GameObject>(LevelingMenu.SeedPath);
            var gameplay = LevelSkeleton.Find(scene, "Gameplay");
            var cup = LevelSkeleton.Find(scene, "Gameplay/Goal/Cup");
            if (seed == null || gameplay == null || cup == null)
            {
                MagicMenuUtil.Log(seed == null
                    ? $"Missing {LevelingMenu.SeedPath}: run Magic > Game > Set Up Leveling first."
                    : "Missing Gameplay or Gameplay/Goal/Cup: run Magic > Level > Create Level Scene Skeleton first.");
                return;
            }

            Undo.SetCurrentGroupName("Place Garden Risky Coins");
            var undoGroup = Undo.GetCurrentGroup();
            var group = LevelSkeleton.Find(scene, GroupPath);
            if (group == null)
            {
                group = new GameObject("Bonus");
                Undo.RegisterCreatedObjectUndo(group, "Add Bonus group");
                group.transform.SetParent(gameplay.transform, false);
            }
            var added = 0;
            var cupPos = cup.transform.position;

            var pond = LevelSkeleton.Find(scene, "Gameplay/InvalidZones/Pond");
            if (pond != null)
            {
                var water = GardenSplashTrapMenu.PondBounds(pond);
                var edge = water.ClosestPoint(new Vector3(cupPos.x, water.center.y, cupPos.z));
                var outward = edge - water.center;
                outward.y = 0f;
                var at = edge + (outward.sqrMagnitude > 0.001f ? outward.normalized : Vector3.right) * Shore;
                added += Add(seed, group.transform, "Coin_Pond", new Vector3(at.x, 0f, at.z));
            }

            var cat = LevelSkeleton.Find(scene, "Gameplay/Hazards/Cat");
            if (cat != null)
            {
                var forward = cat.transform.forward;
                forward.y = 0f;
                var at = cat.transform.position + (forward.sqrMagnitude > 0.001f ? forward.normalized : Vector3.forward) * InFrontOfCat;
                added += Add(seed, group.transform, "Coin_Cat", new Vector3(at.x, cat.transform.position.y, at.z));
            }

            var plateaus = LevelSkeleton.Find(scene, "Environment/Kenney/Plateaus");
            var top = plateaus == null ? null : plateaus.GetComponentsInChildren<BoxCollider>()
                .OrderBy(c => Vector3.Distance(c.bounds.center, cupPos)).FirstOrDefault();
            if (top != null)
                added += Add(seed, group.transform, "Coin_Plateau", new Vector3(top.bounds.center.x, top.bounds.max.y, top.bounds.center.z));
            else
                MagicMenuUtil.Log("No plateaus (Environment/Kenney/Plateaus): run Garden: Build Kenney Level first, then this again.");

            Undo.CollapseUndoOperations(undoGroup);
            if (added > 0)
                EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log($"Risky coins: {added} added under {GroupPath}. Run Garden: Kenney Course Objects for their coin looks, then save the scene.");
        }

        static int Add(GameObject prefab, Transform group, string name, Vector3 position)
        {
            if (group.Find(name) != null)
            {
                MagicMenuUtil.Log($"Skipped (exists) {GroupPath}/{name}");
                return 0;
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, group.gameObject.scene);
            Undo.RegisterCreatedObjectUndo(go, "Add " + name);
            go.name = name;
            go.transform.SetParent(group, false);
            go.transform.position = position;
            MagicMenuUtil.Log($"Added {GroupPath}/{name} at {position}");
            return 1;
        }
    }
}
