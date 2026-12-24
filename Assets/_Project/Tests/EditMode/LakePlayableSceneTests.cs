using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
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
