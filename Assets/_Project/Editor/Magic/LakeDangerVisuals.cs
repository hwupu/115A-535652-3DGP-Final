using System.Collections.Generic;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    // Both setup orders (ice first or expansion first) use the same append-only authoring pass.
    internal static class LakeDangerVisuals
    {
        internal static int Build(Scene scene)
        {
            var host = LevelSkeleton.Find(scene, LakeIceDangerMenu.ControllerPath)?.GetComponent<LakeIceDanger>();
            var root = LevelSkeleton.Find(scene, LakeIceDangerMenu.CoursePath);
            if (host == null || root == null) return 0;
            var crack = LakeIceDangerMaterials.Fracture;
            var edge = AssetDatabase.LoadAssetAtPath<Material>(LakeIceDangerMaterials.Folder + "/CriticalEdge.mat");
            if (crack == null || edge == null)
            {
                MagicMenuUtil.Log("Missing crack or edge material. Run Lake: Set Up Ice Danger.");
                return 0;
            }
            var changes = 0;
            var data = new SerializedObject(host);
            var camera = data.FindProperty("collapseCamera");
            if (camera.objectReferenceValue == null)
            {
                camera.objectReferenceValue = LevelSkeleton.Find(scene, "Cameras/Main Camera")?.GetComponent<Camera>();
                if (data.ApplyModifiedProperties()) changes++;
            }
            var parent = root.transform.Find("RouteFractures");
            if (parent == null)
            {
                parent = new GameObject("RouteFractures").transform;
                SceneManager.MoveGameObjectToScene(parent.gameObject, scene);
                parent.SetParent(root.transform, false);
                Undo.RegisterCreatedObjectUndo(parent.gameObject, "Create Lake Route Fractures");
                changes++;
            }

            var lines = new List<Renderer>();
            var forks = new List<Renderer>();
            var outlines = new List<Renderer>();
            var joins = new Dictionary<string, (Vector2 start, Vector2 fork)>();
            // First reveal the main fissures across the course, then branch out from their joints.
            Cluster("Tee", new Vector3(-0.5f, 0f, 2.7f), 3.1f, 14f);
            Cluster("Switch", new Vector3(6f, 0f, 9.6f), 2.6f, -30f);
            var layout = LakeCourseRouteChecks.Expansion(scene);
            if (layout != null)
            {
                foreach (var point in layout.ShotRoute)
                {
                    if (point == null) continue;
                    var p = point.position;
                    switch (point.name)
                    {
                        case "Gateway": Cluster("Gateway", p, 4.2f, -27f); break;
                        case "Bend_01": Cluster("WestBend", p, 4.6f, 22f); break;
                        case "Bend_02": Cluster("EastBend", p, 3.4f, -31f); break;
                        case "FinalSetup": Cluster("Setup", p, 3.5f, 28f); break;
                        case "FinalApproach": Cluster("Narrows", p, 2.9f, -65f); break;
                        case "Cup": Cluster("Finish", p + new Vector3(-2f, 0f, -2.5f), 3.2f, 12f); break;
                    }
                }
                Cluster("Traverse", new Vector3(-1f, 0f, 46f), 5.4f, 47f);
                Cluster("Return", new Vector3(2f, 0f, 59f), 4.4f, -18f);

                // Keep the long cracks on the exposed ice as they pass through the wall openings.
                Link("Tee", "Switch", new(-1.5f, 4), new(0.6f, 5), new(1, 7), new(3.5f, 9));
                Link("Switch", "Gateway", new(3, 12), new(1, 15), new(1.5f, 16), new(-3, 20), new(-2, 23));
                Link("Gateway", "WestBend", new(-5, 29), new(-10, 31), new(-11, 33), new(-15, 34));
                Link("WestBend", "Traverse", new(-16, 38.6f), new(-13, 41), new(-9, 40), new(-7, 42));
                Link("Traverse", "EastBend", new(-1, 45), new(3, 47), new(4, 50), new(9, 52), new(10, 53));
                Link("EastBend", "Return", new(8.6f, 56), new(5, 55), new(3, 57), new(0, 57));
                Link("Return", "Setup", new(-2, 59), new(-4, 60), new(-7, 59), new(-9, 61));
                Link("Setup", "Narrows", new(-10, 65), new(-8, 66), new(-7, 68), new(-6, 69));
                Link("Narrows", "Finish", new(-5, 71), new(-6, 72));
            }

            Physics.SyncTransforms();
            var surfaces = data.FindProperty("slipperySurfaces");
            for (var i = 0; i < surfaces.arraySize; i++)
            {
                var surface = surfaces.GetArrayElementAtIndex(i).objectReferenceValue as Collider;
                if (surface == null) continue;
                var bounds = surface.bounds;
                var centre = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
                var x = bounds.extents.x - 0.11f;
                var z = bounds.extents.z - 0.11f;
                const float bevel = 0.32f;
                outlines.Add(Line("Edge_" + surface.name, centre, edge, 0.14f, true, new Vector2[]
                {
                    new(-x + bevel, -z), new(x - bevel, -z), new(x, -z + bevel), new(x, z - bevel),
                    new(x - bevel, z), new(-x + bevel, z), new(-x, z - bevel), new(-x, -z + bevel)
                }));
                if (layout != null && LakeCourseExpansionIntegration.Contains(layout.CriticalSurfaces, surface))
                    Cluster(surface.name, centre, Mathf.Min(x, z) * 0.93f, centre.x < 0 ? 28f : -39f);
            }
            changes += LakeCourseExpansionIntegration.Append(host, "earlyCracks", lines);
            lines.AddRange(forks);
            changes += LakeCourseExpansionIntegration.Append(host, "crackSegments", lines);
            changes += LakeCourseExpansionIntegration.Append(host, "criticalOutlines", outlines);
            MagicMenuUtil.Log($"Lake danger visuals: {changes} change(s). Checked {lines.Count} route fractures and {outlines.Count} patch edges. Existing lines kept.");
            return changes;

            void Link(string from, string to, params Vector2[] bends)
            {
                if (!joins.TryGetValue(from, out var a) || !joins.TryGetValue(to, out var b)) return;
                var path = new List<Vector2> { a.fork };
                path.AddRange(bends);
                path.Add(b.start);
                forks.Add(Line(from + "_To_" + to, Vector3.zero, crack, 0.051f, false, path.ToArray()));
            }

            void Cluster(string name, Vector3 centre, float radius, float degrees)
            {
                var angle = degrees * Mathf.Deg2Rad;
                var axis = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                var across = new Vector2(-axis.y, axis.x);
                Vector2 P(float a, float b) => a * axis + b * across;
                var origin = new Vector2(centre.x, centre.z);
                joins[name] = (origin + P(-1f, 0.08f), origin + P(-0.66f, -0.04f));
                var left = P(-0.41f, -0.06f);
                var right = P(0.29f, 0.12f);
                lines.Add(Line(name + "_Spine", centre, crack, 0.108f, false, new[]
                {
                    P(-1f, 0.08f), P(-0.72f, -0.09f), P(-0.66f, -0.04f), left, P(-0.19f, 0.07f),
                    P(-0.08f, 0.02f), P(0.03f, 0.09f), P(0.16f, 0.04f), right, P(0.49f, -0.03f),
                    P(0.55f, 0.01f), P(0.77f, -0.13f), P(1f, -0.17f)
                }));
                forks.Add(Line(name + "_ForkA", centre, crack, 0.062f, false, new[]
                    { left, P(-0.22f, -0.23f), P(-0.24f, -0.34f), P(-0.06f, -0.46f), P(0.08f, -0.76f) }));
                forks.Add(Line(name + "_ForkB", centre, crack, 0.072f, false, new[]
                    { right, P(0.31f, 0.29f), P(0.5f, 0.4f), P(0.48f, 0.5f), P(0.69f, 0.68f) }));
                // Long feathered offshoots reach the open ice between the turns. Start at actual spine joints.
                if (radius >= 3f)
                {
                    forks.Add(Line(name + "_Vein", centre, crack, 0.044f, false, new[]
                    {
                        P(-0.66f,-0.04f), P(-0.77f,0.12f), P(-1.13f,0.19f), P(-1.25f,0.44f),
                        P(-1.69f,0.53f), P(-1.82f,0.75f), P(-2.24f,0.88f)
                    }));
                    forks.Add(Line(name + "_Splinter", centre, crack, 0.028f, false, new[]
                        { P(-1.13f,0.19f), P(-1.38f,0.12f), P(-1.54f,0.21f), P(-1.93f,0.11f) }));
                }
                forks.Add(Line(name + "_Tip", centre, crack, 0.044f, false, new[]
                    { P(0.31f, 0.29f), P(0.2f, 0.38f), P(0.19f, 0.48f), P(-0.08f, 0.63f) }));
            }

            Renderer Line(string name, Vector3 centre, Material material, float width, bool loop, Vector2[] points)
            {
                var existing = parent.Find(name);
                if (existing != null) return existing.GetComponent<LineRenderer>();
                var go = new GameObject(name);
                SceneManager.MoveGameObjectToScene(go, scene);
                go.transform.SetParent(parent, false);
                go.transform.SetPositionAndRotation(centre + Vector3.up * 0.016f, Quaternion.Euler(90f, 0f, 0f));
                var line = go.AddComponent<LineRenderer>();
                line.enabled = false;
                line.useWorldSpace = false;
                line.alignment = LineAlignment.TransformZ;
                line.loop = loop;
                line.positionCount = points.Length;
                for (var i = 0; i < points.Length; i++)
                    line.SetPosition(i, new Vector3(points[i].x, points[i].y, 0f));
                line.widthMultiplier = width;
                if (!loop)
                    line.widthCurve = new AnimationCurve(new Keyframe(0f, name.EndsWith("_Spine") ? 0.12f : 1f),
                        new Keyframe(0.42f, 1f), new Keyframe(1f, 0.06f));
                line.sharedMaterial = material;
                if (!loop) LakeFractureArt.Style(line, material);
                line.shadowCastingMode = ShadowCastingMode.Off;
                line.receiveShadows = false;
                Undo.RegisterCreatedObjectUndo(go, "Create " + name);
                changes++;
                return line;
            }
        }
    }
}
