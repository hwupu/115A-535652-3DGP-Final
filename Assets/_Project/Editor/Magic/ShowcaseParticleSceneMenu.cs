using System.Linq;
using Project3DGP.Game.Showcase;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Showcase > Build Particle Effects Scene (#54): Scenes/Showcase/SC_Particles.unity, to record every particle
    /// effect for the slides (Form A: particles must be shown as video). One station per effect, sorted from the most
    /// eye-catching to the least (the order of the blocks in Build), each on its level's ground with the prop it belongs to:
    ///   L1 effects are instances of Prefabs/FX (edit the prefab and the scene follows);
    ///   L2 and L3 effects are copies from the level scenes (ShowcaseLevelProps): build again after changing them there.
    /// ParticleShowcase moves the camera between them (Left / Right, P = tour). An existing scene is rebuilt only after a
    /// dialog.
    /// </summary>
    public static class ShowcaseParticleSceneMenu
    {
        const string SceneName = "SC_Particles";
        const float Spacing = 60f;   // far apart: no station is in another one's picture
        const string Fx = ParticlePrefabs.Folder + "/";
        const string Prefabs = PlaceholderPrefabsMenu.Folder + "/";
        const string L1 = "L1 Sunny Garden", L2 = "L2 Windy Desert", L3 = "L3 Frozen Lake", All = "Every level";

        static Transform _root;
        static SerializedProperty _list;

        [MenuItem(MagicMenuUtil.Root + "Showcase/Build Particle Effects Scene", priority = ShowcaseScenes.Priority + 1)]
        static void Build()
        {
            // Prefabs first (opening a scene unloads unused assets; Place loads them again by path).
            PlaceholderPrefabsMenu.CreateAll();
            if (GolfBallPrefabMenu.Create() == null)
                return;
            _ = ParticlePrefabs.ImpactSparks;
            _ = ParticlePrefabs.WaterSplash;
            _ = ParticlePrefabs.Confetti;
            _ = ParticlePrefabs.CatZzz;
            _ = ParticlePrefabs.FallingLeaves;
            _ = ParticlePrefabs.Fireflies;

            if (!ShowcaseScenes.Open(SceneName, out var scene) ||
                !ShowcaseScenes.ConfirmRebuild(scene, SceneName, "Stations", "ParticleShowcase"))
                return;

            _root = new GameObject("Stations").transform;
            var showcase = new GameObject("ParticleShowcase").AddComponent<ParticleShowcase>();
            var so = new SerializedObject(showcase);
            so.FindProperty("cameraTransform").objectReferenceValue = Camera.main.transform;
            _list = so.FindProperty("stations");
            _list.arraySize = 0;

            using (var desert = new ShowcaseLevelProps(scene, "L2_Desert"))
            using (var lake = new ShowcaseLevelProps(scene, "L3_Lake"))
            {
                var grass = PlaceholderMaterials.Grass;
                var sand = desert.MaterialOf("Environment/Course/Ground");
                var ice = lake.MaterialOf("Environment/Course/Ground");
                var snow = lake.MaterialOf("Environment/Course/LakeLandscape/NorthExpansion/SnowTrap_02");
                var day = RenderSettings.skybox;

                {
                    var station = Station("Confetti", grass, day);
                    var cup = ShowcaseScenes.Place(Prefabs + "Course/Cup.prefab", station, station.position);
                    var top = cup != null ? ShowcaseScenes.WorldBounds(cup).center : station.position;
                    var fx = Effect(station, "FX_Confetti", new Vector3(top.x, 0.05f, top.z));
                    Add("Confetti", All, "The ball drops into the cup: the level is won.", fx, new Vector3(0f, 1.4f, 0f), new Vector3(0f, 1.2f, -6f));
                }
                {
                    var station = Station("ButtonHit", sand, desert.Sky);
                    var banner = desert.Copy("Environment/Kenney/ObjectsAround/banner", station, station.position);
                    var fx = Part(banner, "FX_ButtonHit");
                    var focus = fx != null ? fx.transform.position - station.position : Vector3.up;
                    var face = fx != null ? fx.transform.forward : Vector3.back;
                    Add("Button sparks", L2, "The ball hits the bonus button on the banner: the hamster levels up.",
                        fx, focus, ViewFrom(face, 3.2f, 0.6f));
                }
                {
                    var station = Station("KeyBurst", sand, desert.Sky);
                    var key = desert.Copy("Environment/Objects/CollectibleKey", station, station.position + Vector3.up * 1.6f);
                    Turn(key);
                    Add("Key burst", L2, "The hamster collects the key above the hot plate; the arena gate opens.",
                        Part(key, "FX_KeyBurst"), new Vector3(0f, 1.6f, 0f), new Vector3(0f, 0.5f, -5f));
                }
                {
                    var station = Station("CrackChips", ice, lake.Sky);
                    var cracks = Enumerable.Range(1, 6)
                        .Where(i => lake.Find($"Environment/Course/IceDanger/Cracks/Crack_{i:00}_03") != null)
                        .Select(i => lake.Copy($"Environment/Course/IceDanger/Cracks/Crack_{i:00}_03", station, station.position + Vector3.up * 0.03f))
                        .Select(crack => crack.GetComponent<Renderer>()).ToArray();
                    foreach (var crack in cracks)
                        crack.enabled = false;
                    var fx = lake.Copy("Gameplay/Hazards/IceDanger/FX_CrackChips", station, station.position);
                    var item = Add("Ice chips", L3, "Every crack that opens in the ice (danger timer) throws up chips.",
                        Particles(fx), new Vector3(0f, 0.3f, 0f), new Vector3(0f, 2.2f, -4.2f));
                    var array = item.FindPropertyRelative("Cracks");
                    array.arraySize = cracks.Length;
                    for (var i = 0; i < cracks.Length; i++)
                        array.GetArrayElementAtIndex(i).objectReferenceValue = cracks[i];
                }
                {
                    var station = Station("KeyShine", sand, desert.Sky);
                    var key = desert.Copy("Environment/Objects/CollectibleKey", station, station.position + Vector3.up * 1.4f);
                    Turn(key);
                    Add("Key shine", L2, "Glitters around the floating key until it is collected.",
                        Part(key, "FX_Shine"), new Vector3(0f, 1.4f, 0f), new Vector3(0f, 0.4f, -3.5f));
                }
                {
                    var station = Station("Embers", sand, desert.Sky);
                    var plate = desert.Copy("Gameplay/Hazards/hole", station, station.position + Vector3.up * 0.02f);
                    Add("Embers", L2, "Ambient: rise from the glowing hot plate, which throws the hamster into the air.",
                        Part(plate, "FX_Embers"), new Vector3(0f, 0.7f, 0f), new Vector3(0f, 1f, -4f));
                }
                {
                    var station = Station("ImpactSparks", grass, day);
                    ShowcaseScenes.Place(Prefabs + "Characters/Hamster.prefab", station, station.position + new Vector3(-0.45f, 0f, -0.75f), 30f);
                    ShowcaseScenes.Place(GolfBallPrefabMenu.PrefabPath, station, station.position + new Vector3(0f, GolfBallPrefabMenu.Diameter / 2f, 0f));
                    var fx = Effect(station, "FX_ImpactSparks", station.position + new Vector3(0f, 0.1f, 0f));
                    Add("Impact sparks", All, "Every shot: the club hits the ball.", fx, new Vector3(0f, 0.4f, 0f), new Vector3(2.2f, 0.9f, -2.2f));
                }
                {
                    var station = Station("WaterSplash", grass, day);
                    ShowcaseScenes.Place(Prefabs + "Course/Pond.prefab", station, station.position);
                    var fx = Effect(station, "FX_WaterSplash", station.position + Vector3.up * 0.05f);
                    Add("Water splash", "L1 and L3", "The ball lands in the pond or hits the splash trap (L1); the ice breaks (L3).",
                        fx, new Vector3(0f, 0.4f, 0f), new Vector3(0f, 1.6f, -3.5f));
                }
                {
                    var station = Station("SnowImpact", snow, lake.Sky);
                    var item = Add("Snow impact", L3, "The ball sinks into a snow patch and stops at once.",
                        Particles(lake.Copy("Gameplay/Hazards/SnowLanding/FX_SnowImpact", station, station.position)),
                        new Vector3(0f, 0.35f, 0f), new Vector3(0f, 0.7f, -2.6f));
                    Ball(item, station, new Vector3(-2f, 3f, 0f), new Vector3(0f, 0.05f, 0f), 0.45f);
                    item.FindPropertyRelative("EmitCount").intValue = 40;
                }
                {
                    var station = Station("IceSkid", ice, lake.Sky);
                    var fx = lake.Copy("Gameplay/Hazards/SnowLanding/FX_IceSkid", station, station.position);
                    var item = Add("Ice skid", L3, "The rolling ball leaves twin marks on the ice.",
                        Particles(fx), new Vector3(0f, 0.1f, 0f), new Vector3(0f, 1.3f, -2.6f));
                    Ball(item, station, new Vector3(-3f, 0.1f, 0f), new Vector3(2f, 0.1f, 0f), 1.6f);
                    item.FindPropertyRelative("Skid").boolValue = true;
                }
                {
                    var station = Station("CatZzz", grass, day);
                    var cat = ShowcaseScenes.Place(Prefabs + "Characters/Cat.prefab", station, station.position, 180f);
                    var bounds = cat != null ? ShowcaseScenes.WorldBounds(cat) : new Bounds(station.position + Vector3.up * 0.5f, Vector3.one);
                    var fx = Effect(station, "FX_CatZzz", new Vector3(bounds.center.x, bounds.max.y + 0.1f, bounds.center.z));
                    var height = bounds.size.y;
                    Add("Cat Zzz", "L1 and L2", "While Sir Grumblepaws sleeps; stops when he opens his eyes.", fx,
                        new Vector3(0f, height * 0.8f, 0f), new Vector3(0.8f, height * 0.6f, -Mathf.Max(2.5f, height * 2.4f)));
                }
                {
                    var station = Station("Fireflies", grass, lake.Sky);   // the night sky: they glow
                    ShowcaseScenes.Place(Prefabs + "Nature/Bush.prefab", station, station.position + new Vector3(-0.8f, 0f, 0.3f));
                    ShowcaseScenes.Place(Prefabs + "Nature/Bush.prefab", station, station.position + new Vector3(0.9f, 0f, 0.6f), 70f);
                    var fx = Effect(station, "FX_Fireflies", station.position + new Vector3(0f, 0.6f, 0f));
                    Gather(fx != null ? fx.gameObject : null, new Vector3(3f, 1.2f, 2f));
                    Dusk(Add("Fireflies", L1, "Ambient: over the bushes near the cat; each firefly is a real point light.",
                        fx, new Vector3(0f, 0.7f, 0f), new Vector3(0f, 0.7f, -3.2f)));
                }
                {
                    var station = Station("FallingLeaves", grass, day);
                    var tree = ShowcaseScenes.Place(Prefabs + "Nature/Tree.prefab", station, station.position);
                    var bounds = tree != null ? ShowcaseScenes.WorldBounds(tree) : new Bounds(station.position + Vector3.up * 2f, Vector3.one * 4f);
                    var fx = Effect(station, "FX_FallingLeaves", new Vector3(bounds.center.x, bounds.min.y + bounds.size.y * 0.7f, bounds.center.z));
                    Add("Falling leaves", L1, "Ambient: drift down from the trees.", fx,
                        new Vector3(0f, bounds.size.y * 0.5f, 0f), new Vector3(0f, 0.3f, -Mathf.Max(5f, bounds.size.y * 1.6f)));
                }
                {
                    var station = Station("WindStreaks", sand, desert.Sky);
                    var fx = desert.Copy("Gameplay/Hazards/WindZone/FX_WindStreaks", station, station.position + Vector3.up * 2f);
                    Bushes(desert, station);
                    Add("Wind streaks", L2, "Ambient in the wind zones: shows where the wind pushes the ball and the hamster.",
                        Particles(fx), new Vector3(0f, 1.6f, 0f), new Vector3(0f, 2f, -11f));
                }
                {
                    var station = Station("Snowfall", ice, lake.Sky);
                    var fx = lake.Copy("Environment/Weather/FX_LakeSnowfall", station, station.position + Vector3.up * 8f);
                    Gather(fx, new Vector3(14f, 2f, 10f));
                    Dusk(Add("Snowfall", L3, "Ambient: falls over the whole course.", Particles(fx), new Vector3(0f, 2f, 0f), new Vector3(0f, 0.3f, -6.5f)));
                }
                {
                    var station = Station("DustDrift", sand, desert.Sky);
                    var fx = desert.Copy("Gameplay/Hazards/WindZone/FX_DustDrift", station, station.position + Vector3.up * 0.3f);
                    Bushes(desert, station);
                    Add("Dust drift", L2, "Ambient in the wind zones: sand blows over the ground.", Particles(fx), new Vector3(0f, 0.8f, 0f), new Vector3(0f, 1.6f, -8f));
                }
                {
                    var station = Station("HeatSmoke", sand, desert.Sky);
                    var plate = desert.Copy("Gameplay/Hazards/hole", station, station.position + Vector3.up * 0.02f);
                    var embers = Part(plate, "FX_Embers");
                    if (embers != null)
                        embers.gameObject.SetActive(false);   // it has its own station
                    Add("Heat smoke", L2, "Ambient: rises from the hot plate.", Part(plate, "FX_HeatSmoke"), new Vector3(0f, 1f, 0f), new Vector3(0f, 1f, -5f));
                }
                {
                    var station = Station("IceGusts", ice, lake.Sky);
                    var fx = lake.Copy("Environment/Weather/FX_LakeIceGusts", station, station.position + new Vector3(-8f, 0.5f, 0f));
                    Gather(fx, new Vector3(1f, 0.6f, 3f));
                    var item = Add("Ice gusts", L3, "Ambient: low gusts sweep over the ice.", Particles(fx), new Vector3(0f, 0.4f, 0f), new Vector3(0f, 0.9f, -3f));
                    Dusk(item);
                    item.FindPropertyRelative("LoopRestartSeconds").floatValue = 5f;   // in the level a gust passes every 12 s
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            ShowcaseScenes.Save(scene, $"Built {SceneName}: {_list.arraySize} effects. Press Play: Left / Right switch, Space replays, P tours, H hides the text. Saved.");
        }

        static Material _sky;

        // The next station: a 50 m square of its level's ground.
        static Transform Station(string name, Material ground, Material sky)
        {
            _sky = sky;
            var station = new GameObject($"Station_{_list.arraySize + 1:00}_{name}").transform;
            station.SetParent(_root, false);
            station.position = new Vector3(_list.arraySize * Spacing, 0f, 0f);
            var plane = ShowcaseScenes.Ground(station, station.position, 50f);
            plane.GetComponent<Renderer>().sharedMaterial = ground;
            return station;
        }

        static ParticleSystem Effect(Transform station, string prefab, Vector3 position) =>
            Particles(ShowcaseScenes.Place(Fx + prefab + ".prefab", station, position));

        static ParticleSystem Particles(GameObject go) => go != null ? go.GetComponent<ParticleSystem>() : null;

        static ParticleSystem Part(GameObject go, string name) =>
            go == null ? null : go.GetComponentsInChildren<ParticleSystem>(true).FirstOrDefault(p => p.name == name);

        // In the level these effects are spread over the whole course: let the same particles appear in front of the camera.
        static void Gather(GameObject effect, Vector3 box)
        {
            if (effect == null || !effect.TryGetComponent<ParticleSystem>(out var particles))
                return;
            var shape = particles.shape;
            shape.scale = box;
        }

        // The key is flat; in the level it spins.
        static void Turn(GameObject key)
        {
            if (key != null)
                key.transform.Rotate(0f, 60f, 0f, Space.World);
        }

        // Something for the wind to blow around: two of the level's tumbleweeds or plants, if they are there.
        static void Bushes(ShowcaseLevelProps desert, Transform station)
        {
            var bush = AssetDatabase.FindAssets("TumbleBush t:Prefab", new[] { "Assets/_Project" }).Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault();
            if (bush == null)
                return;
            foreach (var spot in new[] { new Vector3(-2.5f, 0f, 1f), new Vector3(3f, 0f, 2f) })
            {
                var go = ShowcaseScenes.Place(bush, station, station.position + spot, spot.x * 40f);
                go.transform.position += Vector3.up * -ShowcaseScenes.WorldBounds(go).min.y;
                foreach (var body in go.GetComponentsInChildren<Rigidbody>())
                    body.isKinematic = true;   // a prop here: it stays in the picture
            }
        }

        static void Dusk(SerializedProperty item) => item.FindPropertyRelative("Daylight").floatValue = 0.2f;

        static void Ball(SerializedProperty item, Transform station, Vector3 from, Vector3 to, float seconds)
        {
            var ball = ShowcaseScenes.Place(GolfBallPrefabMenu.PrefabPath, station, station.position + from);
            item.FindPropertyRelative("Ball").objectReferenceValue = ball != null ? ball.transform : null;
            item.FindPropertyRelative("BallFrom").vector3Value = from;
            item.FindPropertyRelative("BallTo").vector3Value = to;
            item.FindPropertyRelative("BallSeconds").floatValue = seconds;
        }

        static Vector3 ViewFrom(Vector3 facing, float distance, float height)
        {
            facing.y = 0f;
            return (facing.sqrMagnitude > 0.01f ? facing.normalized : Vector3.back) * distance + Vector3.up * height;
        }

        // Adds the station made last; focus is relative to it.
        static SerializedProperty Add(string title, string level, string trigger, ParticleSystem effect, Vector3 focus, Vector3 viewOffset)
        {
            var station = _root.GetChild(_root.childCount - 1);
            var target = new GameObject("CameraFocus").transform;
            target.SetParent(station, false);
            target.localPosition = focus;

            _list.arraySize++;
            var item = _list.GetArrayElementAtIndex(_list.arraySize - 1);
            item.FindPropertyRelative("Title").stringValue = title;
            item.FindPropertyRelative("Level").stringValue = level;
            item.FindPropertyRelative("Trigger").stringValue = trigger;
            item.FindPropertyRelative("Effect").objectReferenceValue = effect;
            item.FindPropertyRelative("Focus").objectReferenceValue = target;
            item.FindPropertyRelative("ViewOffset").vector3Value = viewOffset;
            item.FindPropertyRelative("Sky").objectReferenceValue = _sky;
            // A new array element copies the one before it: clear what only some stations use.
            item.FindPropertyRelative("Daylight").floatValue = 1f;
            item.FindPropertyRelative("LoopRestartSeconds").floatValue = 0f;
            item.FindPropertyRelative("Ball").objectReferenceValue = null;
            item.FindPropertyRelative("Skid").boolValue = false;
            item.FindPropertyRelative("EmitCount").intValue = 0;
            item.FindPropertyRelative("Cracks").arraySize = 0;
            return item;
        }
    }
}
