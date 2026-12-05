using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>Shared collider presets (#17). Existing assets keep all Inspector tuning (ADR-0011).</summary>
    public static class SurfacePhysicsPresetsMenu
    {
        public const string Folder = "Assets/_Project/Materials/Physics";
        public static readonly string[] Names = { "Grass", "Sand", "Ice", "Wall", "Water" };

        [MenuItem(MagicMenuUtil.Root + "Game/Create Surface Physics Presets", priority = MagicMenuUtil.GamePriority + 30)]
        public static void CreateAll()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                MagicMenuUtil.Log("Stop Play mode before creating surface physics presets.");
                return;
            }
            // Check every destination before creating anything, including when a path holds another asset type.
            foreach (var name in Names)
                CheckExisting(PathFor(name, Folder));
            foreach (var name in Names)
                EnsurePreset(name);
            AssetDatabase.SaveAssets();
            MagicMenuUtil.Log("Surface physics presets ready in " + Folder + ". Assign them to Collider > Material; see docs/surface-physics.md.");
        }

        public static PhysicsMaterial EnsurePreset(string name, string folder = Folder)
        {
            var path = PathFor(name, folder);
            var existing = CheckExisting(path);
            if (existing != null)
            {
                MagicMenuUtil.Log("Skipped (exists; kept tuning) " + path);
                return existing;
            }

            var material = CreateMaterial(name);
            MagicMenuUtil.EnsureFolder(folder);
            AssetDatabase.CreateAsset(material, path);
            MagicMenuUtil.Log("Created " + path);
            return material;
        }

        /// <summary>Initial values only; this factory never changes an existing asset.</summary>
        public static PhysicsMaterial CreateMaterial(string name)
        {
            float dynamicFriction, staticFriction, bounce;
            switch (name)
            {
                case "Grass": dynamicFriction = 0.5f; staticFriction = 0.6f; bounce = 0.05f; break;
                case "Sand": dynamicFriction = 0.8f; staticFriction = 0.9f; bounce = 0f; break;
                case "Ice": dynamicFriction = 0.02f; staticFriction = 0.03f; bounce = 0.05f; break;
                case "Wall": dynamicFriction = 0.3f; staticFriction = 0.4f; bounce = 0.8f; break;
                case "Water": dynamicFriction = 0f; staticFriction = 0f; bounce = 0f; break;
                default: throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown surface preset.");
            }

            // These modes take priority over the ball's Average settings without changing its prefab.
            return new PhysicsMaterial(name)
            {
                dynamicFriction = dynamicFriction,
                staticFriction = staticFriction,
                bounciness = bounce,
                frictionCombine = name == "Ice" || name == "Water"
                    ? PhysicsMaterialCombine.Minimum : PhysicsMaterialCombine.Maximum,
                bounceCombine = name == "Wall" ? PhysicsMaterialCombine.Maximum : PhysicsMaterialCombine.Minimum,
            };
        }

        static string PathFor(string name, string folder)
        {
            if (Array.IndexOf(Names, name) < 0)
                throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown surface preset.");
            return $"{folder}/{name}.physicMaterial";
        }

        static PhysicsMaterial CheckExisting(string path)
        {
            var existing = AssetDatabase.LoadMainAssetAtPath(path);
            if (existing is PhysicsMaterial material)
                return material;
            if (existing != null || File.Exists(path) || Directory.Exists(path))
                throw new InvalidOperationException($"[Magic] {path} exists but is not a PhysicsMaterial. It was preserved.");
            return null;
        }
    }
}
