using System;
using Project3DGP.Core.Cameras;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Scoring;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    public static class LakeIceGolemMenu
    {
        // First idle frame: the L2 head bone is 2 m up. Exclude the ice golem's antlers.
        const float SceneScale = 2f / 1.303698f;
        const float WalkSpeed = 2.6f;
        const float PatrolWidth = 26f;
        const string Route = "Gameplay/IceGolemRoute";
        const string Bake = "Assets/_Project/Scenes/L3_Lake/IceGolemNavMesh.asset";

        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Set Up Ice Golem", priority = MagicMenuUtil.LevelPriority + 51)]
        static void SetUp()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            var existing = LakePlayableSetupMenu.InScene<LakeIceGolem>(scene);
            if (existing.Count > 0)
            {
                if (existing.Count != 1)
                {
                    MagicMenuUtil.Log("Multiple Lake ice golems found. Kept the existing setup.");
                    return;
                }
                var golem = existing[0];
                if (golem.transform.localScale == Vector3.one &&
                    EditorUtility.DisplayDialog("Match the Desert golem's head height?",
                        "Enlarge the original ice golem by 53% with its collider and kick reach. Keep its route and timing.",
                        "Resize", "Keep current size"))
                {
                    MatchHeadHeight(golem);
                    EditorSceneManager.MarkSceneDirty(scene);
                }
                if (EnsureSounds(golem)) EditorSceneManager.MarkSceneDirty(scene);
                else MagicMenuUtil.Log("Kept existing ice golem sounds and patrol settings.");
                return;
            }
            if (!EditorUtility.DisplayDialog("Set up the Frozen Lake guardian?",
                "Keep GuardianPlaceholder and its minimap icon. Disable its Body and Head, add the animated ice golem, " +
                "bake the bank pocket and connect the rescue switch. Scene changes are undoable. Created assets remain.",
                "Set up", "Cancel")) return;
            Build(scene);
        }

        internal static void Build(Scene scene)
        {
            var root = LevelSkeleton.Find(scene, LakeGreyboxMenu.GuardianPath);
            var body = root?.transform.Find("Body");
            var head = root?.transform.Find("Head");
            var lever = LevelSkeleton.Find(scene, LakeGreyboxMenu.SwitchPath)?.GetComponent<BallHitTarget>();
            var cup = LevelSkeleton.Find(scene, "Gameplay/Goal/Cup")?.GetComponent<Cup>();
            var levels = LakePlayableSetupMenu.InScene<LevelManager>(scene);
            var players = LakePlayableSetupMenu.InScene<PlayerModeController>(scene);
            if (body == null || head == null || !root.activeInHierarchy || lever == null || cup == null ||
                levels.Count != 1 || players.Count != 1 || levels[0].Ball == null || levels[0].Exit == null ||
                levels[0].Goals == null || lever.GetComponentInParent<LevelGoals>() != levels[0].Goals ||
                cup.GetComponentInParent<LevelGoals>() != levels[0].Goals)
            {
                MagicMenuUtil.Log("Missing Lake guardian proxy or playable level references. Check Lake: Build Playable Level first.");
                return;
            }
            if (root.GetComponent<NavMeshAgent>() || root.GetComponent<Rigidbody>() || root.GetComponent<Collider>() ||
                root.GetComponentInChildren<Animator>(true) || LevelSkeleton.Find(scene, Route) ||
                LakePlayableSetupMenu.InScene<LakeRescuePuzzle>(scene).Count != 0)
            {
                MagicMenuUtil.Log("Existing guardian or route found. Kept all edits. Check GuardianPlaceholder and RescueSwitch.");
                return;
            }

            var prefab = LakeIceGolemAssets.Ensure();
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Set up Lake ice golem");
            try
            {
                foreach (var part in new[] { body, head })
                {
                    Undo.RecordObject(part.gameObject, "Hide guardian proxy");
                    part.gameObject.SetActive(false);
                }
                var visual = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.transform);
                Undo.RegisterCreatedObjectUndo(visual, "Place ice golem");
                var capsule = Undo.AddComponent<CapsuleCollider>(root);
                capsule.height = LakeIceGolemAssets.Height;
                capsule.center = Vector3.up * (capsule.height / 2f);
                capsule.radius = 0.5f;
                var rigidbody = Undo.AddComponent<Rigidbody>(root);
                rigidbody.isKinematic = true;
                rigidbody.useGravity = false;
                var agent = Undo.AddComponent<NavMeshAgent>(root);
                agent.height = capsule.height;
                agent.radius = capsule.radius;
                agent.speed = WalkSpeed;
                agent.angularSpeed = 240f;
                agent.stoppingDistance = 0.2f;

                var route = new GameObject("IceGolemRoute");
                route.transform.SetParent(LevelSkeleton.Find(scene, "Gameplay").transform, false);
                var a = Point(route.transform, "PointA", root.transform.position);
                var b = Point(route.transform, "PointB", a.position + Vector3.left * PatrolWidth);
                Undo.RegisterCreatedObjectUndo(route, "Create ice golem route");
                BakePocket(route, a, b);

                var puzzle = Undo.AddComponent<LakeRescuePuzzle>(lever.gameObject);
                var goal = new SerializedObject(puzzle);
                goal.FindProperty("cup").objectReferenceValue = cup;
                goal.ApplyModifiedProperties();
                var guard = new SerializedObject(Undo.AddComponent<LakeIceGolem>(root));
                guard.FindProperty("puzzle").objectReferenceValue = puzzle;
                guard.FindProperty("level").objectReferenceValue = levels[0];
                guard.FindProperty("player").objectReferenceValue = players[0];
                guard.FindProperty("pointA").objectReferenceValue = a;
                guard.FindProperty("pointB").objectReferenceValue = b;
                guard.ApplyModifiedProperties();
                var golem = (LakeIceGolem)guard.targetObject;
                if (root.transform.localScale == Vector3.one) MatchHeadHeight(golem);
                EnsureSounds(golem);
                EditorSceneManager.MarkSceneDirty(scene);
                Undo.CollapseUndoOperations(group);
                MagicMenuUtil.Log("Ice golem ready on GuardianPlaceholder. Review Gameplay/IceGolemRoute and RescueSwitch, then save L3_Lake.");
            }
            catch
            {
                Undo.RevertAllDownToGroup(group);
                throw;
            }
        }

        // Use the Desert clips and linear falloff, with authored sources so overlapping cues can finish.
        static bool EnsureSounds(LakeIceGolem golem)
        {
            var serialized = new SerializedObject(golem);
            Bind("noticeSound", "Notice", "sfx_golem_huh_812300.mp3");
            Bind("kickSound", "Kick", "sfx_golem_kick_19081.mp3");
            return serialized.ApplyModifiedProperties();

            void Bind(string field, string name, string file)
            {
                var slot = serialized.FindProperty(field);
                if (slot.objectReferenceValue != null) return;
                var path = "Assets/ThirdParty/Freesound/" + file;
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if (clip == null)
                {
                    Debug.LogWarning("[Magic] Missing golem sound " + path);
                    return;
                }

                var child = golem.transform.Find(name);
                if (child == null)
                {
                    child = new GameObject(name).transform;
                    child.SetParent(golem.transform, false);
                    child.position = golem.transform.position + Vector3.up;
                    Undo.RegisterCreatedObjectUndo(child.gameObject, "Add ice golem " + name);
                }
                if (!child.TryGetComponent<AudioSource>(out var source))
                {
                    source = Undo.AddComponent<AudioSource>(child.gameObject);
                    source.playOnAwake = false;
                    source.loop = false;
                    source.spatialBlend = 1f;
                    source.dopplerLevel = 0f;
                    source.rolloffMode = AudioRolloffMode.Linear;
                    source.minDistance = 15f;
                    source.maxDistance = 60f;
                }
                if (source.clip == null)
                {
                    Undo.RecordObject(source, "Assign ice golem " + name);
                    source.clip = clip;
                }
                slot.objectReferenceValue = source;
                MagicMenuUtil.Log($"Ice golem {name} sound: {source.clip.name}");
            }
        }

        static void MatchHeadHeight(LakeIceGolem golem)
        {
            var root = golem.transform;
            Undo.RecordObject(root, "Match golem head height");
            root.localScale = Vector3.one * SceneScale;
            var icon = root.GetComponentInChildren<MinimapIcon>();
            if (icon != null)
            {
                Undo.RecordObject(icon.transform, "Keep minimap marker size");
                icon.Apply();
            }

            // The capsule scales with its parent. The serialized kick reach is in world metres.
            var serialized = new SerializedObject(golem);
            var reach = serialized.FindProperty("kickRange");
            if (Mathf.Approximately(reach.floatValue, 0.8f))
                reach.floatValue = 0.8f * SceneScale;
            serialized.ApplyModifiedProperties();
            MagicMenuUtil.Log("Ice golem resized to 2 m at the head. Save L3_Lake.");
        }

        static Transform Point(Transform route, string name, Vector3 position)
        {
            var point = new GameObject(name).transform;
            point.SetParent(route, false);
            point.position = position;
            return point;
        }

        static void SetPatrolBounds(NavMeshSurface surface, Transform a, Transform b)
        {
            // Leave two metres beyond the west stop and four to the bank wall. Keep the tee outside.
            var bounds = new Bounds();
            bounds.SetMinMax(new Vector3(b.localPosition.x - 2f, -1f, 1f),
                new Vector3(a.localPosition.x + 4f, 3f, 15f));
            surface.center = bounds.center;
            surface.size = bounds.size;
        }

        static void BakePocket(GameObject route, Transform a, Transform b)
        {
            var surface = Undo.AddComponent<NavMeshSurface>(route);
            surface.collectObjects = CollectObjects.Volume;
            SetPatrolBounds(surface, a, b);
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.overrideVoxelSize = true;
            surface.voxelSize = 0.08f;
            surface.navMeshData = AssetDatabase.LoadAssetAtPath<NavMeshData>(Bake);
            if (surface.navMeshData == null)
            {
                Physics.SyncTransforms();
                surface.BuildNavMesh();
            }
            else surface.AddData();

            var path = new NavMeshPath();
            if (surface.navMeshData == null || !NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, path) ||
                path.status != NavMeshPathStatus.PathComplete)
                throw new InvalidOperationException("[Magic] No walkable ice golem patrol path. Check the floor and guardian placement.");
            if (!AssetDatabase.Contains(surface.navMeshData))
            {
                MagicMenuUtil.EnsureFolder("Assets/_Project/Scenes/L3_Lake");
                AssetDatabase.CreateAsset(surface.navMeshData, Bake);
                MagicMenuUtil.Log("Baked " + Bake);
            }
            else MagicMenuUtil.Log("Kept " + Bake);
        }
    }
}
