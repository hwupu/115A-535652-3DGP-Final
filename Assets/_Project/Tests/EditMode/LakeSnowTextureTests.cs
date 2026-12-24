using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Snow surfacing must distinguish authored snow from other white objects and preserve the scene.</summary>
    public class LakeSnowTextureTests
    {
        Scene _scene;
        Material _landscapeSnow, _greyboxSnow, _ice, _custom, _textured;
        PhysicsMaterial _physics;
        MethodInfo _collect;

        [SetUp]
        public void SetUp()
        {
            _scene = EditorSceneManager.NewPreviewScene();
            _landscapeSnow = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/LakeLandscape/Snow.mat");
            _greyboxSnow = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/LakeGreybox/Snow.mat");
            _ice = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/LakeLandscape/Ice.mat");
            Assert.That(_landscapeSnow, Is.Not.Null);
            Assert.That(_greyboxSnow, Is.Not.Null);
            Assert.That(_ice, Is.Not.Null);
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Assert.That(shader, Is.Not.Null);
            _custom = new Material(shader) { name = "Human snow replacement", color = Color.magenta };
            _textured = new Material(shader) { name = "Textured snow fixture" };
            _physics = new PhysicsMaterial("Human friction tuning") { dynamicFriction = 0.37f };
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("Project3DGP.EditorTools.LakeSnowTextureMenu"))
                .FirstOrDefault(t => t != null);
            Assert.That(type, Is.Not.Null);
            _collect = type.GetMethod("CollectTargets", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.That(_collect, Is.Not.Null);
        }

        [TearDown]
        public void TearDown()
        {
            if (_scene.IsValid() && _scene.isLoaded)
                EditorSceneManager.ClosePreviewScene(_scene);
            foreach (var item in new Object[] { _custom, _textured, _physics })
                if (item != null) Object.DestroyImmediate(item);
        }

        [Test]
        public void SelectsAuthoredSnowReliefAndCaps_WhileExcludingWhiteGameplayPropsAndIceWalls()
        {
            var expected = new List<MeshRenderer>
            {
                Part("Environment/Course/LakeLandscape/SnowHill", _landscapeSnow),
                Part("Environment/Boundary/LakeLandscape/Column_SnowCap", _landscapeSnow),
                Part("Environment/Props/LakeLandscape/SnowPines/Pine/SnowCap", _landscapeSnow),
                Part("Environment/Props/LakeGreybox/RescueTower/SnowCap", _greyboxSnow),
            };
            for (var i = 1; i <= 4; i++)
                expected.Add(Part($"Environment/Course/LakeGreybox/IceShelf_{i:00}", _greyboxSnow));
            var flag = Part("Gameplay/Goal/Cup/LakeFlag/Pin", _greyboxSnow);
            var rim = Part("Environment/Boundary/LakeGreybox/Rim_North", _greyboxSnow);
            var iceWall = Part("Environment/Boundary/LakeLandscape/Column", _ice);
            var pineBody = Part("Environment/Props/LakeLandscape/SnowPines/Pine/Body", _custom);

            var selected = Collect();

            CollectionAssert.AreEquivalent(expected, selected);
            foreach (var other in new[] { flag, rim, iceWall, pineBody })
                Assert.That(selected, Has.No.Member(other), other.name + " is not an authored snow surface.");
        }

        [Test]
        public void RerunIncludesAlreadyTexturedSnow_AndKeepsHumanReplacementsOutOfTheBatch()
        {
            var original = Part("Environment/Course/LakeLandscape/Hill", _landscapeSnow);
            var textured = Part("Environment/Props/LakeLandscape/SnowRocks/Rock/SnowCap", _textured);
            var custom = Part("Environment/Boundary/LakeLandscape/Column_SnowCap", _custom);
            var whiteProp = Part("Gameplay/Goal/Cup/LakeFlag/Pin", _textured);
            var count = _scene.GetRootGameObjects().Sum(root => root.GetComponentsInChildren<Transform>(true).Length);

            CollectionAssert.AreEquivalent(new[] { original, textured }, Collect());
            CollectionAssert.AreEquivalent(new[] { original, textured }, Collect());

            Assert.That(custom.sharedMaterial, Is.SameAs(_custom));
            Assert.That(whiteProp.sharedMaterial, Is.SameAs(_textured));
            Assert.That(_scene.GetRootGameObjects().Sum(root => root.GetComponentsInChildren<Transform>(true).Length), Is.EqualTo(count));
        }

        [Test]
        public void SelectionDoesNotAlterRenderGeometryPhysicsTransformsOrSourceMaterials()
        {
            var snow = Part("Environment/Course/LakeLandscape/Hill", _landscapeSnow);
            snow.transform.localPosition = new Vector3(-17f, 0.2f, 8f);
            snow.transform.localScale = new Vector3(5f, 2.5f, 4f);
            var filter = snow.GetComponent<MeshFilter>();
            var collider = snow.GetComponent<BoxCollider>();
            collider.sharedMaterial = _physics;
            var mesh = filter.sharedMesh;
            var colour = _landscapeSnow.color;
            var tiling = _landscapeSnow.GetTextureScale("_BaseMap");
            var offset = _landscapeSnow.GetTextureOffset("_BaseMap");

            Assert.That(Collect(), Has.Member(snow));

            Assert.That(snow.sharedMaterial, Is.SameAs(_landscapeSnow));
            Assert.That(filter.sharedMesh, Is.SameAs(mesh));
            Assert.That(collider.sharedMaterial, Is.SameAs(_physics));
            Assert.That(collider.enabled && !collider.isTrigger && snow.gameObject.activeSelf, Is.True);
            Assert.That(snow.transform.localPosition, Is.EqualTo(new Vector3(-17f, 0.2f, 8f)));
            Assert.That(snow.transform.localScale, Is.EqualTo(new Vector3(5f, 2.5f, 4f)));
            Assert.That(_physics.dynamicFriction, Is.EqualTo(0.37f));
            Assert.That(_landscapeSnow.color, Is.EqualTo(colour));
            Assert.That(_landscapeSnow.GetTextureScale("_BaseMap"), Is.EqualTo(tiling));
            Assert.That(_landscapeSnow.GetTextureOffset("_BaseMap"), Is.EqualTo(offset));
        }

        List<MeshRenderer> Collect() => (List<MeshRenderer>)_collect.Invoke(null, new object[] { _scene, _textured });

        MeshRenderer Part(string path, Material material)
        {
            var pieces = path.Split('/');
            Transform parent = null;
            for (var i = 0; i < pieces.Length - 1; i++)
            {
                var existing = parent == null
                    ? _scene.GetRootGameObjects().FirstOrDefault(root => root.name == pieces[i])?.transform
                    : parent.Find(pieces[i]);
                if (existing == null)
                {
                    var group = new GameObject(pieces[i]);
                    SceneManager.MoveGameObjectToScene(group, _scene);
                    group.transform.SetParent(parent, false);
                    existing = group.transform;
                }
                parent = existing;
            }
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            SceneManager.MoveGameObjectToScene(go, _scene);
            go.name = pieces.Last();
            go.transform.SetParent(parent, false);
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            return renderer;
        }
    }
}
