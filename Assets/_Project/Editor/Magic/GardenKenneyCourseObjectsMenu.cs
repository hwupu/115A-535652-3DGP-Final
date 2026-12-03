using System.Collections.Generic;
using System.Linq;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Levels.Garden;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Level > Garden: Kenney Course Objects (#74, PO 2026-12-03: L1 only, shared prefabs untouched): the last
    /// untextured objects in L1 get Kenney looks. In each L1 instance the placeholder renderers are switched off (the
    /// objects, colliders and scripts stay) and a Kenney prop (Create Kenney Prefabs, no colliders) is fitted into the
    /// placeholder's space as a child named "Kenney…":
    ///   Gate (LevelExit)       arch door-large-open around it, door door-rotate in place of the bars (under Bars, so
    ///                          it disappears when the exit opens); the portal surface gets a purple colormap glow
    ///   Cup                    minigolf flag-red in place of the pin and flag; the hole gets the colormap's dark grey
    ///   XpSeed (each)          coin-gold, spinning with the seed
    ///   Splash trap            button-round facing the tee, in place of the bullseye
    ///   Pond                   water from the colormap's blue gradient
    /// Swatch materials: Materials/Kenney/KenneyWater, KenneyHole, KenneyPortal (the Platformer colormap, one colour
    /// strip each). Only what is missing (an object with a "Kenney…" child is skipped; delete it to redo one);
    /// one Undo step (assets excepted); the scene is marked dirty, not saved.
    /// </summary>
    public static class GardenKenneyCourseObjectsMenu
    {
        const string SceneName = "L1_Garden";
        const string MaterialFolder = "Assets/_Project/Materials/Kenney";
        const string Colormap = "Assets/ThirdParty/Kenney/PlatformerKit/Models/Textures/colormap.png";

        [MenuItem(MagicMenuUtil.Root + "Level/Garden: Kenney Course Objects", priority = MagicMenuUtil.LevelPriority + 30)]
        static void Apply()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != SceneName)
            {
                MagicMenuUtil.Log($"Open {SceneName} first.");
                return;
            }
            KenneyPrefabsMenu.Create();   // only the missing prefabs (the new props)
            var arch = KenneyPrefabsMenu.Load("Platformer", "door-large-open");
            var door = KenneyPrefabsMenu.Load("Platformer", "door-rotate");
            var coin = KenneyPrefabsMenu.Load("Platformer", "coin-gold");
            var button = KenneyPrefabsMenu.Load("Platformer", "button-round");
            var flag = KenneyPrefabsMenu.Load("Minigolf", "flag-red");
            if (arch == null || door == null || coin == null || button == null || flag == null)
            {
                MagicMenuUtil.Log("Kenney props missing: pull the branch (Assets/ThirdParty/Kenney) and run Magic > Prefabs > Create Kenney Prefabs.");
                return;
            }
            // Platformer colormap: 16 strips of 32 px; rows of 128 px from the top (v = 0 at the bottom).
            var water = SwatchMaterial("KenneyWater", new Vector2(0.47f, 0.505f), new Vector2(0.001f, 0.24f), emission: 0f);
            var hole = SwatchMaterial("KenneyHole", new Vector2(0.03f, 0.1f), new Vector2(0.001f, 0.001f), emission: 0f);
            var portal = SwatchMaterial("KenneyPortal", new Vector2(0.72f, 0.505f), new Vector2(0.001f, 0.24f), emission: 1.5f);

            Undo.SetCurrentGroupName("Garden Kenney Course Objects");
            var undoGroup = Undo.GetCurrentGroup();
            var changed = 0;

            var exit = Object.FindAnyObjectByType<LevelExit>(FindObjectsInactive.Include);
            if (exit != null && !HasKenney(exit.transform))
            {
                var visual = exit.transform.Find("Visual");
                var bars = visual != null ? visual.Find("Bars") : null;
                var frame = Parts(visual, "PillarLeft", "PillarRight", "Beam");
                if (visual != null && frame.Count > 0)
                {
                    Fit(arch, visual, "KenneyArch", BoundsOf(visual, frame), Quaternion.identity, FitAxes.XY);
                    HideRenderers(frame);
                    changed++;
                }
                if (bars != null)
                {
                    var barParts = bars.GetComponentsInChildren<Renderer>(true).Select(r => r.transform).ToList();
                    if (barParts.Count > 0)
                    {
                        Fit(door, bars, "KenneyDoor", BoundsOf(bars, barParts), Quaternion.identity, FitAxes.XY);
                        HideRenderers(barParts);
                        changed++;
                    }
                }
                var surface = visual != null ? visual.Find("PortalSurface") : null;
                if (surface != null)
                    changed += SetMaterial(surface, portal);
                MagicMenuUtil.Log($"Gate {exit.name}: Kenney arch and door");
            }

            var cup = Object.FindObjectsByType<Cup>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
            if (cup != null && !HasKenney(cup.transform))
            {
                var visual = cup.transform.Find("Visual");
                var pole = Parts(visual, "Pin", "Flag");
                if (visual != null && pole.Count > 0)
                {
                    var target = BoundsOf(visual, pole);
                    var pin = visual.Find("Pin");
                    if (pin != null)   // stand on the pin's foot, not the middle of pin + cloth
                    {
                        var p = BoundsOf(visual, new List<Transform> { pin });
                        target.center = new Vector3(p.center.x, target.center.y, p.center.z);
                    }
                    Fit(flag, visual, "KenneyFlag", target, Quaternion.identity, FitAxes.Y);
                    HideRenderers(pole);
                    changed++;
                }
                var holePart = visual != null ? visual.Find("Hole") : null;
                if (holePart != null)
                    changed += SetMaterial(holePart, hole);
                MagicMenuUtil.Log($"Cup {cup.name}: Kenney flag");
            }

            foreach (var seed in Object.FindObjectsByType<XpCollectible>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (seed.gameObject.scene != scene || HasKenney(seed.transform))
                    continue;
                var visual = seed.transform.Find("Visual");
                if (visual == null)
                    continue;
                var parts = visual.GetComponentsInChildren<Renderer>(true).Select(r => r.transform).ToList();
                Fit(coin, visual, "KenneyCoin", BoundsOf(visual, parts), Quaternion.identity, FitAxes.Max);
                HideRenderers(parts);
                changed++;
            }

            var trap = Object.FindAnyObjectByType<GardenSplashTrap>(FindObjectsInactive.Include);
            if (trap != null && !HasKenney(trap.transform))
            {
                var visual = trap.transform.Find("Visual");
                var parts = Parts(visual, "Ring", "Bullseye", "BullseyeMet");
                if (visual != null && parts.Count > 0)
                {
                    // The button's top (+Y) turned to face +Z, the way the bullseye faces (the tee).
                    Fit(button, visual, "KenneyButton", BoundsOf(visual, Parts(visual, "Ring")), Quaternion.Euler(90f, 0f, 0f), FitAxes.XY);
                    HideRenderers(parts);
                    changed++;
                    MagicMenuUtil.Log($"Splash trap {trap.name}: Kenney button");
                }
            }

            var pond = LevelSkeleton.Find(scene, "Gameplay/InvalidZones/Pond");
            var waterPart = pond != null ? pond.transform.Find("Visual/Water") : null;
            if (waterPart != null)
                changed += SetMaterial(waterPart, water);

            Undo.CollapseUndoOperations(undoGroup);
            if (changed > 0)
                EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log($"Garden Kenney course objects: {changed} change(s). Check the gate, cup, seeds, trap and pond in the Scene view, then save the scene.");
        }

        enum FitAxes { XY, Y, Max }

        static bool HasKenney(Transform root) =>
            root.GetComponentsInChildren<Transform>(true).Any(t => t.name.StartsWith("Kenney"));

        static List<Transform> Parts(Transform visual, params string[] names)
        {
            var list = new List<Transform>();
            if (visual == null)
                return list;
            foreach (var t in visual.GetComponentsInChildren<Transform>(true))
                if (names.Contains(t.name) && t.TryGetComponent(out Renderer _))
                    list.Add(t);
            return list;
        }

        static Bounds BoundsOf(Transform space, List<Transform> parts)
        {
            Bounds? result = null;
            foreach (var part in parts)
            {
                var b = KenneyPrefabsMenu.LocalBounds(space, part.gameObject);
                if (result == null) result = b;
                else
                {
                    var copy = result.Value;
                    copy.Encapsulate(b);
                    result = copy;
                }
            }
            return result ?? new Bounds(Vector3.zero, Vector3.one);
        }

        // Places the prop under parent, scaled uniformly to the target's size on the chosen axes, centred on it
        // in X/Z, its bottom on the target's bottom.
        static void Fit(GameObject prefab, Transform parent, string name, Bounds target, Quaternion rotation, FitAxes axes)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent.gameObject.scene);
            Undo.RegisterCreatedObjectUndo(go, "Add " + name);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localRotation = rotation;
            go.transform.localScale = Vector3.one;
            var b = KenneyPrefabsMenu.LocalBounds(parent, go);
            float Ratio(float want, float have) => have > 0.0001f ? want / have : 1f;
            var scale = axes switch
            {
                FitAxes.Y => Ratio(target.size.y, b.size.y),
                FitAxes.Max => Ratio(Mathf.Max(target.size.x, target.size.y, target.size.z), Mathf.Max(b.size.x, b.size.y, b.size.z)),
                _ => Mathf.Min(Ratio(target.size.x, b.size.x), Ratio(target.size.y, b.size.y)),
            };
            go.transform.localScale = Vector3.one * scale;
            b = KenneyPrefabsMenu.LocalBounds(parent, go);
            var shift = target.center - b.center;
            shift.y = target.min.y - b.min.y;
            go.transform.localPosition += shift;
        }

        static void HideRenderers(IEnumerable<Transform> parts)
        {
            foreach (var part in parts)
                if (part.TryGetComponent(out Renderer renderer) && renderer.enabled)
                {
                    Undo.RecordObject(renderer, "Hide placeholder");
                    renderer.enabled = false;
                }
        }

        static int SetMaterial(Transform part, Material material)
        {
            if (!part.TryGetComponent(out Renderer renderer) || renderer.sharedMaterial == material)
                return 0;
            Undo.RecordObject(renderer, "Kenney material");
            renderer.sharedMaterial = material;
            MagicMenuUtil.Log($"{part.name}: {material.name}");
            return 1;
        }

        // URP Lit showing one strip of the Kenney colormap (tiny tiling = that colour or gradient only).
        static Material SwatchMaterial(string name, Vector2 offset, Vector2 tiling, float emission)
        {
            var path = $"{MaterialFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
                return material;
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Colormap);
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetTexture("_BaseMap", texture);
            material.SetTextureOffset("_BaseMap", offset);
            material.SetTextureScale("_BaseMap", tiling);
            material.SetFloat("_Smoothness", name == "KenneyWater" ? 0.8f : 0.15f);
            if (emission > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetTexture("_EmissionMap", texture);
                material.SetColor("_EmissionColor", Color.white * emission);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            MagicMenuUtil.EnsureFolder(MaterialFolder);
            AssetDatabase.CreateAsset(material, path);
            MagicMenuUtil.Log("Created " + path);
            return material;
        }
    }
}
