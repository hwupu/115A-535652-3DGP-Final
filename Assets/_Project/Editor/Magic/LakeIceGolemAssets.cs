using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Project3DGP.EditorTools
{
    /// <summary>Build the Lake guardian visual from the supplied skinned walk and two matching Mixamo takes.</summary>
    internal static class LakeIceGolemAssets
    {
        const string Source = "Assets/ThirdParty/IceGolem/";
        const string Model = Source + "Mutant Walking.fbx";
        const string Idle = Source + "Orc Idle.fbx";
        const string Kick = Source + "Kick Soccerball.fbx";
        const string Texture = Source + "IceGolem_BaseColor.jpg";
        const string Folder = "Assets/_Project/Art/Characters/IceGolem";
        const string Prefab = "Assets/_Project/Prefabs/Lake/IceGolem.prefab";
        public const float Height = 2.2f;

        internal static GameObject Ensure()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
            if (existing != null) return existing;
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Texture);
            if (texture == null) throw new InvalidOperationException("Missing " + Texture);
            var walk = Import(Model, "Walk", true, null);
            var avatar = AssetDatabase.LoadAllAssetsAtPath(Model).OfType<Avatar>().First(a => a.isValid);
            var idle = Import(Idle, "Idle", true, avatar);
            var kick = Import(Kick, "Kick", false, avatar);

            MagicMenuUtil.EnsureFolder(Folder);
            MagicMenuUtil.EnsureFolder("Assets/_Project/Prefabs/Lake");
            var controller = Controller(idle, InPlaceWalk(walk), kick);
            const string materialPath = Folder + "/IceGolem.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.SetTexture("_BaseMap", texture);
                material.SetFloat("_Smoothness", 0.65f);
                AssetDatabase.CreateAsset(material, materialPath);
                MagicMenuUtil.Log("Created " + materialPath);
            }

            var root = new GameObject("IceGolem");
            try
            {
                var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Model));
                model.transform.SetParent(root.transform, false);
                var skin = model.GetComponentInChildren<SkinnedMeshRenderer>();
                skin.sharedMaterial = material;
                var animator = model.GetComponent<Animator>();
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;

                Fit(model, idle);
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, Prefab);
                AssetDatabase.SaveAssets();
                MagicMenuUtil.Log("Created " + Prefab);
                return prefab;
            }
            finally { Object.DestroyImmediate(root); }
        }

        static void Fit(GameObject model, AnimationClip idle)
        {
            // Renderer bounds include the whole walk cycle. Fit the actual idle pose instead.
            var sample = Object.Instantiate(model);
            var mesh = new Mesh();
            try
            {
                idle.SampleAnimation(sample, 0f);
                sample.GetComponentInChildren<SkinnedMeshRenderer>().BakeMesh(mesh);
                mesh.RecalculateBounds();
                var scale = Height / mesh.bounds.size.y;
                model.transform.localScale = Vector3.one * scale;
                model.transform.localPosition = Vector3.down * (mesh.bounds.min.y * scale);
            }
            finally
            {
                Object.DestroyImmediate(mesh);
                Object.DestroyImmediate(sample);
            }
        }

        static AnimationClip Import(string path, string name, bool loop, Avatar avatar)
        {
            if (AssetImporter.GetAtPath(path) is not ModelImporter importer)
                throw new InvalidOperationException("Missing " + path);
            if (importer.clipAnimations.Length == 0)
            {
                importer.animationType = ModelImporterAnimationType.Generic;
                importer.avatarSetup = avatar == null ? ModelImporterAvatarSetup.CreateFromThisModel : ModelImporterAvatarSetup.CopyFromOther;
                if (avatar != null) importer.sourceAvatar = avatar;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                var take = importer.defaultClipAnimations.Single();
                take.name = name;
                take.loopTime = loop;
                importer.clipAnimations = new[] { take };
                importer.SaveAndReimport();
                MagicMenuUtil.Log("Configured " + path);
            }
            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Single(c => !c.name.StartsWith("__preview__"));
        }

        static AnimationClip InPlaceWalk(AnimationClip source)
        {
            const string path = Folder + "/Walk.anim";
            var existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (existing != null) return existing;

            // Remove only the constant forward travel. Preserve vertical bob, sway and stride timing.
            var binding = AnimationUtility.GetCurveBindings(source).Single(b =>
                b.path == "mixamorig:Hips" && b.propertyName == "m_LocalPosition.z");
            var curve = AnimationUtility.GetEditorCurve(source, binding);
            var speed = (curve.Evaluate(source.length) - curve.Evaluate(0f)) / source.length;
            var keys = curve.keys;
            for (int i = 0; i < keys.Length; i++)
            {
                keys[i].value -= speed * keys[i].time;
                keys[i].inTangent -= speed;
                keys[i].outTangent -= speed;
            }
            var clip = Object.Instantiate(source);
            clip.name = "Walk";
            AnimationUtility.SetEditorCurve(clip, binding, new AnimationCurve(keys));
            AssetDatabase.CreateAsset(clip, path);
            MagicMenuUtil.Log("Created " + path);
            return clip;
        }

        static void SetWalkCadence(AnimatorState walk)
        {
            // Before removing root motion, one 2.133 s cycle covered 1.862 m at the Lake scene scale.
            // Speed is the agent's measured m/s. Only Walk follows it, so Kick keeps its impact frame.
            walk.speed = 2.133f / 1.862f;
            walk.speedParameter = "Speed";
            walk.speedParameterActive = true;
        }

        static AnimatorController Controller(AnimationClip idle, AnimationClip walk, AnimationClip kick)
        {
            const string path = Folder + "/IceGolem.controller";
            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (existing != null) return existing;
            var controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("Kick", AnimatorControllerParameterType.Trigger);
            var machine = controller.layers[0].stateMachine;
            var rest = machine.AddState("Idle");
            rest.motion = idle;
            var move = machine.AddState("Walk");
            move.motion = walk;
            SetWalkCadence(move);
            var strike = machine.AddState("Kick");
            strike.motion = kick;
            machine.defaultState = rest;
            var start = rest.AddTransition(move);
            start.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            var stop = move.AddTransition(rest);
            stop.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
            var windup = machine.AddAnyStateTransition(strike);
            windup.AddCondition(AnimatorConditionMode.If, 0f, "Kick");
            windup.canTransitionToSelf = false;
            foreach (var transition in new[] { start, stop, windup })
            {
                transition.hasExitTime = false;
                transition.hasFixedDuration = true;
                transition.duration = 0.12f;
            }
            var finish = strike.AddTransition(rest);
            finish.hasExitTime = true;
            finish.exitTime = 0.9f;
            finish.duration = 0.15f;
            MagicMenuUtil.Log("Created " + path);
            return controller;
        }
    }
}
