using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    // Scene overrides only. Match the known source material AND location, including both lever states.
    internal static class LakeArtMaterials
    {
        internal const string Folder = "Assets/_Project/Materials/LakeArt";
        internal const string Window = LakeGreyboxMenu.PropsPath + "/RescueTower/RescueWindow";
        const string Cup = "Gameplay/Goal/Cup";
        const string Placeholder = "Assets/_Project/Materials/Placeholder/";
        const string Greybox = LakeGreyboxMaterials.Folder + "/";

        internal static int Apply(Scene scene)
        {
            var changed = 0;
            var gold = Frost("Amber", new Color(1f, 0.62f, 0.08f), 0.45f);
            var steel = Frost("Steel", new Color(0.45f, 0.54f, 0.65f), 0f);
            var red = Frost("LeverRed", new Color(1f, 0.14f, 0.09f), 0.38f);
            var green = Frost("LeverGreen", new Color(0.22f, 1f, 0.42f), 0.38f);
            Replace(LakeGreyboxMenu.BoundaryPath + "/BankAimMarker", Greybox + "Marker.mat", gold);
            Replace(Window, Greybox + "Marker.mat", Frost("Lantern", new Color(1f, 0.65f, 0.24f), 3f));
            Replace(Cup, "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Lit.mat",
                Require<Material>("Assets/_Project/Materials/Kenney/KenneyHole.mat"));
            Replace(Cup + "/LakeFlag/Pin", Greybox + "Snow.mat", LakeSnowTextureAssets.Snow);
            Replace(Cup + "/LakeFlag/Flag", Greybox + "Marker.mat", gold);
            foreach (var lever in new[] { LakeGreyboxMenu.SwitchPath, LakeEastSwitchMenu.SwitchPath })
            {
                var handle = lever + "/Visual/Handle/";
                Replace(handle + "Rod", Placeholder + "Wood.mat", steel);
                Replace(handle + "Knob", Placeholder + "Flag.mat", red);
                Replace(handle + "KnobMet", Placeholder + "GoalMet.mat", green);
            }
            const string gate = "Gameplay/Exit/Gate/Visual/";
            Replace(gate + "PortalSurface", Placeholder + "Portal.mat",
                Require<Material>("Assets/_Project/Materials/Kenney/KenneyPortal.mat"));
            var bars = LevelSkeleton.Find(scene, gate + "Bars");
            if (bars != null)
                foreach (Transform bar in bars.transform)
                    if (bar.name == "Bar" || bar.name == "Crossbar")
                        Set(bar.GetComponent<MeshRenderer>(), Placeholder + "Wood.mat", steel);
            // Frame the light and carry the same diamond motif from the pennant to the gate.
            // All trim is render-only and follows the existing prop when the owner moves it.
            var tower = LevelSkeleton.Find(scene, Window)?.transform;
            var flag = LevelSkeleton.Find(scene, Cup + "/LakeFlag/Flag")?.transform;
            var frame = LevelSkeleton.Find(scene, gate + "Beam")?.transform;
            var snow = LakeSnowTextureAssets.Snow;
            Trim(tower, "WindowMullion", new(0, 0, -0.04f), new(0.07f, 1.2f, 0.06f), steel);
            Trim(tower, "WindowCross", new(0, 0.14f, -0.04f), new(0.8f, 0.07f, 0.06f), steel);
            Trim(tower, "SnowSill", new(0, -0.66f, -0.1f), new(1.2f, 0.12f, 0.24f), snow);
            Trim(tower, "SnowHood", new(0, 0.68f, -0.1f), new(1.2f, 0.16f, 0.24f), snow);
            Trim(flag, "Diamond", Vector3.zero, new(0.2f, 0.2f, 0.024f), snow, 45f);
            Trim(frame, "SnowCrown", new(0, 0.32f, 0), new(3.24f, 0.14f, 0.6f), snow);
            Trim(frame, "Keystone", new(0, 0, -0.3f), new(0.45f, 0.45f, 0.17f), steel, 45f);
            Trim(frame, "Diamond", new(0, 0, -0.4f), new(0.27f, 0.27f, 0.07f), gold, 45f);
            return changed;

            void Trim(Transform anchor, string name, Vector3 at, Vector3 size, Material material, float angle = 0)
            {
                if (anchor == null || anchor.parent.Find(name) != null) return;
                var go = new GameObject(name);
                go.transform.SetParent(anchor.parent, false);
                go.transform.localPosition = anchor.localPosition + anchor.localRotation * at;
                go.transform.localScale = size;
                go.transform.localRotation = anchor.localRotation * Quaternion.Euler(0, 0, angle);
                go.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
                go.AddComponent<MeshRenderer>().sharedMaterial = material;
                Undo.RegisterCreatedObjectUndo(go, "Dress " + anchor.name);
                changed++;
            }

            void Replace(string path, string source, Material target) =>
                Set(LevelSkeleton.Find(scene, path)?.GetComponent<MeshRenderer>(), source, target);

            void Set(MeshRenderer renderer, string source, Material target)
            {
                if (renderer == null || target == null || renderer.sharedMaterials.Length != 1 ||
                    AssetDatabase.GetAssetPath(renderer.sharedMaterial) != source) return;
                Undo.RecordObject(renderer, "Texture " + renderer.name);
                renderer.sharedMaterial = target;
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                changed++;
            }
        }

        internal static T Require<T>(string path) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new IOException("[Magic] Missing or incompatible asset at " + path);

        static Material Frost(string name, Color tint, float glow)
        {
            var path = $"{Folder}/{name}.mat";
            if (File.Exists(path)) return Require<Material>(path);
            var texture = Require<Texture2D>(LakeIceTextureAssets.AlbedoPath);
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = tint };
            material.SetTexture("_BaseMap", texture);
            material.SetFloat("_Smoothness", 0.5f);
            if (glow > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetTexture("_EmissionMap", texture);
                material.SetColor("_EmissionColor", tint.linear * glow);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            AssetDatabase.CreateAsset(material, path);
            MagicMenuUtil.Log("Created " + path);
            return material;
        }
    }
}
