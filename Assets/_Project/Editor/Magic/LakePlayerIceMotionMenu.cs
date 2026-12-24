using System.Collections.Generic;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Opt L3 into surface momentum without changing the shared avatar prefab or other levels.</summary>
    public static class LakePlayerIceMotionMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Add Player Ice Physics", priority = MagicMenuUtil.LevelPriority + 45)]
        static void Add()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            var walkers = LakePlayableSetupMenu.InScene<CharacterWalker>(scene);
            var ground = LevelSkeleton.Find(scene, "Environment/Course/Ground")?.GetComponent<Collider>();
            if (walkers.Count != 1 || LakePlayableSetupMenu.InScene<CameraRig>(scene).Count != 1 ||
                LakePlayableSetupMenu.InScene<PlayerModeController>(scene).Count != 1 ||
                ground == null || ground.isTrigger || !ground.enabled || !ground.gameObject.activeInHierarchy)
            {
                MagicMenuUtil.Log("Player ice physics needs one exploring avatar, camera rig, PlayerModes and solid Ground. " +
                                  "Run Lake: Build Playable Level first; resolve duplicates before wiring.");
                return;
            }
            LakePlayerIceMotionAssets.Ensure();
            var criticalMaterial = CriticalMaterial(scene);
            if (criticalMaterial == null)
            {
                MagicMenuUtil.Log("No Critical surface configured. Run Lake: Set Up Ice Danger first, then add player ice physics.");
                return;
            }
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Add Lake Player Ice Physics");
            try
            {
                var changes = Build(scene, AssetDatabase.LoadAssetAtPath<CharacterSurfaceProfile>(LakePlayerIceMotionAssets.IcePath),
                    AssetDatabase.LoadAssetAtPath<CharacterSurfaceProfile>(LakePlayerIceMotionAssets.CriticalPath), criticalMaterial);
                if (changes > 0) EditorSceneManager.MarkSceneDirty(scene);
                MagicMenuUtil.Log($"Player ice physics: {changes} setup change(s). Existing tuning/bindings kept. " +
                                  "Run Lake: Validate Player Ice Physics, test walking/stopping/turning and snow/stone, then save L3_Lake. " +
                                  "Scene changes are undoable; new profile assets persist.");
            }
            finally
            {
                Undo.CollapseUndoOperations(group);
            }
        }

        internal static int Build(Scene scene, CharacterSurfaceProfile ice, CharacterSurfaceProfile critical, PhysicsMaterial criticalMaterial)
        {
            var walkers = LakePlayableSetupMenu.InScene<CharacterWalker>(scene);
            var rigs = LakePlayableSetupMenu.InScene<CameraRig>(scene);
            var modes = LakePlayableSetupMenu.InScene<PlayerModeController>(scene);
            if (walkers.Count != 1 || rigs.Count != 1 || modes.Count != 1 || ice == null || critical == null || criticalMaterial == null)
                return 0;
            var walker = walkers[0];
            var motion = walker.GetComponent<LakePlayerIceMotion>();
            var changes = 0;
            if (motion == null)
            {
                if (walker.GetComponent<CharacterSurfaceMotion>() != null)
                {
                    MagicMenuUtil.Log("Kept a custom CharacterSurfaceMotion on the Lake avatar. Review/adapt it manually.");
                    return 0;
                }
                motion = Undo.AddComponent<LakePlayerIceMotion>(walker.gameObject);
                changes++;
            }
            Undo.RecordObject(motion, "Wire Player Ice Physics");
            var serialized = new SerializedObject(motion);
            void FillReference(string name, Object value)
            {
                var property = serialized.FindProperty(name);
                if (property.objectReferenceValue != null) return;
                property.objectReferenceValue = value;
                changes++;
            }
            FillReference("playerModes", modes[0]);
            FillReference("cameraRig", rigs[0]);
            var surfaces = serialized.FindProperty("surfaces");
            if (surfaces.arraySize == 0)
            {
                var colliders = CollectIceSurfaces(scene);
                surfaces.arraySize = colliders.Count;
                for (var i = 0; i < colliders.Count; i++)
                {
                    var binding = surfaces.GetArrayElementAtIndex(i);
                    var isPatch = IsCriticalSurface(scene, colliders[i]);
                    binding.FindPropertyRelative("surface").objectReferenceValue = colliders[i];
                    binding.FindPropertyRelative("profile").objectReferenceValue = ice;
                    binding.FindPropertyRelative("overrideMaterial").objectReferenceValue = isPatch ? criticalMaterial : null;
                    binding.FindPropertyRelative("overrideProfile").objectReferenceValue = isPatch ? critical : null;
                }
                changes++;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.RecordPrefabInstancePropertyModifications(motion);
            return changes;
        }

        internal static PhysicsMaterial CriticalMaterial(Scene scene)
        {
            var dangers = LakePlayableSetupMenu.InScene<LakeIceDanger>(scene);
            return dangers.Count == 1 ? new SerializedObject(dangers[0]).FindProperty("criticalSurface").objectReferenceValue as PhysicsMaterial : null;
        }

        internal static List<Collider> CollectIceSurfaces(Scene scene)
        {
            var result = new List<Collider>();
            void Exact(string path)
            {
                var go = LevelSkeleton.Find(scene, path);
                if (go == null) return;
                foreach (var collider in go.GetComponents<Collider>())
                    if (!collider.isTrigger && !result.Contains(collider)) result.Add(collider);
            }
            Exact("Environment/Course/Ground");
            foreach (var name in new[] { "BankWall", "PocketBackWall", "Rim_West", "Rim_East", "Rim_South", "Rim_North" })
                Exact(LakeGreyboxMenu.BoundaryPath + "/" + name);
            foreach (var name in new[] { "SidePatches", "RescueWalkway" })
            {
                var root = LevelSkeleton.Find(scene, LakeIceDangerMenu.CoursePath + "/" + name);
                if (root == null) continue;
                foreach (var collider in root.GetComponentsInChildren<Collider>(true))
                    if (!collider.isTrigger && !result.Contains(collider)) result.Add(collider);
            }
            var expansion = LakeCourseRouteChecks.Expansion(scene);
            if (expansion != null)
                foreach (var collider in LakeCourseExpansionIntegration.AllIce(expansion))
                    if (collider != null && !collider.isTrigger && !result.Contains(collider)) result.Add(collider);
            return result;
        }

        internal static bool IsCriticalSurface(Scene scene, Collider collider)
        {
            var patches = LevelSkeleton.Find(scene, LakeIceDangerMenu.CoursePath + "/SidePatches");
            if (patches != null && collider.transform.IsChildOf(patches.transform)) return true;
            var expansion = LakeCourseRouteChecks.Expansion(scene);
            return expansion != null && LakeCourseExpansionIntegration.Contains(expansion.CriticalSurfaces, collider);
        }
    }
}
