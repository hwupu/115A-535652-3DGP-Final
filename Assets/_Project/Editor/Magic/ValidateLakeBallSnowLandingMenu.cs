using System.Collections.Generic;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Read-only checks of explicit snow physics scope and its authored impact emitter.</summary>
    public static class ValidateLakeBallSnowLandingMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Validate Ball Snow Landing", priority = MagicMenuUtil.LevelPriority + 48)]
        static void Validate()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            var problems = Check(scene);
            if (problems.Count > 0)
                Debug.LogWarning("[Magic] Lake ball snow landing: " + problems.Count + " issue(s). No data changed.\n- " + string.Join("\n- ", problems));
            else
                MagicMenuUtil.Log("Lake ball snow landing: authoring checks OK. Test flat/slope landings, a rolling entry, " +
                                  "one puff per catch, the next shot leaving snow, pause and Retry.");
        }

        internal static List<string> Check(Scene scene)
        {
            var problems = new List<string>();
            var controllers = LakePlayableSetupMenu.InScene<LakeBallSnow>(scene);
            var balls = LakePlayableSetupMenu.InScene<GolfBall>(scene);
            if (controllers.Count != 1)
            {
                problems.Add("Add one LakeBallSnow using Lake: Add Ball Snow Landing.");
                return problems;
            }
            var controller = controllers[0];
            if (!controller.enabled || !controller.gameObject.activeInHierarchy)
                problems.Add("The snow-landing controller must be active and enabled.");
            var serialized = new SerializedObject(controller);
            var ball = serialized.FindProperty("ball").objectReferenceValue as GolfBall;
            if (balls.Count != 1 || ball == null || ball != balls[0])
                problems.Add("Snow landing needs this scene's single GolfBall.");
            var config = serialized.FindProperty("config").objectReferenceValue as LakeSnowLandingConfig;
            CheckConfig(config, problems);
            var expected = LakeBallSnowLandingMenu.CollectSnowSurfaces(scene);
            if (expected.Count == 0) problems.Add("No known solid snow surfaces found. Build the Lake landscape/greybox first.");
            var seen = new HashSet<Collider>();
            var surfaces = serialized.FindProperty("snowSurfaces");
            for (var i = 0; i < surfaces.arraySize; i++)
            {
                var surface = surfaces.GetArrayElementAtIndex(i).objectReferenceValue as Collider;
                if (surface == null || surface.gameObject.scene != scene || surface.isTrigger || !surface.enabled || !surface.gameObject.activeInHierarchy)
                {
                    problems.Add("Snow surface " + i + " needs an active, enabled, solid collider in L3.");
                    continue;
                }
                if (!seen.Add(surface)) problems.Add("Duplicate snow surface: " + surface.name + ".");
                if (!expected.Contains(surface)) problems.Add("Review custom snow surface " + surface.name + "; ice/stone and decorative-cap parent colliders should be excluded.");
            }
            foreach (var surface in expected)
                if (!seen.Contains(surface)) problems.Add("Missing solid snow binding: " + surface.name + ". Existing arrays were preserved; wire it in the Inspector.");
            var puff = serialized.FindProperty("impactPuff").objectReferenceValue as ParticleSystem;
            if (puff == null || puff.gameObject.scene != scene)
                problems.Add("Snow landing needs this scene's authored impact puff.");
            else
            {
                var main = puff.main;
                if (!puff.gameObject.activeInHierarchy || main.loop || main.playOnAwake || main.useUnscaledTime ||
                    main.simulationSpace != ParticleSystemSimulationSpace.World || puff.emission.enabled || main.stopAction != ParticleSystemStopAction.None)
                    problems.Add("Impact puff must be active, world-space, manually emitted, non-looping, scaled-time and kept alive after a burst.");
                var renderer = puff.GetComponent<ParticleSystemRenderer>();
                if (renderer == null || !renderer.enabled || renderer.sharedMaterial == null ||
                    renderer.shadowCastingMode != ShadowCastingMode.Off || renderer.receiveShadows)
                    problems.Add("Impact puff needs an enabled particle renderer/material with shadows off.");
                if (config != null && main.maxParticles < new SerializedObject(config).FindProperty("puffCount").intValue)
                    problems.Add("Impact puff particle cap is smaller than the configured burst count.");
            }
            return problems;
        }

        static void CheckConfig(LakeSnowLandingConfig config, List<string> problems)
        {
            if (config == null)
            {
                problems.Add("Snow landing needs its response configuration.");
                return;
            }
            var serialized = new SerializedObject(config);
            var up = serialized.FindProperty("minUpNormal").floatValue;
            var tolerance = serialized.FindProperty("contactTolerance").floatValue;
            if (float.IsNaN(up) || float.IsInfinity(up) || up < 0.1f || up > 1f)
                problems.Add("Snow Min Up Normal must be finite and within 0.1–1.");
            if (float.IsNaN(tolerance) || float.IsInfinity(tolerance) || tolerance < 0f || tolerance > 0.05f)
                problems.Add("Snow Contact Tolerance must be finite and within 0–0.05 metres.");
            var count = serialized.FindProperty("puffCount").intValue;
            if (count < 1 || count > 96)
                problems.Add("Snow Puff Count must be within 1–96.");
        }
    }
}
