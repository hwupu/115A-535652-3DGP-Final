using System.IO;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>Original, primitive-only Lake materials. Existing assets keep their Inspector settings.</summary>
    internal static class LakeGreyboxMaterials
    {
        internal const string Folder = "Assets/_Project/Materials/LakeGreybox";
        internal const string IcePath = Folder + "/IceSurface.physicsMaterial";
        internal const string BankPath = Folder + "/BankWall.physicsMaterial";

        internal static Material Ice => Colour("Ice", new Color(0.55f, 0.8f, 0.9f));
        internal static Material Snow => Colour("Snow", new Color(0.9f, 0.95f, 1f));
        internal static Material Wall => Colour("Wall", new Color(0.25f, 0.5f, 0.65f));
        internal static Material Stone => Colour("Tower", new Color(0.4f, 0.45f, 0.55f));
        internal static Material Marker => Colour("Marker", new Color(1f, 0.65f, 0.15f));

        internal static void Ensure()
        {
            // Preflight every path before touching the scene. Never replace a file of another type.
            foreach (var name in new[] { "Ice", "Snow", "Wall", "Tower", "Marker" })
                CheckType<Material>($"{Folder}/{name}.mat");
            CheckType<PhysicsMaterial>(IcePath);
            CheckType<PhysicsMaterial>(BankPath);

            _ = Ice; _ = Snow; _ = Wall; _ = Stone; _ = Marker;
            Physics(IcePath, false);
            Physics(BankPath, true);
            AssetDatabase.SaveAssets();
        }

        static Material Colour(string name, Color colour)
        {
            var path = $"{Folder}/{name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
                return existing;

            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader == null)
                throw new System.InvalidOperationException("[Magic] No supported shader for Lake greybox materials.");
            MagicMenuUtil.EnsureFolder(Folder);
            var material = new Material(shader) { name = name, color = colour };
            AssetDatabase.CreateAsset(material, path);
            MagicMenuUtil.Log("Created " + path);
            return material;
        }

        static void Physics(string path, bool bank)
        {
            if (AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path) != null)
                return;

            var material = new PhysicsMaterial(bank ? "BankWall" : "IceSurface")
            {
                dynamicFriction = bank ? 0f : 0.02f,
                staticFriction = bank ? 0f : 0.02f,
                frictionCombine = PhysicsMaterialCombine.Minimum,
                bounciness = bank ? 1f : 0f,
                bounceCombine = bank ? PhysicsMaterialCombine.Maximum : PhysicsMaterialCombine.Minimum,
            };
            AssetDatabase.CreateAsset(material, path);
            MagicMenuUtil.Log("Created " + path);
        }

        static void CheckType<T>(string path) where T : Object
        {
            if (File.Exists(path) && AssetDatabase.LoadAssetAtPath<T>(path) == null)
                throw new System.InvalidOperationException($"[Magic] {path} exists but is not a {typeof(T).Name}. It was preserved.");
        }
    }
}
