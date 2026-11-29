using System.IO;
using Project3DGP.MiniEx.Pongpat.SaveLoad;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Authors the 4.E.1 figures and arena without resetting existing work (ADR-0011).</summary>
    public static class PongpatSaveLoadSetupMenu
    {
        const string ExerciseFolder = "Assets/_Project/MiniExercises/Pongpat/4E1_SaveLoad";
        const string ScenePath = ExerciseFolder + "/Scenes/4E1_SaveLoad.unity";
        const string RootName = "Pongpat Save Load";
        static int _created;
        static int _skipped;
        static int _repaired;

        [MenuItem(MagicMenuUtil.Root + "Mini-Exercises/Pongpat 4.E.1: Set Up Scene",
            priority = MagicMenuUtil.MiniExercisesPriority + 35)]
        public static void SetUpScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                MagicMenuUtil.Log("Stop Play mode before setting up Pongpat 4.E.1.");
                return;
            }
            if (!File.Exists(ScenePath))
            {
                MagicMenuUtil.Log("Pongpat 4.E.1 scene is missing. Run Create All Planned first.");
                return;
            }
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                MagicMenuUtil.Log("Pongpat 4.E.1 needs the URP Lit shader. The scene was not changed.");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                MagicMenuUtil.Log("Cancelled: open scenes were not saved.");
                return;
            }

            var scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            _created = _skipped = _repaired = 0;
            Undo.IncrementCurrentGroup();
            var undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Set up Pongpat 4.E.1");
            try
            {
                var playerMaterial = EnsureMaterial("Player", new Color(0.15f, 0.52f, 0.95f), shader);
                var creatureAMaterial = EnsureMaterial("CreatureA", new Color(1f, 0.63f, 0.18f), shader);
                var creatureBMaterial = EnsureMaterial("CreatureB", new Color(0.57f, 0.36f, 0.88f), shader);
                var arenaMaterial = EnsureMaterial("Arena", new Color(0.25f, 0.36f, 0.36f), shader);
                var root = EnsureRoot(scene);
                EnsureGround(scene, arenaMaterial);
                var arena = EnsureChild(root.transform, "Arena");
                EnsurePrimitive(arena.transform, "Surface", PrimitiveType.Cube,
                    new Vector3(0f, 0.005f, 0f), new Vector3(17.4f, 0.01f, 17.4f), arenaMaterial);
                EnsurePrimitive(arena.transform, "North Border", PrimitiveType.Cube,
                    new Vector3(0f, 0.12f, 8.7f), new Vector3(17.6f, 0.24f, 0.2f), arenaMaterial);
                EnsurePrimitive(arena.transform, "South Border", PrimitiveType.Cube,
                    new Vector3(0f, 0.12f, -8.7f), new Vector3(17.6f, 0.24f, 0.2f), arenaMaterial);
                EnsurePrimitive(arena.transform, "West Border", PrimitiveType.Cube,
                    new Vector3(-8.7f, 0.12f, 0f), new Vector3(0.2f, 0.24f, 17.6f), arenaMaterial);
                EnsurePrimitive(arena.transform, "East Border", PrimitiveType.Cube,
                    new Vector3(8.7f, 0.12f, 0f), new Vector3(0.2f, 0.24f, 17.6f), arenaMaterial);

                var player = EnsureActor(root.transform, "Player", "player", true,
                    new Vector3(0f, 0f, -5f), playerMaterial, 3f, new Vector3[0]);
                var creatureA = EnsureActor(root.transform, "Creature A", "creature-a", false,
                    new Vector3(-6f, 0f, -2f), creatureAMaterial, 1.8f, new[]
                    {
                        new Vector3(-6f, 0f, -2f), new Vector3(-2f, 0f, -2f),
                        new Vector3(-2f, 0f, 4f), new Vector3(-6f, 0f, 4f)
                    });
                var creatureB = EnsureActor(root.transform, "Creature B", "creature-b", false,
                    new Vector3(2f, 0f, 4f), creatureBMaterial, 2.4f, new[]
                    {
                        new Vector3(2f, 0f, 4f), new Vector3(6f, 0f, 4f),
                        new Vector3(6f, 0f, -2f), new Vector3(2f, 0f, -2f)
                    });
                EnsureCamera(scene, root.transform);

                var demo = root.GetComponent<SaveLoadDemo>();
                if (demo == null)
                {
                    demo = Undo.AddComponent<SaveLoadDemo>(root);
                    Created("SaveLoadDemo");
                }
                var settings = new SerializedObject(demo);
                RepairActors(settings.FindProperty("actors"), new[] { player, creatureA, creatureB });
                settings.ApplyModifiedProperties();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                Selection.activeGameObject = root;
                MagicMenuUtil.Log("Pongpat 4.E.1 ready: player and two patrol/rest creatures. Created " +
                    _created + ", skipped " + _skipped + ", repaired " + _repaired + " references. " +
                    "Press Play and follow the on-screen save/load controls. Existing work was preserved. " +
                    "This standalone exercise does not need to be added to the game's Build Settings.");
            }
            finally
            {
                Undo.CollapseUndoOperations(undoGroup);
            }
        }

        static SaveLoadActor EnsureActor(Transform parent, string name, string id, bool player,
            Vector3 position, Material material, float speed, Vector3[] route)
        {
            var existing = parent.Find(name);
            var actorObject = EnsureChild(parent, name);
            if (existing == null)
                actorObject.transform.position = position;
            EnsurePrimitive(actorObject.transform, "Body", PrimitiveType.Capsule,
                new Vector3(0f, 1f, 0f), new Vector3(0.8f, 0.8f, 0.8f), material);
            EnsurePrimitive(actorObject.transform, "Head", PrimitiveType.Sphere,
                new Vector3(0f, 1.9f, 0f), Vector3.one * 0.65f, material);
            // A forward-facing nose makes restored orientation visible from the overview camera.
            EnsurePrimitive(actorObject.transform, "Nose", PrimitiveType.Cube,
                new Vector3(0f, 1.9f, 0.42f), new Vector3(0.2f, 0.2f, 0.4f), material);
            var actor = actorObject.GetComponent<SaveLoadActor>();
            if (actor != null)
            {
                Skipped(name + " SaveLoadActor tuning");
                return actor;
            }
            actor = Undo.AddComponent<SaveLoadActor>(actorObject);
            var settings = new SerializedObject(actor);
            settings.FindProperty("actorId").stringValue = id;
            settings.FindProperty("playerControlled").boolValue = player;
            settings.FindProperty("walkSpeed").floatValue = speed;
            settings.FindProperty("arenaMin").vector2Value = new Vector2(-8f, -8f);
            settings.FindProperty("arenaMax").vector2Value = new Vector2(8f, 8f);
            settings.FindProperty("restDuration").floatValue = player ? 1.5f : 1.8f;
            var points = settings.FindProperty("patrolPoints");
            points.arraySize = route.Length;
            for (var i = 0; i < route.Length; i++)
                points.GetArrayElementAtIndex(i).vector3Value = route[i];
            settings.ApplyModifiedProperties();
            Created(name + " SaveLoadActor");
            return actor;
        }

        static void EnsureCamera(Scene scene, Transform parent)
        {
            const string name = "Save Load Overview Camera";
            var existing = parent.Find(name);
            var node = EnsureChild(parent, name);
            if (existing == null)
            {
                node.transform.position = new Vector3(0f, 22f, -17f);
                node.transform.LookAt(new Vector3(0f, 0f, 1f));
            }
            if (node.GetComponent<Camera>() == null)
            {
                var camera = Undo.AddComponent<Camera>(node);
                camera.orthographic = true;
                camera.orthographicSize = 12f;
                camera.depth = 10f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.09f, 0.14f, 0.18f);
                camera.nearClipPlane = 0.1f;
                camera.farClipPlane = 100f;
                Created("overview Camera");
            }
            foreach (var sceneRoot in scene.GetRootGameObjects())
                if (sceneRoot.GetComponentInChildren<AudioListener>(true) != null)
                    return;
            Undo.AddComponent<AudioListener>(node);
            Created("AudioListener (scene had none)");
        }

        static void EnsureGround(Scene scene, Material material)
        {
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == "Ground")
                {
                    Skipped("Ground and its material");
                    return;
                }
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            Undo.RegisterCreatedObjectUndo(ground, "Create Ground");
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(5f, 1f, 5f);
            ground.GetComponent<Renderer>().sharedMaterial = material;
            Created("Ground");
        }

        static GameObject EnsureRoot(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == RootName)
                {
                    Skipped(RootName);
                    return root;
                }
            var created = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(created, "Create " + RootName);
            Created(RootName);
            return created;
        }

        static GameObject EnsureChild(Transform parent, string name)
        {
            var existing = parent.Find(name);
            if (existing != null)
            {
                Skipped(name);
                return existing.gameObject;
            }
            var created = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(created, "Create " + name);
            created.transform.SetParent(parent, false);
            Created(name);
            return created;
        }

        static void EnsurePrimitive(Transform parent, string name, PrimitiveType type,
            Vector3 position, Vector3 scale, Material material)
        {
            if (parent.Find(name) != null)
            {
                Skipped(name);
                return;
            }
            var created = GameObject.CreatePrimitive(type);
            Undo.RegisterCreatedObjectUndo(created, "Create " + name);
            created.name = name;
            created.transform.SetParent(parent, false);
            created.transform.localPosition = position;
            created.transform.localScale = scale;
            created.GetComponent<Renderer>().sharedMaterial = material;
            // Movement is planar and bounded by the actor; these figures are presentation only.
            Undo.DestroyObjectImmediate(created.GetComponent<Collider>());
            Created(name);
        }

        static Material EnsureMaterial(string name, Color color, Shader shader)
        {
            var path = ExerciseFolder + "/Materials/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                Skipped(path);
                return existing;
            }
            if (File.Exists(path))
                throw new System.InvalidOperationException("Existing non-material file preserved: " + path);
            MagicMenuUtil.EnsureFolder(ExerciseFolder + "/Materials");
            var material = new Material(shader) { name = name, color = color };
            AssetDatabase.CreateAsset(material, path);
            Created(path);
            return material;
        }

        static void RepairActors(SerializedProperty array, SaveLoadActor[] actors)
        {
            foreach (var actor in actors)
            {
                var alreadyReferenced = false;
                var emptySlot = -1;
                for (var j = 0; j < array.arraySize; j++)
                {
                    var reference = array.GetArrayElementAtIndex(j).objectReferenceValue;
                    alreadyReferenced |= reference == actor;
                    if (reference == null && emptySlot < 0)
                        emptySlot = j;
                }
                if (alreadyReferenced)
                    continue;
                if (emptySlot < 0)
                {
                    emptySlot = array.arraySize;
                    array.arraySize++;
                }
                array.GetArrayElementAtIndex(emptySlot).objectReferenceValue = actor;
                _repaired++;
            }
        }

        static void Created(string name)
        {
            _created++;
            MagicMenuUtil.Log("Created " + name + ".");
        }

        static void Skipped(string name)
        {
            _skipped++;
            MagicMenuUtil.Log("Skipped existing " + name + ".");
        }
    }
}
