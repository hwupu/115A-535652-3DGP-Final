using System;
using System.Collections.Generic;
using System.Linq;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    public static class LakeAudioMenu
    {
        const string Track = "Assets/ThirdParty/Freesound/bgm_l3_ice_cavern_loop_368574.mp3";
        internal static readonly (string Key, float Volume)[] Cues =
        {
            (LakeSounds.Fracture, 1f), (LakeSounds.SnowCatch, 0.75f),
            (LakeSounds.RescueChime, 0.8f), (LakeSounds.PatrolResume, 1f)
        };

        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Set Up Audio", priority = MagicMenuUtil.LevelPriority + 52)]
        static void SetUp()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            var players = LakePlayableSetupMenu.InScene<MusicPlayer>(scene);
            var managers = LakePlayableSetupMenu.InScene<GameplaySounds>(scene);
            if (players.Count > 1 || managers.Count > 1 ||
                LakePlayableSetupMenu.InScene<ShotController>(scene).Count != 1 ||
                LakePlayableSetupMenu.InScene<GolfBall>(scene).Count != 1 ||
                LakePlayableSetupMenu.InScene<GolferAvatar>(scene).Count != 1)
            {
                Debug.LogWarning("[Magic] Check for missing or duplicate Lake gameplay and audio components first.");
                return;
            }

            var set = AddSoundsMenu.EnsureSet(scene.name);
            if (managers.Count == 1 && managers[0].Sounds != set)
            {
                Debug.LogWarning("[Magic] Kept the existing GameplaySounds assignment. Assign Sounds_L3_Lake and rerun.");
                return;
            }

            var pending = new List<NamedSoundCue>();
            foreach (var (key, volume) in Cues)
            {
                if (set.Extras.Any(e => e.Name == key)) continue;
                var path = $"Assets/_Project/Audio/{key}.wav";
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if (clip == null)
                {
                    Debug.LogWarning("[Magic] Missing Lake sound " + path);
                    return;
                }
                pending.Add(new NamedSoundCue { Name = key, Cue = new SoundCue { Clips = new[] { clip }, Volume = volume } });
            }
            var music = AssetDatabase.LoadAssetAtPath<AudioClip>(Track);
            if (players.Count == 0 && music == null)
            {
                Debug.LogWarning("[Magic] Missing " + Track);
                return;
            }

            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            if (!EditorApplication.ExecuteMenuItem(MagicMenuUtil.Root + "Game/Add Sounds"))
                throw new InvalidOperationException("[Magic] Could not run Game > Add Sounds.");
            if (pending.Count > 0)
            {
                Undo.RecordObject(set, "Add Lake sound effects");
                set.Extras.AddRange(pending);
                EditorUtility.SetDirty(set);
                AssetDatabase.SaveAssetIfDirty(set);
            }
            if (players.Count == 0)
            {
                var go = new GameObject("Music");
                var source = go.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                source.priority = 0;
                var player = new SerializedObject(go.AddComponent<MusicPlayer>());
                player.FindProperty("music").objectReferenceValue = music;
                player.FindProperty("volume").floatValue = 0.22f; // Match the Desert ambience mix.
                player.ApplyModifiedPropertiesWithoutUndo();
                Undo.RegisterCreatedObjectUndo(go, "Add Lake music");
                EditorSceneManager.MarkSceneDirty(scene);
            }
            Undo.SetCurrentGroupName("Set up Lake audio");
            Undo.CollapseUndoOperations(group);
            MagicMenuUtil.Log($"Lake audio: added {pending.Count} cues, kept {Cues.Length - pending.Count}. " +
                              (players.Count == 0 ? "Added Ice Cavern Loop." : "Kept existing music."));
        }
    }
}
