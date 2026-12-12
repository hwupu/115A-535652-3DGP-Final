using Project3DGP.Core.Environment;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Desert;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Level > Desert: Wire Key, Door, Golem and Ball (#75). Fills the empty references of the L2 objects
    /// after they are placed by hand:
    ///   DesertKey.door           the scene's DesertDoor
    ///   DesertDoor.movingPart    the door's child "gate" (Kenney wall-gate grid)
    ///   DesertGolem              pointA / pointB = GolemRoute/PointA, PointB; ball; playerModes; exit
    ///   Golf ball                AirborneEffectsOnly (wind pushes it only in the air, so it can stop on the ground)
    /// Only what is missing; an assigned field is never replaced. One Undo step; the scene is marked dirty, not saved.
    /// </summary>
    public static class DesertWireObjectsMenu
    {
        [MenuItem(DesertMenuUtil.MenuPrefix + "Wire Key, Door, Golem and Ball", priority = DesertMenuUtil.Priority + 2)]
        static void Wire()
        {
            if (DesertMenuUtil.OpenDesertScene() is not { } scene)
                return;

            Undo.SetCurrentGroupName("Wire Desert Objects");
            var undoGroup = Undo.GetCurrentGroup();
            var filled = 0;
            var ball = Object.FindAnyObjectByType<GolfBall>(FindObjectsInactive.Include);

            var door = Object.FindAnyObjectByType<DesertDoor>(FindObjectsInactive.Include);
            foreach (var key in Object.FindObjectsByType<DesertKey>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                filled += Fill(key, ("door", door));

            if (door != null)
            {
                filled += Fill(door, ("movingPart", DesertMenuUtil.FindDeep(door.transform, "gate")));
                if (!DesertMenuUtil.IsSet(door, "blockers"))
                    MagicMenuUtil.Log($"{door.name}: add the colliders that block the way to Blockers by hand.");
            }
            else
                MagicMenuUtil.Log("No DesertDoor in the scene: key and door skipped.");

            var gameplay = LevelSkeleton.Find(scene, "Gameplay");
            var route = gameplay != null ? DesertMenuUtil.FindDeep(gameplay.transform, "GolemRoute") : null;
            foreach (var golem in Object.FindObjectsByType<DesertGolem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                filled += Fill(golem,
                    ("pointA", route != null ? route.Find("PointA") : null),
                    ("pointB", route != null ? route.Find("PointB") : null),
                    ("ball", ball),
                    ("playerModes", Object.FindAnyObjectByType<PlayerModeController>(FindObjectsInactive.Include)),
                    ("exit", Object.FindAnyObjectByType<LevelExit>(FindObjectsInactive.Include)));
            }

            if (ball != null && ball.GetComponent<AirborneEffectsOnly>() == null)
            {
                Undo.AddComponent<AirborneEffectsOnly>(ball.gameObject);
                MagicMenuUtil.Log($"Added AirborneEffectsOnly to {ball.name}");
                filled++;
            }

            Undo.CollapseUndoOperations(undoGroup);
            if (filled > 0)
                EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log($"Desert wiring: {filled} filled in. Run Desert: Check L2 Setup to see what is left. Save the scene.");
        }

        static int Fill(Object component, params (string Field, Object Value)[] fields)
        {
            var serialized = new SerializedObject(component);
            var count = 0;
            foreach (var (field, value) in fields)
                if (DesertMenuUtil.FillIfEmpty(serialized, field, value))
                    count++;
            serialized.ApplyModifiedProperties();
            return count;
        }
    }
}
