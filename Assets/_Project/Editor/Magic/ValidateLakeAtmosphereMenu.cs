using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Read-only structural weather checks; visibility and coverage still need both gameplay cameras.</summary>
    public static class ValidateLakeAtmosphereMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Validate Atmosphere", priority = MagicMenuUtil.LevelPriority + 35)]
        static void Validate()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                scene.path != LakeGreyboxMenu.ScenePath)
            {
                MagicMenuUtil.Log("Stop Play mode, exit Prefab Mode and open L3_Lake before validating its atmosphere.");
                return;
            }
            var problems = new List<string>();
            Check(scene, LakeAtmosphereMenu.SnowName, snow: true, problems);
            Check(scene, LakeAtmosphereMenu.GustName, snow: false, problems);
            if (problems.Count > 0)
                Debug.LogWarning("[Magic] Lake atmosphere needs attention. Existing settings kept.\n- " + string.Join("\n- ", problems));
            else
                MagicMenuUtil.Log("Lake atmosphere: structural checks OK. Play-test at least 15 seconds from aim and walking cameras; " +
                                  "check snowfall, low occasional gusts, pause, Retry and readable ball/switch/cup/cracks. Save L3_Lake.");
        }

        static void Check(Scene scene, string name, bool snow, List<string> problems)
        {
            var go = LevelSkeleton.Find(scene, LakeAtmosphereMenu.WeatherPath + "/" + name);
            if (go == null || !go.TryGetComponent<ParticleSystem>(out var particles))
            {
                problems.Add(name + " missing: run Lake: Add Snow and Ice Wind.");
                return;
            }
            if (!go.activeInHierarchy)
                problems.Add(name + " or its parent is inactive.");
            var main = particles.main;
            if (!main.loop || !main.playOnAwake || main.simulationSpace != ParticleSystemSimulationSpace.World || main.useUnscaledTime)
                problems.Add(name + " should loop/play on awake in world space using scaled time (pause with gameplay).");
            if (main.maxParticles <= 0 || main.maxParticles > (snow ? 1200 : 192))
                problems.Add(name + " exceeds the initial particle budget (Snow 1200 / Gusts 192), or has a zero cap.");
            if (!particles.emission.enabled || !particles.shape.enabled || particles.shape.shapeType != ParticleSystemShapeType.Box ||
                !particles.velocityOverLifetime.enabled)
                problems.Add(name + " needs emission, box shape and velocity modules enabled.");
            if (!snow && (particles.emission.burstCount == 0 || particles.emission.rateOverTime.constantMax > 0f))
                problems.Add(name + " should use occasional bursts with zero continuous emission.");
            if (snow && particles.emission.rateOverTime.constantMax <= 0f)
                problems.Add(name + " needs continuous snowfall emission.");
            if (particles.collision.enabled || particles.lights.enabled || particles.subEmitters.enabled ||
                particles.externalForces.enabled || go.GetComponentsInChildren<Collider>(true).Length > 0)
                problems.Add(name + " should remain visual atmosphere without collision, lights, external forces or sub-emitters.");
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            var material = renderer != null ? renderer.sharedMaterial : null;
            if (renderer == null || !renderer.enabled || material == null || material.shader == null)
                problems.Add(name + " needs an enabled particle renderer and material.");
            else
            {
                if (material.renderQueue < (int)RenderQueue.Transparent || !material.HasProperty("_Surface") || material.GetFloat("_Surface") < 0.5f ||
                    !material.HasProperty("_ZWrite") || material.GetFloat("_ZWrite") != 0f ||
                    !material.HasProperty("_SrcBlend") || material.GetFloat("_SrcBlend") != (float)BlendMode.SrcAlpha ||
                    !material.HasProperty("_DstBlend") || material.GetFloat("_DstBlend") != (float)BlendMode.OneMinusSrcAlpha)
                    problems.Add(name + " needs the transparent shared ParticleSoft material (depth writes off).");
                if (renderer.shadowCastingMode != ShadowCastingMode.Off || renderer.receiveShadows)
                    problems.Add(name + " should have particle shadows off.");
            }
        }
    }
}
