using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Game.Golf;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project3DGP.Game.Tests
{
    /// <summary>Scratch-only asset and create-only Editor setup checks for #17.</summary>
    public class SurfacePhysicsTests
    {
        const string EditorTypeName = "Project3DGP.EditorTools.SurfacePhysicsPresetsMenu";
        readonly List<PhysicsMaterial> _materials = new();
        readonly List<Material> _visuals = new();
        readonly List<Scene> _scenes = new();
        string _folder;
        Type _editorType;
        GameObject _template;
        Object[] _selectionBefore;


        [SetUp]
        public void SetUp()
        {
            _selectionBefore = Selection.objects;
            _editorType = EditorType(EditorTypeName);
            Assert.That(_editorType, Is.Not.Null, "The Magic preset tool must be compiled before these tests run.");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var scene in _scenes)
                if (scene.IsValid() && scene.isLoaded)
                    EditorSceneManager.ClosePreviewScene(scene);
            _scenes.Clear();
            foreach (var material in _materials)
                if (material != null)
                    Object.DestroyImmediate(material);
            _materials.Clear();
            foreach (var material in _visuals)
                if (material != null)
                    Object.DestroyImmediate(material);
            _visuals.Clear();
            if (!string.IsNullOrEmpty(_folder) && AssetDatabase.IsValidFolder(_folder))
                AssetDatabase.DeleteAsset(_folder);
            _folder = null;
            Selection.objects = _selectionBefore;
        }

        [Test]
        public void AuthoredRamp_RerunPreservesExistingRootAndEditedObjects()
        {
            var scene = EditorScene();
            var root = BuildRamp(scene, out var presets, out var visuals);
            var block = root.transform.Find("Grass Friction/Grass Sliding Block");
            var editedPosition = block.position + new Vector3(0.3f, 0.7f, 0.2f);
            block.position = editedPosition;
            var objectCount = root.GetComponentsInChildren<Transform>(true).Length;

            InvokeRampBuild(scene, presets, visuals);

            Assert.That(scene.GetRootGameObjects(), Has.Length.EqualTo(2));
            Assert.That(FindRoot(scene), Is.SameAs(root));
            Assert.That(root.GetComponentsInChildren<Transform>(true), Has.Length.EqualTo(objectCount));
            Assert.That(block.position, Is.EqualTo(editedPosition));
        }

        [Test]
        public void EnsurePreset_RerunPreservesTunedValuesAndGuid()
        {
            CreateTemporaryFolder();
            var material = EnsurePreset("Ice");
            var path = AssetDatabase.GetAssetPath(material);
            Assert.That(path, Is.EqualTo(_folder + "/Ice.physicMaterial"));
            var guid = AssetDatabase.AssetPathToGUID(path);
            material.dynamicFriction = 0.13f;
            material.staticFriction = 0.19f;
            material.bounciness = 0.27f;
            material.frictionCombine = PhysicsMaterialCombine.Multiply;
            material.bounceCombine = PhysicsMaterialCombine.Average;
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();

            var again = EnsurePreset("Ice");

            Assert.That(again, Is.SameAs(material));
            Assert.That(AssetDatabase.AssetPathToGUID(path), Is.EqualTo(guid));
            Assert.That(again.dynamicFriction, Is.EqualTo(0.13f).Within(0.0001f));
            Assert.That(again.staticFriction, Is.EqualTo(0.19f).Within(0.0001f));
            Assert.That(again.bounciness, Is.EqualTo(0.27f).Within(0.0001f));
            Assert.That(again.frictionCombine, Is.EqualTo(PhysicsMaterialCombine.Multiply));
            Assert.That(again.bounceCombine, Is.EqualTo(PhysicsMaterialCombine.Average));
        }

        [Test]
        public void EnsurePreset_RejectsConflictingFolderWithoutReplacingIt()
        {
            CreateTemporaryFolder();
            var path = _folder + "/Ice.physicMaterial";
            AssetDatabase.CreateFolder(_folder, "Ice.physicMaterial");
            var guid = AssetDatabase.AssetPathToGUID(path);

            var error = Assert.Throws<TargetInvocationException>(() => EnsurePreset("Ice"));

            Assert.That(error.InnerException, Is.TypeOf<InvalidOperationException>());
            Assert.That(AssetDatabase.IsValidFolder(path), Is.True);
            Assert.That(AssetDatabase.AssetPathToGUID(path), Is.EqualTo(guid));
        }

        PhysicsMaterial CreateMaterial(string name)
        {
            var method = _editorType.GetMethod("CreateMaterial", BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            var material = (PhysicsMaterial)method.Invoke(null, new object[] { name });
            _materials.Add(material);
            return material;
        }

        static Type EditorType(string name)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = assembly.GetType(name);
                if (type != null)
                    return type;
            }
            return null;
        }

        GameObject BuildRamp(Scene scene, out PhysicsMaterial[] presets, out Material[] visuals)
        {
            presets = new[] { CreateMaterial("Grass"), CreateMaterial("Sand"), CreateMaterial("Ice"),
                CreateMaterial("Wall"), CreateMaterial("Water") };
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Assert.That(shader, Is.Not.Null);
            var visual = new Material(shader);
            _visuals.Add(visual);
            visuals = new[] { visual, visual, visual, visual, visual };
            InvokeRampBuild(scene, presets, visuals);
            return FindRoot(scene);
        }

        void InvokeRampBuild(Scene scene, PhysicsMaterial[] presets, Material[] visuals)
        {
            if (_template == null)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Shared/GolfBall.prefab");
                Assert.That(prefab, Is.Not.Null);
                _template = Object.Instantiate(prefab);
                _template.name = "Inactive scratch ball template";
                _template.SetActive(false);
                SceneManager.MoveGameObjectToScene(_template, scene);
                _template.GetComponent<SphereCollider>().sharedMaterial = ActualBallMaterial();
            }
            var type = EditorType("Project3DGP.EditorTools.SurfacePhysicsRampMenu");
            Assert.That(type, Is.Not.Null);
            var build = type.GetMethod("Build", BindingFlags.Public | BindingFlags.Static);
            Assert.That(build, Is.Not.Null);
            build.Invoke(null, new object[] { scene, _template, presets, visuals });
        }

        static GameObject FindRoot(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == "Surface Physics Ramp")
                    return root;
            Assert.Fail("Missing authored surface ramp root.");
            return null;
        }

        PhysicsMaterial ActualBallMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>("Assets/_Project/Prefabs/Shared/Ball.physicMaterial");
            if (material != null)
                return material;
            CreateTemporaryFolder();
            var path = _folder + "/Ball.physicMaterial";
            Assert.That(AssetDatabase.CopyAsset("Assets/_Project/Prefabs/Shared/Ball.physicsMaterial", path), Is.True);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
            Assert.That(material, Is.Not.Null, "Import the actual legacy ball settings in an isolated scratch asset.");
            return material;
        }

        PhysicsMaterial EnsurePreset(string name)
        {
            var method = _editorType.GetMethod("EnsurePreset", BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return (PhysicsMaterial)method.Invoke(null, new object[] { name, _folder });
        }

        void CreateTemporaryFolder()
        {
            if (!string.IsNullOrEmpty(_folder))
                return;
            _folder = "Assets/__SurfacePhysicsTests_" + Guid.NewGuid().ToString("N");
            AssetDatabase.CreateFolder("Assets", _folder.Substring("Assets/".Length));
        }

        Scene EditorScene()
        {
            var scene = EditorSceneManager.NewPreviewScene();
            _scenes.Add(scene);
            return scene;
        }
    }
}
