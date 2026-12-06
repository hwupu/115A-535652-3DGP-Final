using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Prefabs > Set Up Desert Golem (L2, Bahadir): the golem from Art/Characters/Golem
    /// (Tripo3D model, CC BY 4.0, rigged and animated with Adobe Mixamo) as a ready prefab. Only what is missing:
    ///   1. FBX import settings (only while an FBX has no clip list yet, so later Inspector tweaks stay):
    ///        Golem.fbx        mesh + skeleton + the Walk clip (looped); Generic rig, avatar from this model
    ///        Golem@Idle.fbx   Idle (looped), Golem@Kick.fbx  Kick (once); Generic, avatar copied from Golem.fbx
    ///      No materials are imported from the FBX (Golem.mat is used instead).
    ///   2. Material  Art/Characters/Golem/Golem.mat (URP Lit on Golem_BaseColor.jpg).
    ///   3. Animator controller  Art/Characters/Golem/Golem.controller: Idle (default) / Walk by float Speed (> 0.1),
    ///      Kick by trigger Kick from any state, back to Idle at the end.
    ///   4. Prefabs/Desert/Golem.prefab: root "Golem" with a capsule collider; child "Visual" = the model scaled to
    ///      Height metres, feet at the root, Animator with the controller (root motion off).
    /// The golem's behaviour (wander, walk to the ball, kick, cooldown) is added on the root later.
    /// No scene is touched.
    /// </summary>
    public static class GolemSetupMenu
    {
        const string Folder = "Assets/_Project/Art/Characters/Golem";
        const string ModelPath = Folder + "/Golem.fbx";
        const string IdlePath = Folder + "/Golem@Idle.fbx";
        const string KickPath = Folder + "/Golem@Kick.fbx";
        const string TexturePath = Folder + "/Golem_BaseColor.jpg";
        const string MaterialPath = Folder + "/Golem.mat";
        const string ControllerPath = Folder + "/Golem.controller";
        const string PrefabPath = PlaceholderPrefabsMenu.Folder + "/Desert/Golem.prefab";
        public const float Height = 2.2f;   // metres: big next to the 1.3 m hamster and the 1.8 m cat

        [MenuItem(MagicMenuUtil.Root + "Prefabs/Set Up Desert Golem", priority = MagicMenuUtil.PrefabsPriority + 20)]
        static void SetUp()
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath) == null)
            {
                MagicMenuUtil.Log($"{ModelPath} is missing.");
                return;
            }

            ConfigureModel(ModelPath, "Walk", true, null);
            var avatar = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<Avatar>().FirstOrDefault();
            ConfigureModel(IdlePath, "Idle", true, avatar);
            ConfigureModel(KickPath, "Kick", false, avatar);

            var material = EnsureMaterial();
            var controller = EnsureController();
            EnsurePrefab(material, controller);
            AssetDatabase.SaveAssets();
            MagicMenuUtil.Log("Desert golem ready: " + PrefabPath);
        }

        // Generic rig; one clip per file, renamed and (un)looped. sourceAvatar null = this file makes the avatar.
        static void ConfigureModel(string path, string clipName, bool loop, Avatar sourceAvatar)
        {
            if (!(AssetImporter.GetAtPath(path) is ModelImporter importer))
            {
                MagicMenuUtil.Log($"{path} is missing.");
                return;
            }
            if (importer.clipAnimations.Length > 0)
                return;   // already configured: keep any Inspector changes

            importer.animationType = ModelImporterAnimationType.Generic;
            if (sourceAvatar == null)
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            else
            {
                importer.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
                importer.sourceAvatar = sourceAvatar;
            }
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.importAnimation = true;

            var clips = importer.defaultClipAnimations;
            if (clips.Length == 0)
            {
                importer.SaveAndReimport();
                clips = importer.defaultClipAnimations;
            }
            foreach (var clip in clips)
            {
                clip.name = clipName;
                clip.loopTime = loop;
            }
            importer.clipAnimations = clips.Take(1).ToArray();
            importer.SaveAndReimport();
            MagicMenuUtil.Log($"{path}: Generic rig, clip {clipName}{(loop ? " (loop)" : "")}");
        }

        static AnimationClip LoadClip(string path) =>
            AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));

        static Material EnsureMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material != null)
                return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath));
            material.SetFloat("_Smoothness", 0.1f);   // dry sandstone
            material.SetFloat("_Metallic", 0f);
            AssetDatabase.CreateAsset(material, MaterialPath);
            MagicMenuUtil.Log("Created " + MaterialPath);
            return material;
        }

        static AnimatorController EnsureController()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller != null)
                return controller;

            controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("Kick", AnimatorControllerParameterType.Trigger);
            var machine = controller.layers[0].stateMachine;

            var idle = machine.AddState("Idle");
            idle.motion = LoadClip(IdlePath);
            var walk = machine.AddState("Walk");
            walk.motion = LoadClip(ModelPath);
            var kick = machine.AddState("Kick");
            kick.motion = LoadClip(KickPath);
            machine.defaultState = idle;

            var toWalk = idle.AddTransition(walk);
            toWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            toWalk.hasExitTime = false;
            toWalk.duration = 0.2f;

            var toIdle = walk.AddTransition(idle);
            toIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
            toIdle.hasExitTime = false;
            toIdle.duration = 0.25f;

            var toKick = machine.AddAnyStateTransition(kick);
            toKick.AddCondition(AnimatorConditionMode.If, 0f, "Kick");
            toKick.hasExitTime = false;
            toKick.duration = 0.15f;
            toKick.canTransitionToSelf = false;

            var kickDone = kick.AddTransition(idle);
            kickDone.hasExitTime = true;
            kickDone.exitTime = 0.9f;
            kickDone.duration = 0.25f;

            MagicMenuUtil.Log("Created " + ControllerPath + " (Idle, Walk, Kick)");
            return controller;
        }

        static void EnsurePrefab(Material material, RuntimeAnimatorController controller)
        {
            if (File.Exists(PrefabPath))
            {
                MagicMenuUtil.Log(PrefabPath + " exists: not changed.");
                return;
            }
            MagicMenuUtil.EnsureFolder(Path.GetDirectoryName(PrefabPath).Replace('\\', '/'));

            var root = new GameObject("Golem");
            try
            {
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
                var visual = (GameObject)PrefabUtility.InstantiatePrefab(model);
                visual.name = "Visual";
                visual.transform.SetParent(root.transform, false);

                foreach (var renderer in visual.GetComponentsInChildren<Renderer>(true))
                    renderer.sharedMaterials = Enumerable.Repeat(material, renderer.sharedMaterials.Length).ToArray();

                // Scale to Height, feet on the root.
                var bounds = Bounds(visual);
                if (bounds.size.y > 0.001f)
                {
                    visual.transform.localScale *= Height / bounds.size.y;
                    bounds = Bounds(visual);
                    visual.transform.position -= new Vector3(0f, bounds.min.y, 0f);
                }

                var animator = visual.GetComponent<Animator>();
                if (animator == null)   // Unity's == null, not ??: a missing component is a "fake null" in the Editor
                    animator = visual.AddComponent<Animator>();
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;   // the golem's script moves the root

                var capsule = root.AddComponent<CapsuleCollider>();
                capsule.height = Height;
                capsule.radius = 0.6f;
                capsule.center = new Vector3(0f, Height / 2f, 0f);

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                MagicMenuUtil.Log($"Created {PrefabPath} ({Height} m)");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        static Bounds Bounds(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
                return new Bounds(go.transform.position, Vector3.zero);
            var result = renderers[0].bounds;
            foreach (var renderer in renderers)
                result.Encapsulate(renderer.bounds);
            return result;
        }
    }
}
