using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project3DGP.Game.Levels.Lake
{
    /// <summary>Drive the tip along each authored ribbon. All times are fractions of the post-hairline budget.</summary>
    internal sealed class LakeCrackSpread
    {
        static readonly int Reveal = Shader.PropertyToID("_Reveal");
        readonly MaterialPropertyBlock _block = new();
        readonly List<Stroke> _strokes = new();

        sealed class Stroke
        {
            public LineRenderer line;
            public float start, end, shown = -1f;
            public MaterialPropertyBlock original;
        }

        internal static bool Supports(Renderer renderer) => renderer is LineRenderer line &&
            line.positionCount >= 2 && line.sharedMaterial != null && line.sharedMaterial.HasProperty(Reveal);

        public LakeCrackSpread(Renderer[] cracks, LineRenderer[] trunks)
        {
            // The editor authors main lines before forks. A fork begins at a vertex of its parent.
            var junctions = new Dictionary<Vector2Int, float>();
            var origins = new Dictionary<Vector2Int, float>();
            float near = float.PositiveInfinity, far = float.NegativeInfinity;
            foreach (var line in trunks)
            {
                if (line == null) continue;
                near = Mathf.Min(near, line.transform.position.z);
                far = Mathf.Max(far, line.transform.position.z);
            }

            var radial = 0;
            foreach (var renderer in cracks)
            {
                if (!Supports(renderer)) continue;
                var line = (LineRenderer)renderer;
                var points = new Vector3[line.positionCount];
                line.GetPositions(points);
                var distances = new float[points.Length];
                for (var i = 1; i < points.Length; i++)
                    distances[i] = distances[i - 1] + Vector3.Distance(points[i], points[i - 1]);
                var length = distances[points.Length - 1];
                if (length < 0.001f) continue;

                float start, duration;
                if (Array.IndexOf(trunks, line) >= 0)
                {
                    // Travel north, leaving the final approach for Warning and the aprons for Critical.
                    var latitude = Mathf.InverseLerp(near, far, line.transform.position.z);
                    start = 0.72f * latitude + (line.transform.position.y > 0.05f ? 0.1f : 0f);
                    duration = Mathf.Clamp(length * 0.012f, 0.045f, 0.12f);
                    origins[Joint(points[0])] = start;
                }
                else if (junctions.TryGetValue(Joint(points[0]), out var arrival))
                {
                    start = arrival + 0.012f;
                    // Links reach the next trunk just as it begins to split.
                    duration = origins.TryGetValue(Joint(points[points.Length - 1]), out var next)
                        ? Mathf.Max(0.005f, next - start)
                        : Mathf.Clamp(length * 0.024f, 0.045f, 0.17f);
                }
                else
                {
                    // Independent impact stars on the original side patches split one spoke at a time.
                    start = 0.12f + 0.042f * radial++;
                    duration = 0.07f;
                }
                start = Mathf.Min(start, 0.96f);
                var end = Mathf.Min(1f, start + duration);
                for (var i = 1; i < points.Length; i++)
                    junctions[Joint(points[i])] = Mathf.Lerp(start, end, distances[i] / length);

                var stroke = new Stroke { line = line, start = start, end = end };
                if (line.HasPropertyBlock())
                {
                    stroke.original = new MaterialPropertyBlock();
                    line.GetPropertyBlock(stroke.original);
                }
                _strokes.Add(stroke);

                Vector2Int Joint(Vector3 p)
                {
                    var world = line.transform.TransformPoint(p);
                    return Vector2Int.RoundToInt(new Vector2(world.x, world.z) * 1000f);
                }
            }
        }

        public void Draw(float progress)
        {
            foreach (var stroke in _strokes)
            {
                var line = stroke.line;
                if (line == null) continue;
                var amount = Mathf.InverseLerp(stroke.start, stroke.end, progress);
                if (amount == stroke.shown) continue;
                line.enabled = amount > 0f;
                if (line.enabled)
                {
                    line.GetPropertyBlock(_block);
                    _block.SetFloat(Reveal, amount);
                    line.SetPropertyBlock(_block);
                }
                stroke.shown = amount;
            }
        }

        public void Restore()
        {
            foreach (var stroke in _strokes)
            {
                if (stroke.line != null && stroke.shown >= 0f) stroke.line.SetPropertyBlock(stroke.original);
                stroke.shown = -1f;
            }
        }
    }
}
