using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Ice UVs must resolve wall fractures without altering the rendered/colliding surface geometry.</summary>
    public class LakeIceTextureTests
    {
        readonly List<Mesh> _meshes = new();
        MethodInfo _project;

        [SetUp]
        public void SetUp()
        {
            _project = EditorType("Project3DGP.EditorTools.LakeIceTextureAssets")
                .GetMethod("CreateProjectedMesh", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.That(_project, Is.Not.Null);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var mesh in _meshes)
                if (mesh != null) Object.DestroyImmediate(mesh);
            _meshes.Clear();
        }

        [Test]
        public void CliffWalls_HaveUsableTextureAreaAndNormalMapTangents_InsteadOfCollapsedVerticalUvs()
        {
            var source = Cliff();
            var result = Project(source, Matrix4x4.TRS(new Vector3(3f, 0f, 9f), Quaternion.Euler(0f, 17f, 0f),
                new Vector3(4.4f, 3.7f, 4.4f)));
            var indices = source.triangles;
            var oldUv = source.uv;
            var uv = result.uv;
            var normals = result.normals;
            var collapsedWalls = 0;
            for (var i = 0; i < indices.Length; i += 3)
            {
                var a = indices[i];
                var b = indices[i + 1];
                var c = indices[i + 2];
                if (Mathf.Abs(normals[a].y) < 0.1f && Area(oldUv[a], oldUv[b], oldUv[c]) < 0.000001f)
                    collapsedWalls++;
                Assert.That(Area(uv[a], uv[b], uv[c]), Is.GreaterThan(0.000001f),
                    "Every visible cliff face needs two texture dimensions, including vertical sides.");
            }
            Assert.That(collapsedWalls, Is.GreaterThan(0), "The fixture must include the original vertical-UV regression.");
            Assert.That(result.tangents, Has.Length.EqualTo(result.vertexCount));
            for (var i = 0; i < result.vertexCount; i++)
            {
                var tangent = result.tangents[i];
                var direction = new Vector3(tangent.x, tangent.y, tangent.z);
                Assert.That(Finite(tangent.x) && Finite(tangent.y) && Finite(tangent.z) && Finite(tangent.w), Is.True);
                Assert.That(direction.magnitude, Is.EqualTo(1f).Within(0.001f));
                Assert.That(Vector3.Dot(direction, normals[i]), Is.EqualTo(0f).Within(0.001f));
            }
        }

        [Test]
        public void EqualWorldMetres_HaveConsistentTextureDensity_AndAdjacentPiecesMeetAtTheSameUv()
        {
            var source = WallQuad();
            var baseUv = Project(source, Matrix4x4.identity).uv;
            var scaledUv = Project(source, Matrix4x4.TRS(new Vector3(4f, 7f, 9f), Quaternion.identity,
                new Vector3(2f, 3f, 4f))).uv;
            Assert.That(Vector2.Distance(scaledUv[0], scaledUv[1]) / Vector2.Distance(baseUv[0], baseUv[1]),
                Is.EqualTo(3f).Within(0.0001f), "A tripled wall height must keep the texture's metre scale.");
            Assert.That(Vector2.Distance(scaledUv[1], scaledUv[2]) / Vector2.Distance(baseUv[1], baseUv[2]),
                Is.EqualTo(4f).Within(0.0001f), "A quadrupled wall width must keep the texture's metre scale.");

            var nextUv = Project(source, Matrix4x4.Translate(new Vector3(0f, 0f, 3f))).uv;
            Assert.That(Vector2.Distance(baseUv[2], nextUv[1]), Is.LessThan(0.0001f));
            Assert.That(Vector2.Distance(baseUv[3], nextUv[0]), Is.LessThan(0.0001f),
                "Adjacent pieces should sample the same texture coordinates at their common world edge.");
        }

        [Test]
        public void RotatedMirroredNonuniformGeometry_UsesTheLargestFaceProjection_WithoutChangingTheSource()
        {
            var source = Cliff();
            var vertices = source.vertices;
            var normals = source.normals;
            var uv = source.uv;
            var indices = source.triangles;
            var originalTangents = source.tangents;
            var calibration = WallQuad();
            var flatUv = Project(calibration, Matrix4x4.identity).uv;
            var density = Area(flatUv[0], flatUv[1], flatUv[2]) /
                          WorldArea(calibration.vertices[0], calibration.vertices[1], calibration.vertices[2]);
            var transform = Matrix4x4.TRS(new Vector3(-13f, 2f, 8f), Quaternion.Euler(15f, 37f, 11f),
                new Vector3(-2f, 3f, 0.75f));
            var result = Project(source, transform);
            var projectedUv = result.uv;
            Assert.That(result, Is.Not.SameAs(source));
            CollectionAssert.AreEqual(vertices, source.vertices);
            CollectionAssert.AreEqual(normals, source.normals);
            CollectionAssert.AreEqual(uv, source.uv);
            CollectionAssert.AreEqual(indices, source.triangles);
            CollectionAssert.AreEqual(originalTangents, source.tangents);
            CollectionAssert.AreEqual(vertices, result.vertices, "Only UV/tangent data should change.");
            CollectionAssert.AreEqual(normals, result.normals);
            CollectionAssert.AreEqual(indices, result.triangles);

            for (var i = 0; i < indices.Length; i += 3)
            {
                var a = transform.MultiplyPoint3x4(vertices[indices[i]]);
                var b = transform.MultiplyPoint3x4(vertices[indices[i + 1]]);
                var c = transform.MultiplyPoint3x4(vertices[indices[i + 2]]);
                var normal = Vector3.Cross(b - a, c - a).normalized;
                var largestProjection = Mathf.Max(Mathf.Abs(normal.x), Mathf.Abs(normal.y), Mathf.Abs(normal.z));
                var expected = WorldArea(a, b, c) * largestProjection * density;
                var actual = Area(projectedUv[indices[i]], projectedUv[indices[i + 1]], projectedUv[indices[i + 2]]);
                Assert.That(actual, Is.EqualTo(expected).Within(Mathf.Max(0.00001f, expected * 0.001f)),
                    "Mirrored/nonuniform transforms must choose a stable face projection at the same metre density.");
            }
        }

        Mesh Cliff()
        {
            var factory = EditorType("Project3DGP.EditorTools.LakeLandscapeAssets")
                .GetMethod("CreateCliff", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.That(factory, Is.Not.Null);
            return Keep((Mesh)factory.Invoke(null, null));
        }

        Mesh WallQuad()
        {
            var mesh = new Mesh { name = "Vertical wall texture fixture" };
            mesh.vertices = new[] { Vector3.zero, new Vector3(0f, 2f, 0f), new Vector3(0f, 2f, 3f), new Vector3(0f, 0f, 3f) };
            mesh.normals = Enumerable.Repeat(Vector3.right, 4).ToArray();
            mesh.uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();
            return Keep(mesh);
        }

        Mesh Project(Mesh source, Matrix4x4 transform) => Keep((Mesh)_project.Invoke(null, new object[] { source, transform }));
        Mesh Keep(Mesh mesh) { _meshes.Add(mesh); return mesh; }

        static Type EditorType(string name)
        {
            var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).FirstOrDefault(t => t != null);
            Assert.That(type, Is.Not.Null, name);
            return type;
        }

        static float Area(Vector2 a, Vector2 b, Vector2 c) => Mathf.Abs((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x)) * 0.5f;
        static float WorldArea(Vector3 a, Vector3 b, Vector3 c) => Vector3.Cross(b - a, c - a).magnitude * 0.5f;
        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
