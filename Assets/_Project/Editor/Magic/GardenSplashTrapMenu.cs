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
    /// so the cup does not wait for it. First placement: on the pond's edge on the cat's side, FromCat metres
    /// further along it, 1.2 m up (a target on a branch), facing the tee; its SplashPoint child sits on the water there.
    /// Move both freely afterwards, but keep the target out of the cat's search area.
    /// The splash is the pond's own (its BallTriggerEffect from Garden: Add Particle Effects).
    /// Only if no GardenSplashTrap exists; one Undo step; the scene is marked dirty, not saved.
    /// Garden: Move Splash Trap Away From the Cat: for a scene where the target still stands in the search area (the cat
    /// walked into the hamster at the ball). Gives the cat its own search centre, where the target was, and moves the
    /// target along the pond. Does nothing if the target is already clear of the cat.
    /// </summary>
    public static class GardenSplashTrapMenu
    {
        const string SceneName = "L1_Garden";
        const string PrefabPath = "Assets/_Project/Prefabs/Course/BranchTarget.prefab";
        const string GroupPath = "Gameplay/Bonus";
        public const string TrapName = "SplashTrap";
        const float Height = 1.2f, OutsidePond = 0.6f, FromCat = 10.5f;
        const float CatRoom = 4f;   // clear metres between the search circle and the target: the cat, the ball and the hamster
        const string SearchCentreName = "CatSearchCentre";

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

            // On the pond's edge, away from the cat; the target a little outside it, up on its "branch".
            var position = TargetSpot(pond, cat.transform.position, out var edge);

            var trap = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            Undo.RegisterCreatedObjectUndo(trap, "Add " + TrapName);
            trap.name = TrapName;
            trap.transform.SetParent(group.transform, true);
            trap.transform.position = position;
            FaceTee(scene, trap.transform);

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

        [MenuItem(MagicMenuUtil.Root + "Level/Garden: Move Splash Trap Away From the Cat", priority = MagicMenuUtil.LevelPriority + 28)]
        static void MoveAway()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var trap = Object.FindAnyObjectByType<GardenSplashTrap>(FindObjectsInactive.Include);
            var cat = Object.FindAnyObjectByType<GardenCat>(FindObjectsInactive.Include);
            var pond = LevelSkeleton.Find(scene, "Gameplay/InvalidZones/Pond");
            if (scene.name != SceneName || trap == null || cat == null || pond == null)
            {
                MagicMenuUtil.Log($"Open {SceneName} with its pond, cat and splash trap first.");
                return;
            }
            var so = new SerializedObject(cat);
            var centreProperty = so.FindProperty("searchCentre");
            var centre = centreProperty.objectReferenceValue as Transform;
            var radius = so.FindProperty("searchRadius").floatValue;
            var gap = Flat(trap.transform.position - (centre != null ? centre.position : cat.transform.position)).magnitude - radius;
            if (gap >= CatRoom)
            {
                MagicMenuUtil.Log($"Skipped: {trap.name} is already {gap:0.0} m outside the cat's search area.");
                return;
            }

            Undo.SetCurrentGroupName("Move Splash Trap Away From the Cat");
            var undoGroup = Undo.GetCurrentGroup();
            if (centre == null || centre == trap.transform)
            {
                centre = EnsureSearchCentre(cat, pond);
                centreProperty.objectReferenceValue = centre;
                so.ApplyModifiedProperties();
                MagicMenuUtil.Log($"The cat searches around {centre.name} {centre.position}, no longer around the trap");
            }
            var from = trap.transform.position;
            Undo.RecordObject(trap.transform, "Move trap");
            trap.transform.position = TargetSpot(pond, cat.transform.position, out var edge);
            FaceTee(scene, trap.transform);
            var point = new SerializedObject(trap).FindProperty("splashPoint").objectReferenceValue as Transform;
            if (point != null)
            {
                Undo.RecordObject(point, "Move splash point");
                point.position = edge;
            }
            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(scene);
            Selection.activeGameObject = trap.gameObject;
            MagicMenuUtil.Log($"Moved {trap.name} from {from} to {trap.transform.position}. Save the scene.");
        }

        /// <summary>Gameplay/Hazards/CatSearchCentre: on the ground at the pond's edge nearest the cat. Created once.</summary>
        internal static Transform EnsureSearchCentre(GardenCat cat, GameObject pond)
        {
            var existing = cat.transform.parent != null ? cat.transform.parent.Find(SearchCentreName) : null;
            if (existing != null)
                return existing;
            var centre = new GameObject(SearchCentreName).transform;
            Undo.RegisterCreatedObjectUndo(centre.gameObject, "Add " + SearchCentreName);
            centre.SetParent(cat.transform.parent, false);
            var catPos = cat.transform.position;
            var edge = PondBounds(pond).ClosestPoint(catPos);
            var position = edge + Flat(catPos - edge).normalized * OutsidePond;
            centre.position = new Vector3(position.x, catPos.y, position.z);
            return centre;
        }

        // On the pond's edge on the cat's side, but further north along it: outside the search area, open from the fairway.
        static Vector3 TargetSpot(GameObject pond, Vector3 cat, out Vector3 edge)
        {
            var water = PondBounds(pond);
            var beside = new Vector3(cat.x, water.max.y, Mathf.Min(cat.z + FromCat, water.max.z - 1f));
            edge = water.ClosestPoint(beside);
            var outward = Flat(beside - edge);
            var position = edge + (outward.sqrMagnitude > 0.001f ? outward.normalized : Vector3.left) * OutsidePond;
            position.y = cat.y + Height;
            return position;
        }

        // The bullseye (+Z) faces the tee.
        static void FaceTee(UnityEngine.SceneManagement.Scene scene, Transform trap)
        {
            var tee = LevelSkeleton.Find(scene, "Gameplay/BallSpawn");
            var toTee = tee != null ? Flat(tee.transform.position - trap.position) : Vector3.zero;
            if (toTee.sqrMagnitude > 0.001f)
                trap.rotation = Quaternion.LookRotation(toTee);
        }

        static Vector3 Flat(Vector3 v) => new(v.x, 0f, v.z);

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
