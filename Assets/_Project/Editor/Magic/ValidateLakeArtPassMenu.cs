using System.Collections.Generic;
using System.Linq;
using Project3DGP.Core.Effects;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    public static class ValidateLakeArtPassMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Validate Art Pass", priority = MagicMenuUtil.LevelPriority + 59)]
        static void Validate()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            var issues = Check(scene);
            if (issues.Count == 0)
                MagicMenuUtil.Log("Lake art checks OK. Review the tower, east lever and open exit in Play Mode.");
            else Debug.LogWarning("[Magic] Lake art needs attention:\n- " + string.Join("\n- ", issues));
        }

        internal static List<string> Check(Scene scene)
        {
            var issues = new List<string>();
            var environment = LevelSkeleton.Find(scene, "Environment");
            var proxy = LevelSkeleton.Find(scene, LakeGreyboxMenu.GuardianPath);
            var layer = LevelMinimap.Layer;
            var count = 0;
            // Include the alternate switch states and open portal. Exclude UI icons and retired blockout parts.
            foreach (var renderer in LakePlayableSetupMenu.InScene<Renderer>(scene))
            {
                if (renderer is not MeshRenderer && renderer is not SkinnedMeshRenderer) continue;
                if (renderer.gameObject.layer == layer || renderer.transform.root.name == "UI") continue;
                if (proxy != null && renderer.transform.parent == proxy.transform && !renderer.gameObject.activeSelf &&
                    (renderer.name == "Head" || renderer.name == "Body")) continue;
                var mesh = renderer is SkinnedMeshRenderer skin ? skin.sharedMesh : renderer.GetComponent<MeshFilter>()?.sharedMesh;
                var materials = renderer.sharedMaterials;
                if (mesh == null || mesh.vertexCount == 0 || materials.Length == 0)
                {
                    issues.Add(renderer.name + " needs geometry and a material.");
                    continue;
                }
                // The plunge surface generates its own animated texture in world space.
                if (materials.Length == 1 && materials[0] != null && materials[0].shader.name == "Project3DGP/Lake/Meltwater") continue;
                if (!mesh.HasVertexAttribute(VertexAttribute.TexCoord0) || materials.Any(m => m == null || m.mainTexture == null))
                    issues.Add(renderer.name + " needs UVs and a mapped surface.");
                if (environment != null && renderer.transform.IsChildOf(environment.transform) &&
                    renderer.enabled && renderer.gameObject.activeInHierarchy) count++;
            }
            MagicMenuUtil.Log($"Lake art: {count} active environment meshes, excluding gameplay, UI, managers and particles.");
            if (count < 100) issues.Add("Fewer than 100 active environment meshes.");
            if (proxy == null || !proxy.TryGetComponent<LakeIceGolem>(out var golem) || !golem.isActiveAndEnabled ||
                golem.GetComponentInChildren<SkinnedMeshRenderer>() == null) issues.Add("Missing active ice golem.");
            const string root = LakeArtPassMenu.Lighting + "/";
            var sun = Lamp(root + "Directional Light", LightType.Directional);
            if (sun != null && sun.shadows == LightShadows.None) issues.Add("Directional shadows are off.");
            Lamp(root + "TowerLamp", LightType.Point);
            var east = Lamp(root + "EastShimmer", LightType.Spot);
            if (east != null && east.GetComponent<LightShimmer>() == null) issues.Add("Missing east shimmer.");
            var gate = Lamp(LakeArtPassMenu.Gate + "/ExitGlow", LightType.Point);
            if (gate != null && gate.GetComponent<ExitGlow>() == null) issues.Add("Missing exit response.");
            var volume = LevelSkeleton.Find(scene, root + "Lake Twilight")?.GetComponent<Volume>();
            var camera = LevelSkeleton.Find(scene, LakeArtPassMenu.CameraPath)?.GetComponent<UniversalAdditionalCameraData>();
            if (volume == null || !volume.isActiveAndEnabled || !volume.isGlobal || volume.weight <= 0 ||
                volume.sharedProfile == null || !volume.sharedProfile.TryGet<Bloom>(out var bloom) || !bloom.active ||
                !bloom.IsActive() || camera == null || !camera.renderPostProcessing)
                issues.Add("Check Lake Twilight, bloom and game camera post-processing.");
            // RenderSettings always refers to the active scene, never an Edit Mode preview.
            if (scene == SceneManager.GetActiveScene() && (!RenderSettings.fog || RenderSettings.skybox == null ||
                RenderSettings.skybox.shader.name != "Project3DGP/Lake/Twilight"))
                issues.Add("Check the twilight sky and fog.");
            return issues;

            Light Lamp(string path, LightType type)
            {
                var light = LevelSkeleton.Find(scene, path)?.GetComponent<Light>();
                if (light == null || !light.isActiveAndEnabled || light.type != type || light.intensity <= 0)
                    issues.Add("Check " + path + ".");
                return light;
            }
        }
    }
}
