using Project3DGP.Core.Cameras;
using Project3DGP.Game.Controls;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Player;
using Project3DGP.Game.Showcase;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Showcase > Build Shot + Clubs Scene (#54): Scenes/Showcase/SC_Shots.unity, to record the hamster's swing
    /// with every club for the slides. A 80 m grass range with distance flags (5/10/20/30 m), the golf ball on the tee,
    /// the real ShotController (all 3 clubs, no session), AimCone, power meter + club cards, the golfer avatar, the
    /// impact sparks (ShotImpactEffect) and the L1 sounds (GameplaySounds, 2D), driven by ShotShowcase (P = auto demo).
    /// The camera orbits the hamster from the side. Built once: if the scene already has a ShotShowcase, nothing is added.
    /// </summary>
    public static class ShowcaseShotSceneMenu
    {
        const string SceneName = "SC_Shots";

        [MenuItem(MagicMenuUtil.Root + "Showcase/Build Shot + Clubs Scene", priority = ShowcaseScenes.Priority)]
        static void Build()
        {
            // Assets first: opening a scene unloads unused assets, so everything is loaded again after Open.
            ClubProfilesMenu.CreateAll();
            PlaceholderPrefabsMenu.CreateAll();
            if (GolfInputAssetMenu.Create() == null || GolfBallPrefabMenu.Create() == null || GolferAvatarPrefabMenu.Create() == null)
                return;
            _ = ParticlePrefabs.ImpactSparks;
            AddSoundsMenu.EnsureSet("L1_Garden");

            if (!ShowcaseScenes.Open(SceneName, out var scene))
                return;
            if (Object.FindAnyObjectByType<ShotShowcase>(FindObjectsInactive.Include) != null)
            {
                MagicMenuUtil.Log($"Skipped: {SceneName} already has a ShotShowcase. Press Play, then P for the auto demo.");
                return;
            }

            // Range: grass + distance flags along +Z (the demo shoots that way).
            var range = new GameObject("Range").transform;
            ShowcaseScenes.Ground(range, new Vector3(0f, 0f, 25f), 80f);
            foreach (var metres in new[] { 5f, 10f, 20f, 30f })
                Flag(range, metres);

            var input = AssetDatabase.LoadAssetAtPath<GolfInput>(GolfInputAssetMenu.InputPath);
            var ballObject = ShowcaseScenes.Place(GolfBallPrefabMenu.PrefabPath, null, new Vector3(0f, GolfBallPrefabMenu.Diameter / 2f, 0f));
            var ball = ballObject.GetComponent<GolfBall>();

            // Shot controller with all clubs (no GameSession here, so the Inspector list is used).
            var shotObject = new GameObject("ShotController");
            shotObject.SetActive(false);   // wire first, so OnEnable sees the references
            var shot = shotObject.AddComponent<ShotController>();
            var shotSo = new SerializedObject(shot);
            shotSo.FindProperty("input").objectReferenceValue = input;
            shotSo.FindProperty("ball").objectReferenceValue = ball;
            shotSo.FindProperty("clubsFromSession").boolValue = false;
            var clubs = shotSo.FindProperty("clubs");
            clubs.arraySize = ClubProfilesMenu.AllPaths.Length;
            for (var i = 0; i < ClubProfilesMenu.AllPaths.Length; i++)
                clubs.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<ClubProfile>(ClubProfilesMenu.AllPaths[i]);
            shotSo.ApplyModifiedPropertiesWithoutUndo();
            shotObject.SetActive(true);

            var coneObject = new GameObject("AimCone");
            var line = coneObject.AddComponent<LineRenderer>();
            line.widthMultiplier = 0.04f;
            line.sharedMaterial = PlaceholderMaterials.White;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Wire(coneObject.AddComponent<AimCone>(), ("shot", shot), ("ball", ball));

            // HUD: power meter (left) + club cards (right), as in the levels.
            var canvas = ShotTestSceneMenu.BuildPowerMeter(shot);
            GameUiBuilder.BuildClubPanel(canvas, ClubProfilesMenu.AllPaths.Length, AssetDatabase.LoadAssetAtPath<AudioClip>(LevelUiMenu.SelectSoundPath));
            GameUiBuilder.EnsureEventSystem(null);

            var avatar = ShowcaseScenes.Place(GolferAvatarPrefabMenu.AvatarPath, null, Vector3.zero).GetComponent<GolferAvatar>();

            // Impact sparks on every shot (same component as the levels).
            var effects = new GameObject("Effects").transform;
            var sparks = ShowcaseScenes.Place(ParticlePrefabs.Folder + "/FX_ImpactSparks.prefab", effects, Vector3.zero);
            if (sparks != null)
                Wire(shotObject.AddComponent<ShotImpactEffect>(), ("shot", shot), ("ball", ball), ("effect", sparks.GetComponent<ParticleSystem>()));

            AddSounds(shot, ball, avatar);

            // Camera: side view on the hamster (right-drag to orbit, F in Play mode switches to the ball).
            var camera = Camera.main;
            var orbit = camera.gameObject.AddComponent<OrbitFollowCamera>();
            var orbitSo = new SerializedObject(orbit);
            orbitSo.FindProperty("target").objectReferenceValue = avatar.transform;
            orbitSo.FindProperty("distance").floatValue = 4f;
            orbitSo.FindProperty("minDistance").floatValue = 1.5f;
            orbitSo.FindProperty("yaw").floatValue = -65f;
            orbitSo.FindProperty("pitch").floatValue = 12f;
            orbitSo.ApplyModifiedPropertiesWithoutUndo();

            var showcase = new GameObject("ShotShowcase").AddComponent<ShotShowcase>();
            Wire(showcase, ("shot", shot), ("ball", ball), ("avatar", avatar), ("orbit", orbit));

            ShowcaseScenes.Save(scene, $"Built {SceneName}: press Play, then P for the auto demo (every club), H hides the text. Saved.");
        }

        // A pole with a red flag and a white plate, metres down the range.
        static void Flag(Transform parent, float metres)
        {
            var flag = new GameObject($"Flag_{metres:0}m").transform;
            flag.SetParent(parent, false);
            flag.position = new Vector3(1.5f, 0f, metres);
            Block(flag, "Pole", new Vector3(0f, 0.6f, 0f), new Vector3(0.04f, 1.2f, 0.04f), PlaceholderMaterials.White);
            Block(flag, "Cloth", new Vector3(0.18f, 1.05f, 0f), new Vector3(0.32f, 0.2f, 0.02f), PlaceholderMaterials.Flag);
            Block(flag, "Line", new Vector3(-1.5f, 0.005f, 0f), new Vector3(6f, 0.01f, 0.05f), PlaceholderMaterials.White);
        }

        static void Block(Transform parent, string name, Vector3 localPosition, Vector3 scale, Material material)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            Object.DestroyImmediate(block.GetComponent<Collider>());   // decoration: the ball flies through
            block.transform.SetParent(parent, false);
            block.transform.localPosition = localPosition;
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().sharedMaterial = material;
        }

        // GameplaySounds with the L1 set; 2D voices, so the recording is loud and clear wherever the camera is.
        static void AddSounds(ShotController shot, GolfBall ball, GolferAvatar avatar)
        {
            const int voiceCount = 8;
            var go = new GameObject("Sounds");
            var voices = new AudioSource[voiceCount];
            for (var i = 0; i < voiceCount; i++)
            {
                var voice = new GameObject($"Voice_{i + 1}").AddComponent<AudioSource>();
                voice.transform.SetParent(go.transform, false);
                voice.playOnAwake = false;
                voice.spatialBlend = 0f;
                voices[i] = voice;
            }
            var sounds = go.AddComponent<GameplaySounds>();
            var so = new SerializedObject(sounds);
            so.FindProperty("sounds").objectReferenceValue = AssetDatabase.LoadAssetAtPath<SoundSet>(AddSoundsMenu.SetPath("L1_Garden"));
            so.FindProperty("shot").objectReferenceValue = shot;
            so.FindProperty("ball").objectReferenceValue = ball;
            so.FindProperty("avatar").objectReferenceValue = avatar.transform;
            var list = so.FindProperty("voices");
            list.arraySize = voiceCount;
            for (var i = 0; i < voiceCount; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = voices[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Wire(Object target, params (string Field, Object Value)[] fields)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in fields)
                so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
