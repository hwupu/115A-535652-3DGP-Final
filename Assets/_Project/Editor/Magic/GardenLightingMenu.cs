using Project3DGP.Core.Effects;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Flow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Level > Garden: Add Lighting Effects (#74, PO 2026-12-03): three lighting effects in three regions,
    /// on top of the sun (Form B: >= 3 lighting effects).
    ///   Environment/Lighting/PondShimmer   blue spot light over the pond + LightShimmer (water reflections)
    ///   Environment/Lighting/Fireflies     FX_Fireflies at the cat's corner: glowing dots, a third of them point lights
    ///   (exit)/ExitGlow                    warm point light under the LevelExit (the gate) + ExitGlow: off until the
    ///                                      exit opens, then fades up and pulses
    /// Only what is missing; one Undo step (the prefabs excepted); the scene is marked dirty, not saved.
    /// Move or tune them freely: reruns skip existing objects.
    /// </summary>
    public static class GardenLightingMenu
    {
        const string SceneName = "L1_Garden";
        const string LightingPath = "Environment/Lighting";

        [MenuItem(MagicMenuUtil.Root + "Level/Garden: Add Lighting Effects", priority = MagicMenuUtil.LevelPriority + 28)]
        static void Add()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != SceneName)
            {
                MagicMenuUtil.Log($"Open {SceneName} first.");
                return;
            }
            var lighting = LevelSkeleton.Find(scene, LightingPath);
            if (lighting == null)
            {
                MagicMenuUtil.Log($"Missing {LightingPath}: run Magic > Level > Create Level Scene Skeleton first.");
                return;
            }
            var fireflies = ParticlePrefabs.Fireflies;   // before the Undo group: creating prefabs isn't undone

            Undo.SetCurrentGroupName("Add Garden Lighting Effects");
            var undoGroup = Undo.GetCurrentGroup();
            var added = 0;

            var pond = LevelSkeleton.Find(scene, "Gameplay/InvalidZones/Pond");
            if (lighting.transform.Find("PondShimmer") == null && pond != null)
            {
                var bounds = GardenSplashTrapMenu.PondBounds(pond);
                var go = New("PondShimmer", lighting.transform, bounds.center + Vector3.up * 7f);
                go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);   // straight down
                var light = go.AddComponent<Light>();
                light.type = LightType.Spot;
                light.color = new Color(0.55f, 0.8f, 1f);
                light.intensity = 6f;
                light.range = 14f;
                light.spotAngle = Mathf.Clamp(2f * Mathf.Atan2(Mathf.Max(bounds.extents.x, bounds.extents.z), 7f) * Mathf.Rad2Deg + 10f, 40f, 120f);
                light.innerSpotAngle = light.spotAngle * 0.6f;
                light.shadows = LightShadows.None;
                var shimmer = go.AddComponent<LightShimmer>();
                var so = new SerializedObject(shimmer);
                so.FindProperty("intensityAmount").floatValue = 0.35f;
                so.FindProperty("shimmerColor").colorValue = new Color(0.75f, 1f, 0.95f, 0.6f);
                so.FindProperty("speed").floatValue = 1.2f;
                so.ApplyModifiedPropertiesWithoutUndo();
                MagicMenuUtil.Log($"Added {LightingPath}/PondShimmer (blue spot over the pond)");
                added++;
            }

            var cat = LevelSkeleton.Find(scene, "Gameplay/Hazards/Cat");
            if (lighting.transform.Find("Fireflies") == null && fireflies != null)
            {
                var at = cat != null ? cat.transform.position + Vector3.up * 1f : lighting.transform.position;
                var go = (GameObject)PrefabUtility.InstantiatePrefab(fireflies, scene);
                Undo.RegisterCreatedObjectUndo(go, "Add Fireflies");
                go.name = "Fireflies";
                go.transform.SetParent(lighting.transform, false);
                go.transform.position = at;
                MagicMenuUtil.Log($"Added {LightingPath}/Fireflies at the cat's corner");
                added++;
            }

            var exit = Object.FindAnyObjectByType<LevelExit>(FindObjectsInactive.Include);
            if (exit != null && exit.GetComponentInChildren<ExitGlow>(true) == null)
            {
                var go = New("ExitGlow", exit.transform, exit.transform.position + Vector3.up * 1.5f);
                var light = go.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(1f, 0.82f, 0.45f);
                light.intensity = 5f;
                light.range = 8f;
                light.shadows = LightShadows.None;
                go.AddComponent<ExitGlow>();
                MagicMenuUtil.Log($"Added ExitGlow under {exit.name} (lights up when the exit opens)");
                added++;
            }
            else if (exit == null)
                MagicMenuUtil.Log("No LevelExit in the scene: no exit glow.");

            Undo.CollapseUndoOperations(undoGroup);
            if (added > 0)
                EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log($"Garden lighting: {added} added. Press Play: the pond shimmers, fireflies by the cat, F5 opens the gate and it glows. Then save the scene.");
        }

        static GameObject New(string name, Transform parent, Vector3 position)
        {
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Add " + name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            return go;
        }
    }
}
