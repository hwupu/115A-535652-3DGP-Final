using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>Original granular snow imagery, matte material and an independent render-only UV cache.</summary>
    internal static class LakeSnowTextureAssets
    {
        internal const string TextureFolder = "Assets/_Project/Art/Textures/LakeSnow";
        internal const string AlbedoPath = TextureFolder + "/PowderSnow_Albedo.png";
        internal const string NormalPath = TextureFolder + "/PowderSnow_NormalSource.png";
        internal const string MeshFolder = TextureFolder + "/ProjectedMeshes";
        internal const string MaterialFolder = "Assets/_Project/Materials/LakeSnowTexture";
        internal const string MaterialPath = MaterialFolder + "/PowderSnow.mat";
        internal static Material Snow => AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);

        internal static void Ensure()
        {
            if ((File.Exists(MaterialPath) || Directory.Exists(MaterialPath) || AssetDatabase.LoadMainAssetAtPath(MaterialPath) != null) && Snow == null)
                throw new InvalidOperationException("[Magic] Existing snow material path has a different type; preserved " + MaterialPath);
            // Share the importer/mapping implementation without creating or changing any ice materials.
            LakeIceTextureAssets.Import(AlbedoPath, normal: false, importStamp: "LakeSnowTexture-v1");
            LakeIceTextureAssets.Import(NormalPath, normal: true, importStamp: "LakeSnowTexture-v1", heightScale: 0.02f);
            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(AlbedoPath);
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(NormalPath);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (albedo == null || normal == null || shader == null)
                throw new InvalidOperationException("[Magic] Import the original snow PNGs and URP Lit shader before applying snow textures.");
            MagicMenuUtil.EnsureFolder(MaterialFolder);
            MagicMenuUtil.EnsureFolder(MeshFolder);
            MagicMenuUtil.EnsureTextFile(MeshFolder + "/.gitkeep", "");
            if (Snow != null)
            {
                MagicMenuUtil.Log("Skipped (exists; kept tuning) " + MaterialPath);
                return;
            }
            var material = new Material(shader) { name = "PowderSnow", color = Color.white, enableInstancing = true };
            material.SetTexture("_BaseMap", albedo);
            material.SetTexture("_BumpMap", normal);
            material.SetTextureScale("_BaseMap", Vector2.one / 1.5f);
            material.SetFloat("_Smoothness", 0.15f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_BumpScale", 0.25f);
            material.EnableKeyword("_NORMALMAP");
            AssetDatabase.CreateAsset(material, MaterialPath);
            MagicMenuUtil.Log("Created " + MaterialPath);
        }
    }
}
