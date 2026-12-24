using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Read-only checks for granite colour/normal imports, lit material and structural render UVs.</summary>
    public static class ValidateLakeGraniteTexturesMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Validate Granite Textures", priority = MagicMenuUtil.LevelPriority + 44)]
        static void Validate()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                scene.path != LakeGreyboxMenu.ScenePath)
            {
                MagicMenuUtil.Log("Stop Play mode, exit Prefab Mode and open L3_Lake before checking granite textures.");
                return;
            }
            var problems = Check(scene);
            if (problems.Count > 0)
                Debug.LogWarning("[Magic] Lake granite textures need attention. No scene data changed.\n- " + string.Join("\n- ", problems));
            else
                MagicMenuUtil.Log("Lake granite textures: material/import/UV checks OK. Inspect stone grain scale and honed finish on tower, " +
                                  "blocker and stone pillars/bases from aim/walking views. Save L3_Lake after review.");
        }

        internal static List<string> Check(Scene scene)
        {
            var problems = new List<string>();
            ValidateLakeIceTexturesMenu.CheckTexture(LakeGraniteTextureAssets.AlbedoPath, normal: false, problems);
            ValidateLakeIceTexturesMenu.CheckTexture(LakeGraniteTextureAssets.NormalPath, normal: true, problems);
            var granite = LakeGraniteTextureAssets.Granite;
            if (granite == null)
                problems.Add("Missing GrayGranite material. Run Lake: Apply Granite Textures.");
            else if (granite.shader == null || granite.shader.name != "Universal Render Pipeline/Lit")
                problems.Add("GrayGranite should use URP Lit for its surface lighting.");
            else
            {
                if (granite.GetTexture("_BaseMap") == null || granite.GetTexture("_BumpMap") == null || !granite.IsKeywordEnabled("_NORMALMAP"))
                    problems.Add("GrayGranite needs its colour/normal textures and normal-map keyword.");
                var scale = granite.GetTextureScale("_BaseMap");
                if (!Finite(scale.x) || !Finite(scale.y) || scale.x <= 0f || scale.y <= 0f)
                    problems.Add("GrayGranite needs finite positive texture tiling; initial tile size is 1 m.");
                if (granite.GetFloat("_Metallic") != 0f)
                    problems.Add("Review GrayGranite's material: structural granite uses Metallic 0.");
            }
            var pending = 0;
            var textured = 0;
            foreach (var renderer in LakeGraniteTextureMenu.CollectTargets(scene, granite))
            {
                if (granite == null || renderer.sharedMaterial != granite)
                {
                    pending++;
                    continue;
                }
                textured++;
                var mesh = renderer.GetComponent<MeshFilter>()?.sharedMesh;
                if (mesh == null || !mesh.isReadable || mesh.uv.Length != mesh.vertexCount || mesh.tangents.Length != mesh.vertexCount ||
                    ValidateLakeIceTexturesMenu.DegenerateUVs(mesh))
                    problems.Add(renderer.name + " needs projected UVs and normal-map tangents; reapply Granite Textures.");
            }
            if (pending > 0)
                problems.Add(pending + " known structural stone renderer(s) still use flat materials. Run Lake: Apply Granite Textures.");
            if (textured == 0)
                problems.Add("No scoped GrayGranite renderers found. Custom replacements are preserved rather than overwritten.");
            return problems;
        }

        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
