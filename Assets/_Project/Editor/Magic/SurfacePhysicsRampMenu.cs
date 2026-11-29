using System;
using System.IO;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Surfaces;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Project3DGP.EditorTools
{
    /// <summary>Creates the missing, saved #17 diagnostic scene. Existing scenes and tuning are preserved.</summary>
    public static class SurfacePhysicsRampMenu
    {
        public const string ScenePath = "Assets/_Project/Scenes/Tests/SurfacePhysicsRamp.unity";
        const string RootName = "Surface Physics Ramp";

        [MenuItem(MagicMenuUtil.Root + "Game/Create Surface Physics Test Ramp", priority = MagicMenuUtil.GamePriority + 31)]
        public static void Create()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                MagicMenuUtil.Log("Stop Play mode before creating the surface physics test ramp.");
                return;
            }
            if (File.Exists(ScenePath))
            {
                MagicMenuUtil.Log("Skipped (exists) " + ScenePath + ". Open it from the Project window; its objects and tuning were kept.");
                EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath));
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                MagicMenuUtil.Log("Cancelled: open scenes were not saved.");
                return;
            }

            // Shared colour getters assume an empty path or a Material. Check all destinations first
            // so a conflicting imported asset is preserved before any getter creates a new material.
            foreach (var name in new[] { "Grass", "Sand", "Stone", "Water", "White" })
                CheckVisualPath(PlaceholderMaterials.Folder + "/" + name + ".mat");
            CheckVisualPath(LakeGreyboxMaterials.Folder + "/Ice.mat");
            SurfacePhysicsPresetsMenu.CreateAll();
            if (GolfBallPrefabMenu.Create() == null)
                throw new InvalidOperationException("[Magic] The golf ball prefab could not be loaded. No test scene was saved.");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // Reload after NewScene: Unity can unload assets when the previous scene closes.
            var presets = new PhysicsMaterial[5];
            for (var i = 0; i < presets.Length; i++)
                presets[i] = SurfacePhysicsPresetsMenu.EnsurePreset(SurfacePhysicsPresetsMenu.Names[i]);
            var visuals = new[]
            {
                PlaceholderMaterials.Grass,
                PlaceholderMaterials.Get("Sand", new Color(0.86f, 0.76f, 0.5f)),
                LakeGreyboxMaterials.Ice,
                PlaceholderMaterials.Stone,
                PlaceholderMaterials.Water,
            };
            Build(scene, AssetDatabase.LoadAssetAtPath<GameObject>(GolfBallPrefabMenu.PrefabPath), presets, visuals);
            MagicMenuUtil.EnsureFolder("Assets/_Project/Scenes/Tests");
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new InvalidOperationException("[Magic] Could not save " + ScenePath + ". The generated scene remains open for review.");
            AssetDatabase.SaveAssets();
            MagicMenuUtil.Log("Created " + ScenePath + ". Press Play, inspect the five tests and Console messages, then stop. " +
                              "The test scene was not added to Build Settings.");
        }

        /// <summary>
        /// Authors objects in the given scene using supplied assets (Grass, Sand, Ice, Wall, Water order).
        /// Also callable by tests with in-memory assets; no production assets are created here.
        /// </summary>
        public static void Build(Scene scene, GameObject ballPrefab, PhysicsMaterial[] presets, Material[] visuals)
        {
            if (!scene.IsValid() || !scene.isLoaded || ballPrefab == null || ballPrefab.GetComponent<GolfBall>() == null ||
                presets == null || presets.Length != 5 || visuals == null || visuals.Length != 5)
                throw new ArgumentException("Surface ramp needs a loaded scene, GolfBall prefab and five preset/visual materials.");
            foreach (var material in presets)
                if (material == null)
                    throw new ArgumentException("A surface physics preset is missing.");
            foreach (var material in visuals)
                if (material == null)
                    throw new ArgumentException("A surface visual material is missing.");
            foreach (var existing in scene.GetRootGameObjects())
                if (existing.name == RootName)
                {
                    MagicMenuUtil.Log("Skipped (exists) " + RootName + "; existing diagnostic objects were kept.");
                    return;
                }

            var root = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(root, scene);
            var rotation = Quaternion.Euler(35f, 0f, 0f);
            var direction = rotation * Vector3.forward;
            var balls = new GolfBall[3];
            var sliders = new Rigidbody[3];
            var probeMaterial = ballPrefab.GetComponent<SphereCollider>().sharedMaterial;
            var names = new[] { "Grass", "Sand", "Ice" };
            for (var i = 0; i < names.Length; i++)
            {
                var lane = Group(root.transform, names[i] + " Friction");
                var centre = new Vector3(-9f + i * 4f, 2.6f, 0f);
                Part(lane, "Ramp", centre, new Vector3(3f, 0.3f, 8f), rotation, visuals[i], presets[i]);
                var end = centre + rotation * new Vector3(0f, 0.15f, 4f);
                Part(lane, "Runout", new Vector3(centre.x, end.y - 0.1f, end.z + 3.98f),
                    new Vector3(3f, 0.2f, 8f), Quaternion.identity, visuals[i], presets[i]);
                var block = Part(lane, names[i] + " Sliding Block", centre + rotation * new Vector3(-0.65f, 0.36f, -3f),
                    Vector3.one * 0.4f, rotation, visuals[3], probeMaterial);
                // A single spherical contact isolates the coefficient: PhysX box manifolds can multiply
                // friction across contacts. Its cube visual and frozen rotation make sliding easy to see.
                Object.DestroyImmediate(block.GetComponent<BoxCollider>());
                block.AddComponent<SphereCollider>().sharedMaterial = probeMaterial;
                var body = block.AddComponent<Rigidbody>();
                body.mass = 0.1f;
                body.linearDamping = 0f;
                body.angularDamping = 0f;
                body.constraints = RigidbodyConstraints.FreezeRotation;
                body.interpolation = RigidbodyInterpolation.Interpolate;
                sliders[i] = body;
                balls[i] = Ball(lane, names[i] + " Golf Ball", ballPrefab,
                    centre + rotation * new Vector3(0.65f, 0.26f, -3f));
                Label(lane, names[i] + "\n35 degrees", new Vector3(centre.x, 5.2f, -4f));
            }

            var wallLane = Group(root.transform, "Wall Ricochet");
            Part(wallLane, "Floor", new Vector3(4f, 0.3f, -1f), new Vector3(3f, 0.2f, 10f),
                Quaternion.identity, visuals[2], presets[2]);
            var wall = Part(wallLane, "RicochetWall", new Vector3(4f, 0.9f, 3f), new Vector3(3f, 1f, 0.3f),
                Quaternion.identity, visuals[3], presets[3]);
            var wallBall = Ball(wallLane, "Wall Golf Ball", ballPrefab, new Vector3(4f, 0.51f, -3f));
            Label(wallLane, "Wall\nRebound", new Vector3(4f, 1.5f, -5f));

            var waterLane = Group(root.transform, "Water Reset");
            Part(waterLane, "Approach", new Vector3(8f, 0.3f, -1f), new Vector3(3f, 0.2f, 8f),
                Quaternion.identity, visuals[0], presets[0]);
            var water = Part(waterLane, "Water Visual", new Vector3(8f, 0.42f, 1.5f), new Vector3(2.8f, 0.02f, 1.5f),
                Quaternion.identity, visuals[4], null);
            Object.DestroyImmediate(water.GetComponent<Collider>());
            var zone = Group(waterLane, "Water InvalidZone").gameObject;
            zone.transform.position = new Vector3(8f, 0.7f, 1.5f);
            var trigger = zone.AddComponent<BoxCollider>();
            trigger.size = new Vector3(2.8f, 1f, 1.5f);
            trigger.isTrigger = true;
            trigger.sharedMaterial = presets[4];
            zone.AddComponent<InvalidZone>();
            var waterBall = Ball(waterLane, "Water Golf Ball", ballPrefab, new Vector3(8f, 0.51f, -2f));
            Label(waterLane, "Water\nInvalidZone reset", new Vector3(8f, 1.5f, -5f));

            var demo = root.AddComponent<SurfacePhysicsRampDemo>();
            var serialized = new SerializedObject(demo);
            var rampBalls = serialized.FindProperty("rampBalls");
            var slidingBlocks = serialized.FindProperty("slidingBlocks");
            rampBalls.arraySize = balls.Length;
            slidingBlocks.arraySize = sliders.Length;
            for (var i = 0; i < balls.Length; i++)
            {
                rampBalls.GetArrayElementAtIndex(i).objectReferenceValue = balls[i];
                slidingBlocks.GetArrayElementAtIndex(i).objectReferenceValue = sliders[i];
            }
            serialized.FindProperty("rampDirection").vector3Value = direction;
            serialized.FindProperty("wallBall").objectReferenceValue = wallBall;
            serialized.FindProperty("ricochetWall").objectReferenceValue = wall.GetComponent<Collider>();
            serialized.FindProperty("waterBall").objectReferenceValue = waterBall;
            serialized.FindProperty("waterTrigger").objectReferenceValue = trigger;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            var camera = Group(root.transform, "Main Camera").gameObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(16f, 23f, -26f);
            camera.transform.LookAt(new Vector3(-1f, 1.5f, 2f));
            camera.orthographic = true;
            camera.orthographicSize = 13f;
            camera.farClipPlane = 100f;
            camera.gameObject.AddComponent<AudioListener>();
            var light = Group(root.transform, "Directional Light").gameObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.5f;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            if (!EditorApplication.isPlaying)
            {
                Undo.RegisterCreatedObjectUndo(root, "Create Surface Physics Ramp");
                EditorSceneManager.MarkSceneDirty(scene);
            }
            Selection.activeGameObject = root;
        }

        static Transform Group(Transform parent, string name)
        {
            var group = new GameObject(name).transform;
            group.SetParent(parent, false);
            return group;
        }

        static void CheckVisualPath(string path)
        {
            var existing = AssetDatabase.LoadMainAssetAtPath(path);
            if (existing is Material)
                return;
            if (existing != null || File.Exists(path) || Directory.Exists(path))
                throw new InvalidOperationException("[Magic] " + path + " exists but is not a Material. It was preserved.");
        }

        static GameObject Part(Transform parent, string name, Vector3 position, Vector3 scale, Quaternion rotation,
            Material visual, PhysicsMaterial physics)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.SetPositionAndRotation(position, rotation);
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = visual;
            part.GetComponent<Collider>().sharedMaterial = physics;
            return part;
        }

        static GolfBall Ball(Transform parent, string name, GameObject prefab, Vector3 position)
        {
            var ball = PrefabUtility.IsPartOfPrefabAsset(prefab)
                ? (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent)
                : Object.Instantiate(prefab, parent);
            ball.name = name;
            ball.transform.position = position;
            return ball.GetComponent<GolfBall>();
        }

        static void Label(Transform parent, string text, Vector3 position)
        {
            var label = Group(parent, "Label").gameObject.AddComponent<TextMesh>();
            label.text = text;
            label.fontSize = 40;
            label.characterSize = 0.16f;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = Color.white;
            label.transform.position = position;
            label.transform.rotation = Quaternion.Euler(35f, -25f, 0f);
        }
    }
}
