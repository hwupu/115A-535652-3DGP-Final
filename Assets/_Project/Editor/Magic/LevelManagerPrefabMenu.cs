using System.IO;
using Project3DGP.Game.Flow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Create the shared flow prefab. Scene references belong on each level instance.</summary>
    public static class LevelManagerPrefabMenu
    {
        public const string PrefabPath = "Assets/_Project/Prefabs/Shared/LevelManager.prefab";

        [MenuItem(MagicMenuUtil.Root + "Game/Create Level Manager Prefab", priority = MagicMenuUtil.GamePriority + 27)]
        public static GameObject Create()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                MagicMenuUtil.Log("Exit Play mode before creating the LevelManager prefab.");
                return null;
            }
            if (File.Exists(PrefabPath))
            {
                var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
                if (existing == null || existing.GetComponent<LevelManager>() == null)
                {
                    Debug.LogWarning("[Magic] " + PrefabPath + " has no LevelManager. Existing file was left untouched.");
                    return null;
                }
                MagicMenuUtil.Log("Skipped (exists) " + PrefabPath);
                return existing;
            }

            MagicMenuUtil.EnsureFolder(Path.GetDirectoryName(PrefabPath));
            var preview = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = new GameObject("LevelManager");
                SceneManager.MoveGameObjectToScene(root, preview);
                root.AddComponent<LevelManager>();
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                MagicMenuUtil.Log("Created " + PrefabPath + ". Add Level Systems wires its scene references.");
                return prefab;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(preview);
            }
        }
    }
}
