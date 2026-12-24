using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>Initial project-authored materials for #33; existing assets keep every setting.</summary>
    internal static class LakeIceDangerMaterials
    {
        internal const string Folder = "Assets/_Project/Materials/LakeIceDanger";
        internal const string GripPath = Folder + "/MarkedIce.physicMaterial";
        internal const string SlipPath = Folder + "/CriticalIce.physicMaterial";

        internal const string FracturePath = Folder + "/Fracture.mat";
        internal static Material Fracture => AssetDatabase.LoadAssetAtPath<Material>(FracturePath);

        internal static void Ensure()
        {
            foreach (var name in new[] { "MarkedIce", "Fracture", "RescueRoute", "CriticalEdge" })
                Check<Material>($"{Folder}/{name}.mat");
            Check<PhysicsMaterial>(GripPath);
            Check<PhysicsMaterial>(SlipPath);
            MagicMenuUtil.EnsureFolder(Folder);
            _ = Colour("MarkedIce", new Color(0.27f, 0.58f, 0.7f));
            if (Fracture == null)
            {
                var shader = Shader.Find("Project3DGP/Lake/Fracture");
                if (shader == null || ShaderUtil.ShaderHasError(shader))
                    throw new InvalidOperationException("[Magic] Let the Lake fracture shader import and check the Console.");
                AssetDatabase.CreateAsset(new Material(shader) { name = "Fracture" }, FracturePath);
                MagicMenuUtil.Log("Created " + FracturePath);
            }
            _ = Colour("CriticalEdge", new Color(1f, 0.49f, 0.04f));
            _ = Colour("RescueRoute", new Color(0.7f, 0.88f, 0.95f));
            Physics(GripPath, 0.2f);
            Physics(SlipPath, 0f);
            AssetDatabase.SaveAssets();
        }

        internal static Material Colour(string name, Color colour = default)
        {
            var path = $"{Folder}/{name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                MagicMenuUtil.Log("Skipped (exists; kept tuning) " + path);
                return existing;
            }
            var shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            if (shader == null)
                throw new InvalidOperationException("[Magic] No supported unlit shader for ice danger materials.");
            var material = new Material(shader) { name = name, color = colour };
            AssetDatabase.CreateAsset(material, path);
            MagicMenuUtil.Log("Created " + path);
            return material;
        }

        static void Physics(string path, float friction)
        {
            if (AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path) != null)
            {
                MagicMenuUtil.Log("Skipped (exists; kept tuning) " + path);
                return;
            }
            var material = new PhysicsMaterial(Path.GetFileNameWithoutExtension(path))
            {
                dynamicFriction = friction,
                staticFriction = friction,
                frictionCombine = PhysicsMaterialCombine.Minimum,
                bounciness = 0f,
                bounceCombine = PhysicsMaterialCombine.Minimum,
            };
            AssetDatabase.CreateAsset(material, path);
            MagicMenuUtil.Log("Created " + path);
        }

        static void Check<T>(string path) where T : UnityEngine.Object
        {
            if ((File.Exists(path) || Directory.Exists(path) || AssetDatabase.LoadMainAssetAtPath(path) != null) &&
                AssetDatabase.LoadAssetAtPath<T>(path) == null)
                throw new InvalidOperationException($"[Magic] {path} exists with a different type; preserved it.");
        }
    }
}
