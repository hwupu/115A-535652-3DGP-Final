using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Read-only material/import/UV checks; texture seams and gloss still need a lit gameplay preview.</summary>
    public static class ValidateLakeIceTexturesMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Validate Ice Textures", priority = MagicMenuUtil.LevelPriority + 40)]
        static void Validate()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                scene.path != LakeGreyboxMenu.ScenePath)
            {
                MagicMenuUtil.Log("Stop Play mode, exit Prefab Mode and open L3_Lake before checking ice textures.");
                return;
            }
            var problems = Check(scene);
            if (problems.Count > 0)
                Debug.LogWarning("[Magic] Lake ice texture checks need attention. No scene data changed.\n- " + string.Join("\n- ", problems));
            else
                MagicMenuUtil.Log("Lake ice textures: material/import/UV checks OK. Preview ground and vertical walls in Play mode; " +
                                  "check tiling, normal strength, gloss and warning-crack visibility. Physics was not changed. Save L3_Lake.");
        }

        internal static List<string> Check(Scene scene)
        {
            var problems = new List<string>();
            CheckTexture(LakeIceTextureAssets.AlbedoPath, normal: false, problems);
            CheckTexture(LakeIceTextureAssets.NormalPath, normal: true, problems);
            foreach (var path in new[] { "Environment/Course/Ground", LakeGreyboxMenu.CoursePath + "/IceVisual",
                         LakeGreyboxMenu.BoundaryPath + "/BankWall", LakeGreyboxMenu.BoundaryPath + "/PocketBackWall" })
            {
                var renderer = LevelSkeleton.Find(scene, path)?.GetComponent<MeshRenderer>();
                if (renderer == null || !Textured(renderer.sharedMaterial))
                    problems.Add(path + " needs a new LakeIceTexture material (custom assignments are kept by the tool).");
            }
            var textured = 0;
            foreach (var root in scene.GetRootGameObjects())
                foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (!Textured(renderer.sharedMaterial)) continue;
                    textured++;
                    var material = renderer.sharedMaterial;
                    if (material.GetTexture("_BaseMap") == null || material.GetTexture("_BumpMap") == null || !material.IsKeywordEnabled("_NORMALMAP"))
                        problems.Add(renderer.name + " needs its base texture, normal map and normal-map keyword.");
                    var scale = material.GetTextureScale("_BaseMap");
                    if (scale.x <= 0f || scale.y <= 0f || !Finite(scale.x) || !Finite(scale.y))
                        problems.Add(material.name + " needs finite positive texture tiling, not the old zero-scale palette swatch.");
                    var filter = renderer.GetComponent<MeshFilter>();
                    var mesh = filter == null ? null : filter.sharedMesh;
                    if (mesh == null || !mesh.isReadable || mesh.uv.Length != mesh.vertexCount || mesh.tangents.Length != mesh.vertexCount)
                        problems.Add(renderer.name + " needs projected UVs and normal-map tangents.");
                    else if (DegenerateUVs(mesh))
                        problems.Add(renderer.name + " has collapsed UV triangles; reapply ice textures for a render-only projected mesh.");
                }
            if (textured == 0) problems.Add("No textured ice renderers found. Run Lake: Apply Ice Textures.");
            var boundary = LevelSkeleton.Find(scene, LakeLandscapeMenu.BoundaryPath);
            if (boundary != null)
                foreach (var renderer in boundary.GetComponentsInChildren<MeshRenderer>(true))
                {
                    var path = AssetDatabase.GetAssetPath(renderer.sharedMaterial);
                    if (path == "Assets/_Project/Materials/LakeLandscape/Ice.mat" || path == "Assets/_Project/Materials/LakeLandscape/DeepIce.mat")
                        problems.Add(renderer.name + " still uses a flat landscape ice material; run Apply Ice Textures.");
                }
            return problems;
        }

        static bool Textured(Material material) => material != null &&
            AssetDatabase.GetAssetPath(material).StartsWith(LakeIceTextureAssets.MaterialFolder + "/");

        internal static void CheckTexture(string path, bool normal, List<string> problems)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
            {
                problems.Add("Missing texture import " + path);
                return;
            }
            if (importer.wrapMode != TextureWrapMode.Repeat || !importer.mipmapEnabled)
                problems.Add(path + " should repeat with mipmaps for the course-sized surface.");
            if (normal && (importer.textureType != TextureImporterType.NormalMap || !importer.convertToNormalmap || importer.sRGBTexture))
                problems.Add(path + " should import as a height-derived normal map in linear space.");
            if (!normal && (importer.textureType != TextureImporterType.Default || !importer.sRGBTexture))
                problems.Add(path + " should import as an sRGB colour texture.");
        }

        internal static bool DegenerateUVs(Mesh mesh)
        {
            var uv = mesh.uv;
            var indices = mesh.triangles;
            for (var i = 0; i < indices.Length; i += 3)
            {
                var a = uv[indices[i + 1]] - uv[indices[i]];
                var b = uv[indices[i + 2]] - uv[indices[i]];
                if (Mathf.Abs(a.x * b.y - a.y * b.x) < 0.000001f) return true;
            }
            return false;
        }

        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
