using Project3DGP.Game.Levels.Garden;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Level > Garden: Set Up Cat Search (#31): at Critical the cat walks around by the pond.
    ///   Environment                 + NavMeshSurface (children only, physics colliders: the ground blocks, walls,
    ///                               trees; flowers and grass have no colliders), baked once into
    ///                               Scenes/L1_Garden/NavMesh-Environment.asset. Rebake with its Inspector button.
    ///   Environment/NavMeshPond     + NavMeshModifierVolume (Not Walkable) over the pond: the cat stays out of the water
    ///   Gameplay/Hazards/Cat        + NavMeshAgent (off until the first walk) + CatSearchWalker (TEMP(#123));
    ///                               GardenCat's Walker, and Search Centre = Gameplay/Hazards/CatSearchCentre (not the
    ///                               splash trap: the cat would walk into the hamster playing the ball there)
    /// Logs whether the cat can reach the search centre. Only what is missing; one Undo step (the bake asset excepted);
    /// the scene is marked dirty, not saved.
    /// </summary>
    public static class GardenCatSearchMenu
    {
        const string SceneName = "L1_Garden";
        const string CatPath = "Gameplay/Hazards/Cat";
        const string AssetFolder = "Assets/_Project/Scenes/L1_Garden";
        const string AssetPath = AssetFolder + "/NavMesh-Environment.asset";
        const string PondBlockerName = "NavMeshPond";

        [MenuItem(MagicMenuUtil.Root + "Level/Garden: Set Up Cat Search", priority = MagicMenuUtil.LevelPriority + 27)]
        static void SetUp()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != SceneName)
            {
                MagicMenuUtil.Log($"Open {SceneName} first.");
                return;
            }
            var environment = LevelSkeleton.Find(scene, "Environment");
            var catObject = LevelSkeleton.Find(scene, CatPath);
            var cat = catObject != null ? catObject.GetComponent<GardenCat>() : null;
            if (environment == null || cat == null)
            {
                MagicMenuUtil.Log(environment == null
                    ? "Missing Environment: run Magic > Level > Create Level Scene Skeleton first."
                    : $"No GardenCat on {CatPath}: run Magic > Level > Garden: Set Up Cat first.");
                return;
            }
            var pond = LevelSkeleton.Find(scene, "Gameplay/InvalidZones/Pond");

            Undo.SetCurrentGroupName("Set Up Garden Cat Search");
            var undoGroup = Undo.GetCurrentGroup();
            var changed = 0;

            if (pond != null && environment.transform.Find(PondBlockerName) == null)
            {
                var blocker = new GameObject(PondBlockerName);
                Undo.RegisterCreatedObjectUndo(blocker, "Add " + PondBlockerName);
                blocker.transform.SetParent(environment.transform, false);
                var bounds = GardenSplashTrapMenu.PondBounds(pond);
                blocker.transform.position = bounds.center;
                var volume = blocker.AddComponent<NavMeshModifierVolume>();
                volume.center = Vector3.zero;
                volume.size = bounds.size + new Vector3(0.5f, 3f, 0.5f);   // a little wider; tall enough for the basin
                volume.area = NavMesh.GetAreaFromName("Not Walkable");
                MagicMenuUtil.Log($"Added Environment/{PondBlockerName} (Not Walkable over the pond)");
                changed++;
            }

            if (!environment.TryGetComponent(out NavMeshSurface surface))
            {
                surface = Undo.AddComponent<NavMeshSurface>(environment);
                surface.collectObjects = CollectObjects.Children;
                surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
                MagicMenuUtil.Log("Added NavMeshSurface to Environment");
                changed++;
            }
            if (surface.navMeshData == null)
            {
                Undo.RecordObject(surface, "Bake Garden NavMesh");
                surface.BuildNavMesh();
                if (surface.navMeshData != null)
                {
                    MagicMenuUtil.EnsureFolder(AssetFolder);
                    AssetDatabase.CreateAsset(surface.navMeshData, AssetPath);
                    MagicMenuUtil.Log("Baked the NavMesh into " + AssetPath);
                    changed++;
                }
                else
                    MagicMenuUtil.Log("The NavMesh bake made nothing: check that Environment has active colliders.");
            }
            else
                MagicMenuUtil.Log("Skipped (baked) the NavMesh: use the NavMeshSurface Bake button on Environment to rebake.");

            if (!catObject.TryGetComponent(out NavMeshAgent agent))
            {
                agent = Undo.AddComponent<NavMeshAgent>(catObject);
                agent.radius = 0.35f;
                agent.height = 0.6f;
                agent.angularSpeed = 360f;
                agent.stoppingDistance = 0.3f;
                agent.enabled = false;   // CatSearchWalker turns it on for the first walk
                MagicMenuUtil.Log($"Added NavMeshAgent (off) to {CatPath}");
                changed++;
            }
            if (!catObject.TryGetComponent(out CatSearchWalker walker))
            {
                walker = Undo.AddComponent<CatSearchWalker>(catObject);
                MagicMenuUtil.Log($"Added CatSearchWalker to {CatPath}");
                changed++;
            }

            var so = new SerializedObject(cat);
            changed += SetIfEmpty(so, "walker", walker);
            if (pond != null && so.FindProperty("searchCentre").objectReferenceValue == null)
                changed += SetIfEmpty(so, "searchCentre", GardenSplashTrapMenu.EnsureSearchCentre(cat, pond));
            var centre = so.FindProperty("searchCentre").objectReferenceValue as Transform;
            so.ApplyModifiedProperties();

            Undo.CollapseUndoOperations(undoGroup);
            if (changed > 0)
                EditorSceneManager.MarkSceneDirty(scene);
            ReportPath(catObject.transform.position, centre != null ? centre.position : (Vector3?)null);
            MagicMenuUtil.Log($"Garden cat search: {changed} change(s). Press Play and F3 (Critical): the cat searches by the pond; then save the scene.");
        }

        static int SetIfEmpty(SerializedObject so, string property, Object value)
        {
            var prop = so.FindProperty(property);
            if (prop == null || prop.objectReferenceValue != null || value == null)
                return 0;
            prop.objectReferenceValue = value;
            MagicMenuUtil.Log($"Set GardenCat.{property} = {value.name}");
            return 1;
        }

        // Can the cat walk from its bed to the search centre? (A raised plateau or a wall in between = a partial path.)
        static void ReportPath(Vector3 from, Vector3? to)
        {
            if (to == null)
                return;
            if (!NavMesh.SamplePosition(from, out var start, 2f, NavMesh.AllAreas) || !NavMesh.SamplePosition(to.Value, out var end, 3f, NavMesh.AllAreas))
            {
                MagicMenuUtil.Log("Cat search check: the cat or its search centre is not near the NavMesh. Move the cat onto the ground near the pond.");
                return;
            }
            var path = new NavMeshPath();
            NavMesh.CalculatePath(start.position, end.position, NavMesh.AllAreas, path);
            MagicMenuUtil.Log(path.status == NavMeshPathStatus.PathComplete
                ? $"Cat search check: OK, the cat can walk to its search centre ({Vector3.Distance(start.position, end.position):0.0} m)."
                : "Cat search check: no full path from the cat to its search centre (a plateau or wall in between). Move one of them.");
        }
    }
}
