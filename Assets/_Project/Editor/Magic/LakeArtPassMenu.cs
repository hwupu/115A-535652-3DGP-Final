using System.IO;
using System.Linq;
using Project3DGP.Core.Effects;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Flow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    public static class LakeArtPassMenu
    {
        internal const string Lighting = "Environment/Lighting";
        internal const string Gate = "Gameplay/Exit/Gate";
        internal const string CameraPath = "Cameras/Main Camera";
        const string Label = "Apply Lake art pass";

        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Apply Art Pass", priority = MagicMenuUtil.LevelPriority + 58)]
        static void Apply()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            var lighting = LevelSkeleton.Find(scene, Lighting);
            var window = LevelSkeleton.Find(scene, LakeArtMaterials.Window);
            var east = LevelSkeleton.Find(scene, LakeEastSwitchMenu.SwitchPath);
            var exit = LevelSkeleton.Find(scene, Gate)?.GetComponent<LevelExit>();
            var camera = LevelSkeleton.Find(scene, CameraPath)?.GetComponent<UniversalAdditionalCameraData>();
            var sun = LevelSkeleton.Find(scene, Lighting + "/Directional Light")?.GetComponent<Light>();
            if (lighting == null || window == null || east == null || exit == null || camera == null || sun == null ||
                LakeGraniteTextureAssets.Granite == null || LakeSnowTextureAssets.Snow == null)
            {
                MagicMenuUtil.Log("Open the expanded, textured Lake with the east switch, tower, gate, sun and main camera.");
                return;
            }

            MagicMenuUtil.EnsureFolder(LakeArtMaterials.Folder);
            var sky = Sky();
            var profile = Profile();
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(Label);
            var changed = 0;
            try
            {
                changed += LakeArtMaterials.Apply(scene);
                var granite = LakeGraniteTextureAssets.Granite;
                var missing = LakeGraniteTextureMenu.CollectTargets(scene, granite).Where(r => r.sharedMaterial != granite);
                changed += LakeGraniteTextureMenu.ApplyTo(missing, granite);
                var root = lighting.transform;
                if (root.Find("TowerLamp") == null)
                    Lamp(root, "TowerLamp", window.transform.position + Vector3.back * 1.4f,
                        new Color(1f, 0.53f, 0.19f), 17f, 9f);
                if (root.Find("EastShimmer") == null)
                {
                    var spot = Lamp(root, "EastShimmer", east.transform.position + new Vector3(0f, 5f, -2f),
                        new Color(0.15f, 0.95f, 1f), 34f, 12f);
                    spot.type = LightType.Spot;
                    spot.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                    spot.spotAngle = 108f;
                    spot.innerSpotAngle = 56f;
                    spot.gameObject.AddComponent<LightShimmer>();
                }
                if (exit.GetComponentInChildren<ExitGlow>(true) == null && exit.transform.Find("ExitGlow") == null)
                    Lamp(exit.transform, "ExitGlow", exit.transform.position + new Vector3(0f, 1.6f, -0.8f),
                        new Color(0.72f, 0.52f, 1f), 15f, 8f).gameObject.AddComponent<ExitGlow>();

                // The volume marks the initial setup. Reruns preserve deliberate fog, camera and lighting edits.
                if (root.Find("Lake Twilight") == null)
                {
                    var volume = Child(root, "Lake Twilight").AddComponent<Volume>();
                    volume.isGlobal = true;
                    volume.sharedProfile = profile;
                    if (!camera.renderPostProcessing)
                    {
                        Undo.RecordObject(camera, Label);
                        camera.renderPostProcessing = true;
                    }
                    if (RenderSettings.skybox == null ||
                        AssetDatabase.GetAssetPath(RenderSettings.skybox) == "Resources/unity_builtin_extra")
                    {
                        // RenderSettings is a scene-owned singleton. Capture it alongside the hierarchy for Undo.
                        Undo.RegisterCompleteObjectUndo(Resources.FindObjectsOfTypeAll<RenderSettings>(), Label);
                        RenderSettings.skybox = sky;
                        if (!RenderSettings.fog)
                        {
                            RenderSettings.fogMode = FogMode.Linear;
                            RenderSettings.fogColor = new Color(0.44f, 0.62f, 0.82f);
                            RenderSettings.fogStartDistance = 18f;
                            RenderSettings.fogEndDistance = 95f;
                            RenderSettings.fog = true;
                        }
                        if (RenderSettings.ambientMode == AmbientMode.Skybox)
                        {
                            RenderSettings.ambientMode = AmbientMode.Trilight;
                            RenderSettings.ambientSkyColor = new Color(0.47f, 0.61f, 0.85f);
                            RenderSettings.ambientEquatorColor = new Color(0.35f, 0.43f, 0.62f);
                            RenderSettings.ambientGroundColor = new Color(0.22f, 0.31f, 0.46f);
                        }
                    }
                    if (sun.type == LightType.Directional && sun.intensity == 1f && sun.color == new Color32(255, 244, 214, 255))
                    {
                        Undo.RecordObject(sun, Label);
                        sun.color = new Color(0.65f, 0.79f, 1f);
                        sun.intensity = 0.65f;
                    }
                }
                if (changed > 0) EditorSceneManager.MarkSceneDirty(scene);
                MagicMenuUtil.Log($"Lake art pass: {changed} scene changes. Kept existing assets and custom overrides. " +
                                  "Validate the art pass and review before saving.");
            }
            finally { Undo.CollapseUndoOperations(group); }

            GameObject Child(Transform parent, string name)
            {
                var go = new GameObject(name);
                go.transform.SetParent(parent, false);
                Undo.RegisterCreatedObjectUndo(go, Label);
                changed++;
                MagicMenuUtil.Log("Added " + name);
                return go;
            }

            Light Lamp(Transform parent, string name, Vector3 position, Color color, float intensity, float range)
            {
                var go = Child(parent, name);
                go.transform.position = position;
                var light = go.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = color;
                light.intensity = intensity;
                light.range = range;
                light.shadows = LightShadows.None;
                return light;
            }
        }

        static Material Sky()
        {
            const string path = LakeArtMaterials.Folder + "/Twilight.mat";
            if (File.Exists(path)) return LakeArtMaterials.Require<Material>(path);
            var shader = LakeArtMaterials.Require<Shader>(LakeArtMaterials.Folder + "/Twilight.shader");
            var sky = new Material(shader);
            AssetDatabase.CreateAsset(sky, path);
            MagicMenuUtil.Log("Created " + path);
            return sky;
        }

        static VolumeProfile Profile()
        {
            const string path = "Assets/_Project/Settings/Volumes/L3_Lake.asset";
            if (File.Exists(path)) return LakeArtMaterials.Require<VolumeProfile>(path);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var bloom = profile.Add<Bloom>();
            bloom.threshold.Override(0.95f);
            bloom.intensity.Override(0.35f);
            bloom.scatter.Override(0.64f);
            var color = profile.Add<ColorAdjustments>();
            color.contrast.Override(6f);
            color.saturation.Override(5f);
            profile.Add<Tonemapping>().mode.Override(TonemappingMode.Neutral);
            AssetDatabase.CreateAsset(profile, path);
            foreach (var part in profile.components)
            {
                part.name = part.GetType().Name;
                AssetDatabase.AddObjectToAsset(part, profile);
            }
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssetIfDirty(profile);
            MagicMenuUtil.Log("Created " + path);
            return profile;
        }
    }
}
