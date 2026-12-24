using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Texture actual snow surfaces while preserving ice, other white objects, custom materials and physics.</summary>
    public static class LakeSnowTextureMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Apply Snow Textures", priority = MagicMenuUtil.LevelPriority + 41)]
        static void Add()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                scene.path != LakeGreyboxMenu.ScenePath)
            {
                MagicMenuUtil.Log("Stop Play mode, exit Prefab Mode and open L3_Lake before texturing its snow.");
                return;
            }
            LakeSnowTextureAssets.Ensure();
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Apply Lake Snow Textures");
            try
            {
                var changed = Apply(scene, LakeSnowTextureAssets.Snow);
                if (changed > 0) EditorSceneManager.MarkSceneDirty(scene);
                MagicMenuUtil.Log($"Lake snow textures: {changed} renderer(s) updated. Known snow hills/blocks/caps textured; " +
                                  "custom materials and ice kept. Run Lake: Validate Snow Textures, preview, then save L3_Lake. " +
                                  "One scene Undo restores earlier materials/render meshes; generated assets persist.");
            }
            finally
            {
                Undo.CollapseUndoOperations(group);
            }
        }

        internal static int Apply(Scene scene, Material snow)
        {
            var changed = 0;
            if (snow == null) return changed;
            foreach (var renderer in CollectTargets(scene, snow))
            {
                if (renderer.sharedMaterials.Length != 1)
                {
                    MagicMenuUtil.Log("Kept multi-material snow mesh " + renderer.name + "; review its per-face materials manually.");
                    continue;
                }
                var filter = renderer.GetComponent<MeshFilter>();
                var projected = filter == null ? null : LakeIceTextureAssets.ProjectedMesh(filter.sharedMesh,
                    renderer.localToWorldMatrix, LakeSnowTextureAssets.MeshFolder, "SnowUV_");
                if (projected == null)
                {
                    MagicMenuUtil.Log("Kept unreadable/missing-normal/zero-scale snow mesh " + renderer.name + "; review it manually.");
                    continue;
                }
                if (renderer.sharedMaterial == snow && filter.sharedMesh == projected) continue;
                Undo.RecordObjects(new Object[] { renderer, filter }, "Texture Snow " + renderer.name);
                renderer.sharedMaterial = snow;
                filter.sharedMesh = projected; // Collider meshes, transforms, physics materials and gameplay are unchanged.
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                PrefabUtility.RecordPrefabInstancePropertyModifications(filter);
                changed++;
            }
            return changed;
        }

        internal static List<MeshRenderer> CollectTargets(Scene scene, Material texturedSnow)
        {
            var result = new List<MeshRenderer>();
            foreach (var path in new[] { LakeLandscapeMenu.CoursePath, LakeLandscapeMenu.BoundaryPath, LakeLandscapeMenu.PropsPath })
            {
                var group = LevelSkeleton.Find(scene, path);
                if (group == null) continue;
                foreach (var renderer in group.GetComponentsInChildren<MeshRenderer>(true))
                    if (KnownSnow(renderer.sharedMaterial, texturedSnow)) result.Add(renderer);
            }
            for (var i = 1; i <= 4; i++)
                AddExact(scene, LakeGreyboxMenu.CoursePath + $"/IceShelf_{i:00}", texturedSnow, result);
            AddExact(scene, LakeGreyboxMenu.PropsPath + "/RescueTower/SnowCap", texturedSnow, result);
            // Do not include Greybox Rim_* (ice walls), the white cup flag, or arbitrary white objects elsewhere.
            return result;
        }

        static bool KnownSnow(Material material, Material texturedSnow)
        {
            if (material == null) return false;
            if (texturedSnow != null && material == texturedSnow) return true;
            var path = AssetDatabase.GetAssetPath(material);
            return path == "Assets/_Project/Materials/LakeLandscape/Snow.mat" || path == "Assets/_Project/Materials/LakeGreybox/Snow.mat";
        }

        static void AddExact(Scene scene, string path, Material snow, List<MeshRenderer> result)
        {
            var renderer = LevelSkeleton.Find(scene, path)?.GetComponent<MeshRenderer>();
            if (renderer != null && KnownSnow(renderer.sharedMaterial, snow) && !result.Contains(renderer)) result.Add(renderer);
        }
    }
}
