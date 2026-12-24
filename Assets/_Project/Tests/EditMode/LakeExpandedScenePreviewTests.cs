using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.Game.Tests
{
    /// <summary>Build the north basin on the real saved Lake in an unsaved preview, using registered assets read-only.</summary>
    public class LakeExpandedScenePreviewTests
    {
        const string ScenePath = "Assets/_Project/Scenes/L3_Lake.unity";
        readonly Dictionary<string, byte[]> _sourceFiles = new();
        Scene _scene;
        int _undoStart = -1;

        [SetUp]
        public void SetUp()
        {
            _sourceFiles[ScenePath] = File.ReadAllBytes(ScenePath);
            _scene = EditorSceneManager.OpenPreviewScene(ScenePath);
            Undo.IncrementCurrentGroup();
            _undoStart = Undo.GetCurrentGroup();
        }

        [TearDown]
        public void TearDown()
        {
            if (_undoStart >= 0) Undo.RevertAllDownToGroup(_undoStart);
            if (_scene.IsValid() && _scene.isLoaded) EditorSceneManager.ClosePreviewScene(_scene);
            foreach (var source in _sourceFiles)
                CollectionAssert.AreEqual(source.Value, File.ReadAllBytes(source.Key), "Preview changed source asset " + source.Key);
            _sourceFiles.Clear();
            _undoStart = -1;
        }

        [Test]
        public void ActualSavedLake_ExpandsAndPassesAllThreeAudits_WithoutSavingOrGeneratingAssets()
        {
            var ground = Find("Environment/Course/Ground");
            var groundPose = EditorJsonUtility.ToJson(ground.transform);
            var groundRender = ground.GetComponent<MeshRenderer>().sharedMaterial;
            var groundMesh = ground.GetComponent<MeshFilter>().sharedMesh;
            var groundPhysics = ground.GetComponent<Collider>().sharedMaterial;
            var bankPosition = Find("Environment/Boundary/LakeGreybox/BankWall").transform.position;
            var rescuePosition = Find("Gameplay/Goal/RescueSwitch").transform.position;
            var manager = All<LevelManager>().Single();
            var originalBall = manager.Ball;
            var originalExit = manager.Exit;

            var ice = Load<PhysicsMaterial>("Assets/_Project/Materials/LakeGreybox/IceSurface.physicMaterial");
            var bank = Load<PhysicsMaterial>("Assets/_Project/Materials/LakeGreybox/BankWall.physicMaterial");
            var grip = Load<PhysicsMaterial>("Assets/_Project/Materials/LakeIceDanger/MarkedIce.physicMaterial");
            var changed = (int)Method("LakeCourseExpansionMenu", "Build").Invoke(null, new object[]
            {
                _scene,
                Load<Material>("Assets/_Project/Materials/LakeIceTexture/GroundIce.mat"),
                Load<Material>("Assets/_Project/Materials/LakeIceTexture/WallIce.mat"),
                Load<Material>("Assets/_Project/Materials/LakeSnowTexture/PowderSnow.mat"),
                Load<Material>("Assets/_Project/Materials/LakeIceTexture/MarkedIce.mat"),
                ice, bank, grip,
                Load<Mesh>("Assets/_Project/Art/LakeLandscape/IceColumn.asset"),
                Load<Mesh>("Assets/_Project/Art/LakeLandscape/SnowHill.asset"),
            });
            Assert.That(changed, Is.GreaterThanOrEqualTo(0)); // Also works after the human has saved the default expansion.
            var layout = All<LakeCourseExpansion>().Single();
            Method("LakeCourseExpansionIntegration", "BindPhysics").Invoke(null, new object[]
            {
                _scene, layout,
                Load<CharacterSurfaceProfile>("Assets/_Project/Settings/Movement/LakeIce.asset"),
                Load<CharacterSurfaceProfile>("Assets/_Project/Settings/Movement/LakeCriticalIce.asset"),
                Load<PhysicsMaterial>("Assets/_Project/Materials/LakeIceDanger/CriticalIce.physicMaterial"),
            });
            Method("LakeCourseExpansionIntegration", "AddWeather").Invoke(null, new object[] { _scene });
            // Deliberately do not call Apply/ProjectTextures: those author projected mesh assets outside the preview.
            Physics.SyncTransforms();

            Assert.That(All<Cup>().Single().transform.position, Is.EqualTo(new Vector3(0f, 0.01f, 76f)));
            Assert.That(originalExit.transform.position, Is.EqualTo(new Vector3(0f, 0f, 78.3f)));
            Assert.That(originalExit.WalkTarget.position.z, Is.EqualTo(79.8f).Within(0.001f));
            Assert.That(manager.Ball, Is.SameAs(originalBall));
            Assert.That(manager.Exit, Is.SameAs(originalExit));
            Assert.That(EditorJsonUtility.ToJson(ground.transform), Is.EqualTo(groundPose));
            Assert.That(ground.GetComponent<MeshRenderer>().sharedMaterial, Is.SameAs(groundRender));
            Assert.That(ground.GetComponent<MeshFilter>().sharedMesh, Is.SameAs(groundMesh));
            Assert.That(ground.GetComponent<Collider>().sharedMaterial, Is.SameAs(groundPhysics));
            Assert.That(Find("Environment/Boundary/LakeGreybox/BankWall").transform.position, Is.EqualTo(bankPosition));
            Assert.That(Find("Gameplay/Goal/RescueSwitch").transform.position, Is.EqualTo(rescuePosition));

            var northFloor = Find("Environment/Course/LakeLandscape/NorthExpansion/NorthIceFloor").GetComponent<Collider>();
            Assert.That(northFloor.bounds.min.z, Is.EqualTo(25f).Within(0.001f));
            Assert.That(northFloor.bounds.max.z, Is.EqualTo(85f).Within(0.001f));
            Assert.That(northFloor.bounds.max.y, Is.EqualTo(ground.GetComponent<Collider>().bounds.max.y).Within(0.001f));
            Assert.That(northFloor.sharedMaterial, Is.SameAs(ice));
            foreach (var x in new[] { -20f, 0f, 20f })
                foreach (var z in new[] { 24.95f, 25f, 25.05f })
                    Assert.That(layout.FloorSections.Any(floor => floor != null && floor.enabled && !floor.isTrigger &&
                        x >= floor.bounds.min.x && x <= floor.bounds.max.x && z >= floor.bounds.min.z && z <= floor.bounds.max.z &&
                        Mathf.Abs(floor.bounds.max.y) < 0.001f), Is.True, $"No floor support across the seam at ({x}, {z}).");
            Assert.That(layout.ShotRoute.Count, Is.EqualTo(12));
            Assert.That(layout.ShotRoute.Single(point => point.name == "FinalSetup").position, Is.EqualTo(new Vector3(-9f, 0f, 64f)));
            Assert.That(layout.ShotRoute.Single(point => point.name == "FinalApproach").position, Is.EqualTo(new Vector3(-6f, 0f, 68f)));

            foreach (var validator in new[] { "ValidateLakePlayableMenu", "ValidateLakeTicket118Menu", "ValidateLakeCourseExpansionMenu" })
            {
                var problems = (List<string>)Method(validator, "Check").Invoke(null, new object[] { _scene });
                Assert.That(problems, Is.Empty, validator + ":\n" + string.Join("\n", problems));
            }
        }

        [Test]
        public void SavedDanger_RibbonsFaceUp_AndRepairPassKeepsExistingGeometry()
        {
            var root = Find("Environment/Course/IceDanger");
            var lines = root.GetComponentsInChildren<LineRenderer>(true);
            var camera = Find("Cameras/Main Camera").GetComponent<Camera>();
            var mesh = new Mesh();
            try
            {
                Assert.That(lines.Count(l => l.loop), Is.EqualTo(4));
                foreach (var line in lines)
                {
                    Assert.That(line.enabled, Is.False);
                    Assert.That(line.GetComponent<Collider>(), Is.Null);
                    if (!line.loop)
                    {
                        Assert.That(line.sharedMaterial.HasProperty("_Reveal"), Is.True, line.name);
                        Assert.That(line.textureMode, Is.EqualTo(LineTextureMode.Stretch));
                        Assert.That(line.positionCount, Is.GreaterThan(3));
                    }
                    line.BakeMesh(mesh, camera, false);
                    var points = mesh.vertices;
                    var indices = mesh.triangles;
                    var normal = Vector3.Cross(points[indices[1]] - points[indices[0]], points[indices[2]] - points[indices[0]]);
                    Assert.That(line.transform.TransformDirection(normal.normalized).y, Is.GreaterThan(0.9f),
                        line.name + " faces away from the gameplay camera.");
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(mesh); }

            var finish = lines.Single(l => l.name == "Finish_Spine");
            finish.widthMultiplier = 0.15f;
            Assert.That(Method("LakeDangerVisuals", "Build").Invoke(null, new object[] { _scene }), Is.EqualTo(0));
            Assert.That(finish.widthMultiplier, Is.EqualTo(0.15f));
            finish.transform.Rotate(180f, 0f, 0f);
            var problems = (List<string>)Method("ValidateLakeIceDangerMenu", "Check").Invoke(null, new object[] { _scene });
            Assert.That(problems.Any(problem => problem.Contains("Finish_Spine")), Is.True);
        }

        T Load<T>(string path) where T : UnityEngine.Object
        {
            _sourceFiles[path] = File.ReadAllBytes(path);
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            Assert.That(asset, Is.Not.Null, "Required registered source asset: " + path);
            return asset;
        }

        GameObject Find(string path)
        {
            var parts = path.Split('/');
            var root = _scene.GetRootGameObjects().Single(go => go.name == parts[0]);
            var result = parts.Length == 1 ? root : root.transform.Find(string.Join("/", parts.Skip(1)))?.gameObject;
            Assert.That(result, Is.Not.Null, "Missing authored object " + path);
            return result;
        }

        T[] All<T>() where T : Component => _scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();

        static MethodInfo Method(string owner, string name)
        {
            var type = AppDomain.CurrentDomain.GetAssemblies().Select(assembly => assembly.GetType("Project3DGP.EditorTools." + owner))
                .FirstOrDefault(value => value != null);
            Assert.That(type, Is.Not.Null, owner);
            var method = type.GetMethod(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.That(method, Is.Not.Null, owner + "." + name);
            return method;
        }
    }
}
