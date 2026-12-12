using Project3DGP.Game.Danger;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Levels.Desert;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Level > Desert: Add Sandstorm (#32). Adds the danger-timer sandstorm to L2:
    ///   Gameplay/Hazards/Sandstorm   DesertSandstorm (flow = LevelManager, config = the DangerManager's config)
    ///   UI/SandstormOverlay          canvas below the HUD (sorting order -10) with two full-screen RawImages:
    ///                                Haze (drifting sand) and Edges (vignette); their textures are generated in Play mode.
    /// Only what is missing; one Undo step; the scene is marked dirty, not saved.
    /// Test it in Play mode with the god keys: F2 = Warning, F3 = Critical.
    /// </summary>
    public static class DesertSandstormMenu
    {
        const int OverlaySortingOrder = -10;   // HUD = 0: the HUD and minimap stay on top of the haze

        [MenuItem(DesertMenuUtil.MenuPrefix + "Add Sandstorm", priority = DesertMenuUtil.Priority)]
        static void Add()
        {
            if (DesertMenuUtil.OpenDesertScene() is not { } scene)
                return;

            Undo.SetCurrentGroupName("Add Desert Sandstorm");
            var undoGroup = Undo.GetCurrentGroup();

            var storm = Object.FindAnyObjectByType<DesertSandstorm>(FindObjectsInactive.Include);
            if (storm == null)
            {
                var parent = LevelSkeleton.Find(scene, "Gameplay/Hazards") != null ? "Gameplay/Hazards" : "Gameplay";
                storm = Undo.AddComponent<DesertSandstorm>(DesertMenuUtil.Ensure(scene, parent, "Sandstorm").gameObject);
                MagicMenuUtil.Log("Added DesertSandstorm on " + storm.name);
            }

            var serialized = new SerializedObject(storm);
            DesertMenuUtil.FillIfEmpty(serialized, "flow", Object.FindAnyObjectByType<LevelManager>(FindObjectsInactive.Include));
            DesertMenuUtil.FillIfEmpty(serialized, "config", ConfigOf(Object.FindAnyObjectByType<DangerManager>(FindObjectsInactive.Include)));
            if (!DesertMenuUtil.IsSet(storm, "haze") || !DesertMenuUtil.IsSet(storm, "edges"))
            {
                var overlay = EnsureOverlay(scene);
                DesertMenuUtil.FillIfEmpty(serialized, "haze", Layer(overlay, "Haze"));
                DesertMenuUtil.FillIfEmpty(serialized, "edges", Layer(overlay, "Edges"));
            }
            serialized.ApplyModifiedProperties();

            if (!DesertMenuUtil.IsSet(storm, "config"))
                MagicMenuUtil.Log("No DangerConfig found: the storm ramps by time. Run Magic > Level > Add Level Systems first.");

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log("Sandstorm ready. Play, press F2 (Warning) and F3 (Critical) to see it. Save the scene.");
        }

        static DangerConfig ConfigOf(DangerManager manager) =>
            manager == null ? null : new SerializedObject(manager).FindProperty("config").objectReferenceValue as DangerConfig;

        // The overlay canvas: under the UI root if the scene has one, else at the root.
        static Transform EnsureOverlay(Scene scene)
        {
            var existing = LevelSkeleton.Find(scene, "UI/SandstormOverlay") ?? LevelSkeleton.Find(scene, "SandstormOverlay");
            if (existing != null)
                return existing.transform;

            var go = new GameObject("SandstormOverlay", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            var ui = LevelSkeleton.Find(scene, "UI");
            if (ui != null)
                go.transform.SetParent(ui.transform, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;   // also correct when nested under another canvas
            canvas.sortingOrder = OverlaySortingOrder;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            Undo.RegisterCreatedObjectUndo(go, "Add SandstormOverlay");
            MagicMenuUtil.Log("Created the SandstormOverlay canvas (no raycaster: it never blocks clicks)");
            return go.transform;
        }

        // A full-screen RawImage child, transparent and off until the storm starts.
        static RawImage Layer(Transform overlay, string name)
        {
            var existing = overlay.Find(name);
            if (existing != null && existing.TryGetComponent(out RawImage image))
                return image;

            var go = new GameObject(name, typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(overlay, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            image = go.GetComponent<RawImage>();
            image.raycastTarget = false;
            image.color = new Color(1f, 1f, 1f, 0f);
            image.enabled = false;
            Undo.RegisterCreatedObjectUndo(go, "Add " + name);
            return image;
        }
    }
}
