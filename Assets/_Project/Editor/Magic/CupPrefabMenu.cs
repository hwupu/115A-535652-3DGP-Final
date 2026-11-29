using System.IO;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Creates the cup or adds its missing Cup component, preserving existing art and collider tuning.</summary>
    public static class CupPrefabMenu
    {
        public const string PrefabPath = "Assets/_Project/Prefabs/Course/Cup.prefab";

        [MenuItem(MagicMenuUtil.Root + "Game/Create Cup Prefab", priority = MagicMenuUtil.GamePriority + 25)]
        public static GameObject Create()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                MagicMenuUtil.Log("Exit Play mode before creating the Cup prefab.");
                return null;
            }

            if (File.Exists(PrefabPath))
            {
                var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
                if (existing == null)
                {
                    MagicMenuUtil.Log("Cannot load " + PrefabPath + ". Existing file was left untouched.");
                    return null;
                }
                if (existing.GetComponent<Cup>() != null)
                {
                    MagicMenuUtil.Log("Skipped (Cup exists) " + PrefabPath);
                    WarnIfNoTrigger(existing);
                    return existing;
                }

                var contents = PrefabUtility.LoadPrefabContents(PrefabPath);
                try
                {
                    if (!HasTrigger(contents))
                    {
                        WarnIfNoTrigger(contents);
                        return null;
                    }
                    contents.AddComponent<Cup>();
                    var prefab = PrefabUtility.SaveAsPrefabAsset(contents, PrefabPath);
                    MagicMenuUtil.Log("Added Cup to " + PrefabPath + "; existing visuals, colliders and transforms preserved.");
                    return prefab;
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(contents);
                }
            }

            MagicMenuUtil.EnsureFolder(Path.GetDirectoryName(PrefabPath));
            var preview = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = new GameObject("Cup");
                SceneManager.MoveGameObjectToScene(root, preview);
                var visual = new GameObject("Visual").transform;
                visual.SetParent(root.transform, false);
                PlaceholderPrefabsMenu.Part(visual, PrimitiveType.Cylinder, "Hole", new Vector3(0f, 0.005f, 0f),
                    new Vector3(0.5f, 0.005f, 0.5f), PlaceholderMaterials.Hole);
                PlaceholderPrefabsMenu.Part(visual, PrimitiveType.Cylinder, "Pin", new Vector3(0f, 1.25f, 0f),
                    new Vector3(0.04f, 1.25f, 0.04f), PlaceholderMaterials.White);
                PlaceholderPrefabsMenu.Part(visual, PrimitiveType.Cube, "Flag", new Vector3(0.4f, 2.25f, 0f),
                    new Vector3(0.8f, 0.5f, 0.02f), PlaceholderMaterials.Flag);
                var trigger = root.AddComponent<BoxCollider>();
                trigger.size = new Vector3(0.5f, 0.2f, 0.5f);
                trigger.isTrigger = true;
                var pin = root.AddComponent<CapsuleCollider>();
                pin.center = new Vector3(0f, 1.25f, 0f);
                pin.radius = 0.04f;
                pin.height = 2.5f;
                root.AddComponent<Cup>();
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                MagicMenuUtil.Log("Created " + PrefabPath + " (Cup, hole trigger and flag).");
                return prefab;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(preview);
            }
        }

        internal static bool HasTrigger(GameObject go)
        {
            foreach (var collider in go.GetComponents<Collider>())
                if (collider.enabled && collider.isTrigger)
                    return true;
            return false;
        }

        internal static void WarnIfNoTrigger(GameObject go)
        {
            if (!HasTrigger(go))
                Debug.LogWarning("[Magic] " + go.name + " needs an enabled trigger Collider on its Cup object. " +
                                 "Existing colliders were preserved; inspect the hole trigger before playing.", go);
        }
    }
}
