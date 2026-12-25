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
    /// <summary>Granite selection is structural, not a global recolouring of gray materials or guardian proxies.</summary>
    public class LakeGraniteTextureTests
    {
        Scene _scene;
        Material _tower, _stone, _snow, _ice, _custom, _textured;
        PhysicsMaterial _physics;
        MethodInfo _collect;

        [SetUp]
        public void SetUp()
        {
            _scene = EditorSceneManager.NewPreviewScene();
            _tower = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/LakeGreybox/Tower.mat");
            _stone = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Placeholder/Stone.mat");
            _snow = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/LakeLandscape/Snow.mat");
            _ice = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/LakeLandscape/Ice.mat");
            foreach (var material in new[] { _tower, _stone, _snow, _ice })
                Assert.That(material, Is.Not.Null);
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Assert.That(shader, Is.Not.Null);
            _custom = new Material(shader) { name = "Human granite replacement", color = Color.magenta };
            _textured = new Material(shader) { name = "Textured granite fixture" };
            _physics = new PhysicsMaterial("Authored granite collision") { dynamicFriction = 0.37f };
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("Project3DGP.EditorTools.LakeGraniteTextureMenu"))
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
        public void SelectsStructuralStone_WithoutTexturingGuardianRocksOrOtherGrayObjects()
        {
            var expected = new[]
            {
                Part("Environment/Boundary/LakeGreybox/DirectShotBlocker", _tower),
                Part("Environment/Props/LakeGreybox/RescueTower/Body", _tower),
                Part("Gameplay/Exit/Gate/Visual/PillarLeft", _stone),
                Part("Gameplay/Exit/Gate/Visual/PillarRight", _stone),
                Part("Gameplay/Exit/Gate/Visual/Beam", _stone),
                Part("Gameplay/Goal/RescueSwitch/Visual/Base", _stone),
                Part("Gameplay/Goal/EastSwitch/Visual/Base", _stone),
            };
            var excluded = new[]
            {
                Part("Gameplay/Hazards/GuardianPlaceholder/Body", _tower),
                Part("Environment/Props/LakeLandscape/SnowRocks/Rock/Visual", _stone),
                Part("UI/GrayBlock", _stone),
                Part("Environment/Props/LakeGreybox/RescueTower/SnowCap", _snow),
                Part("Gameplay/Exit/Gate/Visual/IceDecoration", _ice),
                Part("Gameplay/Goal/RescueSwitch/Visual/CustomHandle", _custom),
            };

            var selected = Collect();

            CollectionAssert.AreEquivalent(expected, selected);
            foreach (var renderer in excluded)
                Assert.That(selected, Has.No.Member(renderer), renderer.name + " is not a structural granite target.");
        }

        [Test]
        public void RerunKeepsTexturedStructuralTargets_AndPreservesCustomReplacements()
        {
            var original = Part("Environment/Boundary/LakeGreybox/DirectShotBlocker", _tower);
            var textured = Part("Gameplay/Exit/Gate/Visual/Beam", _textured);
            var custom = Part("Environment/Props/LakeGreybox/RescueTower/Body", _custom);
            var unrelated = Part("Gameplay/Hazards/GuardianPlaceholder/Body", _textured);
            var count = ObjectCount();

            CollectionAssert.AreEquivalent(new[] { original, textured }, Collect());
            CollectionAssert.AreEquivalent(new[] { original, textured }, Collect());

            Assert.That(custom.sharedMaterial, Is.SameAs(_custom));
            Assert.That(unrelated.sharedMaterial, Is.SameAs(_textured));
            Assert.That(ObjectCount(), Is.EqualTo(count));
        }

        [Test]
        public void SelectionPreservesSourceMaterialsMeshCollisionAndAuthoredTransforms()
        {
            var renderer = Part("Environment/Props/LakeGreybox/RescueTower/Body", _tower);
            renderer.transform.localPosition = new Vector3(5f, 3f, 21f);
            renderer.transform.localScale = new Vector3(3f, 6f, 3f);
            var filter = renderer.GetComponent<MeshFilter>();
            var collider = renderer.GetComponent<BoxCollider>();
            collider.sharedMaterial = _physics;
            collider.enabled = false;
            collider.isTrigger = true;
            var mesh = filter.sharedMesh;
            var colour = _tower.color;
            var tiling = _tower.GetTextureScale("_BaseMap");
            var offset = _tower.GetTextureOffset("_BaseMap");
            var count = ObjectCount();

            Assert.That(Collect(), Has.Member(renderer));

            Assert.That(renderer.sharedMaterial, Is.SameAs(_tower));
            Assert.That(filter.sharedMesh, Is.SameAs(mesh));
            Assert.That(collider.sharedMaterial, Is.SameAs(_physics));
            Assert.That(collider.enabled, Is.False);
            Assert.That(collider.isTrigger, Is.True);
            Assert.That(renderer.gameObject.activeSelf, Is.True);
            Assert.That(renderer.transform.localPosition, Is.EqualTo(new Vector3(5f, 3f, 21f)));
            Assert.That(renderer.transform.localScale, Is.EqualTo(new Vector3(3f, 6f, 3f)));
            Assert.That(_physics.dynamicFriction, Is.EqualTo(0.37f));
            Assert.That(_tower.color, Is.EqualTo(colour));
            Assert.That(_tower.GetTextureScale("_BaseMap"), Is.EqualTo(tiling));
            Assert.That(_tower.GetTextureOffset("_BaseMap"), Is.EqualTo(offset));
            Assert.That(ObjectCount(), Is.EqualTo(count));
        }

        List<MeshRenderer> Collect() => (List<MeshRenderer>)_collect.Invoke(null, new object[] { _scene, _textured });
        int ObjectCount() => _scene.GetRootGameObjects().Sum(root => root.GetComponentsInChildren<Transform>(true).Length);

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
