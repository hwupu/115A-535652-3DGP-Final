using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Garden;
using Project3DGP.Game.Player;
using Project3DGP.Game.Session;
using Project3DGP.Game.Showcase;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// The garden set of the sound recording scene (#54, used by ShowcaseSoundSceneMenu): a "Stage" root with the golfer
    /// avatar and the ball on the tee (shooting along +X), a stone wall, the pond, the cup, a spinning XP seed, the
    /// gate with its portal surface and a glow light, the cat (GardenCat, no timer: the stage sets its alert) and the
    /// shot / splash / confetti particles, plus one camera view per event. Returns the wired SoundStage.
    /// </summary>
    internal static class SoundStageBuilder
    {
        const string Prefabs = PlaceholderPrefabsMenu.Folder + "/";
        static float BallY => GolfBallPrefabMenu.Diameter / 2f;

        /// <summary>Creates the prefabs and assets the set uses (before the scene opens). False if one is missing.</summary>
        public static bool PrepareAssets()
        {
            PlaceholderPrefabsMenu.CreateAll();
            ClubProfilesMenu.CreateAll();
            if (GolfBallPrefabMenu.Create() == null || GolferAvatarPrefabMenu.Create() == null)
                return false;
            CatPrefabEyes.Ensure();
            GateLevelExit.Ensure();
            _ = ParticlePrefabs.ImpactSparks;
            _ = ParticlePrefabs.WaterSplash;
            _ = ParticlePrefabs.Confetti;
            return true;
        }

        public static SoundStage Build()
        {
            var root = new GameObject("Stage").transform;
            ShowcaseScenes.Ground(root, new Vector3(0f, 0f, 2f), 30f);

            var ball = ShowcaseScenes.Place(GolfBallPrefabMenu.PrefabPath, root, new Vector3(0f, BallY, 0f)).GetComponent<GolfBall>();
            var avatar = ShowcaseScenes.Place(GolferAvatarPrefabMenu.AvatarPath, root, Vector3.zero, 90f).GetComponent<GolferAvatar>();

            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Wall";
            wall.transform.SetParent(root, false);
            wall.transform.position = new Vector3(4.5f, 0.6f, 3f);
            wall.transform.localScale = new Vector3(0.3f, 1.2f, 2.5f);
            wall.GetComponent<Renderer>().sharedMaterial = PlaceholderMaterials.Stone;

            var cup = ShowcaseScenes.Place(Prefabs + "Course/Cup.prefab", root, new Vector3(8f, 0f, 1.2f));
            ShowcaseScenes.Place(Prefabs + "Course/Pond.prefab", root, new Vector3(4f, 0f, -4f));
            var gate = ShowcaseScenes.Place(Prefabs + "Course/Gate.prefab", root, new Vector3(-1.5f, 0f, 6.5f));
            var catObject = ShowcaseScenes.Place(Prefabs + "Characters/Cat.prefab", root, new Vector3(-4f, 0f, 2.5f), 120f);
            var seed = Seed(root, new Vector3(2.5f, 0f, 1.8f));

            var spots = new GameObject("Spots").transform;
            spots.SetParent(root, false);
            var land = Spot(spots, "Land", new Vector3(5f, BallY, -0.5f));
            var hard = Spot(spots, "WallHit", new Vector3(4.3f, 0.45f, 3f));
            var outside = Spot(spots, "OutOfBounds", new Vector3(16.5f, -1.5f, 0f));   // past the ground's edge
            var hole = Spot(spots, "Cup", (cup != null ? cup.transform.position : new Vector3(8f, 0f, 1.2f)) + Vector3.up * BallY);
            var pond = Spot(spots, "Pond", new Vector3(4f, 0.05f, -4f));
            var walk = Spot(spots, "WalkTo", new Vector3(-2.5f, 0f, -2.5f));

            var effects = new GameObject("Effects").transform;
            effects.SetParent(root, false);
            var sparks = Fx(effects, "FX_ImpactSparks");
            var splash = Fx(effects, "FX_WaterSplash");
            var confetti = Fx(effects, "FX_Confetti");

            var stage = root.gameObject.AddComponent<SoundStage>();
            var so = new SerializedObject(stage);
            so.FindProperty("cameraTransform").objectReferenceValue = Camera.main != null ? Camera.main.transform : null;
            so.FindProperty("avatar").objectReferenceValue = avatar;
            so.FindProperty("ball").objectReferenceValue = ball;
            so.FindProperty("teeYaw").floatValue = 90f;
            var clubs = so.FindProperty("clubs");
            clubs.arraySize = ClubProfilesMenu.AllPaths.Length;
            for (var i = 0; i < ClubProfilesMenu.AllPaths.Length; i++)
                clubs.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<ClubProfile>(ClubProfilesMenu.AllPaths[i]);
            Set(so, ("landSpot", land), ("hardSpot", hard), ("outSpot", outside), ("cupSpot", hole), ("pondSpot", pond), ("walkSpot", walk),
                ("seed", seed), ("sparks", sparks), ("splash", splash), ("confetti", confetti));
            if (catObject != null)
                so.FindProperty("cat").objectReferenceValue = Cat(catObject, ball);
            if (gate != null)
                Portal(so, gate);

            var views = new GameObject("Views").transform;
            views.SetParent(root, false);
            var list = so.FindProperty("views");
            list.arraySize = 0;
            View(list, views, SoundAction.None, new Vector3(1.5f, 0.5f, 1f), new Vector3(0f, 2.2f, -6.5f));
            foreach (var swing in new[] { SoundAction.SwingClub, SoundAction.SwingHammer, SoundAction.SwingTap })
                View(list, views, swing, new Vector3(0f, 0.5f, 0f), new Vector3(-0.8f, 0.7f, -3.2f));
            View(list, views, SoundAction.BallLand, new Vector3(3f, 0.4f, -0.2f), new Vector3(0f, 1.8f, -5f));
            View(list, views, SoundAction.BallHitHard, new Vector3(3f, 0.5f, 2f), new Vector3(0f, 1.6f, -5.5f));
            View(list, views, SoundAction.OutOfBounds, new Vector3(5f, 0.5f, 0f), new Vector3(-3f, 3f, -8f));
            View(list, views, SoundAction.Footsteps, null, new Vector3(0f, 1.4f, -3.5f), avatar.transform);
            View(list, views, SoundAction.Goal, new Vector3(7.5f, 0.3f, 1.2f), new Vector3(-1f, 1.8f, -4f));
            View(list, views, SoundAction.GateOpen, new Vector3(-1.5f, 1.4f, 6.5f), new Vector3(0f, 0.4f, -5f));
            View(list, views, SoundAction.XpSeed, new Vector3(1.8f, 0.4f, 1.2f), new Vector3(0f, 1.5f, -4f));
            View(list, views, SoundAction.LevelUp, null, new Vector3(2.5f, 0.8f, -0.8f), avatar.transform);
            View(list, views, SoundAction.TimeUp, new Vector3(-2f, 0.5f, 1.2f), new Vector3(1.5f, 2f, -5.5f));
            View(list, views, SoundAction.PondSplash, new Vector3(4f, 0.3f, -4f), new Vector3(0f, 2f, -4.5f));
            foreach (var catAction in new[] { SoundAction.CatSuspicious, SoundAction.CatWake })
                View(list, views, catAction, new Vector3(-4f, 0.5f, 2.5f), new Vector3(2.2f, 0.8f, -1.3f));
            so.ApplyModifiedPropertiesWithoutUndo();
            return stage;
        }

        // The XP seed as a prop only: unpacked, without XpCollectible and colliders (the stage hides and shows it).
        static Transform Seed(Transform root, Vector3 position)
        {
            var seed = ShowcaseScenes.Place(PlaceholderPrefabsMenu.Folder + "/Shared/XpSeed.prefab", root, position);
            if (seed == null)
                return null;
            PrefabUtility.UnpackPrefabInstance(seed, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            foreach (var collectible in seed.GetComponentsInChildren<XpCollectible>(true))
                Object.DestroyImmediate(collectible);
            foreach (var collider in seed.GetComponentsInChildren<Collider>(true))
                Object.DestroyImmediate(collider);
            return seed.transform;
        }

        // GardenCat without a timer: the stage sets its alert; it turns suspicious quickly for the video.
        static GardenCat Cat(GameObject catObject, GolfBall ball)
        {
            if (!catObject.TryGetComponent(out GardenCat cat))
                cat = catObject.AddComponent<GardenCat>();
            var so = new SerializedObject(cat);
            so.FindProperty("lookTarget").objectReferenceValue = ball.transform;
            so.FindProperty("machine.SuspiciousAfterSeconds").floatValue = 1.5f;
            so.ApplyModifiedPropertiesWithoutUndo();
            return cat;
        }

        // The gate's bars (closed) and portal surface (open), plus a purple glow light in front of it.
        static void Portal(SerializedObject so, GameObject gate)
        {
            var bars = FindDeep(gate.transform, "Bars");
            var surface = FindDeep(gate.transform, "PortalSurface");
            SetSingle(so.FindProperty("portalClosed"), bars);
            SetSingle(so.FindProperty("portalOpen"), surface);

            var glow = new GameObject("PortalGlow").AddComponent<Light>();
            glow.transform.SetParent(gate.transform, false);
            glow.transform.localPosition = new Vector3(0f, 1.5f, -0.8f);
            glow.type = LightType.Point;
            glow.color = new Color(0.7f, 0.4f, 1f);
            glow.range = 6f;
            glow.intensity = 4f;
            glow.enabled = false;
            so.FindProperty("portalGlow").objectReferenceValue = glow;
        }

        static void SetSingle(SerializedProperty property, Transform item)
        {
            property.arraySize = item != null ? 1 : 0;
            if (item != null)
                property.GetArrayElementAtIndex(0).objectReferenceValue = item.gameObject;
        }

        static Transform FindDeep(Transform parent, string name)
        {
            foreach (var child in parent.GetComponentsInChildren<Transform>(true))
                if (child.name == name)
                    return child;
            return null;
        }

        static Transform Spot(Transform parent, string name, Vector3 position)
        {
            var spot = new GameObject(name).transform;
            spot.SetParent(parent, false);
            spot.position = position;
            return spot;
        }

        static ParticleSystem Fx(Transform parent, string prefab)
        {
            var go = ShowcaseScenes.Place(ParticlePrefabs.Folder + "/" + prefab + ".prefab", parent, Vector3.zero);
            return go != null ? go.GetComponent<ParticleSystem>() : null;
        }

        static void View(SerializedProperty list, Transform parent, SoundAction action, Vector3? focusPosition, Vector3 offset, Transform focus = null)
        {
            if (focus == null)
                focus = Spot(parent, "View_" + action, focusPosition ?? Vector3.zero);
            list.arraySize++;
            var item = list.GetArrayElementAtIndex(list.arraySize - 1);
            item.FindPropertyRelative("Action").enumValueIndex = (int)action;
            item.FindPropertyRelative("Focus").objectReferenceValue = focus;
            item.FindPropertyRelative("Offset").vector3Value = offset;
        }

        static void Set(SerializedObject so, params (string Field, Object Value)[] fields)
        {
            foreach (var (field, value) in fields)
                so.FindProperty(field).objectReferenceValue = value;
        }
    }
}
