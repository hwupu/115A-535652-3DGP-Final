using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Read-only checks for the original powder snow material, imports and projected snow render meshes.</summary>
    public static class ValidateLakeSnowTexturesMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Validate Snow Textures", priority = MagicMenuUtil.LevelPriority + 42)]
        static void Validate()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                scene.path != LakeGreyboxMenu.ScenePath)
            {
                MagicMenuUtil.Log("Stop Play mode, exit Prefab Mode and open L3_Lake before checking snow textures.");
                return;
            }
            var problems = Check(scene);
            if (problems.Count > 0)
                Debug.LogWarning("[Magic] Lake snow textures need attention. No scene data changed.\n- " + string.Join("\n- ", problems));
            else
                MagicMenuUtil.Log("Lake snow textures: material/import/UV checks OK. Inspect fine grains and matte relief on hills, " +
                                  "snow blocks and caps from aim/walking views. Custom materials and ice are preserved. Save L3_Lake.");
        }

        internal static List<string> Check(Scene scene)
        {
            var problems = new List<string>();
            ValidateLakeIceTexturesMenu.CheckTexture(LakeSnowTextureAssets.AlbedoPath, normal: false, problems);
            ValidateLakeIceTexturesMenu.CheckTexture(LakeSnowTextureAssets.NormalPath, normal: true, problems);
            var snow = LakeSnowTextureAssets.Snow;
            if (snow == null)
                problems.Add("Missing PowderSnow material. Run Lake: Apply Snow Textures.");
            else
            {
                if (snow.shader == null || snow.shader.name != "Universal Render Pipeline/Lit" ||
                    snow.GetTexture("_BaseMap") == null || snow.GetTexture("_BumpMap") == null || !snow.IsKeywordEnabled("_NORMALMAP"))
                    problems.Add("PowderSnow needs URP Lit, its colour/normal textures and normal-map keyword.");
                var scale = snow.GetTextureScale("_BaseMap");
                if (!Finite(scale.x) || !Finite(scale.y) || scale.x <= 0f || scale.y <= 0f)
                    problems.Add("PowderSnow needs finite positive texture tiling; initial tile size is 1.5 m.");
                if (snow.GetFloat("_Metallic") != 0f || snow.GetFloat("_Smoothness") > 0.4f)
                    problems.Add("Review PowderSnow's finish: the dry-snow preset uses Metallic 0 and Smoothness 0.15.");
            }
            var targets = LakeSnowTextureMenu.CollectTargets(scene, snow);
            var pending = 0;
            var textured = 0;
            foreach (var renderer in targets)
            {
                if (snow == null || renderer.sharedMaterial != snow)
                {
                    pending++;
                    continue;
                }
                textured++;
                var mesh = renderer.GetComponent<MeshFilter>()?.sharedMesh;
                if (mesh == null || !mesh.isReadable || mesh.uv.Length != mesh.vertexCount || mesh.tangents.Length != mesh.vertexCount ||
                    ValidateLakeIceTexturesMenu.DegenerateUVs(mesh))
                    problems.Add(renderer.name + " needs readable projected UVs and normal-map tangents; reapply Snow Textures.");
            }
            if (pending > 0)
                problems.Add(pending + " known snow renderer(s) still have flat snow materials. Run Lake: Apply Snow Textures.");
            if (textured == 0)
                problems.Add("No scoped PowderSnow renderers found. Custom replacements are preserved rather than overwritten.");
            return problems;
        }

        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
