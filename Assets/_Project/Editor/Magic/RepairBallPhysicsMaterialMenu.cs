using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>Explicitly requested import repair (#17): move the legacy asset without changing its GUID or tuning.</summary>
    public static class RepairBallPhysicsMaterialMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Game/Repair Ball Physics Material Import", priority = MagicMenuUtil.GamePriority + 29)]
        public static void Repair()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                MagicMenuUtil.Log("Stop Play mode before repairing the ball physics material import.");
                return;
            }
            RepairAtPaths(GolfBallPrefabMenu.LegacyMaterialPath, GolfBallPrefabMenu.MaterialPath);
        }

        /// <summary>Separate paths allow tests to exercise the real Unity importer using only scratch assets.</summary>
        public static PhysicsMaterial RepairAtPaths(string legacyPath, string correctedPath)
        {
            if (!File.Exists(legacyPath))
            {
                var repaired = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(correctedPath);
                if (repaired != null)
                {
                    MagicMenuUtil.Log("Skipped (already repaired) " + correctedPath);
                    return repaired;
                }
                throw new InvalidOperationException("[Magic] No legacy ball material to repair at " + legacyPath);
            }
            if (File.Exists(correctedPath) || File.Exists(correctedPath + ".meta") || Directory.Exists(correctedPath) ||
                AssetDatabase.LoadMainAssetAtPath(correctedPath) != null)
                throw new InvalidOperationException($"[Magic] {correctedPath} already exists. Both files were preserved; resolve the conflict manually.");

            // Reject unrelated files before moving anything. The YAML is moved byte-for-byte, never rewritten here.
            var contents = File.ReadAllText(legacyPath);
            if (!contents.Contains("--- !u!134 &") ||
                (!contents.Contains("\nPhysicsMaterial:") && !contents.Contains("\nPhysicMaterial:")))
                throw new InvalidOperationException("[Magic] The legacy file is not a serialized physics material. It was preserved.");
            var guid = AssetDatabase.AssetPathToGUID(legacyPath);
            if (string.IsNullOrEmpty(guid))
                throw new InvalidOperationException("[Magic] Import the legacy file before repairing it so its existing GUID can be preserved.");

            var error = AssetDatabase.MoveAsset(legacyPath, correctedPath);
            if (!string.IsNullOrEmpty(error))
                throw new InvalidOperationException("[Magic] Ball material move failed: " + error);
            AssetDatabase.ImportAsset(correctedPath, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(correctedPath);
            if (material == null || AssetDatabase.AssetPathToGUID(correctedPath) != guid)
                throw new InvalidOperationException("[Magic] Ball material import repair needs inspection at " + correctedPath + ". No asset was deleted.");
            MagicMenuUtil.Log("Repaired " + correctedPath + "; kept GUID " + guid + " and serialized tuning. Existing prefab references resolve through that GUID.");
            return material;
        }
    }
}
