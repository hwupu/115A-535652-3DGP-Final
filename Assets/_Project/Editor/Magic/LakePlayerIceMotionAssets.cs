using System;
using System.IO;
using Project3DGP.Core.Movement;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>Initial player response profiles. Existing assets keep all balancing values.</summary>
    internal static class LakePlayerIceMotionAssets
    {
        internal const string Folder = "Assets/_Project/Settings/Movement";
        internal const string IcePath = Folder + "/LakeIce.asset";
        internal const string CriticalPath = Folder + "/LakeCriticalIce.asset";

        internal static void Ensure()
        {
            foreach (var path in new[] { IcePath, CriticalPath })
                if ((File.Exists(path) || Directory.Exists(path) || AssetDatabase.LoadMainAssetAtPath(path) != null) &&
                    AssetDatabase.LoadAssetAtPath<CharacterSurfaceProfile>(path) == null)
                    throw new InvalidOperationException("[Magic] Kept incompatible asset at " + path + ". Review it before adding walking physics.");
            MagicMenuUtil.EnsureFolder(Folder);
            Create(IcePath, 8f, 6f);
            Create(CriticalPath, 4f, 3f);
            AssetDatabase.SaveAssets();
        }

        static void Create(string path, float acceleration, float braking)
        {
            if (AssetDatabase.LoadAssetAtPath<CharacterSurfaceProfile>(path) != null)
            {
                MagicMenuUtil.Log("Kept existing player-surface tuning: " + path);
                return;
            }
            var profile = ScriptableObject.CreateInstance<CharacterSurfaceProfile>();
            profile.name = Path.GetFileNameWithoutExtension(path);
            var serialized = new SerializedObject(profile);
            serialized.FindProperty("acceleration").floatValue = acceleration;
            serialized.FindProperty("braking").floatValue = braking;
            serialized.FindProperty("airAcceleration").floatValue = 2f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(profile, path);
            MagicMenuUtil.Log("Created " + path);
        }
    }
}
