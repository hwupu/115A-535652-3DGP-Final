using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Author gentle L3 snowfall and periodic ground-level ice gusts. Runtime needs no setup script.</summary>
    public static class LakeAtmosphereMenu
    {
        internal const string WeatherPath = "Environment/Weather";
        internal const string SnowName = "FX_LakeSnowfall";
        internal const string GustName = "FX_LakeIceGusts";
        internal const string MaterialPath = "Assets/_Project/Materials/FX/ParticleSoft.mat";

        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Add Snow and Ice Wind", priority = MagicMenuUtil.LevelPriority + 34)]
        static void Add()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                scene.path != LakeGreyboxMenu.ScenePath)
            {
                MagicMenuUtil.Log("Stop Play mode, exit Prefab Mode and open L3_Lake before adding its atmosphere.");
                return;
            }
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (LevelSkeleton.Find(scene, "Environment") == null || material == null)
            {
                MagicMenuUtil.Log("Lake atmosphere needs the level skeleton's Environment and the shared " + MaterialPath + ". Nothing added.");
                return;
            }
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Add Lake Snow and Ice Wind");
            try
            {
                var changes = Build(scene, material);
                if (changes > 0)
                    EditorSceneManager.MarkSceneDirty(scene);
                MagicMenuUtil.Log($"Lake atmosphere: {changes} change(s). Existing weather transforms/settings preserved. " +
                                  "Inspect Environment/Weather, run Lake: Validate Atmosphere, then save L3_Lake. " +
                                  "Snowfall is continuous; a low ice gust passes about every 12 seconds. Both pause with the game.");
            }
            finally
            {
                Undo.CollapseUndoOperations(group);
            }
        }

        public static int Build(Scene scene, Material material)
        {
            var environment = LevelSkeleton.Find(scene, "Environment");
            if (environment == null || material == null)
                return 0;
            var changes = 0;
            var weather = environment.transform.Find("Weather");
            if (weather == null)
            {
                var go = new GameObject("Weather");
                SceneManager.MoveGameObjectToScene(go, scene);
                go.transform.SetParent(environment.transform, false);
                Undo.RegisterCreatedObjectUndo(go, "Create Lake Weather");
                weather = go.transform;
                changes++;
                MagicMenuUtil.Log("Created " + WeatherPath);
            }
            changes += Ensure(weather, SnowName, new Vector3(0f, 8f, 0f), material, snow: true);
            changes += Ensure(weather, GustName, new Vector3(-22f, 0.5f, 0f), material, snow: false);
            return changes;
        }

        static int Ensure(Transform parent, string name, Vector3 position, Material material, bool snow)
        {
            var existing = parent.Find(name);
            if (existing != null && existing.TryGetComponent<ParticleSystem>(out _))
            {
                MagicMenuUtil.Log("Skipped (exists; kept all tuning) " + WeatherPath + "/" + name);
                return 0;
            }
            var created = existing == null;
            var go = created ? new GameObject(name) : existing.gameObject;
            if (created)
            {
                SceneManager.MoveGameObjectToScene(go, parent.gameObject.scene);
                go.transform.SetParent(parent, false);
                go.transform.localPosition = position;
            }
            var particles = created ? go.AddComponent<ParticleSystem>() : Undo.AddComponent<ParticleSystem>(go);
            particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            Configure(particles, material, snow);
            if (created)
                Undo.RegisterCreatedObjectUndo(go, "Create " + name); // Record the complete configured object for Redo.
            MagicMenuUtil.Log("Created " + name + " particle system" + (created ? "." : " on existing object; kept its transform."));
            return 1;
        }

        static void Configure(ParticleSystem particles, Material material, bool snow)
        {
            var main = particles.main;
            main.duration = 12f;
            main.loop = true;
            main.playOnAwake = true;
            main.prewarm = snow;
            main.useUnscaledTime = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = snow ? 1200 : 192;
            main.startLifetime = snow ? new ParticleSystem.MinMaxCurve(7f, 10f) : new ParticleSystem.MinMaxCurve(5f, 7f);
            main.startSpeed = 0f;
            main.gravityModifier = 0f;
            main.startSize = snow ? new ParticleSystem.MinMaxCurve(0.035f, 0.075f) : new ParticleSystem.MinMaxCurve(0.05f, 0.1f);
            main.startColor = snow
                ? new ParticleSystem.MinMaxGradient(new Color(0.86f, 0.94f, 1f, 0.65f), new Color(1f, 1f, 1f, 0.85f))
                : new ParticleSystem.MinMaxGradient(new Color(0.65f, 0.85f, 1f, 0.18f), new Color(0.85f, 0.95f, 1f, 0.32f));
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = snow ? 100f : 0f;
            if (!snow)
                emission.SetBursts(new[] { new ParticleSystem.Burst(0.5f, 36, 48), new ParticleSystem.Burst(1.4f, 20, 28) });
            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = snow ? new Vector3(50f, 2f, 50f) : new Vector3(1f, 0.6f, 42f);
            var velocity = particles.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = snow ? new ParticleSystem.MinMaxCurve(0.2f, 0.45f) : new ParticleSystem.MinMaxCurve(5f, 7f);
            velocity.y = snow ? new ParticleSystem.MinMaxCurve(-1.2f, -0.9f) : new ParticleSystem.MinMaxCurve(0.02f, 0.08f);
            velocity.z = new ParticleSystem.MinMaxCurve(-0.15f, 0.15f);
            var noise = particles.noise;
            noise.enabled = true;
            noise.quality = ParticleSystemNoiseQuality.Low;
            noise.strength = snow ? 0.18f : 0.12f;
            noise.frequency = 0.3f;
            noise.scrollSpeed = 0.2f;
            var colour = particles.colorOverLifetime;
            colour.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f),
                    new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
            colour.color = fade;
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.renderMode = snow ? ParticleSystemRenderMode.Billboard : ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = snow ? 0f : 0.15f;
            renderer.lengthScale = snow ? 1f : 1.5f;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }
    }
}
