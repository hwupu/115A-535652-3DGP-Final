using System;
using System.IO;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>Initial L3 snow response configuration; existing tuning is never overwritten.</summary>
    internal static class LakeSnowLandingAssets
    {
        internal const string Folder = "Assets/_Project/Settings/Lake";
        internal const string ConfigPath = Folder + "/SnowLanding.asset";

        internal static void Ensure()
        {
            if ((File.Exists(ConfigPath) || Directory.Exists(ConfigPath) || AssetDatabase.LoadMainAssetAtPath(ConfigPath) != null) &&
                AssetDatabase.LoadAssetAtPath<LakeSnowLandingConfig>(ConfigPath) == null)
                throw new InvalidOperationException("[Magic] Kept incompatible asset at " + ConfigPath + ". Review it before adding snow landing.");
            if (AssetDatabase.LoadAssetAtPath<LakeSnowLandingConfig>(ConfigPath) != null)
            {
                MagicMenuUtil.Log("Kept existing snow-landing tuning: " + ConfigPath);
                return;
            }
            MagicMenuUtil.EnsureFolder(Folder);
            var config = ScriptableObject.CreateInstance<LakeSnowLandingConfig>();
            config.name = "SnowLanding";
            AssetDatabase.CreateAsset(config, ConfigPath);
            AssetDatabase.SaveAssets();
            MagicMenuUtil.Log("Created " + ConfigPath);
        }
    }
}
