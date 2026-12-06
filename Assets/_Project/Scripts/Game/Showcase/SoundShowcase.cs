using System;
using System.Collections;
using System.Collections.Generic;
using Project3DGP.Game.Effects;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project3DGP.Game.Showcase
{
    /// <summary>
    /// One sound on the list. The sound comes from (first match): a level's SoundSet + Key (so it is always the
    /// clip the game plays), a music track, or the entry's own Cue.
    /// </summary>
    [Serializable]
    public class SoundEntry
    {
        [Tooltip("Group header on the list (e.g. \"L1 Sunny Garden\").")]
        public string Group = "";
        public string Title = "Sound";
        [Tooltip("What triggers it in the game (shown under the title).")]
        public string Trigger = "";
        [Header("Source (first match)")]
        public SoundSet Set;
        [Tooltip("SoundSet field (ShotClub, BounceGround, GoalReached...) or the name of one of its Extras.")]
        public string Key = "";
        public AudioClip Music;
        public SoundCue Cue = new();
        [Tooltip("What the stage acts out (the sound plays at the event's moment). None = just the sound.")]
        public SoundAction Action;
    }

    /// <summary>
    /// Recording scene for the slides (#54; Form A: play the sounds and show their trigger events): every game sound on
    /// a list, grouped by level, with its trigger event and a level meter. Plays in 2D (no distance fall-off).
    /// With a SoundStage, each sound's event is acted out (swing, ball lands, footsteps, cat wakes, portal opens...)
    /// and the sound plays at that moment.
    ///   Up / Down   select          Space   play          P   play all in order          H   hide the text
    /// Music plays for <see cref="musicSeconds"/> at its Cue volume and fades out. L2 / L3 owners: add your sounds as rows in the Inspector.
    /// Built by Magic > Showcase > Build Sound Effects Scene.
    /// </summary>
    public class SoundShowcase : MonoBehaviour
    {
        [SerializeField] AudioSource sfxSource;
        [SerializeField] AudioSource musicSource;
        [Tooltip("Optional: acts out each sound's trigger event.")]
        [SerializeField] SoundStage stage;
        [SerializeField] List<SoundEntry> entries = new();
        [Tooltip("Seconds of each music track (then it fades out).")]
        [SerializeField] float musicSeconds = 10f;
        [Tooltip("Gap after each sound effect when playing all (P).")]
        [SerializeField] float gapSeconds = 1.2f;

        readonly List<string> _lines = new();
        readonly List<int> _lineOfEntry = new();
        readonly float[] _samples = new float[256];
        int _index;
        bool _hidden;
        float _level;
        Coroutine _playAll, _musicFade;

        void Start()
        {
            // List lines: a "#" header whenever the group changes, then the entries.
            var group = (string)null;
            for (var i = 0; i < entries.Count; i++)
            {
                if (entries[i].Group != group)
                {
                    group = entries[i].Group;
                    _lines.Add("# " + group);
                }
                _lineOfEntry.Add(_lines.Count);
                _lines.Add(entries[i].Title);
            }
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && entries.Count > 0)
            {
                if (keyboard.downArrowKey.wasPressedThisFrame) Select(_index + 1);
                if (keyboard.upArrowKey.wasPressedThisFrame) Select(_index - 1);
                if (keyboard.spaceKey.wasPressedThisFrame) Play(entries[_index]);
                if (keyboard.pKey.wasPressedThisFrame) TogglePlayAll();
                if (keyboard.hKey.wasPressedThisFrame) _hidden = !_hidden;
            }
            _level = Mathf.Lerp(_level, Mathf.Max(Rms(sfxSource), Rms(musicSource)) * 3f, 1f - Mathf.Exp(-20f * Time.deltaTime));
        }

        float Rms(AudioSource source)
        {
            if (source == null || !source.isPlaying)
                return 0f;
            source.GetOutputData(_samples, 0);
            var sum = 0f;
            foreach (var sample in _samples)
                sum += sample * sample;
            return Mathf.Sqrt(sum / _samples.Length);
        }

        void Select(int index)
        {
            if (_playAll != null)
                return;   // the play-all order owns the selection
            _index = (index % entries.Count + entries.Count) % entries.Count;
        }

        /// <summary>
        /// Plays an entry; returns how long its sound lasts (seconds). With a stage, the stage acts out the event and
        /// plays the sound at its moment (wait for stage.IsBusy to know when it is over).
        /// </summary>
        float Play(SoundEntry entry)
        {
            if (stage != null)
            {
                if (entry.Music == null && entry.Action != SoundAction.None)
                {
                    StopMusic();
                    stage.Perform(entry.Action, () => PlayCue(entry), entry.Set != null ? entry.Set.StepDistance : 0.7f);
                    return 0f;
                }
                stage.Perform(SoundAction.None, null);   // reset the set and go back to the main view
            }
            if (entry.Music != null)
            {
                if (_musicFade != null)
                    StopCoroutine(_musicFade);
                musicSource.Stop();
                musicSource.clip = entry.Music;
                musicSource.volume = entry.Cue.Volume;   // the track's level (PulseBox: 0.45, as in its MusicPlayer)
                musicSource.Play();
                _musicFade = StartCoroutine(FadeMusicAfter(musicSeconds));
                return musicSeconds + 1f;
            }

            StopMusic();
            return PlayCue(entry);
        }

        float PlayCue(SoundEntry entry)
        {
            var cue = Resolve(entry);
            var clip = cue?.Pick();
            if (clip == null)
            {
                Debug.LogWarning($"[Showcase] No clip for \"{entry.Title}\".");
                return 0.2f;
            }
            sfxSource.pitch = cue.PickPitch();
            sfxSource.PlayOneShot(clip, cue.Volume);
            return clip.length / Mathf.Max(0.1f, sfxSource.pitch);
        }

        static SoundCue Resolve(SoundEntry entry)
        {
            if (entry.Set == null)
                return entry.Cue;
            var set = entry.Set;
            return entry.Key switch
            {
                nameof(SoundSet.ShotClub) => set.ShotClub,
                nameof(SoundSet.ShotHammer) => set.ShotHammer,
                nameof(SoundSet.ShotTap) => set.ShotTap,
                nameof(SoundSet.BounceGround) => set.BounceGround,
                nameof(SoundSet.BounceHard) => set.BounceHard,
                nameof(SoundSet.OutOfBounds) => set.OutOfBounds,
                nameof(SoundSet.Footstep) => set.Footstep,
                nameof(SoundSet.GoalReached) => set.GoalReached,
                nameof(SoundSet.GateOpen) => set.GateOpen,
                nameof(SoundSet.XpCollect) => set.XpCollect,
                nameof(SoundSet.LevelUp) => set.LevelUp,
                nameof(SoundSet.LevelFailed) => set.LevelFailed,
                _ => set.Extra(entry.Key),
            };
        }

        void StopMusic()
        {
            if (_musicFade != null)
                StopCoroutine(_musicFade);
            _musicFade = null;
            musicSource.Stop();
        }

        IEnumerator FadeMusicAfter(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            var start = musicSource.volume;
            for (var t = 0f; t < 1f; t += Time.deltaTime)
            {
                musicSource.volume = start * (1f - t);
                yield return null;
            }
            musicSource.Stop();
            _musicFade = null;
        }

        void TogglePlayAll()
        {
            if (_playAll != null)
            {
                StopCoroutine(_playAll);
                _playAll = null;
                StopMusic();
                return;
            }
            _playAll = StartCoroutine(PlayAll());
        }

        IEnumerator PlayAll()
        {
            for (var i = 0; i < entries.Count; i++)
            {
                _index = i;
                var seconds = Play(entries[i]);
                yield return null;   // the stage starts its event
                while (stage != null && stage.IsBusy)
                    yield return null;
                yield return new WaitForSeconds(seconds + gapSeconds);
            }
            _playAll = null;
        }

        void OnGUI()
        {
            if (_hidden || entries.Count == 0)
                return;
            ShowcaseOverlay.Help((_playAll != null ? "P stop" : "P play all") + "   ·   Up / Down select   ·   Space play   ·   H hide text");
            ShowcaseOverlay.List(_lines, _lineOfEntry.Count > _index ? _lineOfEntry[_index] : 0);
            var entry = entries[_index];
            ShowcaseOverlay.Meter(_level);
            ShowcaseOverlay.Caption(entry.Title, string.IsNullOrEmpty(entry.Group) ? entry.Trigger : $"{entry.Group}   ·   {entry.Trigger}");
        }
    }
}
