using System.Collections.Generic;
using Project3DGP.Game.Levels.Lake;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Read-only support/clearance geometry shared by Lake's small and expanded authoring checks.</summary>
    internal static class LakeCourseRouteChecks
    {
        internal static LakeCourseExpansion Expansion(Scene scene)
        {
            var layouts = LakePlayableSetupMenu.InScene<LakeCourseExpansion>(scene);
            return layouts.Count == 1 ? layouts[0] : null;
        }

        internal static bool IsFloor(Scene scene, Collider collider)
        {
            if (collider == null) return false;
            if (LevelSkeleton.Find(scene, "Environment/Course/Ground")?.GetComponent<Collider>() == collider) return true;
            var layout = Expansion(scene);
            return layout != null && LakeCourseExpansionIntegration.Contains(layout.FloorSections, collider);
        }

        internal static bool Supported(Scene scene, Vector3 point, float margin = 0f)
        {
            var ground = LevelSkeleton.Find(scene, "Environment/Course/Ground")?.GetComponent<Collider>();
            if (On(ground, point, margin)) return true;
            var layout = Expansion(scene);
            if (layout != null)
                foreach (var floor in layout.FloorSections)
                    if (On(floor, point, margin)) return true;
            return false;
        }

        static bool On(Collider floor, Vector3 point, float margin)
        {
            if (floor == null || !floor.enabled || floor.isTrigger || !floor.gameObject.activeInHierarchy) return false;
            var bounds = floor.bounds;
            return Mathf.Abs(point.y - bounds.max.y) <= 0.5f &&
                   point.x >= bounds.min.x + margin && point.x <= bounds.max.x - margin &&
                   point.z >= bounds.min.z + margin && point.z <= bounds.max.z - margin;
        }

        internal static bool IntersectsRoute(Bounds bounds, IReadOnlyList<Transform> route, float margin)
        {
            for (var i = 0; i + 1 < route.Count; i++)
                if (route[i] != null && route[i + 1] != null && IntersectsSegment(bounds, route[i].position, route[i + 1].position, margin))
                    return true;
            return false;
        }

        internal static bool IntersectsSegment(Bounds bounds, Vector3 from, Vector3 to, float margin)
        {
            var flat = new Bounds(new Vector3(bounds.center.x, 0f, bounds.center.z), new Vector3(bounds.size.x, 2f, bounds.size.z));
            flat.Expand(new Vector3(margin * 2f, 0f, margin * 2f));
            from.y = to.y = 0f;
            var distance = Vector3.Distance(from, to);
            return flat.Contains(from) || flat.Contains(to) || distance > 0.0001f &&
                flat.IntersectRay(new Ray(from, (to - from) / distance), out var hit) && hit <= distance;
        }

        internal static bool ObstructsWalk(Collider collider, Vector3 from, Vector3 to, float radius)
        {
            // Per-collider conservative bounds work in isolated Editor preview scenes too. A global
            // Physics.SphereCastAll can omit their bodies and silently miss an authored obstruction.
            var bounds = collider.bounds;
            bounds.Expand(radius * 2f);
            var distance = Vector3.Distance(from, to);
            return bounds.Contains(from) || bounds.Contains(to) || distance > 0.0001f &&
                bounds.IntersectRay(new Ray(from, (to - from) / distance), out var hit) && hit <= distance;
        }
    }
}
