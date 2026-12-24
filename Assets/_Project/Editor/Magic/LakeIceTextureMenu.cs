using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Apply new ice render materials/UV copies to known L3 surfaces. Collider/physics assets are untouched.</summary>
    public static class LakeIceTextureMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Apply Ice Textures", priority = MagicMenuUtil.LevelPriority + 39)]
        static void Add()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                scene.path != LakeGreyboxMenu.ScenePath)
            {
                MagicMenuUtil.Log("Stop Play mode, exit Prefab Mode and open L3_Lake before applying its ice textures.");
                return;
            }
            LakeIceTextureAssets.Ensure();
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Apply Lake Ice Textures");
            try
            {
                var changed = Apply(scene, LakeIceTextureAssets.Ground, LakeIceTextureAssets.Wall,
                    LakeIceTextureAssets.DeepWall, LakeIceTextureAssets.Marked);
                if (changed > 0) EditorSceneManager.MarkSceneDirty(scene);
                MagicMenuUtil.Log($"Lake ice textures: {changed} renderer(s) updated. Existing texture tuning/custom materials kept; " +
                                  "physics and snow geometry kept. Inspect ground and walls, run Lake: Validate Ice Textures, then save L3_Lake. " +
                                  "One scene Undo restores earlier meshes/materials; new assets persist.");
            }
            finally
            {
                Undo.CollapseUndoOperations(group);
            }
        }

        public static int Apply(Scene scene, Material ground, Material wall, Material deepWall, Material marked)
        {
            var changed = 0;
            var targets = new Dictionary<MeshRenderer, Material>();
            AddExact(scene, "Environment/Course/Ground", ground, targets);
            AddExact(scene, LakeGreyboxMenu.CoursePath + "/IceVisual", ground, targets);
            foreach (var name in new[] { "BankWall", "PocketBackWall", "Rim_West", "Rim_East", "Rim_South", "Rim_North" })
                AddExact(scene, LakeGreyboxMenu.BoundaryPath + "/" + name, wall, targets);
            AddGroup(scene, LakeIceDangerMenu.CoursePath + "/SidePatches", marked, targets);
            AddGroup(scene, LakeIceDangerMenu.CoursePath + "/RescueWalkway", ground, targets);
            foreach (var path in new[] { LakeLandscapeMenu.BoundaryPath, LakeLandscapeMenu.PropsPath + "/DistantIcePeaks" })
            {
                var root = LevelSkeleton.Find(scene, path);
                if (root == null) continue;
                foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    var current = renderer.sharedMaterial;
                    var asset = AssetDatabase.GetAssetPath(current);
                    if (asset == "Assets/_Project/Materials/LakeLandscape/Ice.mat" || current == wall)
                        targets[renderer] = wall;
                    else if (asset == "Assets/_Project/Materials/LakeLandscape/DeepIce.mat" || current == deepWall)
                        targets[renderer] = deepWall;
                }
            }
            foreach (var pair in targets)
            {
                var renderer = pair.Key;
                var material = pair.Value;
                if (renderer.sharedMaterials.Length != 1)
                {
                    MagicMenuUtil.Log("Kept multi-material mesh on " + renderer.name + "; review per-face texturing manually.");
                    continue;
                }
                if (material == null || !KnownMaterial(renderer.sharedMaterial, ground, wall, deepWall, marked))
                {
                    MagicMenuUtil.Log("Kept custom material on " + renderer.name + ". Assign a new LakeIceTexture material manually if desired.");
                    continue;
                }
                var filter = renderer.GetComponent<MeshFilter>();
                var mesh = filter == null ? null : LakeIceTextureAssets.ProjectedMesh(filter.sharedMesh, renderer.localToWorldMatrix);
                if (mesh == null)
                {
                    MagicMenuUtil.Log("Kept unreadable/missing-normal/zero-scale render mesh on " + renderer.name + "; review it manually.");
                    continue;
                }
                if (renderer.sharedMaterial == material && filter.sharedMesh == mesh) continue;
                Undo.RecordObjects(new Object[] { renderer, filter }, "Texture " + renderer.name);
                renderer.sharedMaterial = material;
                filter.sharedMesh = mesh; // The original MeshCollider.sharedMesh remains exactly as authored.
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                PrefabUtility.RecordPrefabInstancePropertyModifications(filter);
                changed++;
            }
            return changed;
        }

        static bool KnownMaterial(Material material, params Material[] replacements)
        {
            if (material == null) return true;
            foreach (var candidate in replacements)
                if (candidate != null && candidate == material) return true;
            var path = AssetDatabase.GetAssetPath(material);
            return path == "Resources/unity_builtin_extra" || path == "Library/unity default resources" ||
                   path == "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Lit.mat" ||
                   path == "Assets/_Project/Materials/LakeGreybox/Ice.mat" || path == "Assets/_Project/Materials/LakeGreybox/Wall.mat" ||
                   path == "Assets/_Project/Materials/LakeGreybox/Snow.mat" || path == "Assets/_Project/Materials/LakeLandscape/Ice.mat" ||
                   path == "Assets/_Project/Materials/LakeLandscape/DeepIce.mat" || path == "Assets/_Project/Materials/LakeIceDanger/MarkedIce.mat" ||
                   path == "Assets/_Project/Materials/LakeIceDanger/RescueRoute.mat";
        }

        static void AddExact(Scene scene, string path, Material material, Dictionary<MeshRenderer, Material> targets)
        {
            var renderer = LevelSkeleton.Find(scene, path)?.GetComponent<MeshRenderer>();
            if (renderer != null) targets[renderer] = material;
            else MagicMenuUtil.Log("No MeshRenderer at " + path + "; existing content kept.");
        }

        static void AddGroup(Scene scene, string path, Material material, Dictionary<MeshRenderer, Material> targets)
        {
            var group = LevelSkeleton.Find(scene, path);
            if (group == null) return;
            foreach (var renderer in group.GetComponentsInChildren<MeshRenderer>(true)) targets[renderer] = material;
        }
    }
}
