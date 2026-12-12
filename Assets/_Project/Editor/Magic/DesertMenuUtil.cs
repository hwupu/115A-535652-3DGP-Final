using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Shared helpers of the L2 Windy Desert Magic tools (Magic > Level > Desert: ...). Like every Magic tool they
    /// only fill what is missing: an assigned reference is never replaced.
    /// </summary>
    internal static class DesertMenuUtil
    {
        public const string SceneName = "L2_Desert";
        public const string MenuPrefix = MagicMenuUtil.Root + "Level/Desert: ";
        public const int Priority = MagicMenuUtil.LevelPriority + 60;

        /// <summary>The open L2 scene, or null (and a hint in the Console) when another scene is open.</summary>
        public static Scene? OpenDesertScene()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name == SceneName)
                return scene;
            MagicMenuUtil.Log($"Open {SceneName} first (this is an L2 tool).");
            return null;
        }

        /// <summary>Assigns a serialized reference only if it is empty. Returns true when it filled it.</summary>
        public static bool FillIfEmpty(SerializedObject target, string field, Object value)
        {
            var property = target.FindProperty(field);
            if (property == null || property.objectReferenceValue != null || value == null)
                return false;
            property.objectReferenceValue = value;
            MagicMenuUtil.Log($"{target.targetObject.name}: {field} = {value.name}");
            return true;
        }

        /// <summary>True when the serialized reference is assigned (or the array has at least one element).</summary>
        public static bool IsSet(Object component, string field)
        {
            var property = new SerializedObject(component).FindProperty(field);
            if (property == null)
                return false;
            return property.isArray ? property.arraySize > 0 : property.objectReferenceValue != null;
        }

        /// <summary>The child with this name anywhere under the parent (depth first), or null.</summary>
        public static Transform FindDeep(Transform parent, string name)
        {
            foreach (Transform child in parent)
            {
                if (child.name == name)
                    return child;
                var found = FindDeep(child, name);
                if (found != null)
                    return found;
            }
            return null;
        }

        /// <summary>The object at this scene path, created empty (with Undo) under its parent if missing.</summary>
        public static Transform Ensure(Scene scene, string parentPath, string name)
        {
            var existing = LevelSkeleton.Find(scene, parentPath + "/" + name);
            if (existing != null)
                return existing.transform;
            var parent = LevelSkeleton.Find(scene, parentPath);
            var go = new GameObject(name);
            if (parent != null)
                go.transform.SetParent(parent.transform, false);
            Undo.RegisterCreatedObjectUndo(go, "Add " + name);
            MagicMenuUtil.Log($"Created {parentPath}/{name}");
            return go.transform;
        }
    }
}
