using System.IO;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Create the shared stroke counter; LevelManager (#27) connects shots to CountStroke.</summary>
    public static class ScoreKeeperPrefabMenu
    {
        public const string PrefabPath = "Assets/_Project/Prefabs/Shared/ScoreKeeper.prefab";

        [MenuItem(MagicMenuUtil.Root + "Game/Create Score Keeper Prefab", priority = MagicMenuUtil.GamePriority + 26)]
        public static GameObject Create()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                MagicMenuUtil.Log("Exit Play mode before creating the ScoreKeeper prefab.");
                return null;
            }
            if (File.Exists(PrefabPath))
            {
                MagicMenuUtil.Log("Skipped (exists) " + PrefabPath);
                var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
                if (existing == null || existing.GetComponent<ScoreKeeper>() == null)
                {
                    Debug.LogWarning("[Magic] " + PrefabPath + " has no ScoreKeeper. Existing file was left untouched.");
                    return null;
                }
                return existing;
            }

            MagicMenuUtil.EnsureFolder(Path.GetDirectoryName(PrefabPath));
            var preview = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = new GameObject("ScoreKeeper");
                SceneManager.MoveGameObjectToScene(root, preview);
                root.AddComponent<ScoreKeeper>();
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                MagicMenuUtil.Log("Created " + PrefabPath + ". LevelManager (#27) connects ShotTaken to CountStroke.");
                return prefab;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(preview);
            }
        }
    }
}
