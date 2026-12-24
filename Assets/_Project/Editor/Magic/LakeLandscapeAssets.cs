using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>Original faceted geometry and Lake materials; created in the Editor, never during gameplay.</summary>
    internal static class LakeLandscapeAssets
    {
        const string MeshFolder = "Assets/_Project/Art/LakeLandscape";
        const string MaterialFolder = "Assets/_Project/Materials/LakeLandscape";
        const string PalettePath = "Assets/ThirdParty/Kenney/PlatformerKit/Models/Textures/colormap.png";

        internal static Material Snow => AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/Snow.mat");
        internal static Material Ice => AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/Ice.mat");
        internal static Material DeepIce => AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/DeepIce.mat");
        internal static Material Trail => AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/Trail.mat");
        internal static Mesh Cliff => AssetDatabase.LoadAssetAtPath<Mesh>(MeshFolder + "/IceColumn.asset");
        internal static Mesh Hill => AssetDatabase.LoadAssetAtPath<Mesh>(MeshFolder + "/SnowHill.asset");
        internal static Mesh Cone => AssetDatabase.LoadAssetAtPath<Mesh>(MeshFolder + "/SnowCap.asset");

        internal static void Ensure()
        {
            foreach (var name in new[] { "Snow", "Ice", "DeepIce", "Trail" })
                Check<Material>(MaterialFolder + "/" + name + ".mat");
            foreach (var name in new[] { "IceColumn", "SnowHill", "SnowCap" })
                Check<Mesh>(MeshFolder + "/" + name + ".asset");
            var palette = AssetDatabase.LoadAssetAtPath<Texture2D>(PalettePath);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (palette == null || shader == null)
                throw new InvalidOperationException("[Magic] Lake landscape needs the existing Kenney Platformer palette and URP Lit shader. Nothing overwritten.");
            MagicMenuUtil.EnsureFolder(MaterialFolder);
            MagicMenuUtil.EnsureFolder(MeshFolder);
            var white = WhiteSwatch(palette);
            Material("Snow", new Color(0.92f, 0.97f, 1f), 0.12f, shader, palette, white);
            Material("Ice", new Color(0.34f, 0.69f, 0.86f), 0.6f, shader, palette, white);
            Material("DeepIce", new Color(0.16f, 0.37f, 0.53f), 0.3f, shader, palette, white);
            Material("Trail", new Color(1f, 0.7f, 0.24f), 0.15f, shader, palette, white);
            EnsureMesh("IceColumn", CreateCliff);
            EnsureMesh("SnowHill", CreateHill);
            EnsureMesh("SnowCap", CreateCone);
            AssetDatabase.SaveAssets();
        }

        static void Material(string name, Color colour, float smoothness, Shader shader, Texture2D palette, Vector2 white)
        {
            var path = MaterialFolder + "/" + name + ".mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null)
            {
                MagicMenuUtil.Log("Skipped (exists; kept tuning) " + path);
                return;
            }
            var material = new Material(shader) { name = name, color = colour, enableInstancing = true };
            material.SetTexture("_BaseMap", palette);
            // Like Kenney's palette UVs: sample its white swatch, then apply the Lake colour.
            material.SetTextureScale("_BaseMap", Vector2.zero);
            material.SetTextureOffset("_BaseMap", white);
            material.SetFloat("_Smoothness", smoothness);
            AssetDatabase.CreateAsset(material, path);
            MagicMenuUtil.Log("Created " + path);
        }

        static void EnsureMesh(string name, Func<Mesh> create)
        {
            var path = MeshFolder + "/" + name + ".asset";
            if (AssetDatabase.LoadAssetAtPath<Mesh>(path) != null)
            {
                MagicMenuUtil.Log("Skipped (exists) " + path);
                return;
            }
            AssetDatabase.CreateAsset(create(), path);
            MagicMenuUtil.Log("Created " + path);
        }

        static void Check<T>(string path) where T : UnityEngine.Object
        {
            if ((File.Exists(path) || Directory.Exists(path) || AssetDatabase.LoadMainAssetAtPath(path) != null) &&
                AssetDatabase.LoadAssetAtPath<T>(path) == null)
                throw new InvalidOperationException("[Magic] Existing asset has a different type; preserved " + path);
        }

        // Read a GPU copy so the third-party texture/importer stays untouched and need not be Read/Write enabled.
        static Vector2 WhiteSwatch(Texture2D palette)
        {
            var previous = RenderTexture.active;
            var target = RenderTexture.GetTemporary(palette.width, palette.height, 0, RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.Linear);
            var copy = new Texture2D(palette.width, palette.height, TextureFormat.RGBA32, false, true);
            try
            {
                Graphics.Blit(palette, target);
                RenderTexture.active = target;
                copy.ReadPixels(new Rect(0, 0, palette.width, palette.height), 0, 0);
                copy.Apply();
                var pixels = copy.GetPixels32();
                var best = 0;
                var distance = int.MaxValue;
                for (var i = 0; i < pixels.Length; i++)
                {
                    var p = pixels[i];
                    var d = (255 - p.r) * (255 - p.r) + (255 - p.g) * (255 - p.g) + (255 - p.b) * (255 - p.b);
                    if (d >= distance) continue;
                    best = i;
                    distance = d;
                }
                return new Vector2((best % palette.width + 0.5f) / palette.width, (best / palette.width + 0.5f) / palette.height);
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.DestroyImmediate(copy);
            }
        }

        internal static Mesh CreateCliff()
        {
            var mesh = new Facets("IceColumn");
            var ring = new[] { new Vector3(-0.35f, 0f, -0.5f), new Vector3(0.35f, 0f, -0.5f),
                new Vector3(0.5f, 0f, -0.35f), new Vector3(0.5f, 0f, 0.35f), new Vector3(0.35f, 0f, 0.5f),
                new Vector3(-0.35f, 0f, 0.5f), new Vector3(-0.5f, 0f, 0.35f), new Vector3(-0.5f, 0f, -0.35f) };
            for (var i = 0; i < ring.Length; i++)
            {
                var a = ring[i];
                var b = ring[(i + 1) % ring.Length];
                mesh.Quad(a, a + Vector3.up, b + Vector3.up, b);
                mesh.Triangle(Vector3.up, b + Vector3.up, a + Vector3.up);
                mesh.Triangle(Vector3.zero, a, b);
            }
            return mesh.Build();
        }

        internal static Mesh CreateHill()
        {
            var mesh = new Facets("SnowHill");
            const int sides = 12;
            var radii = new[] { 1f, 0.65f, 0.3f };
            var heights = new[] { 0f, 0.35f, 0.7f };
            for (var i = 0; i < sides; i++)
            {
                var a = 2f * Mathf.PI * i / sides;
                var b = 2f * Mathf.PI * (i + 1) / sides;
                for (var ring = 0; ring < radii.Length - 1; ring++)
                    mesh.Quad(Point(a, radii[ring], heights[ring]), Point(a, radii[ring + 1], heights[ring + 1]),
                        Point(b, radii[ring + 1], heights[ring + 1]), Point(b, radii[ring], heights[ring]));
                mesh.Triangle(Point(a, 0.3f, 0.7f), Vector3.up, Point(b, 0.3f, 0.7f));
                mesh.Triangle(Vector3.zero, Point(a, 1f, 0f), Point(b, 1f, 0f));
            }
            return mesh.Build();
        }

        internal static Mesh CreateCone()
        {
            var mesh = new Facets("SnowCap");
            const int sides = 10;
            for (var i = 0; i < sides; i++)
            {
                var a = Point(2f * Mathf.PI * i / sides, 0.5f, 0f);
                var b = Point(2f * Mathf.PI * (i + 1) / sides, 0.5f, 0f);
                mesh.Triangle(a, Vector3.up, b);
                mesh.Triangle(Vector3.zero, a, b);
            }
            return mesh.Build();
        }

        static Vector3 Point(float angle, float radius, float height) =>
            new(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius);

        sealed class Facets
        {
            readonly string _name;
            readonly List<Vector3> _vertices = new();
            readonly List<int> _triangles = new();
            readonly List<Vector2> _uvs = new();
            internal Facets(string name) => _name = name;
            internal void Triangle(Vector3 a, Vector3 b, Vector3 c)
            {
                foreach (var v in new[] { a, b, c })
                {
                    _triangles.Add(_vertices.Count);
                    _vertices.Add(v);
                    _uvs.Add(new Vector2(v.x + 0.5f, v.z + 0.5f));
                }
            }
            internal void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                Triangle(a, b, c);
                Triangle(a, c, d);
            }
            internal Mesh Build()
            {
                var mesh = new Mesh { name = _name };
                mesh.SetVertices(_vertices);
                mesh.SetTriangles(_triangles, 0);
                mesh.SetUVs(0, _uvs);
                mesh.RecalculateNormals(); // Separate vertices keep the intended flat facets.
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
