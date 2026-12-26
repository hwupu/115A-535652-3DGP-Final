using Project3DGP.Game.Effects;
using Project3DGP.Game.Showcase;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Showcase > Build Sound Effects Scene (#54): Scenes/Showcase/SC_Sounds.unity, to record every game sound
    /// for the slides (Form A: play the sounds and show what triggers them). SoundShowcase lists them from the most
    /// interesting to the least (the order of the rows in Fill), music last, with the trigger event. The sounds come from
    /// the assets the game plays: the SoundSets, the L2 / L3 scene objects that own a clip, and the picked music.
    /// Each sound effect is acted out on a set (SoundStageBuilder / SoundStage): garden, desert corner, lake corner.
    /// SoundSet extras that no code plays (ScarabHit, SandLanding, IceCrack, GuardianHit, SnowLanding: early plans) are left out.
    /// An existing scene is rebuilt only after a dialog.
    /// </summary>
    public static class ShowcaseSoundSceneMenu
    {
        const string SceneName = "SC_Sounds";
        const string All = "every level", Garden = "Sunny Garden", Desert = "Windy Desert", Lake = "Frozen Lake", Menus = "menus";

        [MenuItem(MagicMenuUtil.Root + "Showcase/Build Sound Effects Scene", priority = ShowcaseScenes.Priority + 2)]
        static void Build()
        {
            if (AddSoundsMenu.Clips(AddSoundsMenu.UiClick.Group).Length == 0)
            {
                MagicMenuUtil.Log("No Kenney Impact Sounds found (pull the branch).");
                return;
            }
            if (!SoundStageBuilder.PrepareAssets())
                return;
            foreach (var level in new[] { "L1_Garden", "L2_Desert", "L3_Lake" })
                AddSoundsMenu.EnsureSet(level);

            if (!ShowcaseScenes.Open(SceneName, out var scene) ||
                !ShowcaseScenes.ConfirmRebuild(scene, SceneName, "Stage", "SoundShowcase"))
                return;

            var soundStage = SoundStageBuilder.Build(scene);

            var go = new GameObject("SoundShowcase");
            var sfx = Source(go.transform, "Sfx");
            var music = Source(go.transform, "Music");
            var showcase = go.AddComponent<SoundShowcase>();
            var so = new SerializedObject(showcase);
            so.FindProperty("sfxSource").objectReferenceValue = sfx;
            so.FindProperty("musicSource").objectReferenceValue = music;
            so.FindProperty("stage").objectReferenceValue = soundStage;
            var list = so.FindProperty("entries");
            list.arraySize = 0;
            Fill(scene, list);
            so.ApplyModifiedPropertiesWithoutUndo();

            ShowcaseScenes.Save(scene, $"Built {SceneName}: {list.arraySize} sounds. Press Play: Up / Down select, Space plays, P plays all, H hides the text. Saved.");
        }

        static void Fill(Scene scene, SerializedProperty list)
        {
            SoundSet Set(string level) => AssetDatabase.LoadAssetAtPath<SoundSet>(AddSoundsMenu.SetPath(level));
            SoundSet l1 = Set("L1_Garden"), l2 = Set("L2_Desert"), l3 = Set("L3_Lake");
            using var desert = new ShowcaseLevelProps(scene, "L2_Desert");
            using var lake = new ShowcaseLevelProps(scene, "L3_Lake");

            const string golem = "Gameplay/Hazards/Golem", door = "Environment/Kenney/AutomaticDoor", cup = "Gameplay/Goal/Cup";
            Clip(list, "L2 and L3", "Golem \"huh?\"", "The golem notices the resting ball", desert.Clip(golem, "DesertGolem", "noticeSound"), 1f, SoundAction.GolemNotice);
            Clip(list, "L2 and L3", "Golem kick", "The golem kicks the ball away", desert.Clip(golem, "DesertGolem", "kickSound"), 1f, SoundAction.GolemKick);
            FromSet(list, Lake, "Ice cracks", "The first crack opens by the tee", l3, "LakeFracture", SoundAction.IceFracture);
            FromSet(list, Garden, "Cat wakes up", "The danger bar is full: the level is lost", l1, "CatWake", SoundAction.CatWake);
            FromSet(list, All, "Sledgehammer", "A shot with the sledgehammer", l1, nameof(SoundSet.ShotHammer), SoundAction.SwingHammer);
            Clip(list, Desert, "Win fanfare", "The ball sinks into the desert cup", desert.Clip(cup, "DesertHoleFinish", "winSound"), 0.8f, SoundAction.DesertWin);
            Clip(list, Lake, "Victory chime", "The ball drops into the last cup", AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Project/Audio/LakeVictory.wav"), 1f, SoundAction.LakeWin);
            Clip(list, Desert, "Gate sinks", "The key is collected: the arena gate opens", desert.Clip(door, "DesertDoor", "openSound"), 1f, SoundAction.DesertGate);
            FromSet(list, Lake, "Lever chime", "The ball hits a rescue lever", l3, "RescueChime", SoundAction.SwitchChime);
            FromSet(list, Garden, "Pond splash", "The ball lands in the pond", l1, "PondSplash", SoundAction.PondSplash);
            FromSet(list, All, "Goal reached", "The ball drops into the cup or hits a target", l1, nameof(SoundSet.GoalReached), SoundAction.Goal);
            FromSet(list, All, "Level up", "Enough XP: the hamster unlocks a club or a skill", l1, nameof(SoundSet.LevelUp), SoundAction.LevelUp);
            FromSet(list, All, "Portal opens", "All goals are met: the exit opens", l1, nameof(SoundSet.GateOpen), SoundAction.GateOpen);
            FromSet(list, Garden, "Cat suspicious", "Danger bar at Warning: the cat looks around", l1, "CatSuspicious", SoundAction.CatSuspicious);
            FromSet(list, All, "Time up", "The danger bar is full", l1, nameof(SoundSet.LevelFailed), SoundAction.TimeUp);
            FromSet(list, All, "Golf club", "A shot with the standard club", l1, nameof(SoundSet.ShotClub), SoundAction.SwingClub);
            FromSet(list, All, "Mysterious tool", "A small, precise tap", l1, nameof(SoundSet.ShotTap), SoundAction.SwingTap);
            FromSet(list, Lake, "Snow catch", "The ball sinks into a snow patch and stops", l3, "SnowCatch", SoundAction.SnowCatch);
            FromSet(list, All, "XP seed", "The ball picks up a sunflower seed", l1, nameof(SoundSet.XpCollect), SoundAction.XpSeed);
            Clip(list, Desert, "Storm wind", "Loops near the wind zones", AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/ThirdParty/Freesound/sfx_wind_storm_loop_136287.mp3"), 0.8f, SoundAction.StormWind);
            FromSet(list, Lake, "Patrol click", "The ice golem goes back to his patrol", l3, "PatrolResume", SoundAction.PatrolResume);
            FromSet(list, All, "Hard bounce", "The ball hits a wall, rock or tree", l1, nameof(SoundSet.BounceHard), SoundAction.BallHitHard);
            Steps(list, lake, "ice", "Steps on ice", "The hamster walks over the ice", SoundAction.IceSteps);
            Steps(list, lake, "snow", "Steps on snow", "The hamster walks over snow", SoundAction.SnowSteps);
            FromSet(list, Garden, "Steps on grass", "The hamster walks (one step every 0.7 m)", l1, nameof(SoundSet.Footstep), SoundAction.Footsteps);
            FromSet(list, Desert, "Steps on sand", "The hamster walks over sand", l2, nameof(SoundSet.Footstep), SoundAction.SandSteps);
            FromSet(list, Garden, "Ball lands on grass", "The ball bounces (louder when faster)", l1, nameof(SoundSet.BounceGround), SoundAction.BallLand);
            FromSet(list, Desert, "Ball lands on sand", "The ball bounces (louder when faster)", l2, nameof(SoundSet.BounceGround), SoundAction.SandLand);
            FromSet(list, Lake, "Ball lands on ice", "The ball bounces (louder when faster)", l3, nameof(SoundSet.BounceGround), SoundAction.IceLand);
            FromSet(list, All, "Out of bounds", "The ball leaves the course and is put back", l1, nameof(SoundSet.OutOfBounds), SoundAction.OutOfBounds);
            Clip(list, All, "Club card", "A club is picked (keys 1-3, wheel or a click)", AssetDatabase.LoadAssetAtPath<AudioClip>(LevelUiMenu.SelectSoundPath), 0.5f);
            OwnCue(list, Menus, "Button click", "Any menu button", AddSoundsMenu.UiClick);
            OwnCue(list, Menus, "Back / close", "Back, Cancel, Close, Skip or Resume", AddSoundsMenu.UiBack);
            OwnCue(list, Menus, "Volume slider", "Dragging a volume slider in Settings", AddSoundsMenu.UiSlider);

            // Music last: each track runs for 10 s.
            foreach (var (sceneName, musicPath, volume, jingle) in AddMusicMenu.Tracks())
            {
                if (jingle != null)
                    Clip(list, sceneName, "Rescue fanfare", "The Ending opens: the princess is rescued", AssetDatabase.LoadAssetAtPath<AudioClip>(jingle), 1f);
                Music(list, sceneName, AssetDatabase.LoadAssetAtPath<AudioClip>(musicPath), volume);
            }
            Music(list, "L2_Desert", desert.Clip("Music", "MusicPlayer", "music"), 1f);
            Music(list, "L3_Lake", lake.Clip("Music", "MusicPlayer", "music"), 1f);
        }

        static AudioSource Source(Transform parent, string name)
        {
            var audio = new GameObject(name).AddComponent<AudioSource>();
            audio.transform.SetParent(parent, false);
            audio.playOnAwake = false;
            audio.spatialBlend = 0f;
            return audio;
        }

        // A new row, emptied (a new array element copies the one before it).
        static SerializedProperty Next(SerializedProperty list, string where, string title, string trigger, SoundAction action)
        {
            list.arraySize++;
            var item = list.GetArrayElementAtIndex(list.arraySize - 1);
            item.FindPropertyRelative("Group").stringValue = where;
            item.FindPropertyRelative("Title").stringValue = title;
            item.FindPropertyRelative("Trigger").stringValue = trigger;
            item.FindPropertyRelative("Action").enumValueIndex = (int)action;
            item.FindPropertyRelative("Set").objectReferenceValue = null;
            item.FindPropertyRelative("Key").stringValue = "";
            item.FindPropertyRelative("Music").objectReferenceValue = null;
            var cue = item.FindPropertyRelative("Cue");
            cue.FindPropertyRelative("Clips").arraySize = 0;
            cue.FindPropertyRelative("Volume").floatValue = 1f;
            return item;
        }

        static void FromSet(SerializedProperty list, string where, string title, string trigger, SoundSet set, string key, SoundAction action)
        {
            if (set == null)
                return;
            var item = Next(list, where, title, trigger, action);
            item.FindPropertyRelative("Set").objectReferenceValue = set;
            item.FindPropertyRelative("Key").stringValue = key;
        }

        static void OwnCue(SerializedProperty list, string where, string title, string trigger, (string Group, float Volume) pick) =>
            Cue(Next(list, where, title, trigger, SoundAction.None), pick.Volume, AddSoundsMenu.Clips(pick.Group));

        static void Clip(SerializedProperty list, string where, string title, string trigger, AudioClip clip, float volume, SoundAction action = SoundAction.None)
        {
            if (clip == null)
            {
                MagicMenuUtil.Log($"No clip for \"{title}\" (skipped)");
                return;
            }
            Cue(Next(list, where, title, trigger, action), volume, clip);
        }

        // The hamster's steps on ice / snow, from LakeFootsteps on the avatar in L3.
        static void Steps(SerializedProperty list, ShowcaseLevelProps lake, string field, string title, string trigger, SoundAction action)
        {
            var avatar = lake.Find("Gameplay/Player/GolferAvatar");
            var steps = avatar != null ? avatar.GetComponent("LakeFootsteps") : null;
            if (steps == null)
                return;
            var source = new SerializedObject(steps).FindProperty(field);
            var clips = source.FindPropertyRelative("Clips");
            var array = new AudioClip[clips.arraySize];
            for (var i = 0; i < array.Length; i++)
                array[i] = (AudioClip)clips.GetArrayElementAtIndex(i).objectReferenceValue;
            Cue(Next(list, Lake, title, trigger, action), source.FindPropertyRelative("Volume").floatValue, array);
        }

        static void Music(SerializedProperty list, string sceneName, AudioClip track, float volume)
        {
            if (track == null)
                return;
            var item = Next(list, sceneName, "Music", $"Background music in {sceneName} (loops)", SoundAction.None);
            item.FindPropertyRelative("Music").objectReferenceValue = track;
            item.FindPropertyRelative("Cue").FindPropertyRelative("Volume").floatValue = volume;
        }

        static void Cue(SerializedProperty item, float volume, params AudioClip[] clips)
        {
            var cue = item.FindPropertyRelative("Cue");
            cue.FindPropertyRelative("Volume").floatValue = volume;
            var array = cue.FindPropertyRelative("Clips");
            array.arraySize = clips.Length;
            for (var i = 0; i < clips.Length; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = clips[i];
        }
    }
}
