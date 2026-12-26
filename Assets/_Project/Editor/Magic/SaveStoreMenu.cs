using Project3DGP.Game.Session;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    public static class SaveStoreMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Game/Add Save Store", priority = MagicMenuUtil.GamePriority + 16)]
        static void Add()
        {
            if (GameSessionMenu.CreatePrefab() == null)
                return;

            const string path = GameSessionMenu.PrefabPath;
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                if (root.GetComponent<ISaveStore>() != null)
                {
                    MagicMenuUtil.Log($"Skipped (existing save store) {path}");
                    return;
                }
                root.AddComponent<JsonSaveStore>();
                PrefabUtility.SaveAsPrefabAsset(root, path, out var saved);
                if (saved)
                    MagicMenuUtil.Log($"Added JsonSaveStore to {path}. Pause to save, then use Continue on the main menu.");
                else
                    Debug.LogError($"[Magic] Could not save {path}.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }
}
