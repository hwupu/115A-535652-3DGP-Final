using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Texture L3's structural stone blocks as granite, preserving other gray objects and shared prefab assets.</summary>
    public static class LakeGraniteTextureMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Apply Granite Textures", priority = MagicMenuUtil.LevelPriority + 43)]
        static void Add()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                scene.path != LakeGreyboxMenu.ScenePath)
            {
                MagicMenuUtil.Log("Stop Play mode, exit Prefab Mode and open L3_Lake before texturing its granite blocks.");
                return;
            }
            LakeGraniteTextureAssets.Ensure();
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Apply Lake Granite Textures");
            try
            {
                var changed = Apply(scene, LakeGraniteTextureAssets.Granite);
                if (changed > 0) EditorSceneManager.MarkSceneDirty(scene);
                MagicMenuUtil.Log($"Lake granite textures: {changed} renderer(s) updated. Tower/blocker and structural stone bases/pillars textured; " +
                                  "custom materials and other surfaces kept. Run Lake: Validate Granite Textures, preview, then save L3_Lake. " +
                                  "One scene Undo restores earlier render materials/meshes; generated assets persist.");
            }
            finally
            {
                Undo.CollapseUndoOperations(group);
            }
        }

        internal static int Apply(Scene scene, Material granite) =>
            ApplyTo(CollectTargets(scene, granite), granite);

        internal static int ApplyTo(IEnumerable<MeshRenderer> targets, Material granite)
        {
            var changed = 0;
            if (granite == null) return changed;
            foreach (var renderer in targets)
            {
                if (renderer.sharedMaterials.Length != 1)
                {
                    MagicMenuUtil.Log("Kept multi-material granite mesh " + renderer.name + "; review per-face materials manually.");
                    continue;
                }
                var filter = renderer.GetComponent<MeshFilter>();
                var projected = filter == null ? null : LakeIceTextureAssets.ProjectedMesh(filter.sharedMesh,
                    renderer.localToWorldMatrix, LakeGraniteTextureAssets.MeshFolder, "GraniteUV_");
                if (projected == null)
                {
                    MagicMenuUtil.Log("Kept unreadable/missing-normal/zero-scale stone mesh " + renderer.name + "; review it manually.");
                    continue;
                }
                if (renderer.sharedMaterial == granite && filter.sharedMesh == projected) continue;
                Undo.RecordObjects(new Object[] { renderer, filter }, "Texture Granite " + renderer.name);
                renderer.sharedMaterial = granite;
                filter.sharedMesh = projected; // Scene-only render overrides; colliders and shared source meshes stay intact.
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                PrefabUtility.RecordPrefabInstancePropertyModifications(filter);
                changed++;
            }
            return changed;
        }

        internal static List<MeshRenderer> CollectTargets(Scene scene, Material texturedGranite)
        {
            var result = new List<MeshRenderer>();
            AddExact(scene, LakeGreyboxMenu.BoundaryPath + "/DirectShotBlocker", texturedGranite, result);
            AddExact(scene, LakeGreyboxMenu.PropsPath + "/RescueTower/Body", texturedGranite, result);
            foreach (var path in new[] { "Gameplay/Exit", LakeGreyboxMenu.SwitchPath, LakeEastSwitchMenu.SwitchPath })
            {
                var group = LevelSkeleton.Find(scene, path);
                if (group == null) continue;
                foreach (var renderer in group.GetComponentsInChildren<MeshRenderer>(true))
                    if (KnownStone(renderer.sharedMaterial, texturedGranite) && !result.Contains(renderer)) result.Add(renderer);
            }
            // GuardianPlaceholder shares Tower.mat but is an NPC proxy. Gray scenery rocks and arbitrary gray props are not granite blocks.
            return result;
        }

        static bool KnownStone(Material material, Material texturedGranite)
        {
            if (material == null) return false;
            if (texturedGranite != null && material == texturedGranite) return true;
            var path = AssetDatabase.GetAssetPath(material);
            return path == "Assets/_Project/Materials/LakeGreybox/Tower.mat" || path == "Assets/_Project/Materials/Placeholder/Stone.mat";
        }

        static void AddExact(Scene scene, string path, Material granite, List<MeshRenderer> result)
        {
            var renderer = LevelSkeleton.Find(scene, path)?.GetComponent<MeshRenderer>();
            if (renderer != null && KnownStone(renderer.sharedMaterial, granite) && !result.Contains(renderer)) result.Add(renderer);
        }
    }
}
