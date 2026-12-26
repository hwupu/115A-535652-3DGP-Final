using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Shared helpers for the recording scenes (Magic > Showcase, #54): Scenes/Showcase/SC_*.unity, made for the slide
    /// videos and NOT in Build Settings. Each tool creates its scene if missing (or opens it), adds its setup only if
    /// the scene doesn't have it yet, and saves the scene. A scene that was built before is only rebuilt after the human
    /// agrees in a dialog (ConfirmRebuild); nothing else is reset or deleted (ADR-0011).
    /// </summary>
    internal static class ShowcaseScenes
    {
        public const string Folder = "Assets/_Project/Scenes/Showcase";
        public const int Priority = MagicMenuUtil.GamePriority + 40;

        /// <summary>
        /// Opens Scenes/Showcase/&lt;name&gt;.unity, creating it (camera + light + Kenney day sky) if missing.
        /// Returns false if the user cancelled saving the open scenes.
        /// </summary>
        public static bool Open(string name, out Scene scene)
        {
            scene = default;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                MagicMenuUtil.Log("Stop Play mode first, then run this again.");
                return false;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                MagicMenuUtil.Log("Cancelled: open scenes were not saved.");
                return false;
            }
            var path = $"{Folder}/{name}.unity";
            if (File.Exists(path))
            {
                scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                return true;
            }

            MagicMenuUtil.EnsureFolder(Folder);
            scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var sky = KenneySky.Get("day");
            if (sky != null)
                RenderSettings.skybox = sky;
            EditorSceneManager.SaveScene(scene, path);
            MagicMenuUtil.Log("Created scene " + path + " (not in Build Settings: it's only for recording)");
            return true;
        }

        /// <summary>The root object with this name, or null.</summary>
        public static GameObject FindRoot(Scene scene, string name)
        {
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == name)
                    return root;
            return null;
        }

        /// <summary>
        /// True if the scene has none of these root objects yet, or the human agrees to replace them (then they are gone).
        /// Other objects in the scene stay.
        /// </summary>
        public static bool ConfirmRebuild(Scene scene, string sceneName, params string[] rootNames)
        {
            var old = System.Array.FindAll(System.Array.ConvertAll(rootNames, name => FindRoot(scene, name)), root => root != null);
            if (old.Length == 0)
                return true;
            var list = string.Join(", ", System.Array.ConvertAll(old, root => root.name));
            if (!EditorUtility.DisplayDialog($"Rebuild {sceneName}?",
                    $"{sceneName} is already built. Replace {list} with the current version?\n\n" +
                    "Changes made by hand inside these objects are lost; other objects stay.", "Replace", "Cancel"))
            {
                MagicMenuUtil.Log($"Cancelled: {sceneName} left as it is.");
                return false;
            }
            foreach (var root in old)
                Object.DestroyImmediate(root);
            MagicMenuUtil.Log($"Removed the old {list} from {sceneName}.");
            return true;
        }

        /// <summary>A grass plane of size x size metres, centred at <paramref name="center"/>.</summary>
        public static GameObject Ground(Transform parent, Vector3 center, float size)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);   // 10 m x 10 m at scale 1
            ground.name = "Ground";
            ground.transform.SetParent(parent, false);
            ground.transform.position = center;
            ground.transform.localScale = new Vector3(size / 10f, 1f, size / 10f);
            ground.GetComponent<Renderer>().sharedMaterial = PlaceholderMaterials.Grass;
            return ground;
        }

        /// <summary>Instantiates a prefab (linked) under parent at a world position; null (and a log line) if missing.</summary>
        public static GameObject Place(string prefabPath, Transform parent, Vector3 position, float yaw = 0f)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (asset == null)
            {
                MagicMenuUtil.Log("Missing " + prefabPath + " (skipped)");
                return null;
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            return go;
        }

        /// <summary>World bounds of every renderer under go (a 1 m box at its position if none).</summary>
        public static Bounds WorldBounds(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return new Bounds(go.transform.position, Vector3.one);
            var bounds = renderers[0].bounds;
            foreach (var r in renderers)
                bounds.Encapsulate(r.bounds);
            return bounds;
        }

        public static void Save(Scene scene, string summary)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            MagicMenuUtil.Log(summary);
        }
    }
}
