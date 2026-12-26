using System.Collections.Generic;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Copies props and effects out of a level scene into the open showcase scene (#54). The L2 and L3 effects were
    /// authored in their level scenes, not as prefabs, so the recording scenes take them from there. Copies are for the
    /// eyes only: scripts, colliders, physics, NavMesh agents and audio are removed. The level is opened next to the
    /// showcase scene, read, and closed again without saving. Use with "using".
    /// </summary>
    internal sealed class ShowcaseLevelProps : System.IDisposable
    {
        readonly Scene _target, _level;

        /// <summary>The level's sky material.</summary>
        public Material Sky { get; }

        public ShowcaseLevelProps(Scene target, string level)
        {
            _target = target;
            _level = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{level}.unity", OpenSceneMode.Additive);
            SceneManager.SetActiveScene(_level);
            Sky = RenderSettings.skybox;
            SceneManager.SetActiveScene(_target);
        }

        public void Dispose() => EditorSceneManager.CloseScene(_level, true);

        /// <summary>The object at a path from the scene root ("Gameplay/Hazards/Golem"), or null and a log line.</summary>
        public Transform Find(string path)
        {
            var slash = path.IndexOf('/');
            var root = _level.GetRootGameObjects().FirstOrDefault(r => r.name == (slash < 0 ? path : path[..slash]));
            var found = root == null ? null : slash < 0 ? root.transform : root.transform.Find(path[(slash + 1)..]);
            if (found == null)
                MagicMenuUtil.Log($"Missing {path} in {_level.name} (skipped)");
            return found;
        }

        /// <summary>A copy of the object under parent at a world position (its rotation and size stay), or null.</summary>
        public GameObject Copy(string path, Transform parent, Vector3 position)
        {
            var source = Find(path);
            if (source == null)
                return null;
            var copy = Object.Instantiate(source.gameObject);
            SceneManager.MoveGameObjectToScene(copy, _target);
            copy.name = source.name;
            copy.transform.SetParent(parent, false);
            copy.transform.SetPositionAndRotation(position, source.rotation);
            copy.transform.localScale = source.lossyScale;   // the stations are not scaled
            copy.SetActive(true);
            Strip(copy);
            return copy;
        }

        public Material MaterialOf(string path)
        {
            var source = Find(path);
            return source != null && source.TryGetComponent<Renderer>(out var renderer) ? renderer.sharedMaterial : PlaceholderMaterials.Stone;
        }

        /// <summary>The AudioClip in a field of a component in the level, so the showcase always uses the level's own sound.</summary>
        public AudioClip Clip(string path, string component, string field)
        {
            var source = Find(path);
            var owner = source != null ? source.GetComponent(component) : null;
            var clip = owner == null ? null : new UnityEditor.SerializedObject(owner).FindProperty(field)?.objectReferenceValue as AudioClip;
            if (clip == null)
                MagicMenuUtil.Log($"No sound in {_level.name} {path} {component}.{field}");
            return clip;
        }

        static void Strip(GameObject copy)
        {
            // Scripts can require each other: keep trying until none is left (at most a few rounds).
            for (var round = 0; round < 5; round++)
            {
                var scripts = copy.GetComponentsInChildren<MonoBehaviour>(true).Where(s => !IsLightData(s)).ToList();
                if (scripts.Count == 0)
                    break;
                foreach (var script in scripts)
                    if (script != null && !IsRequired(script, scripts))
                        Object.DestroyImmediate(script);
            }
            Remove<NavMeshAgent>(copy);
            Remove<Joint>(copy);
            Remove<Rigidbody>(copy);
            Remove<Collider>(copy);
            Remove<AudioSource>(copy);
            foreach (var icon in copy.GetComponentsInChildren<Transform>(true).Where(t => t.name == "MinimapIcon").ToList())
                if (icon != null) Object.DestroyImmediate(icon.gameObject);
        }

        static bool IsLightData(MonoBehaviour script) => script.GetType().Name == "UniversalAdditionalLightData";

        static bool IsRequired(MonoBehaviour script, IEnumerable<MonoBehaviour> others) =>
            others.Any(other => other != null && other != script && other.gameObject == script.gameObject &&
                other.GetType().GetCustomAttributes(typeof(RequireComponent), true).Cast<RequireComponent>().Any(r =>
                    new[] { r.m_Type0, r.m_Type1, r.m_Type2 }.Any(t => t != null && t.IsInstanceOfType(script))));

        static void Remove<T>(GameObject copy) where T : Component
        {
            foreach (var component in copy.GetComponentsInChildren<T>(true))
                Object.DestroyImmediate(component);
        }
    }
}
