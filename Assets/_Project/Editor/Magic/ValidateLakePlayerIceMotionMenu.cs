using System.Collections.Generic;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Read-only authoring checks; the feel of sliding still needs human Play Mode review.</summary>
    public static class ValidateLakePlayerIceMotionMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Validate Player Ice Physics", priority = MagicMenuUtil.LevelPriority + 46)]
        static void Validate()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            var problems = Check(scene);
            if (problems.Count > 0)
                Debug.LogWarning("[Magic] Lake player ice physics: " + problems.Count + " issue(s). No data changed.\n- " + string.Join("\n- ", problems));
            else
                MagicMenuUtil.Log("Lake player ice physics: authoring checks OK. Play-test gradual acceleration, stopping/turning, " +
                                  "Critical patches, snow/stone, jumps, V camera views, Q/shooting, pause and Retry.");
        }

        internal static List<string> Check(Scene scene)
        {
            var problems = new List<string>();
            var ground = LevelSkeleton.Find(scene, "Environment/Course/Ground")?.GetComponent<Collider>();
            if (ground == null || !ground.enabled || ground.isTrigger || !ground.gameObject.activeInHierarchy)
                problems.Add("Ground must have an active, enabled, non-trigger support collider for the player.");
            var walkers = LakePlayableSetupMenu.InScene<CharacterWalker>(scene);
            var motions = LakePlayableSetupMenu.InScene<LakePlayerIceMotion>(scene);
            if (walkers.Count != 1 || motions.Count != 1 || motions[0].GetComponent<CharacterWalker>() != walkers[0])
            {
                problems.Add("Add one LakePlayerIceMotion to the exploring CharacterWalker via Lake: Add Player Ice Physics.");
                return problems;
            }
            var motion = motions[0];
            if (!motion.enabled || motion.GetComponent<CharacterController>() == null)
                problems.Add("The player surface-motion component must be enabled and have its CharacterController.");
            var serialized = new SerializedObject(motion);
            foreach (var name in new[] { "playerModes", "cameraRig" })
            {
                var reference = serialized.FindProperty(name).objectReferenceValue as Component;
                if (reference == null || reference.gameObject.scene != scene)
                    problems.Add("Player ice motion needs this scene's " + name + ".");
            }
            var expected = LakePlayerIceMotionMenu.CollectIceSurfaces(scene);
            var seen = new HashSet<Collider>();
            var criticalMaterial = LakePlayerIceMotionMenu.CriticalMaterial(scene);
            var bindings = serialized.FindProperty("surfaces");
            for (var i = 0; i < bindings.arraySize; i++)
            {
                var entry = bindings.GetArrayElementAtIndex(i);
                var surface = entry.FindPropertyRelative("surface").objectReferenceValue as Collider;
                if (surface == null || surface.gameObject.scene != scene || surface.isTrigger)
                {
                    problems.Add("Surface binding " + i + " needs a solid collider in L3.");
                    continue;
                }
                if (!seen.Add(surface)) problems.Add("Duplicate player surface binding for " + surface.name + ".");
                if (!expected.Contains(surface)) problems.Add("Review custom player ice surface " + surface.name + ": snow/stone should retain normal control.");
                CheckProfile(entry.FindPropertyRelative("profile").objectReferenceValue as CharacterSurfaceProfile, surface.name, problems);
                var material = entry.FindPropertyRelative("overrideMaterial").objectReferenceValue as PhysicsMaterial;
                var alternate = entry.FindPropertyRelative("overrideProfile").objectReferenceValue as CharacterSurfaceProfile;
                var isPatch = LakePlayerIceMotionMenu.IsCriticalSurface(scene, surface);
                if (isPatch)
                {
                    if (criticalMaterial == null || material != criticalMaterial || alternate == null)
                        problems.Add(surface.name + " needs the IceDanger Critical material and alternate walking profile.");
                    CheckProfile(alternate, surface.name + " Critical", problems);
                }
                else if (material != null || alternate != null)
                    problems.Add("Review alternate response on " + surface.name + "; default Critical slipping belongs only to marked patches.");
            }
            foreach (var surface in expected)
                if (!seen.Contains(surface)) problems.Add("Missing player ice binding: " + surface.name + ". Existing arrays were preserved; wire it in the Inspector.");
            var layers = serialized.FindProperty("groundLayers").intValue;
            foreach (var surface in expected)
                if ((layers & (1 << surface.gameObject.layer)) == 0)
                    problems.Add("Ground Layers excludes bound surface " + surface.name + ".");
            return problems;
        }

        static void CheckProfile(CharacterSurfaceProfile profile, string label, List<string> problems)
        {
            if (profile == null)
            {
                problems.Add(label + " has no walking surface profile.");
                return;
            }
            var serialized = new SerializedObject(profile);
            foreach (var name in new[] { "acceleration", "braking", "airAcceleration" })
            {
                var value = serialized.FindProperty(name).floatValue;
                if (float.IsNaN(value) || float.IsInfinity(value) || value < 0f || name != "airAcceleration" && value == 0f)
                    problems.Add(label + " has an invalid " + name + " value.");
            }
        }
    }
}
