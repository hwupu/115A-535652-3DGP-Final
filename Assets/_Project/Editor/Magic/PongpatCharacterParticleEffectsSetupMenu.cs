using System.Collections.Generic;
using System.IO;
using Project3DGP.Core.Effects;
using Project3DGP.Core.Movement;
using Project3DGP.MiniEx.Pongpat.CharacterParticleEffects;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Authors the independent 4.D.3 arena without resetting existing scene work.</summary>
    public static class PongpatCharacterParticleEffectsSetupMenu
    {
        const string ExerciseFolder = "Assets/_Project/MiniExercises/Pongpat/4D3_CharacterParticleEffects";
        const string ScenePath = ExerciseFolder + "/Scenes/4D3_CharacterParticleEffects.unity";
        const string SoundFolder = "Assets/ThirdParty/Kenney/ImpactSounds/";
        const string RootName = "Pongpat Character Particle Effects";
        static int _created;
        static int _skipped;
        static int _repaired;

        [MenuItem(MagicMenuUtil.Root + "Mini-Exercises/Pongpat 4.D.3: Set Up Scene",
            priority = MagicMenuUtil.MiniExercisesPriority + 34)]
        public static void SetUpScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                MagicMenuUtil.Log("Stop Play mode before setting up Pongpat 4.D.3.");
                return;
            }
            if (!File.Exists(ScenePath))
            {
                MagicMenuUtil.Log("Pongpat 4.D.3 scene is missing. Run Create All Planned first.");
                return;
            }

            // Check dependencies before opening or changing the scene. These sounds are already credited CC0 assets.
            var footsteps = AssetDatabase.LoadAssetAtPath<AudioClip>(SoundFolder + "footstep_grass_000.ogg");
            var jumpSound = AssetDatabase.LoadAssetAtPath<AudioClip>(SoundFolder + "impactSoft_medium_000.ogg");
            var collectSound = AssetDatabase.LoadAssetAtPath<AudioClip>(SoundFolder + "impactBell_heavy_000.ogg");
            var surfaceShader = Shader.Find("Universal Render Pipeline/Lit");
            var particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (footsteps == null || jumpSound == null || collectSound == null ||
                surfaceShader == null || particleShader == null)
            {
                MagicMenuUtil.Log("Pongpat 4.D.3 needs the three Kenney ImpactSounds clips and URP Lit/Particles Unlit shaders. " +
                    "Restore/import those dependencies, then run the command again. The scene was not changed.");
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
            Undo.SetCurrentGroupName("Set up Pongpat 4.D.3");
            try
            {
                var characterMaterial = EnsureMaterial("Character", new Color(0.12f, 0.48f, 0.9f), surfaceShader);
                var boundaryMaterial = EnsureMaterial("Boundary", new Color(0.24f, 0.3f, 0.38f), surfaceShader);
                var collectibleMaterial = EnsureMaterial("Collectible", new Color(1f, 0.72f, 0.12f), surfaceShader);
                var particleMaterial = EnsureMaterial("Particle", Color.white, particleShader);
                var root = EnsureRoot(scene);
                EnsureGround(scene, boundaryMaterial);
                var boundary = EnsureChild(root.transform, "Boundary");
                EnsurePrimitive(boundary.transform, "North Wall", PrimitiveType.Cube,
                    new Vector3(0f, 1f, 10f), new Vector3(20.4f, 2f, 0.4f), boundaryMaterial);
                EnsurePrimitive(boundary.transform, "South Wall", PrimitiveType.Cube,
                    new Vector3(0f, 1f, -10f), new Vector3(20.4f, 2f, 0.4f), boundaryMaterial);
                EnsurePrimitive(boundary.transform, "West Wall", PrimitiveType.Cube,
                    new Vector3(-10f, 1f, 0f), new Vector3(0.4f, 2f, 20.4f), boundaryMaterial);
                EnsurePrimitive(boundary.transform, "East Wall", PrimitiveType.Cube,
                    new Vector3(10f, 1f, 0f), new Vector3(0.4f, 2f, 20.4f), boundaryMaterial);

                var character = EnsureCharacter(root.transform, characterMaterial);
                var itemsRoot = EnsureChild(root.transform, "Collectibles");
                var collectibles = new Transform[8];
                var positions = new[]
                {
                    new Vector3(-6f, 0.6f, -5f), new Vector3(-3f, 0.6f, -3f),
                    new Vector3(3f, 0.6f, -3f), new Vector3(6f, 0.6f, -5f),
                    new Vector3(-6f, 0.6f, 3f), new Vector3(-3f, 0.6f, 6f),
                    new Vector3(3f, 0.6f, 6f), new Vector3(6f, 0.6f, 3f)
                };
                for (var i = 0; i < collectibles.Length; i++)
                    collectibles[i] = EnsurePrimitive(itemsRoot.transform, "Collectible " + (i + 1).ToString("00"),
                        PrimitiveType.Sphere, positions[i], Vector3.one * 0.35f, collectibleMaterial, false).transform;

                var effects = EnsureChild(root.transform, "Effects");
                var run = EnsureEffect(effects.transform, "Run Dust", footsteps, particleMaterial, 0);
                var jump = EnsureEffect(effects.transform, "Jump Burst", jumpSound, particleMaterial, 1);
                var collect = EnsureEffect(effects.transform, "Collect Sparkle", collectSound, particleMaterial, 2);
                EnsureCamera(scene, root.transform);

                var demo = root.GetComponent<CharacterParticleEffectsDemo>();
                if (demo == null)
                {
                    demo = Undo.AddComponent<CharacterParticleEffectsDemo>(root);
                    Created("demo controls and event counters");
                }
                var settings = new SerializedObject(demo);
                RepairReference(settings, "character", character);
                RepairReference(settings, "runEffect", run);
                RepairReference(settings, "jumpEffect", jump);
                RepairReference(settings, "collectEffect", collect);
                RepairCollectibles(settings.FindProperty("collectibles"), collectibles);
                settings.ApplyModifiedProperties();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                Selection.activeGameObject = root;
                MagicMenuUtil.Log("Pongpat 4.D.3 ready: 3 particle/sound pairs and 8 collectibles. Created " +
                    _created + ", skipped " + _skipped + ", repaired " + _repaired + " references. " +
                    "Press Play: WASD/arrows move, Shift sprints, Space jumps, R resets. Existing work was preserved.");
            }
            finally
            {
                Undo.CollapseUndoOperations(undoGroup);
            }
        }

        static CharacterWalker EnsureCharacter(Transform parent, Material material)
        {
            var character = EnsureChild(parent, "Character");
            var controller = character.GetComponent<CharacterController>();
            if (controller == null)
            {
                controller = Undo.AddComponent<CharacterController>(character);
                controller.center = Vector3.up;
                controller.height = 2f;
                controller.radius = 0.45f;
                controller.stepOffset = 0.3f;
                Created("CharacterController");
            }
            EnsurePrimitive(character.transform, "Visual", PrimitiveType.Capsule,
                character.transform.position + Vector3.up, new Vector3(0.8f, 1f, 0.8f), material, false);
            var walker = character.GetComponent<CharacterWalker>();
            if (walker == null)
            {
                walker = Undo.AddComponent<CharacterWalker>(character);
                Created("CharacterWalker");
            }
            return walker;
        }

        static PairedEffect EnsureEffect(Transform parent, string name, AudioClip clip, Material material, int kind)
        {
            var node = EnsureChild(parent, name);
            var particles = node.GetComponent<ParticleSystem>();
            if (particles == null)
            {
                particles = Undo.AddComponent<ParticleSystem>(node);
                ConfigureParticles(particles, material, kind);
                Created(name + " particles");
            }
            var audio = node.GetComponent<AudioSource>();
            if (audio == null)
            {
                audio = Undo.AddComponent<AudioSource>(node);
                audio.playOnAwake = false;
                audio.spatialBlend = 0f;
                audio.loop = false;
                Created(name + " audio source");
            }
            var pair = node.GetComponent<PairedEffect>();
            var newPair = pair == null;
            if (newPair)
            {
                pair = Undo.AddComponent<PairedEffect>(node);
                Created(name + " paired event");
            }
            var settings = new SerializedObject(pair);
            RepairReference(settings, "particles", particles);
            RepairReference(settings, "audioSource", audio);
            RepairReference(settings, "clip", clip);
            if (newPair)
            {
                settings.FindProperty("particleCount").intValue = kind == 0 ? 10 : kind == 1 ? 26 : 30;
                settings.FindProperty("volume").floatValue = kind == 0 ? 0.35f : 0.6f;
            }
            settings.ApplyModifiedProperties();
            return pair;
        }

        static void ConfigureParticles(ParticleSystem particles, Material material, int kind)
        {
            particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.playOnAwake = false;
            main.loop = true;
            main.duration = 1f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 256;
            main.startLifetime = kind == 0 ? new ParticleSystem.MinMaxCurve(0.35f, 0.6f) :
                new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
            main.startSpeed = kind == 0 ? new ParticleSystem.MinMaxCurve(0.3f, 0.8f) :
                new ParticleSystem.MinMaxCurve(1.4f, 2.5f);
            main.startSize = kind == 0 ? new ParticleSystem.MinMaxCurve(0.1f, 0.2f) :
                new ParticleSystem.MinMaxCurve(0.06f, 0.14f);
            main.startColor = kind == 0 ? new Color(0.78f, 0.62f, 0.4f) :
                kind == 1 ? new Color(0.2f, 0.9f, 1f) : new Color(1f, 0.76f, 0.1f);
            main.gravityModifier = kind == 1 ? 0.3f : 0.1f;
            var emission = particles.emission;
            emission.enabled = false; // PairedEffect.Emit controls every burst and its matching sound.
            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = kind == 0 ? ParticleSystemShapeType.Hemisphere :
                kind == 1 ? ParticleSystemShapeType.Cone : ParticleSystemShapeType.Sphere;
            shape.radius = kind == 2 ? 0.25f : 0.18f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            if (kind == 1) shape.angle = 65f;
            var size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        static void EnsureCamera(Scene scene, Transform parent)
        {
            var existing = parent.Find("Particle Effects Overview Camera");
            var node = EnsureChild(parent, "Particle Effects Overview Camera");
            if (existing == null)
            {
                node.transform.position = new Vector3(0f, 20f, -15f);
                node.transform.LookAt(Vector3.zero);
            }
            if (node.GetComponent<Camera>() == null)
            {
                var camera = Undo.AddComponent<Camera>(node);
                camera.orthographic = true;
                camera.orthographicSize = 13f;
                camera.depth = 10f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.1f, 0.14f, 0.2f);
                camera.nearClipPlane = 0.1f;
                camera.farClipPlane = 100f;
                Created("overview Camera");
            }
            foreach (var root in scene.GetRootGameObjects())
                if (root.GetComponentInChildren<AudioListener>(true) != null)
                    return; // Preserve the scaffold listener and avoid duplicate-listener warnings.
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
            EnsurePrimitive(null, "Ground", PrimitiveType.Plane, Vector3.zero, new Vector3(5f, 1f, 5f), material);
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

        static GameObject EnsurePrimitive(Transform parent, string name, PrimitiveType type,
            Vector3 position, Vector3 scale, Material material, bool collision = true)
        {
            var existing = parent != null ? parent.Find(name) : null;
            if (existing != null)
            {
                Skipped(name);
                return existing.gameObject;
            }
            var created = GameObject.CreatePrimitive(type);
            Undo.RegisterCreatedObjectUndo(created, "Create " + name);
            created.name = name;
            created.transform.SetParent(parent, false);
            created.transform.position = position;
            created.transform.localScale = scale;
            created.GetComponent<Renderer>().sharedMaterial = material;
            // Only remove the collider supplied on this new visual; never touch existing colliders.
            if (!collision)
                Undo.DestroyObjectImmediate(created.GetComponent<Collider>());
            Created(name);
            return created;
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

        static void RepairReference(SerializedObject settings, string name, Object value)
        {
            var property = settings.FindProperty(name);
            if (property.objectReferenceValue != null)
                return;
            property.objectReferenceValue = value;
            _repaired++;
        }

        static void RepairCollectibles(SerializedProperty array, Transform[] collectibles)
        {
            var referenced = new HashSet<Object>();
            for (var i = 0; i < array.arraySize; i++)
                if (array.GetArrayElementAtIndex(i).objectReferenceValue != null)
                    referenced.Add(array.GetArrayElementAtIndex(i).objectReferenceValue);
            for (var i = 0; i < collectibles.Length; i++)
            {
                if (referenced.Contains(collectibles[i]))
                    continue;
                var slot = -1;
                if (i < array.arraySize && array.GetArrayElementAtIndex(i).objectReferenceValue == null)
                    slot = i;
                for (var j = 0; slot < 0 && j < array.arraySize; j++)
                    if (array.GetArrayElementAtIndex(j).objectReferenceValue == null)
                        slot = j;
                if (slot < 0)
                {
                    slot = array.arraySize;
                    array.arraySize++;
                }
                array.GetArrayElementAtIndex(slot).objectReferenceValue = collectibles[i];
                referenced.Add(collectibles[i]);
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
