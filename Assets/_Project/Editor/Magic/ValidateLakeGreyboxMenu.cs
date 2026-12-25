using System.Collections.Generic;
using Project3DGP.Game.Golf;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Read-only structural check for #11. Play-test the actual shots separately.</summary>
    public static class ValidateLakeGreyboxMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Validate Temporary Layout", priority = MagicMenuUtil.LevelPriority + 31)]
        static void Validate()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.path != LakeGreyboxMenu.ScenePath)
            {
                MagicMenuUtil.Log("Open L3_Lake first (this check is Level 3 only).");
                return;
            }
            var problems = new List<string>();
            foreach (var slot in LevelSkeleton.Slots)
                if (!LevelSkeleton.Exists(scene, slot))
                    problems.Add("Missing skeleton slot " + slot.Path);

            foreach (var name in new[] { "BankWall", "PocketBackWall", "DirectShotBlocker",
                         "Rim_West", "Rim_East", "Rim_South", "Rim_North" })
            {
                var path = LakeGreyboxMenu.BoundaryPath + "/" + name;
                var wall = Solid(scene, path, problems);
                if (wall != null && (name == "BankWall" || name == "PocketBackWall"))
                    CheckPhysics(wall, LakeGreyboxMaterials.BankPath, problems);
            }
            for (var i = 1; i <= 4; i++)
            {
                var shelf = Solid(scene, $"{LakeGreyboxMenu.CoursePath}/IceShelf_{i:00}", problems);
                if (shelf != null)
                    CheckPhysics(shelf, LakeGreyboxMaterials.IcePath, problems);
            }
            var ground = Solid(scene, "Environment/Course/Ground", problems);
            if (ground != null)
                CheckPhysics(ground, LakeGreyboxMaterials.IcePath, problems);

            var ice = Required(scene, LakeGreyboxMenu.CoursePath + "/IceVisual", problems);
            if (ice != null && ice.GetComponent<Collider>() != null)
                problems.Add("IceVisual should have no collider; Ground provides the floor at y=0.");
            Solid(scene, LakeGreyboxMenu.PropsPath + "/RescueTower/Body", problems);
            var guardian = LevelSkeleton.Find(scene, LakeGreyboxMenu.GuardianPath);
            var animated = guardian != null && guardian.TryGetComponent<Project3DGP.Game.Levels.Lake.LakeIceGolem>(out _);
            Solid(scene, LakeGreyboxMenu.GuardianPath + (animated ? "" : "/Body"), problems);

            var target = Required(scene, LakeGreyboxMenu.SwitchPath, problems);
            if (target != null)
            {
                if (!target.TryGetComponent<BallHitTarget>(out var goal) || !goal.enabled)
                    problems.Add("RescueSwitch needs an enabled BallHitTarget (Course/Lever prefab).");
                Solid(scene, LakeGreyboxMenu.SwitchPath, problems);
            }
            var cup = Required(scene, "Gameplay/Goal/Cup", problems);
            if (cup != null && !System.Array.Exists(cup.GetComponents<Collider>(), c => c.enabled && c.isTrigger))
                problems.Add("Cup needs an enabled trigger collider.");
            if (!System.Array.Exists(EditorBuildSettings.scenes, s => s.enabled && s.path == scene.path))
                problems.Add("L3_Lake is not enabled in Build Settings. Run Magic > Scenes > Sync Build Settings.");

            if (problems.Count > 0)
            {
                Debug.LogWarning("[Magic] Lake greybox: " + problems.Count + " check(s) need attention. " +
                                 "Existing edits were preserved; inspect them before changing anything.\n- " +
                                 string.Join("\n- ", problems));
                return;
            }
            MagicMenuUtil.Log("Lake greybox: structural checks OK. Play-test tee -> bank -> switch -> cup, " +
                              "then save L3_Lake. This does not test shot power, completion (#18/#27), AI or final art (#76).");
        }

        static GameObject Required(Scene scene, string path, List<string> problems)
        {
            var go = LevelSkeleton.Find(scene, path);
            if (go == null)
                problems.Add("Missing " + path);
            else if (!go.activeInHierarchy)
                problems.Add("Inactive " + path);
            return go;
        }

        static Collider Solid(Scene scene, string path, List<string> problems)
        {
            var go = Required(scene, path, problems);
            if (go == null)
                return null;
            var collider = go.GetComponent<Collider>();
            if (collider == null || !collider.enabled || collider.isTrigger)
            {
                problems.Add(path + " needs an enabled solid collider.");
                return null;
            }
            return collider;
        }

        static void CheckPhysics(Collider collider, string expectedPath, List<string> problems)
        {
            if (collider.sharedMaterial == null)
                problems.Add(collider.name + " has no physics material.");
            else if (AssetDatabase.GetAssetPath(collider.sharedMaterial) != expectedPath)
                problems.Add(collider.name + " uses a custom physics material; confirm its friction/bounce in Play mode.");
        }
    }
}
