using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.Game.Tests
{
    /// <summary>Verify the saved production course, not only an isolated setup fixture. Never save the preview.</summary>
    public class LakePlayableSceneTests
    {
        [Test]
        public void IceGolem_IdleFeetMeetTheIceAndWalkLoopsInPlace()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/L3_Lake.unity");
            var mesh = new Mesh();
            try
            {
                var golem = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<LakeIceGolem>()).Single();
                var animator = golem.GetComponentInChildren<Animator>();
                Assert.That(animator.applyRootMotion, Is.False);
                var clips = animator.runtimeAnimatorController.animationClips;
                var idle = clips.Single(c => c.name == "Idle");
                var walk = clips.Single(c => c.name == "Walk");
                Assert.That(idle.isLooping && walk.isLooping, Is.True);
                Assert.That(clips.Single(c => c.name == "Kick").isLooping, Is.False);
                idle.SampleAnimation(animator.gameObject, 0f);
                var skin = golem.GetComponentInChildren<SkinnedMeshRenderer>();
                Assert.That(skin.sharedMaterial.GetTexture("_BaseMap"), Is.Not.Null);
                skin.BakeMesh(mesh);
                mesh.RecalculateBounds();
                var floor = golem.transform.position.y;
                var head = animator.GetComponentsInChildren<Transform>().Single(t => t.name == "mixamorig:Head");
                Assert.That(head.position.y - floor, Is.EqualTo(2f).Within(0.01f), "Match the L2 idle head, excluding antlers.");
                Assert.That(skin.transform.position.y + mesh.bounds.min.y, Is.EqualTo(floor).Within(0.01f));
                var capsule = golem.GetComponent<CapsuleCollider>();
                Assert.That(mesh.bounds.size.y, Is.EqualTo(capsule.height * golem.transform.lossyScale.y).Within(0.01f));
                var hips = animator.transform.Find("mixamorig:Hips");
                walk.SampleAnimation(animator.gameObject, 0f);
                var start = hips.localPosition.z;
                walk.SampleAnimation(animator.gameObject, walk.length - 0.001f);
                Assert.That(hips.localPosition.z, Is.EqualTo(start).Within(0.01f));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(mesh);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void SavedLake_HasMappedCourseAndRegionalLights_DetectsMissingLeverStateTexture()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/L3_Lake.unity");
            try
            {
                var type = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(a => a.GetType("Project3DGP.EditorTools.ValidateLakeArtPassMenu")).First(t => t != null);
                var check = type.GetMethod("Check", BindingFlags.Static | BindingFlags.NonPublic);
                List<string> Audit() => (List<string>)check.Invoke(null, new object[] { scene });
                Assert.That(Audit(), Is.Empty);

                var gameplay = scene.GetRootGameObjects().Single(r => r.name == "Gameplay");
                var knob = gameplay.transform.Find("Goal/EastSwitch/Visual/Handle/KnobMet").GetComponent<MeshRenderer>();
                knob.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Placeholder/GoalMet.mat");
                Assert.That(Audit(), Has.Some.Contains("KnobMet"));
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }

        [Test]
        public void SavedLake_HasCompleteWiringWalkableLandscapeAndClearGoalExitRoutes()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/L3_Lake.unity");
            try
            {
                var type = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(a => a.GetType("Project3DGP.EditorTools.ValidateLakePlayableMenu"))
                    .FirstOrDefault(t => t != null);
                Assert.That(type, Is.Not.Null);
                var check = type.GetMethod("Check", BindingFlags.Static | BindingFlags.NonPublic);
                Assert.That(check, Is.Not.Null);
                var problems = (List<string>)check.Invoke(null, new object[] { scene });
                foreach (var root in scene.GetRootGameObjects())
                    foreach (var part in root.GetComponentsInChildren<Transform>(true))
                        if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(part.gameObject) > 0)
                            problems.Add("Missing script on " + part.name);
                Assert.That(problems, Is.Empty, string.Join("\n", problems));
            }
            finally
            {
                if (scene.IsValid() && scene.isLoaded)
                    EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
