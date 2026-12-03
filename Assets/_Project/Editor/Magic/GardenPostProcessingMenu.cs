using Project3DGP.Game.Effects;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Level > Garden: Add Post-Processing (#74, PO 2026-12-03 "sunny storybook"): scene effects for L1.
    ///   Settings/Volumes/L1_Garden.asset     soft bloom, warm colour grading, light vignette, ACES tonemapping
    ///   Settings/Volumes/DangerPulse.asset   red vignette + red tint (shared: any level can use it)
    ///   Settings/Volumes/SunFlare.asset      procedural lens flare (glow, halo, a few ghosts; no textures)
    ///   Environment/Lighting/Global Volume   the L1 profile
    ///   Environment/Lighting/Danger Volume   DangerPulse at weight 0 + DangerVignette (pulses at Critical)
    ///   Directional Light                    + Lens Flare (SRP) with SunFlare, hidden behind trees (occlusion)
    ///   Main Camera                          Post Processing on
    /// Assets are made once and never overwritten (tune them in the Inspector); scene parts only if missing;
    /// one Undo step (the assets excepted); the scene is marked dirty, not saved.
    /// </summary>
    public static class GardenPostProcessingMenu
    {
        const string SceneName = "L1_Garden";
        const string LightingPath = "Environment/Lighting";
        const string Folder = "Assets/_Project/Settings/Volumes";

        [MenuItem(MagicMenuUtil.Root + "Level/Garden: Add Post-Processing", priority = MagicMenuUtil.LevelPriority + 29)]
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
            var gardenProfile = Profile("L1_Garden", BuildGarden);
            var dangerProfile = Profile("DangerPulse", BuildDanger);
            var flare = Flare();

            Undo.SetCurrentGroupName("Add Garden Post-Processing");
            var undoGroup = Undo.GetCurrentGroup();
            var added = 0;

            if (lighting.transform.Find("Global Volume") == null)
            {
                var volume = NewVolume("Global Volume", lighting.transform, gardenProfile, priority: 0f);
                volume.weight = 1f;
                added++;
            }
            if (lighting.transform.Find("Danger Volume") == null)
            {
                var volume = NewVolume("Danger Volume", lighting.transform, dangerProfile, priority: 1f);
                volume.weight = 0f;
                volume.gameObject.AddComponent<DangerVignette>();
                added++;
            }

            var sun = FindSun();
            if (sun == null)
                MagicMenuUtil.Log("No directional light in the scene: no lens flare.");
            else if (!sun.TryGetComponent(out LensFlareComponentSRP _))
            {
                var component = Undo.AddComponent<LensFlareComponentSRP>(sun.gameObject);
                component.lensFlareData = flare;
                component.intensity = 1f;
                component.useOcclusion = true;   // trees and walls hide the flare
                MagicMenuUtil.Log($"Added Lens Flare (SRP) to {sun.name}");
                added++;
            }

            var camera = FindMainCamera(scene);
            if (camera != null)
            {
                var data = camera.GetUniversalAdditionalCameraData();
                if (!data.renderPostProcessing)
                {
                    Undo.RecordObject(data, "Post Processing On");
                    data.renderPostProcessing = true;
                    MagicMenuUtil.Log($"Turned on Post Processing on {camera.name}");
                    added++;
                }
            }
            else
                MagicMenuUtil.Log("No Main Camera found: turn on Post Processing on the game camera by hand.");

            Undo.CollapseUndoOperations(undoGroup);
            if (added > 0)
                EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log($"Garden post-processing: {added} change(s). Press Play: warm soft look, sun flare; F3 (Critical) pulses red. Then save the scene.");
        }

        static Volume NewVolume(string name, Transform parent, VolumeProfile profile, float priority)
        {
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Add " + name);
            go.transform.SetParent(parent, false);
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = priority;
            volume.sharedProfile = profile;
            MagicMenuUtil.Log($"Added {LightingPath}/{name} ({profile.name})");
            return volume;
        }

        // ---------- assets (made once) ----------

        static VolumeProfile Profile(string name, System.Action<VolumeProfile> build)
        {
            var path = $"{Folder}/{name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (existing != null)
                return existing;
            MagicMenuUtil.EnsureFolder(Folder);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
            build(profile);
            foreach (var component in profile.components)
            {
                component.name = component.GetType().Name;
                AssetDatabase.AddObjectToAsset(component, profile);
            }
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssetIfDirty(profile);
            MagicMenuUtil.Log("Created " + path);
            return profile;
        }

        static void BuildGarden(VolumeProfile profile)
        {
            var bloom = profile.Add<Bloom>();
            bloom.threshold.Override(0.9f);
            bloom.intensity.Override(0.6f);
            bloom.scatter.Override(0.7f);
            var color = profile.Add<ColorAdjustments>();
            color.postExposure.Override(0.25f);   // ACES darkens a little: lift it back
            color.contrast.Override(10f);
            color.saturation.Override(12f);
            color.colorFilter.Override(new Color(1f, 0.97f, 0.9f));   // warm afternoon
            var vignette = profile.Add<Vignette>();
            vignette.intensity.Override(0.2f);
            vignette.smoothness.Override(0.45f);
            var tonemapping = profile.Add<Tonemapping>();
            tonemapping.mode.Override(TonemappingMode.ACES);
        }

        static void BuildDanger(VolumeProfile profile)
        {
            var vignette = profile.Add<Vignette>();
            vignette.color.Override(new Color(0.75f, 0.05f, 0.05f));
            vignette.intensity.Override(0.45f);
            vignette.smoothness.Override(0.5f);
            var color = profile.Add<ColorAdjustments>();
            color.colorFilter.Override(new Color(1f, 0.86f, 0.86f));
        }

        static LensFlareDataSRP Flare()
        {
            var path = $"{Folder}/SunFlare.asset";
            var existing = AssetDatabase.LoadAssetAtPath<LensFlareDataSRP>(path);
            if (existing != null)
                return existing;
            MagicMenuUtil.EnsureFolder(Folder);
            var data = ScriptableObject.CreateInstance<LensFlareDataSRP>();
            data.elements = new[]
            {
                Element(SRPLensFlareType.Circle, 0f, 0.35f, new Color(1f, 0.92f, 0.75f), 0.9f, fallOff: 0.15f),   // the glow
                Element(SRPLensFlareType.Circle, 0f, 1.4f, new Color(1f, 0.85f, 0.6f), 0.18f, fallOff: 1f),      // the halo
                Element(SRPLensFlareType.Polygon, 0.45f, 0.12f, new Color(0.6f, 0.8f, 1f), 0.3f, fallOff: 0.6f),  // ghosts
                Element(SRPLensFlareType.Polygon, 0.85f, 0.22f, new Color(1f, 0.7f, 0.5f), 0.22f, fallOff: 0.7f),
                Element(SRPLensFlareType.Circle, 1.35f, 0.3f, new Color(0.6f, 1f, 0.7f), 0.15f, fallOff: 0.9f),
            };
            AssetDatabase.CreateAsset(data, path);
            MagicMenuUtil.Log("Created " + path);
            return data;
        }

        static LensFlareDataElementSRP Element(SRPLensFlareType type, float position, float size, Color tint, float intensity, float fallOff)
        {
            return new LensFlareDataElementSRP
            {
                flareType = type,
                position = position,
                uniformScale = size,
                tint = tint,
                localIntensity = intensity,
                fallOff = fallOff,
                sideCount = 6,
            };
        }

        static Light FindSun()
        {
            Light best = null;
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                if (light.type == LightType.Directional && (best == null || light.intensity > best.intensity))
                    best = light;
            return best;
        }

        static Camera FindMainCamera(UnityEngine.SceneManagement.Scene scene)
        {
            var tagged = GameObject.FindWithTag("MainCamera");
            if (tagged != null && tagged.scene == scene && tagged.TryGetComponent(out Camera camera))
                return camera;
            return null;
        }
    }
}
