using System.Collections.Generic;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Read-only north-basin footprint, floor continuity, authored route and system-integration checks.</summary>
    public static class ValidateLakeCourseExpansionMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Validate Expanded Course", priority = MagicMenuUtil.LevelPriority + 51)]
        static void Validate()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            var problems = Check(scene);
            if (problems.Count == 0)
                MagicMenuUtil.Log("Expanded Lake: floor/route/integration checks OK. Play the Standard-Club route and final approach, " +
                                  "then verify full goal -> exit -> Ending, failure and Retry before accepting balance.");
            else Debug.LogWarning("[Magic] Expanded Lake needs attention. No data changed.\n- " + string.Join("\n- ", problems));
        }

        internal static List<string> Check(Scene scene)
        {
            var problems = new List<string>();
            var layouts = LakePlayableSetupMenu.InScene<LakeCourseExpansion>(scene);
            if (layouts.Count != 1)
            {
                problems.Add("Expected one LakeCourseExpansion. Run Lake: Expand Challenge Course.");
                return problems;
            }
            var layout = layouts[0];
            Physics.SyncTransforms();
            if (!layout.isActiveAndEnabled || layout.LayoutVersion != 1) problems.Add("Expanded course layout must be active with supported version 1.");
            var floorCount = 0;
            var footprint = new Bounds();
            foreach (var floor in layout.FloorSections)
            {
                if (floor == null || !floor.enabled || floor.isTrigger || !floor.gameObject.activeInHierarchy || floor.gameObject.scene != scene)
                {
                    problems.Add("Every expanded floor reference must be a solid enabled collider in this scene.");
                    continue;
                }
                if (floorCount++ == 0) footprint = floor.bounds;
                else footprint.Encapsulate(floor.bounds);
            }
            if (floorCount < 2 || footprint.size.x < 79.5f || footprint.size.z < 109.5f)
                problems.Add("Expanded floor sections must cover the original basin and the approximately 80 x 110 metre footprint.");
            var previousGap = float.PositiveInfinity;
            for (var gate = 1; gate <= 3; gate++)
            {
                var left = LevelSkeleton.Find(scene, LakeCourseExpansionMenu.BoundaryPath + $"/Crossbar_{gate:00}_Left")?.GetComponent<Collider>();
                var right = LevelSkeleton.Find(scene, LakeCourseExpansionMenu.BoundaryPath + $"/Crossbar_{gate:00}_Right")?.GetComponent<Collider>();
                if (left == null || right == null || !left.enabled || !right.enabled || left.isTrigger || right.isTrigger ||
                    !left.gameObject.activeInHierarchy || !right.gameObject.activeInHierarchy)
                {
                    problems.Add("Crossbar " + gate + " needs both active solid ice shoulders.");
                    continue;
                }
                var gap = right.bounds.min.x - left.bounds.max.x;
                if (gap < 1.6f || gap >= previousGap)
                    problems.Add("Crossbar openings must narrow progressively while retaining a walkable final gap; review crossbar " + gate + ".");
                previousGap = gap;
            }
            if (layout.ShotRoute.Count < 9) problems.Add("The expanded course needs the opening route, gateway, doglegs and finish waypoints.");
            foreach (var group in new[] { layout.IceSurfaces, layout.SnowSurfaces, layout.CriticalSurfaces })
            {
                if (group.Count == 0) problems.Add("Expanded ice, snow and Critical reference groups must not be empty.");
                foreach (var surface in group)
                    if (surface == null || surface.gameObject.scene != scene || !surface.enabled || surface.isTrigger || !surface.gameObject.activeInHierarchy)
                        problems.Add("Expanded challenge surfaces must remain active, enabled solid colliders in this scene.");
            }
            for (var i = 0; i < layout.ShotRoute.Count; i++)
            {
                var point = layout.ShotRoute[i];
                if (point == null || point.gameObject.scene != scene)
                {
                    problems.Add("Expanded shot route has a missing or foreign waypoint at " + i + ".");
                    continue;
                }
                if (!LakeCourseRouteChecks.Supported(scene, point.position)) problems.Add(point.name + " is outside the authored playable floors.");
                if (i + 1 >= layout.ShotRoute.Count || layout.ShotRoute[i + 1] == null) continue;
                var next = layout.ShotRoute[i + 1].position;
                var steps = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(point.position, next)));
                for (var step = 0; step <= steps; step++)
                    if (!LakeCourseRouteChecks.Supported(scene, Vector3.Lerp(point.position, next, (float)step / steps)))
                    {
                        problems.Add("A floor gap interrupts " + point.name + " -> " + layout.ShotRoute[i + 1].name + "; Standard Club must not need an unsupported long jump.");
                        break;
                    }
            }
            foreach (var surface in layout.SnowSurfaces)
                if (surface == null || LakeCourseRouteChecks.IntersectsRoute(surface.bounds, layout.ShotRoute, 0.5f))
                    problems.Add("Snow catch pads must be solid and leave the intended route clear.");
            foreach (var surface in layout.CriticalSurfaces)
                if (surface == null || LakeCourseRouteChecks.IntersectsRoute(surface.bounds, layout.ShotRoute, 1f))
                    problems.Add("Critical side patches must leave the approach and victory route clear.");
            CheckBindings(scene, layout, problems);
            foreach (var name in new[] { LakeCourseExpansionIntegration.NorthSnow, LakeCourseExpansionIntegration.NorthGust })
            {
                var effect = LevelSkeleton.Find(scene, LakeAtmosphereMenu.WeatherPath + "/" + name)?.GetComponent<ParticleSystem>();
                if (effect == null || !effect.gameObject.activeInHierarchy || effect.main.useUnscaledTime ||
                    effect.main.simulationSpace != ParticleSystemSimulationSpace.World || !effect.main.loop)
                    problems.Add("North basin needs authored scaled-time world-space weather: " + name + ".");
            }
            return problems;
        }

        static void CheckBindings(Scene scene, LakeCourseExpansion layout, List<string> problems)
        {
            var motions = LakePlayableSetupMenu.InScene<CharacterSurfaceMotion>(scene);
            var snow = LakePlayableSetupMenu.InScene<LakeBallSnow>(scene);
            var danger = LakePlayableSetupMenu.InScene<LakeIceDanger>(scene);
            if (motions.Count != 1) problems.Add("Expanded ice needs the player's surface-motion component.");
            else foreach (var surface in LakeCourseExpansionIntegration.AllIce(layout))
                if (!Assigned(motions[0], "surfaces", surface, "surface")) problems.Add("Missing expanded player-ice binding: " + (surface == null ? "empty surface" : surface.name));
            if (snow.Count != 1) problems.Add("Expanded snow needs LakeBallSnow.");
            else foreach (var surface in layout.SnowSurfaces)
                if (!Assigned(snow[0], "snowSurfaces", surface)) problems.Add("Missing expanded snow-catch binding: " + (surface == null ? "empty surface" : surface.name));
            if (danger.Count != 1) problems.Add("Expanded Critical patches need LakeIceDanger.");
            else foreach (var surface in layout.CriticalSurfaces)
                if (!Assigned(danger[0], "slipperySurfaces", surface)) problems.Add("Missing expanded Critical binding: " + (surface == null ? "empty surface" : surface.name));
        }

        static bool Assigned(Object target, string field, Object value, string child = null)
        {
            if (value == null) return false;
            var values = new SerializedObject(target).FindProperty(field);
            for (var i = 0; i < values.arraySize; i++)
            {
                var entry = values.GetArrayElementAtIndex(i);
                if ((child == null ? entry : entry.FindPropertyRelative(child)).objectReferenceValue == value) return true;
            }
            return false;
        }
    }
}
