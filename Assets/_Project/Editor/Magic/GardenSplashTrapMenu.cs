using Project3DGP.Game.Effects;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Garden;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Level > Garden: Place Splash Trap (#31): the optional bonus target (PO 2026-12-03) as
    /// Gameplay/Bonus/SplashTrap, a BranchTarget prefab instance (#22) + GardenSplashTrap. It is outside Gameplay/Goal,
    /// so the cup does not wait for it. First placement: on the pond's edge nearest the cat, 1.2 m up (a target on a
    /// branch), facing the tee; its SplashPoint child sits on the water there. Move both freely afterwards.
    /// The splash is the pond's own (its BallTriggerEffect from Garden: Add Particle Effects).
    /// Only if no GardenSplashTrap exists; one Undo step; the scene is marked dirty, not saved.
    /// </summary>
    public static class GardenSplashTrapMenu
    {
        const string SceneName = "L1_Garden";
        const string PrefabPath = "Assets/_Project/Prefabs/Course/BranchTarget.prefab";
        const string GroupPath = "Gameplay/Bonus";
        public const string TrapName = "SplashTrap";
        const float Height = 1.2f, OutsidePond = 0.6f;

        [MenuItem(MagicMenuUtil.Root + "Level/Garden: Place Splash Trap", priority = MagicMenuUtil.LevelPriority + 26)]
        static void Place()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != SceneName)
            {
                MagicMenuUtil.Log($"Open {SceneName} first.");
                return;
            }
            var existing = Object.FindAnyObjectByType<GardenSplashTrap>(FindObjectsInactive.Include);
            if (existing != null)
            {
                MagicMenuUtil.Log($"Skipped (exists) {existing.name}");
                return;
            }
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var pond = LevelSkeleton.Find(scene, "Gameplay/InvalidZones/Pond");
            var cat = LevelSkeleton.Find(scene, "Gameplay/Hazards/Cat");
            var gameplay = LevelSkeleton.Find(scene, "Gameplay");
            if (prefab == null || pond == null || cat == null || gameplay == null)
            {
                MagicMenuUtil.Log(prefab == null
                    ? $"Missing {PrefabPath}: run Magic > Prefabs > Create Placeholder Prefabs first."
                    : "Missing Gameplay/InvalidZones/Pond or Gameplay/Hazards/Cat: run Magic > Level > Garden: Place Temporary Layout first.");
                return;
            }

            Undo.SetCurrentGroupName("Place Garden Splash Trap");
            var undoGroup = Undo.GetCurrentGroup();

            var group = LevelSkeleton.Find(scene, GroupPath);
            if (group == null)
            {
                group = new GameObject("Bonus");
                Undo.RegisterCreatedObjectUndo(group, "Add Bonus group");
                group.transform.SetParent(gameplay.transform, false);
                MagicMenuUtil.Log("Added " + GroupPath);
            }

            // The pond edge nearest the cat, on the water surface; the target a little outside it, up on its "branch".
            var water = PondBounds(pond);
            var catPos = cat.transform.position;
            var edge = water.ClosestPoint(new Vector3(catPos.x, water.max.y, catPos.z));
            var outward = catPos - edge;
            outward.y = 0f;
            outward = outward.sqrMagnitude > 0.001f ? outward.normalized : Vector3.left;
            var position = edge + outward * OutsidePond;
            position.y = cat.transform.position.y + Height;

            var trap = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            Undo.RegisterCreatedObjectUndo(trap, "Add " + TrapName);
            trap.name = TrapName;
            trap.transform.SetParent(group.transform, true);
            trap.transform.position = position;
            var tee = LevelSkeleton.Find(scene, "Gameplay/BallSpawn");
            if (tee != null)
            {
                var toTee = tee.transform.position - position;
                toTee.y = 0f;
                if (toTee.sqrMagnitude > 0.001f)
                    trap.transform.rotation = Quaternion.LookRotation(toTee);   // the bullseye (+Z) faces the tee
            }

            var point = new GameObject("SplashPoint");
            Undo.RegisterCreatedObjectUndo(point, "Add SplashPoint");
            point.transform.SetParent(trap.transform, false);
            point.transform.position = edge;

            if (!trap.TryGetComponent(out BallHitTarget _))
                MagicMenuUtil.Log($"{PrefabPath} has no BallHitTarget: rebuild it with Create Placeholder Prefabs (#22).");
            var component = Undo.AddComponent<GardenSplashTrap>(trap);
            var so = new SerializedObject(component);
            so.FindProperty("splash").objectReferenceValue = pond.GetComponent<BallTriggerEffect>();
            so.FindProperty("splashPoint").objectReferenceValue = point.transform;
            so.ApplyModifiedPropertiesWithoutUndo();
            if (pond.GetComponent<BallTriggerEffect>() == null)
                MagicMenuUtil.Log("The pond has no splash: run Magic > Level > Garden: Add Particle Effects, then set the trap's Splash.");

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(scene);
            Selection.activeGameObject = trap;
            MagicMenuUtil.Log($"Placed {GroupPath}/{TrapName} at {position} (selected). Move it onto a branch over the pond if you like, then run Garden: Set Up Cat Search and save the scene.");
        }

        // The water's bounds (the pond's renderers), else its trigger, else a 4 m square.
        internal static Bounds PondBounds(GameObject pond)
        {
            var renderers = pond.GetComponentsInChildren<Renderer>();
            if (renderers.Length > 0)
            {
                var bounds = renderers[0].bounds;
                foreach (var r in renderers)
                    bounds.Encapsulate(r.bounds);
                return bounds;
            }
            return pond.TryGetComponent(out Collider c) ? c.bounds : new Bounds(pond.transform.position, new Vector3(4f, 0.1f, 4f));
        }
    }
}
