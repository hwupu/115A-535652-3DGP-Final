using System.Collections.Generic;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Showcase;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Showcase > Build Sound Effects Scene (#54): Scenes/Showcase/SC_Sounds.unity, to record every game sound
    /// for the slides (Form A: play the sounds and show what triggers them). SoundShowcase lists them by group with the
    /// trigger event, from the same assets the game plays (docs/audio/sound-list.md):
    ///   Shots and progress (every level)  the shared SoundSet events, from Sounds_L1_Garden
    ///   L1 / L2 / L3                      each level's ground, wall, footstep and gate sounds + its extras
    ///   Menus (GUI)                       UiSounds clicks + the club card sound
    ///   Music                             the picked BGM tracks (Add Music) + the ending fanfare
    /// The hamster stands next to the list for the video. L2 / L3 owners add their own rows (e.g. music) in the Inspector.
    /// Built once: if the scene already has a SoundShowcase, nothing is added.
    /// </summary>
    public static class ShowcaseSoundSceneMenu
    {
        const string SceneName = "SC_Sounds";

        static readonly (string Level, string Name)[] Levels =
        {
            ("L1_Garden", "L1 Sunny Garden"), ("L2_Desert", "L2 Windy Desert"), ("L3_Lake", "L3 Frozen Lake"),
        };

        static readonly Dictionary<string, string> ExtraTriggers = new()
        {
            ["CatSuspicious"] = "The cat turns suspicious (danger bar at Warning)",
            ["CatWake"] = "The cat wakes up (danger bar full)",
            ["PondSplash"] = "The ball lands in the pond",
            ["ScarabHit"] = "A scarab hits the ball or the hamster",
            ["SandLanding"] = "The ball lands in a sand trap",
            ["IceCrack"] = "The ice cracks",
            ["GuardianHit"] = "The guardian hits or blocks the ball",
            ["SnowLanding"] = "The ball lands in snow",
        };

        [MenuItem(MagicMenuUtil.Root + "Showcase/Build Sound Effects Scene", priority = ShowcaseScenes.Priority + 2)]
        static void Build()
        {
            if (AddSoundsMenu.Clips(AddSoundsMenu.UiClick.Group).Length == 0)
            {
                MagicMenuUtil.Log("No Kenney Impact Sounds found (pull the branch).");
                return;
            }
            PlaceholderPrefabsMenu.CreateAll();
            foreach (var (level, _) in Levels)
                AddSoundsMenu.EnsureSet(level);

            if (!ShowcaseScenes.Open(SceneName, out var scene))
                return;
            if (Object.FindAnyObjectByType<SoundShowcase>(FindObjectsInactive.Include) != null)
            {
                MagicMenuUtil.Log($"Skipped: {SceneName} already has a SoundShowcase. Press Play, then P to play all.");
                return;
            }

            // Something to look at: the hamster on a patch of grass, right of the list.
            var stage = new GameObject("Stage").transform;
            ShowcaseScenes.Ground(stage, Vector3.zero, 20f);
            ShowcaseScenes.Place(PlaceholderPrefabsMenu.Folder + "/Characters/Hamster.prefab", stage, new Vector3(0.7f, 0f, 0f), 200f);
            var camera = Camera.main.transform;
            camera.SetPositionAndRotation(new Vector3(0f, 0.9f, -3f), Quaternion.Euler(8f, 0f, 0f));

            var go = new GameObject("SoundShowcase");
            var sfx = Source(go.transform, "Sfx");
            var music = Source(go.transform, "Music");
            var showcase = go.AddComponent<SoundShowcase>();
            var so = new SerializedObject(showcase);
            so.FindProperty("sfxSource").objectReferenceValue = sfx;
            so.FindProperty("musicSource").objectReferenceValue = music;
            var list = so.FindProperty("entries");
            list.arraySize = 0;

            var l1 = AssetDatabase.LoadAssetAtPath<SoundSet>(AddSoundsMenu.SetPath("L1_Garden"));
            const string shared = "Shots and progress (every level)";
            FromSet(list, shared, "Shot: standard club", "The hamster swings the standard golf club", l1, nameof(SoundSet.ShotClub));
            FromSet(list, shared, "Shot: sledgehammer", "The hamster smashes the ball with the sledgehammer", l1, nameof(SoundSet.ShotHammer));
            FromSet(list, shared, "Shot: mysterious tool", "A small precise tap with the mysterious tool", l1, nameof(SoundSet.ShotTap));
            FromSet(list, shared, "Out of bounds", "The ball leaves the course and is put back", l1, nameof(SoundSet.OutOfBounds));
            FromSet(list, shared, "Goal reached", "The ball drops into the cup or hits a target", l1, nameof(SoundSet.GoalReached));
            FromSet(list, shared, "XP seed collected", "The hamster picks up a sunflower seed (XP)", l1, nameof(SoundSet.XpCollect));
            FromSet(list, shared, "Level up", "Enough XP: the hamster levels up and unlocks a club or skill", l1, nameof(SoundSet.LevelUp));
            FromSet(list, shared, "Time up", "The danger bar is full: the level is lost", l1, nameof(SoundSet.LevelFailed));

            foreach (var (level, name) in Levels)
            {
                var set = AssetDatabase.LoadAssetAtPath<SoundSet>(AddSoundsMenu.SetPath(level));
                if (set == null)
                    continue;
                FromSet(list, name, "Ball lands", "The ball bounces on the ground (louder when faster)", set, nameof(SoundSet.BounceGround));
                FromSet(list, name, "Ball hits something hard", "The ball hits a wall, rock or tree", set, nameof(SoundSet.BounceHard));
                FromSet(list, name, "Footsteps", "The hamster walks (one step every 0.7 m)", set, nameof(SoundSet.Footstep));
                FromSet(list, name, "Gate opens", "All goals are met: the exit opens", set, nameof(SoundSet.GateOpen));
                foreach (var extra in set.Extras)
                    FromSet(list, name, extra.Name, ExtraTriggers.TryGetValue(extra.Name, out var trigger) ? trigger : "", set, extra.Name);
            }

            const string menus = "Menus (GUI)";
            OwnCue(list, menus, "Button click", "Any menu button", AddSoundsMenu.UiClick);
            OwnCue(list, menus, "Back / close", "Back, Cancel, Close, Skip or Resume", AddSoundsMenu.UiBack);
            OwnCue(list, menus, "Volume slider", "Dragging a volume slider in Settings", AddSoundsMenu.UiSlider);
            var select = AssetDatabase.LoadAssetAtPath<AudioClip>(LevelUiMenu.SelectSoundPath);
            if (select != null)
                Clip(list, menus, "Club card select", "A club is picked (keys 1-3, wheel or a click on the card)", select, 0.5f, music: false);

            foreach (var (sceneName, musicPath, volume, jingle) in AddMusicMenu.Tracks())
            {
                var track = AssetDatabase.LoadAssetAtPath<AudioClip>(musicPath);
                if (track != null)
                    Clip(list, "Music", $"{sceneName} music", $"Background music in {sceneName} (loops)", track, volume, music: true);
                var fanfare = jingle != null ? AssetDatabase.LoadAssetAtPath<AudioClip>(jingle) : null;
                if (fanfare != null)
                    Clip(list, "Music", $"{sceneName} fanfare", $"Plays once when {sceneName} opens: the princess is rescued", fanfare, 1f, music: false);
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            ShowcaseScenes.Save(scene, $"Built {SceneName}: {list.arraySize} sounds. Press Play: Up / Down select, Space plays, P plays all, H hides the text. Saved.");
        }

        static AudioSource Source(Transform parent, string name)
        {
            var audio = new GameObject(name).AddComponent<AudioSource>();
            audio.transform.SetParent(parent, false);
            audio.playOnAwake = false;
            audio.spatialBlend = 0f;
            return audio;
        }

        static SerializedProperty Next(SerializedProperty list, string group, string title, string trigger)
        {
            list.arraySize++;
            var item = list.GetArrayElementAtIndex(list.arraySize - 1);
            item.FindPropertyRelative("Group").stringValue = group;
            item.FindPropertyRelative("Title").stringValue = title;
            item.FindPropertyRelative("Trigger").stringValue = trigger;
            return item;
        }

        static void FromSet(SerializedProperty list, string group, string title, string trigger, SoundSet set, string key)
        {
            if (set == null)
                return;
            var item = Next(list, group, title, trigger);
            item.FindPropertyRelative("Set").objectReferenceValue = set;
            item.FindPropertyRelative("Key").stringValue = key;
        }

        static void OwnCue(SerializedProperty list, string group, string title, string trigger, (string Group, float Volume) pick)
        {
            var clips = AddSoundsMenu.Clips(pick.Group);
            var cue = Next(list, group, title, trigger).FindPropertyRelative("Cue");
            var array = cue.FindPropertyRelative("Clips");
            array.arraySize = clips.Length;
            for (var i = 0; i < clips.Length; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = clips[i];
            cue.FindPropertyRelative("Volume").floatValue = pick.Volume;
        }

        // A single clip: as music (Music field, plays on the music source) or as a one-shot cue.
        static void Clip(SerializedProperty list, string group, string title, string trigger, AudioClip clip, float volume, bool music)
        {
            var item = Next(list, group, title, trigger);
            var cue = item.FindPropertyRelative("Cue");
            cue.FindPropertyRelative("Volume").floatValue = volume;
            if (music)
            {
                item.FindPropertyRelative("Music").objectReferenceValue = clip;
                return;
            }
            var array = cue.FindPropertyRelative("Clips");
            array.arraySize = 1;
            array.GetArrayElementAtIndex(0).objectReferenceValue = clip;
        }
    }
}
