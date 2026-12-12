using System.Collections.Generic;
using Project3DGP.Core.Environment;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Desert;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Level > Desert: Check L2 Setup (#75). Read-only: lists in the Console what the L2 level still misses
    /// (danger config, sandstorm, key and door, golem, hole finish, ball, wind zone sound, tumbleweeds).
    /// Changes nothing; the other Desert tools fix most of what it reports.
    /// </summary>
    public static class DesertCheckSetupMenu
    {
        [MenuItem(DesertMenuUtil.MenuPrefix + "Check L2 Setup", priority = DesertMenuUtil.Priority + 3)]
        static void Check()
        {
            if (DesertMenuUtil.OpenDesertScene() is not { } scene)
                return;
            var problems = new List<string>();
            void Require(bool ok, string problem)
            {
                if (!ok)
                    problems.Add(problem);
            }

            var danger = Object.FindAnyObjectByType<DangerManager>(FindObjectsInactive.Include);
            Require(danger != null && DesertMenuUtil.IsSet(danger, "config"),
                "DangerManager with a DangerConfig (Magic > Level > Add Level Systems)");

            var storm = Object.FindAnyObjectByType<DesertSandstorm>(FindObjectsInactive.Include);
            Require(storm != null, "Sandstorm (Desert: Add Sandstorm)");
            if (storm != null)
                Require(DesertMenuUtil.IsSet(storm, "haze") && DesertMenuUtil.IsSet(storm, "edges"),
                    "Sandstorm Haze / Edges images (Desert: Add Sandstorm)");

            var door = Object.FindAnyObjectByType<DesertDoor>(FindObjectsInactive.Include);
            var key = Object.FindAnyObjectByType<DesertKey>(FindObjectsInactive.Include);
            Require(key != null && DesertMenuUtil.IsSet(key, "door"), "DesertKey linked to the door (Desert: Wire ...)");
            Require(door != null && DesertMenuUtil.IsSet(door, "movingPart"), "DesertDoor Moving Part (Desert: Wire ...)");
            Require(door != null && DesertMenuUtil.IsSet(door, "blockers"), "DesertDoor Blockers (by hand)");

            var golem = Object.FindAnyObjectByType<DesertGolem>(FindObjectsInactive.Include);
            Require(golem != null, "DesertGolem (Magic > Prefabs > Set Up Desert Golem, then place it)");
            if (golem != null)
                foreach (var field in new[] { "pointA", "pointB", "ball", "playerModes", "exit" })
                    Require(DesertMenuUtil.IsSet(golem, field), $"Golem {field} (Desert: Wire ...)");

            var cup = LevelSkeleton.Find(scene, "Gameplay/Goal/Cup");
            Require(cup != null && cup.GetComponent<DesertHoleFinish>() != null, "Cup sink + fanfare (Desert: Add Hole Finish)");
            Require(cup != null && cup.GetComponent<BallTriggerEffect>() != null, "Cup confetti (Desert: Add Hole Finish)");

            var ball = Object.FindAnyObjectByType<GolfBall>(FindObjectsInactive.Include);
            Require(ball != null && ball.GetComponent<AirborneEffectsOnly>() != null,
                "AirborneEffectsOnly on the ball, or the wind never lets it stop (Desert: Wire ...)");

            // The wind loop must fade with distance, or it is heard everywhere (logarithmic rolloff never reaches 0).
            var zones = Object.FindObjectsByType<SandWindZone>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Require(zones.Length > 0, "a SandWindZone");
            foreach (var zone in zones)
                if (zone.TryGetComponent(out AudioSource source))
                    Require(source.spatialBlend >= 0.99f && source.rolloffMode == AudioRolloffMode.Linear,
                        $"{zone.name}: wind sound 3D (Spatial Blend 1) with Linear rolloff");

            Require(Object.FindAnyObjectByType<DriftRespawner>(FindObjectsInactive.Include) != null, "a tumbleweed spawner (DriftRespawner)");
            Require(Object.FindAnyObjectByType<DesertBannerBonus>(FindObjectsInactive.Include) != null, "the banner bonus (DesertBannerBonus)");

            if (problems.Count == 0)
            {
                MagicMenuUtil.Log("L2 setup: everything is in place.");
                return;
            }
            foreach (var problem in problems)
                Debug.LogWarning("[Magic] L2 missing: " + problem);
            MagicMenuUtil.Log($"L2 setup: {problems.Count} item(s) missing (warnings above).");
        }
    }
}
