using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>Import original ice imagery and create new lit materials/render meshes. Existing tuning stays intact.</summary>
    internal static class LakeIceTextureAssets
    {
        internal const string TextureFolder = "Assets/_Project/Art/Textures/LakeIce";
        internal const string AlbedoPath = TextureFolder + "/CrackedIce_Albedo.png";
        internal const string NormalPath = TextureFolder + "/CrackedIce_NormalSource.png";
        internal const string MeshFolder = TextureFolder + "/ProjectedMeshes";
        internal const string MaterialFolder = "Assets/_Project/Materials/LakeIceTexture";
        const string ImportStamp = "LakeIceTexture-v1";

        internal static Material Ground => Load("GroundIce");
        internal static Material Wall => Load("WallIce");
        internal static Material DeepWall => Load("DeepWallIce");
        internal static Material Marked => Load("MarkedIce");
        static Material Load(string name) => AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/" + name + ".mat");

        internal static void Ensure()
        {
            foreach (var name in new[] { "GroundIce", "WallIce", "DeepWallIce", "MarkedIce" })
                Check<Material>(MaterialFolder + "/" + name + ".mat");
            Import(AlbedoPath, normal: false);
            Import(NormalPath, normal: true);
            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(AlbedoPath);
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(NormalPath);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (albedo == null || normal == null || shader == null)
                throw new InvalidOperationException("[Magic] Import the original ice PNGs and URP Lit shader before applying ice textures.");
            MagicMenuUtil.EnsureFolder(MaterialFolder);
            MagicMenuUtil.EnsureFolder(MeshFolder);
            MagicMenuUtil.EnsureTextFile(MeshFolder + "/.gitkeep", ""); // Keep its metadata paired even if every custom surface is skipped.
            CreateMaterial("GroundIce", Color.white, 5f, 0.75f, shader, albedo, normal);
            CreateMaterial("WallIce", new Color(0.88f, 0.97f, 1f), 4f, 0.65f, shader, albedo, normal);
            CreateMaterial("DeepWallIce", new Color(0.5f, 0.7f, 0.85f), 4f, 0.55f, shader, albedo, normal);
            CreateMaterial("MarkedIce", new Color(0.65f, 0.8f, 0.9f), 5f, 0.82f, shader, albedo, normal);
        }

        internal static void Import(string path, bool normal, string importStamp = ImportStamp, float heightScale = 0.03f)
        {
            if (!File.Exists(path))
                throw new InvalidOperationException("[Magic] Missing original texture " + path);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
                throw new InvalidOperationException("[Magic] Could not import " + path);
            if (importer.userData == importStamp)
                return; // Keep later human import tuning.
            if (!string.IsNullOrEmpty(importer.userData))
                throw new InvalidOperationException("[Magic] Custom import metadata kept on " + path + "; review it manually.");
            importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.sRGBTexture = !normal;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 4;
            importer.mipmapEnabled = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;
            importer.isReadable = false;
            if (normal)
            {
                importer.convertToNormalmap = true;
                importer.heightmapScale = heightScale;
                importer.normalmapFilter = TextureImporterNormalFilter.Standard;
            }
            importer.userData = importStamp;
            importer.SaveAndReimport(); // Unity writes metadata; neither source PNG is edited.
            MagicMenuUtil.Log("Configured repeat/mip import for " + path + (normal ? " (height-derived normal)." : "."));
        }

        static void CreateMaterial(string name, Color tint, float tileMetres, float smoothness, Shader shader,
            Texture2D albedo, Texture2D normal)
        {
            var path = MaterialFolder + "/" + name + ".mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null)
            {
                MagicMenuUtil.Log("Skipped (exists; kept tuning) " + path);
                return;
            }
            var material = new Material(shader) { name = name, color = tint, enableInstancing = true };
            material.SetTexture("_BaseMap", albedo);
            material.SetTexture("_BumpMap", normal);
            material.SetTextureScale("_BaseMap", Vector2.one / tileMetres);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_BumpScale", 0.3f);
            material.EnableKeyword("_NORMALMAP");
            AssetDatabase.CreateAsset(material, path);
            MagicMenuUtil.Log("Created " + path);
        }

        internal static Mesh ProjectedMesh(Mesh source, Matrix4x4 objectToWorld, string folder = MeshFolder, string prefix = "IceUV_")
        {
            if (source == null || !source.isReadable || source.normals.Length != source.vertexCount ||
                Mathf.Abs(objectToWorld.determinant) < 0.0000001f)
                return null;
            var signature = new StringBuilder();
            foreach (var value in source.vertices) Append(signature, value);
            foreach (var value in source.normals) Append(signature, value);
            foreach (var value in source.triangles) signature.Append(value).Append(',');
            for (var i = 0; i < 16; i++)
                signature.Append((Mathf.Round(objectToWorld[i] * 10000f) / 10000f).ToString("R", CultureInfo.InvariantCulture)).Append(',');
            // Geometry+transform only: a projected copy has the same identity on rerun, regardless of its UVs/name.
            var path = folder + "/" + prefix + Hash128.Compute(signature.ToString()) + ".asset";
            Check<Mesh>(path);
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;
            var mesh = CreateProjectedMesh(source, objectToWorld);
            mesh.name = Path.GetFileNameWithoutExtension(path);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        /// <summary>Render-only copy with nondegenerate world-metre UVs on ground and vertical faces.</summary>
        internal static Mesh CreateProjectedMesh(Mesh source, Matrix4x4 objectToWorld)
        {
            var mesh = UnityEngine.Object.Instantiate(source);
            var vertices = mesh.vertices;
            if (mesh.normals.Length != vertices.Length) mesh.RecalculateNormals();
            var normals = mesh.normals;
            var normalMatrix = objectToWorld.inverse.transpose;
            var uv = new Vector2[vertices.Length];
            for (var i = 0; i < vertices.Length; i++)
            {
                var point = objectToWorld.MultiplyPoint3x4(vertices[i]);
                var normal = normalMatrix.MultiplyVector(normals[i]).normalized;
                var abs = new Vector3(Mathf.Abs(normal.x), Mathf.Abs(normal.y), Mathf.Abs(normal.z));
                uv[i] = abs.y >= abs.x && abs.y >= abs.z ? new Vector2(point.x, point.z)
                    : abs.x > abs.z ? new Vector2(point.z, point.y) : new Vector2(point.x, point.y);
            }
            mesh.uv = uv;
            mesh.RecalculateTangents();
            return mesh;
        }

        static void Append(StringBuilder text, Vector3 value)
        {
            text.Append(value.x.ToString("R", CultureInfo.InvariantCulture)).Append(',')
                .Append(value.y.ToString("R", CultureInfo.InvariantCulture)).Append(',')
                .Append(value.z.ToString("R", CultureInfo.InvariantCulture)).Append(';');
        }

        static void Check<T>(string path) where T : UnityEngine.Object
        {
            if ((File.Exists(path) || Directory.Exists(path) || AssetDatabase.LoadMainAssetAtPath(path) != null) &&
                AssetDatabase.LoadAssetAtPath<T>(path) == null)
                throw new InvalidOperationException("[Magic] Existing file has a different type; preserved " + path);
        }
    }
}
