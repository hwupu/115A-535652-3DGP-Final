using System.Collections.Generic;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Author L3 snow catches and one reusable world-space puff; never changes shared ball assets.</summary>
    public static class LakeBallSnowLandingMenu
    {
        internal const string HostPath = "Gameplay/Hazards/SnowLanding";
        internal const string PuffName = "FX_SnowImpact";

        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Add Ball Snow Landing", priority = MagicMenuUtil.LevelPriority + 47)]
        static void Add()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            var balls = LakePlayableSetupMenu.InScene<GolfBall>(scene);
            var controllers = LakePlayableSetupMenu.InScene<LakeBallSnow>(scene);
            var material = AssetDatabase.LoadAssetAtPath<Material>(LakeAtmosphereMenu.MaterialPath);
            if (balls.Count != 1 || LevelSkeleton.Find(scene, "Gameplay/Hazards") == null || material == null ||
                CollectSnowSurfaces(scene).Count == 0)
            {
                MagicMenuUtil.Log("Ball snow landing needs one GolfBall, Gameplay/Hazards, solid snow and the shared soft-particle material. " +
                                  "Run Lake: Build Playable Level first.");
                return;
            }
            var slot = LevelSkeleton.Find(scene, HostPath);
            if (controllers.Count > 1 || controllers.Count == 1 && controllers[0].gameObject != slot)
            {
                MagicMenuUtil.Log("Kept existing snow-landing controller(s) outside the expected slot. Resolve duplicates/placement before wiring.");
                return;
            }
            LakeSnowLandingAssets.Ensure();
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Add Lake Ball Snow Landing");
            try
            {
                var changes = Build(scene, balls[0],
                    AssetDatabase.LoadAssetAtPath<LakeSnowLandingConfig>(LakeSnowLandingAssets.ConfigPath), material);
                if (changes > 0) EditorSceneManager.MarkSceneDirty(scene);
                MagicMenuUtil.Log($"Ball snow landing: {changes} setup change(s). Existing tuning, bindings and particle settings kept. " +
                                  "Run Lake: Validate Ball Snow Landing, preview a landing and the next shot, then save L3_Lake. " +
                                  "Scene changes are undoable; the new config asset persists.");
            }
            finally { Undo.CollapseUndoOperations(group); }
        }

        internal static int Build(Scene scene, GolfBall ball, LakeSnowLandingConfig config, Material material)
        {
            var hazards = LevelSkeleton.Find(scene, "Gameplay/Hazards");
            if (!scene.IsValid() || hazards == null || ball == null || ball.gameObject.scene != scene || config == null || material == null)
                return 0;
            var host = LevelSkeleton.Find(scene, HostPath);
            var existing = LakePlayableSetupMenu.InScene<LakeBallSnow>(scene);
            if (existing.Count > 1 || existing.Count == 1 && existing[0].gameObject != host) return 0;
            var changes = 0;
            var newHost = host == null;
            if (newHost)
            {
                host = new GameObject("SnowLanding");
                SceneManager.MoveGameObjectToScene(host, scene);
                host.transform.SetParent(hazards.transform, false);
                changes++;
            }
            var controller = host.GetComponent<LakeBallSnow>();
            if (controller == null)
            {
                controller = newHost ? host.AddComponent<LakeBallSnow>() : Undo.AddComponent<LakeBallSnow>(host);
                changes++;
            }
            var serialized = new SerializedObject(controller);
            void Fill(string name, Object value)
            {
                var property = serialized.FindProperty(name);
                if (property.objectReferenceValue != null) return;
                property.objectReferenceValue = value;
                changes++;
            }
            Fill("ball", ball);
            Fill("config", config);
            var puffReference = serialized.FindProperty("impactPuff");
            if (puffReference.objectReferenceValue == null)
            {
                var puff = EnsurePuff(host.transform, material, ref changes, !newHost);
                Fill("impactPuff", puff);
            }
            var surfaces = serialized.FindProperty("snowSurfaces");
            if (surfaces.arraySize == 0)
            {
                var colliders = CollectSnowSurfaces(scene);
                surfaces.arraySize = colliders.Count;
                for (var i = 0; i < colliders.Count; i++) surfaces.GetArrayElementAtIndex(i).objectReferenceValue = colliders[i];
                changes++;
            }
            if (newHost)
            {
                serialized.ApplyModifiedPropertiesWithoutUndo();
                // Snapshot the complete new hierarchy after wiring. A snapshot of an empty host loses refs on Redo.
                Undo.RegisterCreatedObjectUndo(host, "Create Lake Snow Landing");
            }
            else
            {
                // Existing hosts need property Undo after any newly created child/component is recorded.
                serialized.ApplyModifiedProperties();
            }
            PrefabUtility.RecordPrefabInstancePropertyModifications(controller);
            return changes;
        }

        internal static List<Collider> CollectSnowSurfaces(Scene scene)
        {
            var result = new List<Collider>();
            foreach (var renderer in LakeSnowTextureMenu.CollectTargets(scene, LakeSnowTextureAssets.Snow))
                foreach (var collider in renderer.GetComponents<Collider>())
                    if (!collider.isTrigger && !result.Contains(collider)) result.Add(collider);
            // A decorative snow cap must not turn a parent ice cliff/tree/rock collider into snow.
            return result;
        }

        static ParticleSystem EnsurePuff(Transform parent, Material material, ref int changes, bool recordUndo)
        {
            var existing = parent.Find(PuffName);
            if (existing != null && existing.TryGetComponent<ParticleSystem>(out var existingPuff)) return existingPuff;
            var created = existing == null;
            var go = created ? new GameObject(PuffName) : existing.gameObject;
            if (created)
            {
                SceneManager.MoveGameObjectToScene(go, parent.gameObject.scene);
                go.transform.SetParent(parent, false);
            }
            var particles = created || !recordUndo ? go.AddComponent<ParticleSystem>() : Undo.AddComponent<ParticleSystem>(go);
            if (!created && recordUndo)
                Undo.RecordObjects(new Object[] { particles, particles.GetComponent<ParticleSystemRenderer>() }, "Configure New Snow Impact Puff");
            particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            ConfigurePuff(particles, material);
            if (created && recordUndo) Undo.RegisterCreatedObjectUndo(go, "Create Lake Snow Impact Puff");
            changes++;
            return particles;
        }

        static void ConfigurePuff(ParticleSystem particles, Material material)
        {
            var main = particles.main;
            main.duration = 0.7f;
            main.loop = false;
            main.playOnAwake = false;
            main.useUnscaledTime = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 96;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.13f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.85f, 0.93f, 1f), Color.white);
            main.gravityModifier = 0.5f;
            main.stopAction = ParticleSystemStopAction.None;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var emission = particles.emission;
            emission.enabled = false;
            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 65f;
            shape.radius = 0.15f;
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0.7f, 0.4f), new GradientAlphaKey(0f, 1f) });
            var colour = particles.colorOverLifetime;
            colour.enabled = true;
            colour.color = fade;
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }
    }
}
