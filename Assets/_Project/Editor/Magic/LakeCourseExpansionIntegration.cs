using System.Collections.Generic;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Connect only newly authored expansion content to the existing Lake physics, textures and weather.</summary>
    public static class LakeCourseExpansionIntegration
    {
        internal const string NorthSnow = "FX_LakeSnowfall_North";
        internal const string NorthGust = "FX_LakeIceGusts_North";

        public static int Apply(Scene scene)
        {
            var layouts = LakePlayableSetupMenu.InScene<LakeCourseExpansion>(scene);
            if (layouts.Count != 1) return 0;
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Connect Expanded Frozen Lake");
            var changes = 0;
            try
            {
                changes += BindPhysics(scene, layouts[0],
                    AssetDatabase.LoadAssetAtPath<CharacterSurfaceProfile>(LakePlayerIceMotionAssets.IcePath),
                    AssetDatabase.LoadAssetAtPath<CharacterSurfaceProfile>(LakePlayerIceMotionAssets.CriticalPath),
                    LakePlayerIceMotionMenu.CriticalMaterial(scene));
                changes += LakeDangerVisuals.Build(scene);
                changes += ProjectTextures(scene);
                changes += AddWeather(scene);
                if (changes > 0 && !EditorSceneManager.IsPreviewScene(scene)) EditorSceneManager.MarkSceneDirty(scene);
                MagicMenuUtil.Log($"Lake expansion integration: {changes} change(s); existing surface entries and weather tuning preserved.");
            }
            finally { Undo.CollapseUndoOperations(group); }
            return changes;
        }

        internal static int BindPhysics(Scene scene, LakeCourseExpansion layout, CharacterSurfaceProfile ice,
            CharacterSurfaceProfile critical, PhysicsMaterial criticalMaterial)
        {
            var changes = 0;
            var motions = LakePlayableSetupMenu.InScene<LakePlayerIceMotion>(scene);
            if (motions.Count == 1 && ice != null && critical != null && criticalMaterial != null)
            {
                var motion = motions[0];
                Undo.RegisterCompleteObjectUndo(motion, "Append Expanded Ice Surfaces");
                var serialized = new SerializedObject(motion);
                var surfaces = serialized.FindProperty("surfaces");
                foreach (var surface in AllIce(layout))
                {
                    if (surface == null || HasSurface(surfaces, surface)) continue;
                    var slot = surfaces.GetArrayElementAtIndex(surfaces.arraySize++);
                    var isCritical = Contains(layout.CriticalSurfaces, surface);
                    slot.FindPropertyRelative("surface").objectReferenceValue = surface;
                    slot.FindPropertyRelative("profile").objectReferenceValue = ice;
                    slot.FindPropertyRelative("overrideMaterial").objectReferenceValue = isCritical ? criticalMaterial : null;
                    slot.FindPropertyRelative("overrideProfile").objectReferenceValue = isCritical ? critical : null;
                    changes++;
                }
                serialized.ApplyModifiedProperties();
                PrefabUtility.RecordPrefabInstancePropertyModifications(motion);
            }
            else MagicMenuUtil.Log("Expansion ice bindings need the Lake player-motion component and its existing profiles. Run Build Playable Level.");
            var snow = LakePlayableSetupMenu.InScene<LakeBallSnow>(scene);
            if (snow.Count == 1) changes += Append(snow[0], "snowSurfaces", layout.SnowSurfaces);
            else MagicMenuUtil.Log("Expansion snow catches need LakeBallSnow. Run Build Playable Level.");
            var dangers = LakePlayableSetupMenu.InScene<LakeIceDanger>(scene);
            if (dangers.Count == 1) changes += Append(dangers[0], "slipperySurfaces", layout.CriticalSurfaces);
            else MagicMenuUtil.Log("Expansion Critical patches need LakeIceDanger. Run Build Playable Level.");
            return changes;
        }

        static bool HasSurface(SerializedProperty entries, Collider surface)
        {
            for (var i = 0; i < entries.arraySize; i++)
                if (entries.GetArrayElementAtIndex(i).FindPropertyRelative("surface").objectReferenceValue == surface) return true;
            return false;
        }

        internal static int Append(Object owner, string field, IReadOnlyList<Component> added)
        {
            var changes = 0;
            Undo.RegisterCompleteObjectUndo(owner, "Append Expanded " + field);
            var serialized = new SerializedObject(owner);
            var entries = serialized.FindProperty(field);
            foreach (var surface in added)
            {
                if (surface == null) continue;
                var found = false;
                for (var i = 0; i < entries.arraySize; i++)
                    if (entries.GetArrayElementAtIndex(i).objectReferenceValue == surface) { found = true; break; }
                if (found) continue;
                entries.GetArrayElementAtIndex(entries.arraySize++).objectReferenceValue = surface;
                changes++;
            }
            serialized.ApplyModifiedProperties();
            PrefabUtility.RecordPrefabInstancePropertyModifications(owner);
            return changes;
        }

        internal static bool Contains(IReadOnlyList<Collider> entries, Collider value)
        {
            foreach (var entry in entries) if (entry == value) return true;
            return false;
        }

        internal static List<Collider> AllIce(LakeCourseExpansion layout)
        {
            var result = new List<Collider>();
            foreach (var group in new[] { layout.IceSurfaces, layout.CriticalSurfaces })
                foreach (var surface in group)
                    if (surface != null && !result.Contains(surface)) result.Add(surface);
            return result;
        }

        static int ProjectTextures(Scene scene)
        {
            var changes = 0;
            var renderers = new List<MeshRenderer>();
            foreach (var path in new[] { LakeCourseExpansionMenu.CoursePath, LakeCourseExpansionMenu.BoundaryPath, LakeCourseExpansionMenu.PropsPath })
            {
                var root = LevelSkeleton.Find(scene, path);
                if (root == null) continue;
                renderers.AddRange(root.GetComponentsInChildren<MeshRenderer>(true));
            }
            var migratedRim = LevelSkeleton.Find(scene, LakeGreyboxMenu.BoundaryPath + "/Rim_North")?.GetComponent<MeshRenderer>();
            if (migratedRim != null) renderers.Add(migratedRim); // Its wider scale needs fresh metre-sized UVs as well.
            foreach (var renderer in renderers)
            {
                if (renderer.sharedMaterials.Length != 1) continue;
                var material = renderer.sharedMaterial;
                var snow = material != null && material == LakeSnowTextureAssets.Snow;
                var ice = material != null && (material == LakeIceTextureAssets.Ground || material == LakeIceTextureAssets.Wall ||
                    material == LakeIceTextureAssets.DeepWall || material == LakeIceTextureAssets.Marked);
                if (!snow && !ice) continue; // Human replacements retain their material/UV decisions.
                var filter = renderer.GetComponent<MeshFilter>();
                var mesh = filter == null ? null : LakeIceTextureAssets.ProjectedMesh(filter.sharedMesh, renderer.localToWorldMatrix,
                    snow ? LakeSnowTextureAssets.MeshFolder : LakeIceTextureAssets.MeshFolder, snow ? "SnowUV_" : "IceUV_");
                if (mesh == null || filter.sharedMesh == mesh) continue;
                Undo.RecordObject(filter, "Project Expanded Surface " + renderer.name);
                filter.sharedMesh = mesh; // Collider meshes are deliberately not replaced.
                PrefabUtility.RecordPrefabInstancePropertyModifications(filter);
                changes++;
            }
            return changes;
        }

        internal static int AddWeather(Scene scene)
        {
            var weather = LevelSkeleton.Find(scene, LakeAtmosphereMenu.WeatherPath);
            if (weather == null) return 0;
            var changes = 0;
            foreach (var snow in new[] { true, false })
            {
                var name = snow ? NorthSnow : NorthGust;
                if (weather.transform.Find(name) != null) continue; // Preserve the entire existing authored emitter.
                var source = weather.transform.Find(snow ? LakeAtmosphereMenu.SnowName : LakeAtmosphereMenu.GustName);
                if (source == null || source.GetComponent<ParticleSystem>() == null)
                {
                    MagicMenuUtil.Log("Add the original Lake atmosphere before its north-basin coverage.");
                    continue;
                }
                var go = Object.Instantiate(source.gameObject, weather.transform);
                go.name = name;
                go.transform.SetPositionAndRotation(snow ? new Vector3(0f, 8f, 55f) : new Vector3(-39f, 0.5f, 55f), Quaternion.identity);
                var particles = go.GetComponent<ParticleSystem>();
                particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = particles.main;
                main.maxParticles = snow ? 2300 : 384;
                main.useUnscaledTime = false;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.loop = true;
                main.playOnAwake = true;
                main.prewarm = snow;
                if (!snow)
                {
                    main.duration = 20f;
                    main.startLifetime = new ParticleSystem.MinMaxCurve(11f, 14f);
                }
                var shape = particles.shape;
                shape.scale = snow ? new Vector3(80f, 2f, 60f) : new Vector3(1f, 0.6f, 56f);
                if (snow)
                {
                    var emission = particles.emission;
                    emission.rateOverTime = 200f; // Same gentle density per square metre as the original basin.
                }
                Undo.RegisterCreatedObjectUndo(go, "Add North Lake Weather");
                changes++;
            }
            return changes;
        }
    }
}
