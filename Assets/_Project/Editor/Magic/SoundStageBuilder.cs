using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Garden;
using Project3DGP.Game.Player;
using Project3DGP.Game.Session;
using Project3DGP.Game.Showcase;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// The garden set of the sound recording scene (#54, used by ShowcaseSoundSceneMenu): a "Stage" root with the golfer
    /// avatar and the ball on the tee (shooting along +X), a stone wall, the pond, the cup, a spinning XP seed, the
    /// gate with its portal surface and a glow light, the cat (GardenCat, no timer: the stage sets its alert) and the
    /// shot / splash / confetti particles, plus one camera view per event. The L2 and L3 sounds are acted out on a desert
    /// corner (golem, sinking gate, wind, cup) and a lake corner (cracking ice, snow patch, lever, ice golem, cup) beside it,
    /// with props copied from the level scenes (ShowcaseLevelProps). Returns the wired SoundStage.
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

        public static SoundStage Build(Scene scene)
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

            var acts = so.FindProperty("acts");
            acts.arraySize = 0;
            Desert(scene, root, acts, list, views, confetti);
            Lake(scene, root, acts, list, views, confetti);
            so.ApplyModifiedPropertiesWithoutUndo();
            return stage;
        }

        // The desert corner, 60 m to the right of the garden.
        static void Desert(Scene scene, Transform root, SerializedProperty acts, SerializedProperty list, Transform views, ParticleSystem confetti)
        {
            var at = new Vector3(60f, 0f, 0f);
            var set = Set(root, "Desert", at);
            using var level = new ShowcaseLevelProps(scene, "L2_Desert");
            Ground(set, at, level.MaterialOf("Environment/Course/Ground"));

            var golem = level.Copy("Gameplay/Hazards/Golem", set, at + new Vector3(0f, 0f, 2f));
            if (golem != null)
            {
                golem.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                var animator = golem.GetComponentInChildren<Animator>();
                var rest = Spot(set, "GolemBall", at + new Vector3(0.3f, BallY, 0.4f));
                var act = Act(acts, SoundAction.GolemNotice, ("Animator", animator), ("Mover", golem.transform),
                    ("BallFrom", Spot(set, "GolemBallFar", at + new Vector3(0.5f, BallY, -2.5f))));
                act.FindPropertyRelative("WalkSpeed").floatValue = 1f;
                act.FindPropertyRelative("SoundDelay").floatValue = 0.4f;
                act.FindPropertyRelative("MoveBy").vector3Value = new Vector3(0f, 0f, -2f);
                act.FindPropertyRelative("MoveSeconds").floatValue = 1.8f;
                act = Act(acts, SoundAction.GolemKick, ("Animator", animator), ("BallFrom", rest),
                    ("BallAfter", Spot(set, "KickedBall", at + new Vector3(4f, BallY, -9f))));
                act.FindPropertyRelative("Trigger").stringValue = "Kick";
                act.FindPropertyRelative("SoundDelay").floatValue = 0.5f;   // DesertGolem.kickImpactSeconds
                foreach (var action in new[] { SoundAction.GolemNotice, SoundAction.GolemKick })
                    View(list, views, action, at + new Vector3(0.3f, 1.3f, 0.8f), new Vector3(3.6f, 0.8f, -5f));
            }

            var gate = level.Copy("Environment/Kenney/AutomaticDoor", set, at + new Vector3(-13f, 0f, 3f));
            if (gate != null)
            {
                var act = Act(acts, SoundAction.DesertGate, ("Mover", FindDeep(gate.transform, "gate")));
                act.FindPropertyRelative("MoveBy").vector3Value = new Vector3(0f, -4.5f, 0f);
                act.FindPropertyRelative("MoveSeconds").floatValue = 1.5f;
                View(list, views, SoundAction.DesertGate, at + new Vector3(-13f, 1.8f, 3f), new Vector3(1.5f, 0.6f, -8f));
            }

            var wind = level.Copy("Gameplay/Hazards/WindZone/FX_WindStreaks", set, at + new Vector3(16f, 2f, 0f));
            if (wind != null)
            {
                Act(acts, SoundAction.StormWind, ("Effect", wind.GetComponent<ParticleSystem>())).FindPropertyRelative("HoldSeconds").floatValue = 5f;
                View(list, views, SoundAction.StormWind, at + new Vector3(16f, 1.6f, 0f), new Vector3(0f, 2f, -11f));
            }
            StepsAct(set, acts, list, views, SoundAction.SandSteps, at + new Vector3(8f, 0f, -8f));
            LandAct(set, acts, list, views, SoundAction.SandLand, at + new Vector3(8f, 0f, -14f));
            CupAct(set, acts, list, views, SoundAction.DesertWin, at + new Vector3(-4f, 0f, -8f), confetti);
        }

        // The lake corner, 120 m to the right of the garden.
        static void Lake(Scene scene, Transform root, SerializedProperty acts, SerializedProperty list, Transform views, ParticleSystem confetti)
        {
            var at = new Vector3(120f, 0f, 0f);
            var set = Set(root, "Lake", at);
            using var level = new ShowcaseLevelProps(scene, "L3_Lake");
            Ground(set, at, level.MaterialOf("Environment/Course/Ground"));

            var cracks = new System.Collections.Generic.List<Renderer>();
            for (var i = 1; i <= 6; i++)
            {
                var crack = level.Copy($"Environment/Course/IceDanger/Cracks/Crack_{i:00}_03", set, at + new Vector3(0f, 0.03f, 0f));
                if (crack == null) continue;
                cracks.Add(crack.GetComponent<Renderer>());
                cracks[^1].enabled = false;
            }
            var act = Act(acts, SoundAction.IceFracture);
            act.FindPropertyRelative("MoveSeconds").floatValue = 1.5f;
            var array = act.FindPropertyRelative("Cracks");
            array.arraySize = cracks.Count;
            for (var i = 0; i < cracks.Count; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = cracks[i];
            View(list, views, SoundAction.IceFracture, at + new Vector3(0f, 0.2f, 0f), new Vector3(0f, 3f, -4.5f));

            // A flat snow patch: the ball lands in it, the hamster walks over it.
            var snowAt = at + new Vector3(10f, 0f, 0f);
            var snow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            snow.name = "SnowPatch";
            snow.transform.SetParent(set, false);
            snow.transform.position = snowAt;
            snow.transform.localScale = new Vector3(6f, 0.03f, 6f);
            snow.GetComponent<Renderer>().sharedMaterial = level.MaterialOf("Environment/Course/LakeLandscape/NorthExpansion/SnowTrap_02");
            Object.DestroyImmediate(snow.GetComponent<Collider>());
            var puff = level.Copy("Gameplay/Hazards/SnowLanding/FX_SnowImpact", set, snowAt + Vector3.up * 0.05f);
            if (puff != null) puff.transform.rotation = Quaternion.LookRotation(Vector3.up);
            act = Act(acts, SoundAction.SnowCatch, ("BallFrom", Spot(set, "SnowFrom", snowAt + new Vector3(-4.5f, BallY, 0f))),
                ("BallTo", Spot(set, "SnowTo", snowAt + new Vector3(0f, 0.08f, 0f))), ("Effect", puff != null ? puff.GetComponent<ParticleSystem>() : null));
            act.FindPropertyRelative("EmitCount").intValue = 40;
            View(list, views, SoundAction.SnowCatch, snowAt + new Vector3(-0.2f, 0.25f, 0f), new Vector3(0f, 0.7f, -2.4f));

            var leverAt = at + new Vector3(-10f, 0f, 0f);
            var lever = level.Copy("Gameplay/Goal/RescueSwitch", set, leverAt);
            if (lever != null)
            {
                act = Act(acts, SoundAction.SwitchChime, ("BallFrom", Spot(set, "LeverFrom", leverAt + new Vector3(-0.5f, BallY, -3.5f))),
                    ("BallTo", Spot(set, "LeverTo", leverAt + new Vector3(0f, BallY, -0.4f))), ("Mover", FindDeep(lever.transform, "Handle")));
                act.FindPropertyRelative("Apex").floatValue = 0.6f;
                act.FindPropertyRelative("TurnBy").vector3Value = new Vector3(70f, 0f, 0f);
                act.FindPropertyRelative("MoveSeconds").floatValue = 0.25f;
                View(list, views, SoundAction.SwitchChime, leverAt + new Vector3(0f, 0.4f, -0.5f), new Vector3(2.2f, 0.9f, -2.2f));
            }

            var golemAt = at + new Vector3(-18f, 0f, 2f);
            var golem = level.Copy("Gameplay/Hazards/GuardianPlaceholder", set, golemAt);
            if (golem != null)
            {
                golem.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                act = Act(acts, SoundAction.PatrolResume, ("Animator", golem.GetComponentInChildren<Animator>()), ("Mover", golem.transform));
                act.FindPropertyRelative("WalkSpeed").floatValue = 1f;
                act.FindPropertyRelative("MoveBy").vector3Value = new Vector3(0f, 0f, -2f);
                act.FindPropertyRelative("MoveSeconds").floatValue = 1.8f;
                View(list, views, SoundAction.PatrolResume, golemAt + new Vector3(0f, 1.2f, -1f), new Vector3(3f, 0.6f, -4.5f));
            }

            StepsAct(set, acts, list, views, SoundAction.IceSteps, at + new Vector3(0f, 0f, -7f));
            StepsAct(set, acts, list, views, SoundAction.SnowSteps, snowAt);
            LandAct(set, acts, list, views, SoundAction.IceLand, at + new Vector3(-6f, 0f, -12f));
            CupAct(set, acts, list, views, SoundAction.LakeWin, at + new Vector3(5f, 0f, -9f), confetti);
        }

        // The hamster walks 4 m from left to right.
        static void StepsAct(Transform set, SerializedProperty acts, SerializedProperty list, Transform views, SoundAction action, Vector3 centre)
        {
            var from = Spot(set, action + "From", centre + Vector3.left * 1.8f);
            from.rotation = Quaternion.Euler(0f, 90f, 0f);
            Act(acts, action, ("AvatarAt", from), ("WalkTo", Spot(set, action + "To", centre + Vector3.right * 2.2f)));
            View(list, views, action, centre + Vector3.up * 0.5f, new Vector3(0f, 0.9f, -3.8f));
        }

        // The ball drops onto the ground.
        static void LandAct(Transform set, SerializedProperty acts, SerializedProperty list, Transform views, SoundAction action, Vector3 centre)
        {
            Act(acts, action, ("BallFrom", Spot(set, action + "From", centre + new Vector3(-3f, BallY, 0f))),
                ("BallTo", Spot(set, action + "To", centre + new Vector3(0.8f, BallY, 0f))));
            View(list, views, action, centre + Vector3.up * 0.4f, new Vector3(0f, 1.2f, -4f));
        }

        static void CupAct(Transform set, SerializedProperty acts, SerializedProperty list, Transform views, SoundAction action, Vector3 position, ParticleSystem confetti)
        {
            ShowcaseScenes.Place(Prefabs + "Course/Cup.prefab", set, position);
            // Its own confetti: the garden's stays at the garden's cup.
            var own = Fx(set, "FX_Confetti");
            if (own != null) own.transform.position = position + Vector3.up * 0.05f;
            var act = Act(acts, action, ("BallFrom", Spot(set, action + "From", position + new Vector3(-4.5f, BallY, -0.5f))),
                ("BallTo", Spot(set, action + "To", position + Vector3.up * BallY)), ("Effect", own != null ? own : confetti));
            act.FindPropertyRelative("HoldSeconds").floatValue = 3f;
            View(list, views, action, position + new Vector3(-0.5f, 0.8f, 0f), new Vector3(-1f, 1.4f, -5f));
        }

        static Transform Set(Transform root, string name, Vector3 position)
        {
            var set = new GameObject(name).transform;
            set.SetParent(root, false);
            set.position = position;
            return set;
        }

        static void Ground(Transform set, Vector3 position, Material material) =>
            ShowcaseScenes.Ground(set, position, 50f).GetComponent<Renderer>().sharedMaterial = material;

        // A new PropAct row with default values and these references.
        static SerializedProperty Act(SerializedProperty acts, SoundAction action, params (string Field, Object Value)[] fields)
        {
            acts.arraySize++;
            var item = acts.GetArrayElementAtIndex(acts.arraySize - 1);
            foreach (var field in new[] { "AvatarAt", "WalkTo", "BallFrom", "BallTo", "BallAfter", "Animator", "Effect", "Mover" })
                item.FindPropertyRelative(field).objectReferenceValue = null;
            item.FindPropertyRelative("Action").enumValueIndex = (int)action;
            item.FindPropertyRelative("Apex").floatValue = 1.5f;
            item.FindPropertyRelative("Trigger").stringValue = "";
            item.FindPropertyRelative("WalkSpeed").floatValue = 0f;
            item.FindPropertyRelative("SoundDelay").floatValue = 0f;
            item.FindPropertyRelative("EmitCount").intValue = 0;
            item.FindPropertyRelative("MoveBy").vector3Value = Vector3.zero;
            item.FindPropertyRelative("TurnBy").vector3Value = Vector3.zero;
            item.FindPropertyRelative("MoveSeconds").floatValue = 1f;
            item.FindPropertyRelative("Cracks").arraySize = 0;
            item.FindPropertyRelative("HoldSeconds").floatValue = 1.5f;
            foreach (var (field, value) in fields)
                item.FindPropertyRelative(field).objectReferenceValue = value;
            return item;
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
