using Project3DGP.Game.Showcase;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Showcase > Build Particle Effects Scene (#54): Scenes/Showcase/SC_Particles.unity, to record every particle
    /// effect for the slides (Form A: particles must be shown as video). One station per effect in a row along +X,
    /// each with the prop it belongs to and an instance of the game's prefab from Prefabs/FX (edit the prefab and the
    /// scene follows):
    ///   Impact sparks (hamster + ball) · Water splash (pond) · Confetti (cup) · Cat Zzz (cat) · Falling leaves (tree) · Fireflies (bushes)
    /// ParticleShowcase moves the camera between them (Left / Right, P = tour). L2 / L3 owners add their effects as new
    /// stations by hand (Inspector list). Built once: if the scene already has a ParticleShowcase, nothing is added.
    /// </summary>
    public static class ShowcaseParticleSceneMenu
    {
        const string SceneName = "SC_Particles";
        const float Spacing = 8f;
        const string Fx = ParticlePrefabs.Folder + "/";
        const string Prefabs = PlaceholderPrefabsMenu.Folder + "/";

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

            if (!ShowcaseScenes.Open(SceneName, out var scene))
                return;
            if (Object.FindAnyObjectByType<ParticleShowcase>(FindObjectsInactive.Include) != null)
            {
                MagicMenuUtil.Log($"Skipped: {SceneName} already has a ParticleShowcase. Press Play, then P for the tour.");
                return;
            }

            var root = new GameObject("Stations").transform;
            ShowcaseScenes.Ground(root, new Vector3(Spacing * 2.5f, 0f, 0f), 80f);
            var showcase = new GameObject("ParticleShowcase").AddComponent<ParticleShowcase>();
            var so = new SerializedObject(showcase);
            so.FindProperty("cameraTransform").objectReferenceValue = Camera.main.transform;
            var list = so.FindProperty("stations");
            list.arraySize = 0;
            var index = 0;

            // 1. Impact sparks: the hamster next to the ball, sparks at the ball.
            {
                var station = Station(root, index, "ImpactSparks");
                ShowcaseScenes.Place(Prefabs + "Characters/Hamster.prefab", station, station.position + new Vector3(-0.45f, 0f, -0.75f), 30f);
                ShowcaseScenes.Place(GolfBallPrefabMenu.PrefabPath, station, station.position + new Vector3(0f, GolfBallPrefabMenu.Diameter / 2f, 0f));
                var fx = Effect(station, "FX_ImpactSparks", station.position + new Vector3(0f, 0.1f, 0f));
                Add(list, index++, "Impact sparks", "Every shot: a burst at the ball when the club hits it (ShotImpactEffect).",
                    fx, Focus(station, new Vector3(0f, 0.4f, 0f)), new Vector3(2.2f, 0.9f, -2.2f));
            }
            // 2. Water splash: the pond, splash in the middle.
            {
                var station = Station(root, index, "WaterSplash");
                ShowcaseScenes.Place(Prefabs + "Course/Pond.prefab", station, station.position);
                var fx = Effect(station, "FX_WaterSplash", station.position + new Vector3(0f, 0.05f, 0f));
                Add(list, index++, "Water splash", "The ball lands in a pond (BallTriggerEffect on the pond); in L1 it also splashes the cat awake.",
                    fx, Focus(station, new Vector3(0f, 0.4f, 0f)), new Vector3(0f, 1.6f, -3.5f));
            }
            // 3. Confetti: the cup, confetti from the hole.
            {
                var station = Station(root, index, "Confetti");
                var cup = ShowcaseScenes.Place(Prefabs + "Course/Cup.prefab", station, station.position);
                var top = cup != null ? ShowcaseScenes.WorldBounds(cup).center : station.position;
                var fx = Effect(station, "FX_Confetti", new Vector3(top.x, station.position.y + 0.05f, top.z));
                Add(list, index++, "Confetti", "The ball drops into the cup: the level goal is met (BallTriggerEffect on the cup).",
                    fx, Focus(station, new Vector3(0f, 1.4f, 0f)), new Vector3(0f, 1.2f, -6f));
            }
            // 4. Zzz above the cat's head.
            {
                var station = Station(root, index, "CatZzz");
                var cat = ShowcaseScenes.Place(Prefabs + "Characters/Cat.prefab", station, station.position, 180f);
                var bounds = cat != null ? ShowcaseScenes.WorldBounds(cat) : new Bounds(station.position + Vector3.up * 0.5f, Vector3.one);
                var fx = Effect(station, "FX_CatZzz", new Vector3(bounds.center.x, bounds.max.y + 0.1f, bounds.center.z));
                var height = bounds.size.y;
                Add(list, index++, "Cat Zzz", "Loops while Sir Grumblepaws sleeps (Asleep, Twitching); stops when he opens his eyes (CatSleepEffect).",
                    fx, Focus(station, new Vector3(0f, height * 0.8f, 0f)), new Vector3(0.8f, height * 0.6f, -Mathf.Max(2.5f, height * 2.4f)));
            }
            // 5. Falling leaves under the tree's crown.
            {
                var station = Station(root, index, "FallingLeaves");
                var tree = ShowcaseScenes.Place(Prefabs + "Nature/Tree.prefab", station, station.position);
                var bounds = tree != null ? ShowcaseScenes.WorldBounds(tree) : new Bounds(station.position + Vector3.up * 2f, Vector3.one * 4f);
                var fx = Effect(station, "FX_FallingLeaves", new Vector3(bounds.center.x, bounds.min.y + bounds.size.y * 0.7f, bounds.center.z));
                Add(list, index++, "Falling leaves", "Ambient: leaves drift down from every tree in the Sunny Garden.",
                    fx, Focus(station, new Vector3(0f, bounds.size.y * 0.5f, 0f)), new Vector3(0f, 0.3f, -Mathf.Max(5f, bounds.size.y * 1.6f)));
            }
            // 6. Fireflies over a few bushes.
            {
                var station = Station(root, index, "Fireflies");
                ShowcaseScenes.Place(Prefabs + "Nature/Bush.prefab", station, station.position + new Vector3(-0.8f, 0f, 0.3f));
                ShowcaseScenes.Place(Prefabs + "Nature/Bush.prefab", station, station.position + new Vector3(0.9f, 0f, 0.6f), 70f);
                var fx = Effect(station, "FX_Fireflies", station.position + new Vector3(0f, 0.6f, 0f));
                Add(list, index++, "Fireflies", "Ambient: glowing fireflies over the garden bushes; each one is a real point light (Lights module).",
                    fx, Focus(station, new Vector3(0f, 0.7f, 0f)), new Vector3(0f, 0.8f, -4f));
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            ShowcaseScenes.Save(scene, $"Built {SceneName}: {index} effects. Press Play: Left / Right switch, Space replays, P tours, H hides the text. Saved.");
        }

        static Transform Station(Transform root, int index, string name)
        {
            var station = new GameObject($"Station_{index + 1}_{name}").transform;
            station.SetParent(root, false);
            station.position = new Vector3(index * Spacing, 0f, 0f);
            return station;
        }

        static ParticleSystem Effect(Transform station, string prefab, Vector3 position)
        {
            var go = ShowcaseScenes.Place(Fx + prefab + ".prefab", station, position);
            return go != null ? go.GetComponent<ParticleSystem>() : null;
        }

        static Transform Focus(Transform station, Vector3 offset)
        {
            var focus = new GameObject("CameraFocus").transform;
            focus.SetParent(station, false);
            focus.localPosition = offset;
            return focus;
        }

        static void Add(SerializedProperty list, int index, string title, string trigger, ParticleSystem effect, Transform focus, Vector3 viewOffset)
        {
            list.arraySize = index + 1;
            var item = list.GetArrayElementAtIndex(index);
            item.FindPropertyRelative("Title").stringValue = title;
            item.FindPropertyRelative("Trigger").stringValue = trigger;
            item.FindPropertyRelative("Effect").objectReferenceValue = effect;
            item.FindPropertyRelative("Focus").objectReferenceValue = focus;
            item.FindPropertyRelative("ViewOffset").vector3Value = viewOffset;
        }
    }
}
