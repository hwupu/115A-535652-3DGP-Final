using System.Collections.Generic;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>Break up straight spans at authoring time. Keep every original vertex so forks stay attached.</summary>
    internal static class LakeFractureArt
    {
        internal static void Style(LineRenderer line, Material material)
        {
            if (material == null || !material.HasProperty("_Reveal")) return;
            var source = new Vector3[line.positionCount];
            line.GetPositions(source);
            var result = new List<Vector3> { source[0] };
            var origin = line.transform.TransformPoint(source[1]);
            var random = new System.Random(Mathf.RoundToInt(origin.x * 1000f) ^ Mathf.RoundToInt(origin.z * 33000f));
            for (var i = 1; i < source.Length; i++)
                Split(source[i - 1], source[i], 0);
            line.positionCount = result.Count;
            line.SetPositions(result.ToArray());
            line.sharedMaterial = material;
            line.textureMode = LineTextureMode.Stretch;
            // Leave room on each side of the dark split for chipped edges and translucent frost.
            line.widthMultiplier *= 3.4f;
            line.numCornerVertices = 2;

            void Split(Vector3 a, Vector3 b, int depth)
            {
                var delta = b - a;
                if (depth >= 6 || delta.sqrMagnitude < 0.025f)
                {
                    result.Add(b);
                    return;
                }
                var across = new Vector3(-delta.y, delta.x, 0f);
                var joint = a + delta * (0.38f + (float)random.NextDouble() * 0.24f)
                              + across * (((float)random.NextDouble() - 0.5f) * 0.29f);
                Split(a, joint, depth + 1);
                Split(joint, b, depth + 1);
            }
        }
    }
}
