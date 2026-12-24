using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>Original gray granite imagery, honed stone material and an independent render-only UV cache.</summary>
    internal static class LakeGraniteTextureAssets
    {
        internal const string TextureFolder = "Assets/_Project/Art/Textures/LakeGranite";
        internal const string AlbedoPath = TextureFolder + "/GrayGranite_Albedo.png";
        internal const string NormalPath = TextureFolder + "/GrayGranite_NormalSource.png";
        internal const string MeshFolder = TextureFolder + "/ProjectedMeshes";
        internal const string MaterialFolder = "Assets/_Project/Materials/LakeGraniteTexture";
        internal const string MaterialPath = MaterialFolder + "/GrayGranite.mat";
        internal static Material Granite => AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);

        internal static void Ensure()
        {
            if ((File.Exists(MaterialPath) || Directory.Exists(MaterialPath) || AssetDatabase.LoadMainAssetAtPath(MaterialPath) != null) && Granite == null)
                throw new InvalidOperationException("[Magic] Existing granite material path has a different type; preserved " + MaterialPath);
            LakeIceTextureAssets.Import(AlbedoPath, normal: false, importStamp: "LakeGraniteTexture-v1");
            LakeIceTextureAssets.Import(NormalPath, normal: true, importStamp: "LakeGraniteTexture-v1", heightScale: 0.01f);
            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(AlbedoPath);
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(NormalPath);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (albedo == null || normal == null || shader == null)
                throw new InvalidOperationException("[Magic] Import the original granite PNGs and URP Lit shader before applying granite textures.");
            MagicMenuUtil.EnsureFolder(MaterialFolder);
            MagicMenuUtil.EnsureFolder(MeshFolder);
            MagicMenuUtil.EnsureTextFile(MeshFolder + "/.gitkeep", "");
            if (Granite != null)
            {
                MagicMenuUtil.Log("Skipped (exists; kept tuning) " + MaterialPath);
                return;
            }
            var material = new Material(shader) { name = "GrayGranite", color = Color.white, enableInstancing = true };
            material.SetTexture("_BaseMap", albedo);
            material.SetTexture("_BumpMap", normal);
            material.SetTextureScale("_BaseMap", Vector2.one); // One original texture tile per world metre.
            material.SetFloat("_Smoothness", 0.32f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_BumpScale", 0.2f);
            material.EnableKeyword("_NORMALMAP");
            AssetDatabase.CreateAsset(material, MaterialPath);
            MagicMenuUtil.Log("Created " + MaterialPath);
        }
    }
}
